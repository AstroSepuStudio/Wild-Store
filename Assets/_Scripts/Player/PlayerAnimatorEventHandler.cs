using UnityEngine;

public class PlayerAnimatorEventHandler : MonoBehaviour
{
    [SerializeField] SFXData[] _footsteps;
    [SerializeField] AudioSource _playerAudioSource;

    public void PlayFootstepAudio()
    {
        SFXData data = _footsteps[Random.Range(0, _footsteps.Length)];
        AudioManager.Instance.PlaySFX(data, _playerAudioSource);
    }
}
