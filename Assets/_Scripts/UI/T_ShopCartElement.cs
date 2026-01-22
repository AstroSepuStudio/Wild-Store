using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class T_ShopCartElement : MonoBehaviour
{
    [SerializeField] Image _elementIcon;
    [SerializeField] TextMeshProUGUI _elementName;
    [SerializeField] TextMeshProUGUI _elementQuantity;
    [SerializeField] TextMeshProUGUI _elementPrice;

    private T_ShopManager _shopManager;
    private T_ShopElementData _shopElementData;
    private int _amount;

    public T_ShopElementData ShopElementData => _shopElementData;
    public int Amount => _amount;

    public void SetUp(T_ShopManager shopManager, T_ShopElementData data, int amount)
    {
        _shopManager = shopManager;
        _shopElementData = data;
        _amount = amount;
        UpdateWidget();
    }

    public void UpdateAmount(int newAmount)
    {
        _amount = newAmount;
        UpdateWidget();
    }

    void UpdateWidget()
    {
        _elementIcon.sprite = _shopElementData.Icon;
        _elementName.text = _shopElementData.Name;
        _elementQuantity.text = $"x{_amount}";
        _elementPrice.text = $"${_shopElementData.Price * _amount}";
    }

    public void RemoveFromCart()
    {
        _shopManager.RemoveFromCart(this);
    }

    public void IncreaseElementAmount()
    {
        _shopManager.IncreaseElementAmount(this);
    }

    public void DecreaseElementAmount()
    {
        _shopManager.DecreaseElementAmount(this);
    }
}
