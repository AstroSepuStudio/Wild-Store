using UnityEngine;
using UnityEngine.Events;

public class DayNightEventListener : MonoBehaviour
{
    public UnityEvent OnDayStart;
    public UnityEvent OnShiftEnd;
    public UnityEvent OnDayEnd;

    private void Awake()
    {
        DayNightCycleManager.OnDayStart += OnDayStartCall;
        DayNightCycleManager.OnShiftFinishes += OnShiftFinishCall;
        DayNightCycleManager.OnDayEnd += OnDayEndCall;
    }

    private void OnDestroy()
    {
        DayNightCycleManager.OnDayStart -= OnDayStartCall;
        DayNightCycleManager.OnShiftFinishes -= OnShiftFinishCall;
        DayNightCycleManager.OnDayEnd -= OnDayEndCall;
    }

    private void OnDayEndCall()
    {
        OnDayEnd?.Invoke();
    }

    private void OnShiftFinishCall()
    {
        OnShiftEnd?.Invoke();
    }

    private void OnDayStartCall()
    {
        OnDayStart?.Invoke();
    }
}
