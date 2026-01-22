using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyBindingDisplay : MonoBehaviour
{
    [SerializeField] int bindingIndex = 0;
    [SerializeField] InputActionReference _action;
    [SerializeField] TextMeshProUGUI _text;

    void Start()
    {
        DisplayKeyBind(_action.action, _text);
    }

    void DisplayKeyBind(InputAction action, TextMeshProUGUI text)
    {
        var binding = action.bindings[bindingIndex];
        string displayName = InputControlPath.ToHumanReadableString(
            binding.effectivePath,
            InputControlPath.HumanReadableStringOptions.OmitDevice);

        text.text = displayName;
    }
}
