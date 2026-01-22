using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerFollowCamera : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] Rig _followCameraRig;

    [SerializeField] float maxAngle = 90f;
    [SerializeField] Vector2 x_maxOffset = new Vector2(0.1f, 0.1f);
    [SerializeField] Vector2 y_maxOffset;
    [SerializeField] float x_offsetMultiplier = 0.1f;
    [SerializeField] float y_offsetMultiplier = 0.1f;

    [SerializeField] float transitionDuration = 0.5f;

    Transform _playerCameraTransform;
    Vector3 _initialLeftPupilPos;
    Vector3 _initialRightPupilPos;
    bool _inFront;

    Coroutine _currentTransition;

    private void Start()
    {
        _playerCameraTransform = _playerData.PlayerCamera.transform;
        _initialLeftPupilPos = _playerData.PlayerLeftPupil.localPosition;
        _initialRightPupilPos = _playerData.PlayerRightPupil.localPosition;

        _followCameraRig.weight = 0f;
    }

    void Update()
    {
        bool isCameraInFront = IsInFront(_playerCameraTransform);

        if (isCameraInFront && !_inFront)
        {
            _inFront = true;

            if (_currentTransition != null) StopCoroutine(_currentTransition);
            _currentTransition = StartCoroutine(SmoothTransitionToTarget());
        }
        else if (!isCameraInFront && _inFront)
        {
            _inFront = false;

            if (_currentTransition != null) StopCoroutine(_currentTransition);
            _currentTransition = StartCoroutine(SmoothReturnToDefault());
        }

        if (_inFront && _currentTransition == null)
        {
            Vector3 localCamPos = _playerData.PlayerHead.InverseTransformPoint(_playerCameraTransform.position);
            Vector2 pupilOffset = new Vector2(localCamPos.x, localCamPos.y);

            pupilOffset.x *= x_offsetMultiplier;
            pupilOffset.y *= y_offsetMultiplier;

            pupilOffset.x = Mathf.Clamp(pupilOffset.x, x_maxOffset.x, x_maxOffset.y);
            pupilOffset.y = Mathf.Clamp(pupilOffset.y, y_maxOffset.x, y_maxOffset.y);

            _playerData.PlayerLeftPupil.localPosition = new Vector3(pupilOffset.x, pupilOffset.y, _initialLeftPupilPos.z);
            _playerData.PlayerRightPupil.localPosition = new Vector3(pupilOffset.x, pupilOffset.y, _initialRightPupilPos.z);
        }
    }

    bool IsInFront(Transform obj)
    {
        Vector3 toTarget = (obj.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toTarget);
        float angle = Mathf.Acos(dot) * Mathf.Rad2Deg;

        return angle <= maxAngle;
    }

    IEnumerator SmoothTransitionToTarget()
    {
        float elapsedTime = 0f;
        float startWeight = _followCameraRig.weight;

        Vector3 startLeftPupilPos = _playerData.PlayerLeftPupil.localPosition;
        Vector3 startRightPupilPos = _playerData.PlayerRightPupil.localPosition;

        Vector3 targetLeftPupilPos = Vector3.zero;
        Vector3 targetRightPupilPos = Vector3.zero;

        while (elapsedTime < transitionDuration)
        {
            float t = elapsedTime / transitionDuration;
            _followCameraRig.weight = Mathf.Lerp(startWeight, 1f, t);

            // Compute target pupil positions
            Vector3 localCamPos = _playerData.PlayerHead.InverseTransformPoint(_playerCameraTransform.position);
            Vector2 pupilOffset = new Vector2(localCamPos.x, localCamPos.y);

            pupilOffset.x *= x_offsetMultiplier;
            pupilOffset.y *= y_offsetMultiplier;
            pupilOffset.x = Mathf.Clamp(pupilOffset.x, x_maxOffset.x, x_maxOffset.y);
            pupilOffset.y = Mathf.Clamp(pupilOffset.y, y_maxOffset.x, y_maxOffset.y);

            targetLeftPupilPos = new Vector3(pupilOffset.x, pupilOffset.y, _initialLeftPupilPos.z);
            targetRightPupilPos = new Vector3(pupilOffset.x, pupilOffset.y, _initialRightPupilPos.z);

            // Smoothly move the pupils
            _playerData.PlayerLeftPupil.localPosition = Vector3.Lerp(startLeftPupilPos, targetLeftPupilPos, t);
            _playerData.PlayerRightPupil.localPosition = Vector3.Lerp(startRightPupilPos, targetRightPupilPos, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final values are set
        _followCameraRig.weight = 1f;
        _playerData.PlayerLeftPupil.localPosition = targetLeftPupilPos;
        _playerData.PlayerRightPupil.localPosition = targetRightPupilPos;

        _currentTransition = null;
    }

    IEnumerator SmoothReturnToDefault()
    {
        float elapsedTime = 0f;
        float startWeight = _followCameraRig.weight;

        Vector3 startLeftPupilPos = _playerData.PlayerLeftPupil.localPosition;
        Vector3 startRightPupilPos = _playerData.PlayerRightPupil.localPosition;

        while (elapsedTime < transitionDuration)
        {
            float t = elapsedTime / transitionDuration;
            _followCameraRig.weight = Mathf.Lerp(startWeight, 0f, t);

            _playerData.PlayerLeftPupil.localPosition = Vector3.Lerp(startLeftPupilPos, _initialLeftPupilPos, t);
            _playerData.PlayerRightPupil.localPosition = Vector3.Lerp(startRightPupilPos, _initialRightPupilPos, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final values are set
        _followCameraRig.weight = 0f;
        _playerData.PlayerLeftPupil.localPosition = _initialLeftPupilPos;
        _playerData.PlayerRightPupil.localPosition = _initialRightPupilPos;

        _currentTransition = null;
    }
}
