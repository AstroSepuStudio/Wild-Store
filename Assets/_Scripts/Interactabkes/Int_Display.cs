using System;
using System.Collections;
using UnityEngine;

public class Int_Display : MonoBehaviour, IListenActions
{
    [SerializeField] float _delayBetweenTransfer = 0.15f;
    [SerializeField] Transform[] _displayPositions;

    public PO_StoreElement[] _displayedElements;
    bool _activeAction;
    bool _transfer;

    private void Start()
    {
        if (_displayedElements == null)
            _displayedElements = new PO_StoreElement[_displayPositions.Length];

        if (_displayedElements[0] != null)
        {
            PO_StoreElement[] tmp = new PO_StoreElement[_displayedElements.Length];
            Array.Copy(_displayedElements, tmp, _displayedElements.Length);
            Array.Clear(_displayedElements, 0, _displayedElements.Length);

            foreach (var storeElement in tmp)
            {
                if (storeElement == null) continue;

                storeElement.PickUp();
                AddElement(storeElement, null);
            }
        }
    }

    public void OnStartPrimaryAction(PlayerData playerData)
    {
        PickableObjectBase[] heldItems = playerData.PlayerInventory.GetHeldItems();
        if (heldItems == null || _activeAction) return;

        _activeAction = true;

        foreach (PickableObjectBase item in heldItems)
        {
            if (item == null) continue;

            if (item is PO_Container containerElement)
            {
                if (!containerElement.HasElements()) continue;

                _transfer = true;
                StartCoroutine(TransferElementsToDisplay(containerElement, playerData));
                return;
            }
        }

        // Check if player has element in hands
        foreach (var item in heldItems)
        {
            if (item == null) continue;

            if (item is PO_StoreElement storeElement)
            {
                AddElement(storeElement, playerData);
                return;
            }
        }
    }

    public void OnStopPrimaryAction(PlayerData playerData)
    {
        _transfer = false;
        _activeAction = false;
    }

    public bool IsFull()
    {
        foreach (var item in _displayedElements)
        {
            if (item == null)
                return false;
        }

        return true;
    }

    public bool HasElements()
    {
        foreach (var item in _displayedElements)
        {
            if (item != null)
                return true;
        }

        return false;
    }

    IEnumerator TransferElementsToDisplay(PO_Container containerElement, PlayerData playerData)
    {
        float timer = 0f;

        while (containerElement.HasElements() && !IsFull() && _transfer)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                PO_StoreElement element = containerElement.TakeElement();
                AddElement(element, playerData);
                timer = _delayBetweenTransfer;
            }
            yield return null;
        }

        _activeAction = false;
        _transfer = false;
    }

    private void AddElement(PO_StoreElement element, PlayerData playerData)
    {
        if (playerData != null)
            playerData.PlayerInventory.RemoveItemReference(element);

        for (int i = 0; i < _displayedElements.Length; i++)
        {
            if (_displayedElements[i] != null) continue;

            _displayedElements[i] = element;
            element.transform.parent = _displayPositions[i];
            StartCoroutine(SmoothMoveAndRotate(element.transform, 0.3f));
            break;
        }
    }

    public void OnStartSecondaryAction(PlayerData playerData)
    {
        if (!HasElements()) return;

        PickableObjectBase[] heldItems = playerData.PlayerInventory.GetHeldItems();
        _activeAction = true;

        // Check if player has a box
        foreach (var item in heldItems)
        {
            if (item == null) continue;

            if (item is PO_Container containerElement)
            {
                if (containerElement.IsFull()) continue;

                _transfer = true;
                StartCoroutine(TransferElementsToPlayer(containerElement));
                return;
            }
        }

        // Check if player can pick up element in empty slot
        foreach (var item in heldItems)
        {
            if (item == null)
            {
                for (int i = _displayedElements.Length - 1; i >= 0; i--)
                {
                    if (_displayedElements[i] == null) continue;

                    playerData.PlayerInventory.TryPickUpItem(_displayedElements[i]);
                    _displayedElements[i] = null;
                    _activeAction = false;
                    break;
                }
                return;
            }
        }
    }

    public void OnStopSecondaryAction(PlayerData playerData)
    {
        _activeAction = false;
        _transfer = false;
    }

    IEnumerator TransferElementsToPlayer(PO_Container containerElement)
    {
        float timer = 0f;

        while (!containerElement.IsFull() && HasElements() && _transfer)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                for (int i = _displayedElements.Length - 1; i >= 0; i--)
                {
                    if (_displayedElements[i] == null) continue;

                    containerElement.AddElement(_displayedElements[i]);
                    _displayedElements[i] = null;
                    timer = _delayBetweenTransfer;
                    break;
                }
            }
            yield return null;
        }
    }

    public void NPC_TakeElement(PO_Container basket, PO_StoreElement buyElement)
    {
        for (int i = 0; i < _displayedElements.Length; i++)
        {
            if (_displayedElements[i] == buyElement)
            {
                basket.AddElement(_displayedElements[i]);
                _displayedElements[i] = null;
                return;
            }
        }
    }

    IEnumerator SmoothMoveAndRotate(Transform elementTransform, float duration)
    {
        Vector3 startPosition = elementTransform.localPosition;
        Quaternion startRotation = elementTransform.localRotation;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            elementTransform.localPosition = Vector3.Lerp(startPosition, Vector3.zero, t);
            elementTransform.localRotation = Quaternion.Slerp(startRotation, Quaternion.identity, t);
            elementTransform.localScale = Vector3.Lerp(Vector3.one / 2, Vector3.one, t);
            yield return null;
        }

        elementTransform.localPosition = Vector3.zero;
        elementTransform.localRotation = Quaternion.identity;
        elementTransform.localScale = Vector3.one;
    }
}
