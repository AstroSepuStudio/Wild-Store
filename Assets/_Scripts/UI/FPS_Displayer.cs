using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FPS_Displayer : MonoBehaviour
{
    [SerializeField] PlayerData _pData;
    [SerializeField] TextMeshProUGUI _fpsTxt;

    private void Start()
    {
        _fpsTxt.enabled = false;
        GameTick.OnTick += OnTick;
        _pData.PlayerInput.actions["FPS"].started += ToggleFPS;
    }

    private void ToggleFPS(InputAction.CallbackContext context)
    {
        _fpsTxt.enabled = !_fpsTxt.enabled;
    }

    private void OnDestroy()
    {
        _pData.PlayerInput.actions["FPS"].started -= ToggleFPS;
    }

    private void OnTick()
    {
        float fps = 1 / Time.deltaTime;
        _fpsTxt.SetText(fps.ToString());
    }
}
