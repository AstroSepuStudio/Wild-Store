using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundTester : MonoBehaviour
{
    [SerializeField] SFXData[] _datas;
    [SerializeField] PlayerInput _playerInput;
    [SerializeField] AudioSource _audioSource;
    [SerializeField] TextMeshProUGUI _txt;

    int _currentIndex = 0;

    private void Start()
    {
        _playerInput.actions["PrimaryAction"].started += ctx => PlayPreviousSFX();
        _playerInput.actions["SecondaryAction"].started += ctx => PlayNextSFX();
        _playerInput.actions["Interact"].started += ctx => ReplaySFX();
    }

    private void PlayNextSFX()
    {
        if (_datas.Length == 0 || _audioSource == null) return;

        _audioSource.Stop();
        _currentIndex = (_currentIndex + 1) % _datas.Length;

        SFXData sfx = _datas[_currentIndex];
        if (sfx != null && sfx.clip != null)
        {
            _audioSource.clip = sfx.clip;
            _audioSource.volume = sfx.volume;
            _audioSource.Play();
            _txt.SetText(sfx.name);
        }
    }

    private void PlayPreviousSFX()
    {
        if (_datas.Length == 0 || _audioSource == null) return;

        _audioSource.Stop();
        _currentIndex = (_currentIndex - 1 + _datas.Length) % _datas.Length;

        SFXData sfx = _datas[_currentIndex];
        if (sfx != null && sfx.clip != null)
        {
            _audioSource.clip = sfx.clip;
            _audioSource.volume = sfx.volume;
            _audioSource.Play();
            _txt.SetText(sfx.name);
        }
    }

    private void ReplaySFX()
    {
        _audioSource.Stop();

        SFXData sfx = _datas[_currentIndex];
        if (sfx != null && sfx.clip != null)
        {
            _audioSource.clip = sfx.clip;
            _audioSource.volume = sfx.volume;
            _audioSource.Play();
        }
    }
}
