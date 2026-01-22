using System;
using System.Collections;
using UnityEngine;

public class PO_Container : PickableObjectBase
{
    [SerializeField] Animator _animator;

    [SerializeField] PO_StoreElement[] _storeElements;
    [SerializeField] Transform[] _displayPositions;
    [SerializeField] float _defaultTrowForce = 3;

    Coroutine _currentCoroutine;

    public void SetElements(PO_StoreElement[] storeElements) {  _storeElements = storeElements; }

    private void Start()
    {
        if (_storeElements == null || _storeElements.Length != _displayPositions.Length)
            _storeElements = new PO_StoreElement[_displayPositions.Length];

        if (_storeElements[0] != null)
        {
            PO_StoreElement[] tmp = new PO_StoreElement[_storeElements.Length];
            Array.Copy(_storeElements, tmp, _storeElements.Length);

            Array.Clear(_storeElements, 0, _storeElements.Length);

            foreach (var storeElement in tmp)
            {
                if (storeElement == null) continue;

                storeElement.PickUp();
                AddElement(storeElement);
            }
        }
    }

    public void DropAllElements()
    {
        for (int i = 0; i < _storeElements.Length; i++)
        {
            if (_storeElements[i] == null) continue;

            PO_StoreElement element = _storeElements[i];
            _storeElements[i] = null;

            element.Drop();
            element.Trow(_defaultTrowForce);
        }
    }

    public PO_StoreElement TakeElement()
    {
        for (int i = 0; i < _storeElements.Length; i++)
        {
            if (_storeElements[i] == null) continue;

            PO_StoreElement element = _storeElements[i];
            _storeElements[i] = null;

            return element;
        }

        return null;
    }

    public void AddElement(PO_StoreElement element)
    {
        for (int i = 0; i < _storeElements.Length; i++)
        {
            if (_storeElements[i] != null) continue;

            _storeElements[i] = element;
            element.transform.parent = _displayPositions[i];

            StartCoroutine(SmoothMoveAndRotate(element.transform, 0.3f));
            break;
        }
    }

    public bool IsFull()
    {
        foreach (var item in _storeElements)
        {
            if (item == null)
                return false;
        }

        return true;
    }

    public bool HasElements()
    {
        foreach (var item in _storeElements)
        {
            if (item != null)
                return true;
        }

        return false;
    }

    public override void OnPickUp()
    {
        if (_animator == null) return;

        if (Mathf.Approximately(_animator.GetFloat("Open"), 1) && _currentCoroutine != null)
            return;

        _currentCoroutine = StartCoroutine(OpenContainer(1, 0.3f));

        transform.localScale = Vector3.one / 2;
    }

    public override void OnDrop()
    {
        transform.localScale = Vector3.one;
    }

    IEnumerator OpenContainer(float targetValue, float duration)
    {
        float startValue = _animator.GetFloat("Open");
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newValue = Mathf.Lerp(startValue, targetValue, elapsedTime / duration);
            _animator.SetFloat("Open", newValue);
            yield return null;
        }

        _animator.SetFloat("Open", targetValue);

        _currentCoroutine = null;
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
            elementTransform.localScale = Vector3.Lerp(Vector3.one * 2, Vector3.one, t);
            yield return null;
        }

        elementTransform.localPosition = Vector3.zero;
        elementTransform.localRotation = Quaternion.identity;
        elementTransform.localScale = Vector3.one;
    }
}
