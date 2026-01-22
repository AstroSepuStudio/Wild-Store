using TMPro;
using UnityEngine;

public class StoreData : MonoBehaviour
{
    [SerializeField] int _storeBalance;
    [SerializeField] int _currentDayGains;
    [SerializeField] TextMeshProUGUI _balanceTxt;
    [SerializeField] DisplayParent[] _instancedDisplayers;
    [SerializeField] Int_ConveyorBelt[] _cashRegisters;
    
    public int StoreBalance => _storeBalance;
    public int DayGains => _currentDayGains;

    private void Start()
    {
        _balanceTxt.SetText($"${_storeBalance}");
    }

    public void IncreaseStoreBalance(int amount)
    {
        _storeBalance += amount;
        _currentDayGains += amount;
        _balanceTxt.SetText($"${_storeBalance}");
    }

    public void DecreaseStoreBalance(int amount)
    {
        _storeBalance -= amount;
        _currentDayGains -= amount;
        _balanceTxt.SetText($"${_storeBalance}");
    }

    public DisplayParent[] GetDisplayers()
    {
        return _instancedDisplayers;
    }

    public Int_ConveyorBelt[] GetCashRegisters()
    {
        return _cashRegisters;
    }
}
