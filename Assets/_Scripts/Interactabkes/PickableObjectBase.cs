using UnityEngine;

public class PickableObjectBase : MonoBehaviour, IInteractable
{
    [SerializeField] Rigidbody _rb;
    [SerializeField] Collider _collider;
    [SerializeField] Vector3 _handOffset;

    public virtual void PickUp(Transform parent)
    {
        _rb.isKinematic = true;
        _collider.enabled = false;
        transform.parent = parent;
        transform.localPosition = Vector3.zero + _handOffset;

        OnPickUp();
    }

    public virtual void PickUp()
    {
        _rb.isKinematic = true;
        _collider.enabled = false;

        OnPickUp();
    }

    public void Drop()
    {
        transform.parent = null;
        _rb.isKinematic = false;
        _collider.enabled = true;

        OnDrop();
    }

    public void Trow(float force)
    {
        Vector3 trowVector = new(Random.Range(-1, 1), Random.Range(0.5f, 1), Random.Range(-1, 1));
        trowVector.Normalize();
        _rb.AddForce(trowVector * force, ForceMode.Impulse);
    }

    public void Trow(Vector3 trowVector)
    {
        _rb.AddForce(trowVector, ForceMode.Impulse);
    }

    public void EnableCollider()
    {
        _collider.enabled = true;
    }

    public void DisableCollider()
    {
        _collider.enabled = false;
    }

    public virtual void OnStartInteract(PlayerData playerData)
    {
        playerData.PlayerInventory.TryPickUpItem(this);
    }

    public void OnStopInteract(PlayerData playerData)
    {

    }

    public virtual void OnPickUp() { }

    public virtual void OnDrop() { }
}
