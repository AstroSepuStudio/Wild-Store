using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Int_ConveyorBelt : MonoBehaviour, IInteractable
{
    [SerializeField] StoreData _storeData;
    [SerializeField] TextMeshProUGUI _costTxt;
    [SerializeField] AudioSource _audioSource;
    [SerializeField] SFXData _paymentSFX;

    [SerializeField] Transform[] _clientPositions;
    [SerializeField] Transform[] _elementsPositions;
    [SerializeField] Transform[] _registeredElementsPositions;
    [SerializeField] Queue<NPC_BuyerState> _npcQueue = new();

    [SerializeField] float _shakeStrenght;

    List<PO_StoreElement> _elementsToPay = new();
    List<PO_StoreElement> _registeredElements = new();
    int _totalCost;

    bool _isErrorAnimationPlaying = false;
    bool _npcReached = false;

    private void Start()
    {
        DayNightCycleManager.OnDayEnd += ClosePayBox;
    }

    public void OnStartInteract(PlayerData playerData)
    {
        if (_elementsToPay.Count == 0 && _npcQueue.Count > 0 && _npcReached)
        {
            AudioManager.Instance.PlaySFX(_paymentSFX, _audioSource);
            _storeData.IncreaseStoreBalance(_totalCost);
            _totalCost = 0;
            _costTxt.SetText("Waiting...");

            NPC_BuyerState buyer = _npcQueue.Dequeue();
            buyer.OnFinishedBuying();

            int index = 0;
            foreach (var npc in _npcQueue)
            {
                npc.UpdateTargetPosition(_clientPositions[index]);
                index++;
            }

            foreach (var element in _registeredElements)
            {
                buyer.GetStateMachine().Basket.AddElement(element);
            }
            _registeredElements.Clear();

            _npcReached = false;
        }
        else
        {
            StartCoroutine(ErrorCostAnimation());
        }
    }

    public void ClosePayBox()
    {
        foreach (var element in _elementsToPay)
        {
            element.LeaveBuyingState();
            element.Drop();
            element.Trow(1);
        }

        foreach (var element in _registeredElements)
        {
            element.LeaveBuyingState();
            element.Drop();
            element.Trow(1);
        }

        _elementsToPay.Clear();
        _registeredElements.Clear();

        _totalCost = 0;
        _costTxt.SetText($"${_totalCost}");

        _npcQueue.Clear();
        _npcReached = false;
    }

    public bool IsFull()
    {
        if (_npcQueue.Count == _clientPositions.Length)
            return true;
        return false;
    }

    public void OnStopInteract(PlayerData playerData)
    {

    }

    public Transform EnterQueue(NPC_BuyerState npc)
    {
        _npcQueue.Enqueue(npc);

        int index = Mathf.Clamp(_npcQueue.Count - 1, 0, _clientPositions.Length - 1);

        return _clientPositions[index];
    }

    public void NPC_ReachedSpot(NPC_BuyerState buyer)
    {
        if (_npcQueue.Peek() == buyer)
        {
            StartCoroutine(TransferElementsToConveyorBelt(buyer.GetStateMachine().Basket));
            _npcReached = true;
        }
    }

    IEnumerator TransferElementsToConveyorBelt(PO_Container basket)
    {
        int index = 0;

        while (basket.HasElements())
        {
            PO_StoreElement element = basket.TakeElement();
            _elementsToPay.Add(element);
            element.transform.SetParent(_elementsPositions[index]);
            StartCoroutine(SmoothMoveAndRotate(element, 0.3f, true));
            index++;
            yield return null;
        }
    }

    IEnumerator SmoothMoveAndRotate(PO_StoreElement element, float duration, bool enterBuyState)
    {
        Transform elementTransform = element.transform;
        elementTransform.GetLocalPositionAndRotation(out Vector3 startPosition, out Quaternion startRotation);
        elementTransform.localScale = Vector3.one;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            elementTransform.SetLocalPositionAndRotation(
                Vector3.Lerp(startPosition, Vector3.zero, t), 
                Quaternion.Slerp(startRotation, Quaternion.identity, t));
            yield return null;
        }

        elementTransform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        if (enterBuyState)
            element.EnterBuyingState(this);
    }

    IEnumerator SmoothMoveAndRotate(Transform element, float duration)
    {
        element.GetLocalPositionAndRotation(out Vector3 startPosition, out Quaternion startRotation);
        element.localScale = Vector3.one;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            element.SetLocalPositionAndRotation(
                Vector3.Lerp(startPosition, Vector3.zero, t),
                Quaternion.Slerp(startRotation, Quaternion.identity, t));
            yield return null;
        }

        element.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    public void PlayerInteractedWithObject(PO_StoreElement element)
    {
        _registeredElements.Add(element);
        _elementsToPay.Remove(element);
        _totalCost += element.GetPrice();
        _costTxt.SetText($"${_totalCost}");

        foreach (Transform pos in _registeredElementsPositions)
        {
            if (pos.childCount != 0) continue;

            element.transform.SetParent(pos);
        }

        StartCoroutine(SmoothMoveAndRotate(element, 0.3f, false));

        if (_elementsPositions[0].childCount != 0 || _elementsPositions[1].childCount != 0) 
            return;

        for (int i = 2; i < _elementsPositions.Length; i++)
        {
            if (_elementsPositions[i].childCount == 0) continue;

            Transform child = _elementsPositions[i].GetChild(0);
            child.SetParent(_elementsPositions[i - 2]);
            StartCoroutine(SmoothMoveAndRotate(child, 0.3f));
        }
    }

    IEnumerator ErrorCostAnimation()
    {
        if (_isErrorAnimationPlaying)
            yield break;

        _isErrorAnimationPlaying = true;

        Vector3 originalPos = _costTxt.rectTransform.localPosition;
        Color originalColor = _costTxt.color;

        _costTxt.color = Color.red;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float offset = Mathf.Sin(elapsed * 50f) * _shakeStrenght;
            _costTxt.rectTransform.localPosition = originalPos + new Vector3(offset, 0f, 0f);
            yield return null;
        }

        _costTxt.rectTransform.localPosition = originalPos;
        _costTxt.color = originalColor;

        _isErrorAnimationPlaying = false;
    }

}
