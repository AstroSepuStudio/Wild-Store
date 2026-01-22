using UnityEngine;

[System.Serializable]
public class NPC_Stats
{
    public float ChanceToBecomeClient;
    public BuyListElement[] BuyList;

    public NPC_Stats(float chance, BuyListElement[] buyList)
    {
        ChanceToBecomeClient = chance;
        BuyList = buyList;
    }
}

[System.Serializable]
public class BuyListElement
{
    public PO_StoreElement.StoreElement Store_Element;
    public int Quantity;

    public BuyListElement(PO_StoreElement.StoreElement storeElement, int quantity)
    {
        Store_Element = storeElement;
        Quantity = quantity;
    }
}