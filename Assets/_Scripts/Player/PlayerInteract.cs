using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] Transform _interactTargetPos;

    IInteractable _currentInteractable;
    IListenActions _currentActionListener;

    void Start()
    {
        GameTick.Subscribe(OnTick);

        _playerData.PlayerInput.actions["Interact"].started += OnStartInteract;
        _playerData.PlayerInput.actions["Interact"].canceled += OnStopInteract;

        _playerData.PlayerInput.actions["PrimaryAction"].started += OnStartPrimaryAction;
        _playerData.PlayerInput.actions["PrimaryAction"].canceled += OnStopPrimaryAction;

        _playerData.PlayerInput.actions["SecondaryAction"].started += OnStartSecondaryAction;
        _playerData.PlayerInput.actions["SecondaryAction"].canceled += OnStopSecondaryAction;
    }

    private void OnDestroy()
    {
        GameTick.Unsubscribe(OnTick);

        _playerData.PlayerInput.actions["Interact"].started -= OnStartInteract;
        _playerData.PlayerInput.actions["Interact"].canceled -= OnStopInteract;

        _playerData.PlayerInput.actions["PrimaryAction"].started -= OnStartPrimaryAction;
        _playerData.PlayerInput.actions["PrimaryAction"].canceled -= OnStopPrimaryAction;

        _playerData.PlayerInput.actions["SecondaryAction"].started -= OnStartSecondaryAction;
        _playerData.PlayerInput.actions["SecondaryAction"].canceled -= OnStopSecondaryAction;
    }

    void OnTick()
    {
        _playerData.HUDManager.DisplayInteractButton(false);
        _playerData.HUDManager.DisplayPrimaryActionButton(false);
        _playerData.HUDManager.DisplaySecondaryActionButton(false);

        if (Physics.Linecast(
            _playerData.PlayerCamera.transform.position,
            _interactTargetPos.position,
            out RaycastHit hit))
        {
            if (hit.transform.CompareTag("Interactable"))
                _playerData.HUDManager.DisplayInteractButton(true);
            else if (hit.transform.CompareTag("ActionListener"))
            {
                _playerData.HUDManager.DisplayPrimaryActionButton(true);
                _playerData.HUDManager.DisplaySecondaryActionButton(true);
            }
        }
    }

    private void OnStartInteract(InputAction.CallbackContext context)
    {
        if (Physics.Linecast(
            _playerData.PlayerCamera.transform.position,
            _interactTargetPos.position, 
            out RaycastHit hit))
        {
            if (!hit.transform.TryGetComponent(out _currentInteractable)) return;

            _currentInteractable.OnStartInteract(_playerData);
        }
    }

    private void OnStopInteract(InputAction.CallbackContext context)
    {
        if (_currentInteractable == null) return;

        _currentInteractable.OnStopInteract(_playerData);
        _currentInteractable = null;
    }

    private void OnStartPrimaryAction(InputAction.CallbackContext context)
    {
        if (Physics.Linecast(
            _playerData.PlayerCamera.transform.position,
            _interactTargetPos.position,
            out RaycastHit hit))
        {
            if (!hit.transform.TryGetComponent(out _currentActionListener)) return;

            _currentActionListener.OnStartPrimaryAction(_playerData);
        }
    }

    private void OnStopPrimaryAction(InputAction.CallbackContext context)
    {
        if (_currentActionListener == null) return;

        _currentActionListener.OnStopPrimaryAction(_playerData);
        _currentActionListener = null;
    }

    private void OnStartSecondaryAction(InputAction.CallbackContext context)
    {
        if (Physics.Linecast(
            _playerData.PlayerCamera.transform.position,
            _interactTargetPos.position,
            out RaycastHit hit))
        {
            if (!hit.transform.TryGetComponent(out _currentActionListener)) return;

            _currentActionListener.OnStartSecondaryAction(_playerData);
        }
    }

    private void OnStopSecondaryAction(InputAction.CallbackContext context)
    {
        if (_currentActionListener == null) return;

        _currentActionListener.OnStopSecondaryAction(_playerData);
        _currentActionListener = null;
    }
}
