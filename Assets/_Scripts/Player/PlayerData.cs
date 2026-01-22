using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerData : MonoBehaviour
{
    [SerializeField] bool _mainMenu;
    [SerializeField] Transform _playerSpawnPoint;

    public PlayerMovement PlayerMovement;
    public CameraMovement CameraMovement;
    public PlayerInteract PlayerInteract;
    public PlayerInventory PlayerInventory;

    public PlayerInput PlayerInput;
    public CharacterController CharacterController;
    public Animator PlayerAnimator;

    public Camera PlayerCamera;
    public Transform CameraPivot;
    public Transform PlayerShoulder;
    public Transform PlayerHead;
    public Transform PlayerModel;
    public Transform PlayerRightHand;
    public Transform PlayerLeftHand;
    public Transform PlayerLeftPupil;
    public Transform PlayerRightPupil;

    public HUD_Manager HUDManager;

    private void Awake()
    {
        if (_mainMenu) return;
        DayNightCycleManager.OnDayStart += OnDayStart;
        DayNightCycleManager.OnDayEnd += OnDayEnd;
    }

    private void Start()
    {
        if (_mainMenu) return;
        PlayerInput.enabled = false;
    }

    private void OnDestroy()
    {
        if (_mainMenu) return;
        DayNightCycleManager.OnDayStart -= OnDayStart;
        DayNightCycleManager.OnDayEnd -= OnDayEnd;
    }

    void OnDayStart()
    {
        PlayerInput.enabled = true;
        CharacterController.enabled = false;
        CharacterController.transform.position = _playerSpawnPoint.position;
        CharacterController.enabled = true;
    }

    void OnDayEnd()
    {
        PlayerInput.enabled = false;
    }
}
