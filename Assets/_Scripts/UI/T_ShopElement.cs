using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class T_ShopElement : MonoBehaviour
{
    [SerializeField] T_ShopElementData _data;
    [SerializeField] Image _elementIcon;
    [SerializeField] TextMeshProUGUI _elementName;
    [SerializeField] TextMeshProUGUI _elementPrice;

    void Start()
    {
        _elementIcon.sprite = _data.Icon;
        _elementName.text = _data.Name;
        _elementPrice.text = $"${_data.Price}";
    }

    public void AddToCart()
    {
        T_ShopManager.Instance.AddToCart(_data);
    }
}
