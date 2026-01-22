using System;
using TMPro;
using UnityEngine;

public enum DayStage { Morning, Afternoon, Evening, Night, Cursed}

public class DayNightCycleManager : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] float _realSecondsPerGameDay = 1800f;
    [SerializeField] TextMeshProUGUI _timeDisplay;

    [Header("Game Time")]
    [SerializeField] int _startHour = 8;
    [SerializeField] int _endHour = 3;
    [SerializeField] DayStage _currentDayStage;

    [Header("Ambience Settings")]
    [SerializeField] Transform _sunTransform;
    [SerializeField] Light _sunLight;

    [SerializeField] Color _morningAmbientColor;
    [SerializeField] Color _dayAmbientColor;
    [SerializeField] Color _nightAmbientColor;

    [SerializeField] float _sunMinAngle = 0f;
    [SerializeField] float _sunMaxAngle = 180f;

    [SerializeField] float _tempAtStart = 2500f;
    [SerializeField] float _tempAtMidday = 6500f;
    [SerializeField] float _tempAtNight = 20000f;

    int _currentDay;
    float _secondsPast;
    float _currentTime;
    float _realSecondsTill24;
    float _realSecondsTill14;
    public static bool IsDayActive = false;

    public int CurrentDay => _currentDay;
    public DayStage CurrentDayStage => _currentDayStage;
    public static event Action OnDayStart;
    public static event Action OnShiftFinishes;
    public static event Action OnDayEnd;

    float _timePerGameMinute;

    void Start()
    {
        _currentDay = 0; // TODO: Get day from saved json
        _timePerGameMinute = _realSecondsPerGameDay / GetTotalGameMinutes();
        _realSecondsTill24 = (_startHour <= 24 ? (24 - _startHour) : 0) * 60 * _timePerGameMinute;
        _realSecondsTill14 = (_startHour <= 14 ? (14 - _startHour) : 0) * 60 * _timePerGameMinute;
    }

    void Update()
    {
        if (!IsDayActive) return;

        _secondsPast += Time.deltaTime;
        _currentTime += Time.deltaTime / _timePerGameMinute;

        if (_currentTime >= 22 * 60)
        {
            _currentTime -= 22 * 60;
            OnShiftFinishes?.Invoke();
            _currentDayStage = DayStage.Cursed;
        }
        else if (_currentTime >= 21 * 60)
            _currentDayStage = DayStage.Night;

        else if (_currentTime >= 17 * 60)
            _currentDayStage = DayStage.Evening;

        else if (_currentTime >= 12 * 60)
            _currentDayStage = DayStage.Afternoon;

        UpdateClockUI();
        UpdateVisualAmbience();

        float hour = GetCurrentHour();
        if (hour >= 3 && hour < 5)
        {
            EndDay();
        }
    }

    public void StartDay()
    {
        _currentDay++;
        _currentDayStage = DayStage.Morning;

        _secondsPast = 0;
        _currentTime = _startHour * 60;
        IsDayActive = true;
        OnDayStart?.Invoke();
        UpdateClockUI();

        RenderSettings.ambientLight = _morningAmbientColor;
        RenderSettings.skybox.SetFloat("_InterpolationMorning2Day", 0);
        RenderSettings.skybox.SetFloat("_InterpolationDay2Night", 0);
    }

    public void EndDay()
    {
        IsDayActive = false;
        OnDayEnd?.Invoke();
    }

    public void ResetDay()
    {
        StartDay();
    }

    public void FinishDayManually()
    {
        EndDay();
    }

    private void UpdateClockUI()
    {
        int hour = GetCurrentHour();
        int minute = GetCurrentMinute();
        _timeDisplay.text = $"{hour:00}:{minute:00}";
    }

    public int GetCurrentHour()
    {
        return Mathf.FloorToInt(_currentTime / 60f) % 24;
    }

    private int GetCurrentMinute()
    {
        return Mathf.FloorToInt(_currentTime % 60f);
    }

    private float GetTotalGameMinutes()
    {
        int dayMinutes = (24 - _startHour + _endHour) % 24;
        if (dayMinutes == 0) dayMinutes = 24;
        return dayMinutes * 60;
    }

    private void UpdateVisualAmbience()
    {
        float interpolation = _secondsPast / _realSecondsPerGameDay;
        float hour = GetCurrentHour();

        if (hour >= 8 && hour <= 14)
        {
            float interpolationTo14 = Mathf.Clamp(_secondsPast / _realSecondsTill14, 0, 1);
            RenderSettings.skybox.SetFloat("_InterpolationMorning2Day", interpolationTo14);
            RenderSettings.ambientLight = Color.Lerp(_morningAmbientColor, _dayAmbientColor, interpolationTo14);
        }
        else if (hour < 8 || hour > 14)
        {
            float interpolationTo24 = Mathf.Clamp((_secondsPast - _realSecondsTill14) / (_realSecondsTill24 - _realSecondsTill14), 0, 1);
            RenderSettings.skybox.SetFloat("_InterpolationDay2Night", interpolationTo24);
            RenderSettings.ambientLight = Color.Lerp(_dayAmbientColor, _nightAmbientColor, interpolationTo24);
        }

        float sunAngle = Mathf.Lerp(_sunMinAngle, _sunMaxAngle, interpolation);
        _sunTransform.rotation = Quaternion.Euler(sunAngle, 0f, 0f);

        float currentHour = GetCurrentHour() + GetCurrentMinute() / 60f;

        float targetTemperature;
        if (currentHour > 8 && currentHour <= 14f)
            targetTemperature = Mathf.Lerp(_tempAtStart, _tempAtMidday, (currentHour - 8f) / 6f);
        else
        {
            float adjustedHour = currentHour < 14f ? currentHour + 24f : currentHour;
            targetTemperature = Mathf.Lerp(_tempAtMidday, _tempAtNight, (adjustedHour - 14f) / 13f);
        }

        _sunLight.colorTemperature = targetTemperature;
    }
}
