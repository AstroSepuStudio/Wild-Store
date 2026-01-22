using UnityEngine;

public class PlayerRBPusher : MonoBehaviour
{
    [SerializeField] PlayerData _pData;
    [SerializeField] float _initialImpulse;
    [SerializeField] float _pushForce;

    private void OnCollisionEnter(Collision collision)
    {
        collision.rigidbody.AddForce(_pData.CharacterController.transform.forward * _initialImpulse, ForceMode.Impulse);
    }

    private void OnCollisionStay(Collision collision)
    {
        collision.rigidbody.AddForce(_pData.CharacterController.transform.forward * _pushForce, ForceMode.Force);
    }
}
