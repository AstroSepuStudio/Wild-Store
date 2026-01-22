using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IG_CanvasManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] string _mainMenuSceneName;

    [SerializeField] PlayerData _pData;
    [SerializeField] DayNightCycleManager _dayNightCycleManager;
    [SerializeField] StoreData _storeData;

    [SerializeField] GameObject _menu;
    [SerializeField] GameObject _tablet;

    [SerializeField] CanvasGroup _blackFadeGroup;
    [SerializeField] CanvasGroup _dayGainsGroup;
    [SerializeField] CanvasGroup _newDayGroup;
    [SerializeField] TextMeshProUGUI _dayTxt;
    [SerializeField] TextMeshProUGUI _dayGainsTxt;
    [SerializeField] TextMeshProUGUI _totalBalanceTxt;
    [SerializeField] TextMeshProUGUI _newDayTxt;

    [SerializeField] SFXData[] _typingSFX;
    [SerializeField] AudioSource _audioSource;

    Stack<GameObject> _windowStack = new();
    public bool HasOpenWindows => _windowStack.Count > 0;

    float _fadeInTime = 1f;
    WaitForSeconds _charDelay = new(0.25f);
    WaitForSeconds _sleepTime = new(2f);

    private void Awake()
    {
        _pData.PlayerInput.actions["Cancel"].performed += OnEscapePressed;
        _pData.PlayerInput.actions["Tablet"].performed += TryOpenTablet;

        DayNightCycleManager.OnDayEnd += OnDayEnd;
    }

    private void Start()
    {
        _windowStack.Clear();
        StartCoroutine(LoadGameSequence());
    }

    private void OnDestroy()
    {
        if (_pData == null) return;
        if (_pData.PlayerInput == null) return;

        _pData.PlayerInput.actions["Cancel"].performed -= OnEscapePressed;
        _pData.PlayerInput.actions["Tablet"].performed -= TryOpenTablet;
        DayNightCycleManager.OnDayEnd -= OnDayEnd;
    }

    void OnDayEnd()
    {
        CloseAllWindows();
        StartCoroutine(StartDayTransition());
    }

    IEnumerator StartDayTransition()
    {
        _dayGainsTxt.text = "";
        _dayTxt.text = "";
        _newDayTxt.text = "";
        _totalBalanceTxt.text = "";
        _newDayTxt.text = "";
        _dayGainsGroup.alpha = 1f;
        _newDayGroup.alpha = 0f;

        yield return StartCoroutine(FadeInCanvasGroup(_blackFadeGroup));

        char[] charArray = $"Day {_dayNightCycleManager.CurrentDay}".ToCharArray();
        yield return StartCoroutine(TypeCharArray(charArray, _dayTxt));

        charArray = $"Gains: ${_storeData.DayGains}".ToCharArray();
        yield return StartCoroutine(TypeCharArray(charArray, _dayGainsTxt));

        charArray = $"Total Balance: ${_storeData.StoreBalance}".ToCharArray();
        yield return StartCoroutine(TypeCharArray(charArray, _totalBalanceTxt));

        yield return _sleepTime;

        yield return StartCoroutine(FadeOutCanvasGroup(_dayGainsGroup));

        yield return StartCoroutine(FadeInCanvasGroup(_newDayGroup));

        charArray = $"Day {_dayNightCycleManager.CurrentDay + 1}".ToCharArray();
        yield return StartCoroutine(TypeCharArray(charArray, _newDayTxt));

        yield return _sleepTime;

        _dayNightCycleManager.StartDay();

        yield return StartCoroutine(FadeOutCanvasGroup(_newDayGroup));

        yield return StartCoroutine(FadeOutCanvasGroup(_blackFadeGroup));
    }

    IEnumerator LoadGameSequence()
    {
        _newDayTxt.text = "";
        _blackFadeGroup.alpha = 1f;

        yield return StartCoroutine(FadeInCanvasGroup(_newDayGroup));

        char[] charArray = $"Day {_dayNightCycleManager.CurrentDay + 1}".ToCharArray();
        yield return StartCoroutine(TypeCharArray(charArray, _newDayTxt));

        yield return _sleepTime;

        _dayNightCycleManager.StartDay();

        yield return StartCoroutine(FadeOutCanvasGroup(_newDayGroup));

        yield return StartCoroutine(FadeOutCanvasGroup(_blackFadeGroup));
    }

    IEnumerator TypeCharArray(char[] charArray, TextMeshProUGUI targetText)
    {
        targetText.SetText("");
        int index = 0;
        while (index < charArray.Length)
        {
            string str = charArray[index].ToString();

            targetText.text += charArray[index];
            index++;
            if (!str.Equals(" "))
                AudioManager.Instance.PlaySFX(_typingSFX[Random.Range(0, _typingSFX.Length)], _audioSource);
            yield return _charDelay;
        }
    }

    IEnumerator FadeInCanvasGroup(CanvasGroup group)
    {
        float timer = 0;
        while (timer < _fadeInTime)
        {
            group.alpha = timer / _fadeInTime;
            timer += Time.deltaTime;
            yield return null;
        }
        group.alpha = 1f;
    }

    IEnumerator FadeOutCanvasGroup(CanvasGroup group)
    {
        float timer = _fadeInTime;
        while (timer > 0)
        {
            group.alpha = timer / _fadeInTime;
            timer -= Time.deltaTime;
            yield return null;
        }
        group.alpha = 0f;
    }

    private void TryOpenTablet(InputAction.CallbackContext context)
    {
        if (!HasOpenWindows)
        {
            OpenWindow(_tablet);
            PauseGame(true);
        }
        else if (_windowStack.Contains(_tablet))
        {
            CloseAllWindows();
        }
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        if (HasOpenWindows)
        {
            CloseTopWindow();
            if (!HasOpenWindows)
                PauseGame(false);
        }
        else
        {
            OpenWindow(_menu);
            PauseGame(true);
        }
    }

    public void OpenWindow(GameObject window)
    {
        window.SetActive(true);
        _windowStack.Push(window);
    }

    public void CloseTopWindow()
    {
        if (_windowStack.Count > 0)
        {
            var topWindow = _windowStack.Pop();
            topWindow.SetActive(false);
        }
    }

    public void CloseAllWindows()
    {
        while (_windowStack.Count > 0)
        {
            _windowStack.Pop().SetActive(false);
        }
        PauseGame(false);
    }

    public static void PauseGame(bool pause)
    {
        if (pause)
        {
            Time.timeScale = 0;
            GameManager.UnlockCursor();
        }
        else
        {
            Time.timeScale = 1;
            GameManager.LockCursor();
        }
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1;
        GameManager.UnlockCursor();
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    public void ResumeGame()
    {
        CloseAllWindows();
    }
}
