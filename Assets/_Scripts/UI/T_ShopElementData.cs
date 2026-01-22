using UnityEngine;

[CreateAssetMenu(fileName = "Shop Element", menuName = "WildStore/Shop Element Data")]
public class T_ShopElementData : ScriptableObject
{
    public Sprite Icon;
    public string Name;
    public int Price;
    public GameObject StoreElementPrefab;
    public int Quantity;
}
