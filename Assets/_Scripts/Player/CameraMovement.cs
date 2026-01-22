using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] float _sensitivity;
    [SerializeField] float _zoomSensitivity = 2f;
    [SerializeField] float _minZoom = 2f;
    [SerializeField] float _maxZoom = 10f;
    [SerializeField] LayerMask _collisionDetectionMask;
    [SerializeField] float _dampingSpeed = 5f;

    Vector3 _currentVelocity = Vector3.zero;
    Vector3 _cameraOffset;
    float _cameraDistance;
    float xRotation;
    float x;
    float y;

    InputAction _zoomAction;

    public float ZoomInterpolation { get { return Mathf.InverseLerp(_minZoom, _maxZoom, _cameraDistance); } }

    private void Start()
    {
        _cameraOffset = _playerData.PlayerCamera.transform.localPosition;
        _cameraDistance = Vector3.Distance(transform.localPosition, _cameraOffset);
        GameManager.LockCursor();

        _zoomAction = _playerData.PlayerInput.actions["Zoom"];
    }

    public void SetSensitivity(float sensitivity)
    {
        _sensitivity = sensitivity;
    }

    void Update()
    {
        float scrollInput = _zoomAction.ReadValue<float>();
        _cameraDistance = Mathf.Clamp(_cameraDistance - scrollInput * _zoomSensitivity, _minZoom, _maxZoom);

        transform.position = Vector3.SmoothDamp
            (transform.position, _playerData.PlayerHead.position, ref _currentVelocity, _dampingSpeed * Time.deltaTime);

        x = _sensitivity * Time.deltaTime * Input.GetAxis("Mouse X");
        y = _sensitivity * Time.deltaTime * Input.GetAxis("Mouse Y");

        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -85, 85);

        transform.localRotation = Quaternion.Euler(xRotation, transform.localRotation.eulerAngles.y + x, 0);

        // Origen del rayo desde la posición del jugador
        Vector3 origin = transform.position + transform.right;
        Vector3 targetPosition = origin + (transform.forward * -_cameraDistance);

        // Disparar un rayo entre el jugador y la posición de la cámara esperada
        if (Physics.Linecast(origin, targetPosition, out RaycastHit hit, _collisionDetectionMask))
        {
            Vector3 safePos = origin + (targetPosition - origin).normalized * (hit.distance - 0.5f);
            // Si hay colisión, mover la cámara a la posición segura
            _playerData.PlayerCamera.transform.position = safePos;
        }
        else
        {
            // Mantener la posición normal de la cámara si no hay colisión
            _playerData.PlayerCamera.transform.position = targetPosition;
        }
    }
}
