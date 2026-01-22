using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] Rig _rHandRig;
    [SerializeField] Rig _lHandRig;

    PickableObjectBase _r_Hand_item;
    PickableObjectBase _l_Hand_item;

    private void Start()
    {   
        _rHandRig.weight = 0f;
        _lHandRig.weight = 0f;
        _playerData.PlayerInput.actions["Drop"].started += DropHeldItem;    
    }

    private void OnDestroy(){   _playerData.PlayerInput.actions["Drop"].started -= DropHeldItem;    }

    private void DropHeldItem(InputAction.CallbackContext context)
    {
        if (_l_Hand_item != null)
        {
            _l_Hand_item.Drop();
            _l_Hand_item = null;
            _lHandRig.weight = 0f;
        }
        else if (_r_Hand_item != null)
        {
            _r_Hand_item.Drop();
            _r_Hand_item = null;
            _rHandRig.weight = 0f;
        }

        CheckForDropButton();
    }

    public void TryPickUpItem(PickableObjectBase itemToPickUp)
    {
        if (itemToPickUp is PO_StoreElement storeElement)
        {
            PO_Container container = null;

            if (_r_Hand_item is PO_Container rightContainer && !rightContainer.IsFull())
                container = rightContainer;

            else if (_l_Hand_item is PO_Container leftContainer && !leftContainer.IsFull())
                container = leftContainer;

            if (container != null)
            {
                storeElement.PickUp();
                container.AddElement(storeElement);
                return;
            }
        }

        if (_l_Hand_item == null)
        {
            _lHandRig.weight = 1f;
            PickUpItem(itemToPickUp, ref _l_Hand_item, _playerData.PlayerLeftHand);
        }
        else if (_r_Hand_item == null)
        {
            _rHandRig.weight = 1f;
            PickUpItem(itemToPickUp, ref _r_Hand_item, _playerData.PlayerRightHand);
        }
    }

    void PickUpItem(PickableObjectBase itemToPickUp, ref PickableObjectBase handItem, Transform handTransform)
    {
        handItem = itemToPickUp;
        handItem.PickUp(handTransform);
        itemToPickUp.transform.forward = _playerData.CharacterController.transform.forward;

        CheckForDropButton();
    }

    public PickableObjectBase GetHeldItem()
    {
        if (_l_Hand_item != null)
            return _l_Hand_item;
        else if (_r_Hand_item != null)
            return _r_Hand_item;

        return null;
    }

    public PickableObjectBase[] GetHeldItems()
    {
        PickableObjectBase[] heldItems = new PickableObjectBase[2];
        heldItems[0] = _l_Hand_item;
        heldItems[1] = _r_Hand_item;
        return heldItems;
    }

    public void RemoveItemReference(PO_StoreElement element)
    {
        if (_l_Hand_item == element)
        {
            _l_Hand_item = null;
            _lHandRig.weight = 0f;
        }
        else if (_r_Hand_item == element)
        {
            _r_Hand_item = null;
            _rHandRig.weight = 0f;
        }

        CheckForDropButton();
    }

    void CheckForDropButton()
    {
        if (_l_Hand_item == null &&
            _r_Hand_item == null)
            _playerData.HUDManager.DisplayDropButton(false);
        else
            _playerData.HUDManager.DisplayDropButton(true);
    }
}
