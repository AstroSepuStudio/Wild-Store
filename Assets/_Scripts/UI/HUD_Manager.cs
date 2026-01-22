using UnityEngine;

public class HUD_Manager : MonoBehaviour
{
    [SerializeField] GameObject _interactButtonDisplay;
    [SerializeField] GameObject _primaryActionButtonDisplay;
    [SerializeField] GameObject _secondaryActionButtonDisplay;
    [SerializeField] GameObject _dropButtonDisplay;

    public void DisplayInteractButton(bool display) { _interactButtonDisplay.SetActive(display); }

    public void DisplayDropButton(bool display) { _dropButtonDisplay.SetActive(display); }

    public void DisplayPrimaryActionButton(bool display) { _primaryActionButtonDisplay.SetActive(display); }

    public void DisplaySecondaryActionButton(bool display) { _secondaryActionButtonDisplay.SetActive(display); }
}
