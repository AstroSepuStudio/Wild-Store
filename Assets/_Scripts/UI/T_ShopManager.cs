using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class T_ShopManager : MonoBehaviour
{
    public static T_ShopManager Instance;

    [SerializeField] StoreData _storeData;
    [SerializeField] Transform _buyPosition;
    [SerializeField] Transform _cartContentParent;

    [SerializeField] GameObject _boxPrefab;
    [SerializeField] GameObject _shopCartElementPrefab;
    [SerializeField] TextMeshProUGUI _totalTxt;
    [SerializeField] GameObject _currentCostDialogue;
    [SerializeField] TextMeshProUGUI _currentCostDialogueText;

    private List<T_ShopCartElement> _buyList = new();
    private int _totalPrice;

    private void Awake()
    {
        if (Instance != null)
            Destroy(Instance);

        Instance = this;
    }

    public void AddToCart(T_ShopElementData data)
    {
        _currentCostDialogue.SetActive(true);

        _totalPrice += data.Price;
        _totalTxt.text = $"Total: ${_totalPrice}";
        _currentCostDialogueText.text = $"${_totalPrice}";

        foreach (T_ShopCartElement item in _buyList)
        {
            if (item.ShopElementData != data) continue;

            item.UpdateAmount(item.Amount + 1);
            return;
        }

        GameObject cartElementWidget = Instantiate(_shopCartElementPrefab, _cartContentParent);
        T_ShopCartElement cartElement = cartElementWidget.GetComponent<T_ShopCartElement>();
        cartElement.SetUp(this, data, 1);
        _buyList.Add(cartElement);
    }

    public void RemoveFromCart(T_ShopCartElement cartElement)
    {
        _totalPrice -= cartElement.ShopElementData.Price * cartElement.Amount;
        _totalTxt.text = $"Total: ${_totalPrice}";
        _currentCostDialogueText.text = $"${_totalPrice}";

        _buyList.Remove(cartElement);
        Destroy(cartElement.gameObject);

        if (_buyList.Count <= 0)
            _currentCostDialogue.SetActive(false);
    }

    public void IncreaseElementAmount(T_ShopCartElement cartElement)
    {
        cartElement.UpdateAmount(cartElement.Amount + 1);

        _totalPrice += cartElement.ShopElementData.Price;
        _totalTxt.text = $"Total: ${_totalPrice}";
        _currentCostDialogueText.text = $"${_totalPrice}";
    }

    public void DecreaseElementAmount(T_ShopCartElement cartElement)
    {
        cartElement.UpdateAmount(cartElement.Amount - 1);

        if (cartElement.Amount <= 0)
            RemoveFromCart(cartElement);
        else
        {
            _totalPrice -= cartElement.ShopElementData.Price;
            _totalTxt.text = $"Total: ${_totalPrice}";
            _currentCostDialogueText.text = $"${_totalPrice}";
        }
    }

    public void PayCart()
    {
        if (_storeData.StoreBalance < _totalPrice)
        {
            Debug.Log("No money buddy");
            return;
        }

        if (_buyList.Count == 0)
        {
            Debug.Log("No cart elements");
            return;
        }

        _storeData.DecreaseStoreBalance(_totalPrice);
        _totalPrice = 0;
        _totalTxt.text = $"$0";

        // Instantiate boxes with the products
        foreach (var element in _buyList) // Check each cart element
        {
            for (int boxIndex = 0; boxIndex < element.Amount; boxIndex++) // Cycle by the amount of repeated cart elements of the same type
            {
                // Instantiate a box for each cart element requested
                Vector3 position = new (Random.Range(-2f, 2f), Random.Range(-2f, 2f), Random.Range(-2f, 2f));
                position += _buyPosition.position;
                GameObject box = Instantiate(_boxPrefab, position, Quaternion.identity);
                PO_Container containter = box.GetComponent<PO_Container>();

                PO_StoreElement[] storeElements = new PO_StoreElement[12];
                // Instantiate all the store elements that will go to the box
                for (int elementIndex = 0; elementIndex < element.ShopElementData.Quantity; elementIndex++)
                {
                    GameObject strElement = Instantiate(element.ShopElementData.StoreElementPrefab);
                    PO_StoreElement storeElement = strElement.GetComponent<PO_StoreElement>();
                    storeElements[elementIndex] = storeElement;
                }

                containter.SetElements(storeElements);
            }
        }

        // Clear cart
        foreach (var cartElement in _buyList)
        {
            Destroy(cartElement.gameObject);
        }
        _buyList.Clear();
        _currentCostDialogueText.text = $"${0}";
        _currentCostDialogue.SetActive(false);
    }
}
