using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MM_CanvasManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerData _pData;
    [SerializeField] string _gameSceneName = "GameScene";

    Stack<GameObject> _windowStack = new();
    public bool HasOpenWindows => _windowStack.Count > 0;

    private void Awake()
    {
        _pData.PlayerInput.actions["Cancel"].performed += OnEscapePressed;
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        if (HasOpenWindows)
        {
            CloseTopWindow();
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
    }

    public void LoadGame()
    {
        StartCoroutine(TransitionToGameScene());
    }

    IEnumerator TransitionToGameScene()
    {
        yield return null;

        SceneManager.LoadScene(_gameSceneName);
    }

    public void QuitApplication()
    {
        Application.Quit();
    }

    public void OpenSettings()
    {

    }
}
