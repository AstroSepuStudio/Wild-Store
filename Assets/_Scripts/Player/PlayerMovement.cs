using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] float _walkingSpeed;
    [SerializeField] float _sprintSpeed;
    [SerializeField] float _rotationSpeed = 5f;
    [SerializeField] float _gravity = -9.81f;
    [SerializeField] float _jumpForce;

    [SerializeField] float _walkSprintBlendingDuration = 0.2f;
    [SerializeField] LayerMask _groundLayer;
    [SerializeField] Vector3 _detectionOffset;
    [SerializeField] float _detectionRadius = 0.6f;

    bool _isGrounded;
    bool _tryingToJump;
    float _currentSpeed;
    Vector2 _inputDirection;
    Vector3 _movementDirection;
    Coroutine _currentCoroutine;
    Vector3 _verticalVelocity;

    void Start()
    {
        _currentSpeed = _walkingSpeed;
        _playerData.PlayerInput.actions["Sprint"].started += StartSprint;
        _playerData.PlayerInput.actions["Sprint"].canceled += StopSprint;
        _playerData.PlayerInput.actions["Jump"].started += StartJump;
        _playerData.PlayerInput.actions["Jump"].canceled += StopJump;
    }

    private void OnDestroy()
    {
        _playerData.PlayerInput.actions["Sprint"].started -= StartSprint;
        _playerData.PlayerInput.actions["Sprint"].canceled -= StopSprint;
    }

    private void StopSprint(InputAction.CallbackContext context)
    {
        _currentSpeed = _walkingSpeed;
    }

    private void StartSprint(InputAction.CallbackContext context)
    {
        _currentSpeed = _sprintSpeed;
    }

    private void StartJump(InputAction.CallbackContext context)
    {
        _tryingToJump = true;
    }

    private void StopJump(InputAction.CallbackContext context)
    {
        _tryingToJump = false;
    }

    void Update()
    {
        _isGrounded = Physics.CheckSphere(transform.position + _detectionOffset, _detectionRadius, _groundLayer);
        _verticalVelocity.y += _gravity * Time.deltaTime;

        _inputDirection = _playerData.PlayerInput.actions["Move"].ReadValue<Vector2>();

        float targetValue;
        if (_inputDirection.Equals(Vector2.zero))
            targetValue = 0f;
        else if (Mathf.Approximately(_currentSpeed, _walkingSpeed))
            targetValue = 1f;
        else if (Mathf.Approximately(_currentSpeed, _sprintSpeed))
            targetValue = 2f;
        else
            targetValue = -1f;

        if (targetValue != -1f && _currentCoroutine == null)
        {
            if (!Mathf.Approximately(_playerData.PlayerAnimator.GetFloat("WalkSprintBlend"), targetValue))
                _currentCoroutine = StartCoroutine(TransitionWalkSprintAnimation(targetValue));
        }

        if (!_isGrounded)
            _playerData.PlayerAnimator.SetBool("Fall", true);
        else
        {
            _playerData.PlayerAnimator.SetBool("Fall", false);
            if (_verticalVelocity.y <= -3f) // Stop acumulation gravity if its on ground
                _verticalVelocity.y = -3f;

            if (_tryingToJump)
            {
                _tryingToJump = false;
                _verticalVelocity.y = _jumpForce;
            }
        }

        _playerData.CharacterController.Move(_verticalVelocity);

        if (Mathf.Approximately(targetValue, 0))
            return;

        _movementDirection =
                        _playerData.CameraPivot.right * _inputDirection.x +
                        _playerData.CameraPivot.forward * _inputDirection.y;

        _movementDirection.y = 0;
        _movementDirection.Normalize();

        _playerData.CharacterController.Move(_currentSpeed * Time.deltaTime * _movementDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_movementDirection), Time.deltaTime * _rotationSpeed);
    }

    private IEnumerator TransitionWalkSprintAnimation(float targetValue)
    {
        float startValue = _playerData.PlayerAnimator.GetFloat("WalkSprintBlend");
        float elapsedTime = 0f;
        float currentValue;

        while (elapsedTime < _walkSprintBlendingDuration)
        {
            elapsedTime += Time.deltaTime;
            currentValue = Mathf.Lerp(startValue, targetValue, elapsedTime / _walkSprintBlendingDuration);
            _playerData.PlayerAnimator.SetFloat("WalkSprintBlend", currentValue);
            yield return null;
        }

        // Ensure it reaches exactly the target value
        _playerData.PlayerAnimator.SetFloat("WalkSprintBlend", targetValue);
        _currentCoroutine = null;
    }
}
