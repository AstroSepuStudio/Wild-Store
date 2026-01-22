using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("References")] 
    [SerializeField] PlayerData _playerData;
    [SerializeField] DayNightCycleManager _dayNightCycleManager;
    [SerializeField] AudioSource _ambientAudioSource;

    [Header("Volume Control")]
    [Range(0f, 1f)] public float MasterVolume = 1f;

    [Header("Ambient Sounds")]
    [SerializeField] SFXData[] _morningAmbienceSounds;
    [SerializeField] SFXData[] _dayAmbienceSounds;
    [SerializeField] SFXData[] _nightAmbienceSounds;
    [SerializeField] SFXData[] _cursedAmbienceSounds;
    [SerializeField] float _ambientMinInterval = 5f;
    [SerializeField] float _ambientMaxInterval = 15f;
    [SerializeField] float _ambientSoundMinDistance = 20f;
    [SerializeField] float _ambientSoundRadius = 10f;

    float _timer;
    Coroutine _fadeOutCoroutine;

    private void Awake()
    {
        if (Instance != null)
            Destroy(Instance);

        Instance = this;
        DayNightCycleManager.OnDayStart += OnDayStart;
        DayNightCycleManager.OnDayEnd += OnDayEnd;
    }

    private void OnDestroy()
    {
        DayNightCycleManager.OnDayStart -= OnDayStart;
        DayNightCycleManager.OnDayEnd -= OnDayEnd;
    }

    private void OnDayStart()
    {
        GameTick.OnTick += OnTick;
    }

    private void OnDayEnd()
    {
        GameTick.OnTick -= OnTick;
        StartCoroutine(FadeOutAmbientSound(1));
    }

    public void PlaySFX(SFXData sfxData, AudioSource source)
    {
        if (sfxData == null || sfxData.clip == null || source == null) return;

        source.PlayOneShot(sfxData.clip, sfxData.volume * MasterVolume);
    }

    void OnTick()
    {
        SFXData[] ambientDatas;
        if (_dayNightCycleManager.CurrentDayStage == DayStage.Morning)
            ambientDatas = _morningAmbienceSounds;
        else if (_dayNightCycleManager.CurrentDayStage == DayStage.Afternoon || _dayNightCycleManager.CurrentDayStage == DayStage.Evening)
            ambientDatas = _dayAmbienceSounds;
        else if (_dayNightCycleManager.CurrentDayStage == DayStage.Night)
            ambientDatas = _nightAmbienceSounds;
        else
            ambientDatas = _cursedAmbienceSounds;

        if (ambientDatas.Length == 0) return;

        _timer -= GameTick.TickRate;
        if (_timer > 0) return;

        var randomSFX = ambientDatas[Random.Range(0, ambientDatas.Length)];

        Vector3 randomOffset = Random.onUnitSphere;
        Vector3 position = _playerData.CharacterController.transform.position + randomOffset * Random.Range(_ambientSoundMinDistance, _ambientSoundRadius);

        if (_ambientAudioSource.isPlaying)
        {
            if (_fadeOutCoroutine != null)
                StopCoroutine(_fadeOutCoroutine);

            _fadeOutCoroutine = StartCoroutine(FadeOutAndPlayNew(randomSFX, position, 5f));
        }
        else
            PlayAmbientClip(randomSFX, position);

        _timer = Random.Range(_ambientMinInterval, _ambientMaxInterval);
    }

    IEnumerator FadeOutAmbientSound(float duration)
    {
        float startVolume = _ambientAudioSource.volume;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            _ambientAudioSource.volume = Mathf.Lerp(startVolume, 0f, time / duration);
            yield return null;
        }

        _ambientAudioSource.Stop();
        _ambientAudioSource.volume = startVolume;
    }

    IEnumerator FadeOutAndPlayNew(SFXData newSFX, Vector3 position, float fadeDuration = 1f)
    { 
        yield return StartCoroutine(FadeOutAmbientSound(fadeDuration));
        PlayAmbientClip(newSFX, position);
    }

    void PlayAmbientClip(SFXData sfxData, Vector3 position)
    {
        _ambientAudioSource.transform.position = position;
        _ambientAudioSource.clip = sfxData.clip;
        _ambientAudioSource.volume = sfxData.volume * MasterVolume;
        _ambientAudioSource.Play();
    }
}
