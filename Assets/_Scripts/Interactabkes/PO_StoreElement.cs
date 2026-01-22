using UnityEngine;

public class PO_StoreElement : PickableObjectBase
{
    public enum StoreElement
    {
        DryDogFood//, DryCatFood, WetDogFood, WetCatFood
    }

    public StoreElement Store_Element;
    [SerializeField] int Price;

    bool _buyingState = false;
    Int_ConveyorBelt _conveyorBelt;

    public int GetPrice() { return Price; }

    public override void OnStartInteract(PlayerData playerData)
    {
        if (_buyingState)
        {
            _conveyorBelt.PlayerInteractedWithObject(this);
            _buyingState = false;
            DisableCollider();
        }
        else
            base.OnStartInteract(playerData);
    }

    public void EnterBuyingState(Int_ConveyorBelt conveyorBelt)
    {
        _buyingState = true;
        _conveyorBelt = conveyorBelt;
        EnableCollider();
    }

    public void LeaveBuyingState()
    {
        _buyingState = false;
        _conveyorBelt = null;
    }
}
