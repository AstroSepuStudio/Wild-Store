using System.Collections;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] AudioSource _musicAudioSource;
    [SerializeField] SFXData[] _musicTracks;

    Coroutine _musicCoroutine;
    Coroutine _musicFadeOutCoroutine;

    private void Awake()
    {
        DayNightCycleManager.OnDayStart += OnDayStart;
        DayNightCycleManager.OnShiftFinishes += OnShiftFinish;
    }

    private void OnDestroy()
    {
        DayNightCycleManager.OnDayStart -= OnDayStart;
        DayNightCycleManager.OnShiftFinishes -= OnShiftFinish;
    }

    void OnDayStart()
    {
        if (_musicTracks.Length > 0)
            _musicCoroutine = StartCoroutine(PlayRandomMusic());
    }

    private void OnShiftFinish()
    {
        if (_musicCoroutine != null)
        {
            StopCoroutine(_musicCoroutine);
            _musicCoroutine = null;
        }

        if (_musicFadeOutCoroutine != null)
            StopCoroutine(_musicFadeOutCoroutine);

        _musicFadeOutCoroutine = StartCoroutine(FadeOutMusic(5f));
    }

    IEnumerator PlayRandomMusic()
    {
        while (true)
        {
            var randomTrack = _musicTracks[Random.Range(0, _musicTracks.Length)];

            _musicAudioSource.clip = randomTrack.clip;
            _musicAudioSource.volume = randomTrack.volume * AudioManager.Instance.MasterVolume;
            _musicAudioSource.Play();

            yield return new WaitForSeconds(randomTrack.clip.length);
        }
    }

    IEnumerator FadeOutMusic(float duration)
    {
        float startVolume = _musicAudioSource.volume;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            _musicAudioSource.volume = Mathf.Lerp(startVolume, 0f, time / duration);
            yield return null;
        }

        _musicAudioSource.Stop();
        _musicAudioSource.volume = startVolume;
    }
}
