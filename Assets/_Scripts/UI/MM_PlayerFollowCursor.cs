using UnityEngine;
using UnityEngine.Animations.Rigging;

public class MM_PlayerFollowCursor : MonoBehaviour
{
    [Header("Cursor Follow")]
    [SerializeField] Camera _camera;
    [SerializeField] Transform _mousePositionT;
    [SerializeField] float _distance;

    [SerializeField] PlayerData _playerData;

    [SerializeField] Vector2 x_maxOffset = new Vector2(0.1f, 0.1f);
    [SerializeField] Vector2 y_maxOffset;
    [SerializeField] float x_offsetMultiplier = 0.1f;
    [SerializeField] float y_offsetMultiplier = 0.1f;

    Vector3 _initialLeftPupilPos;
    Vector3 _initialRightPupilPos;

    private void Start()
    {
        _initialLeftPupilPos = _playerData.PlayerLeftPupil.localPosition;
        _initialRightPupilPos = _playerData.PlayerRightPupil.localPosition;
    }

    void Update()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        Vector3 worldPos = ray.GetPoint(_distance);

        _mousePositionT.position = worldPos;

        Vector3 localTargetPos = _playerData.PlayerHead.InverseTransformPoint(worldPos);
        Vector2 pupilOffset = new Vector2(localTargetPos.x, localTargetPos.y);

        pupilOffset.x *= x_offsetMultiplier;
        pupilOffset.y *= y_offsetMultiplier;

        pupilOffset.x = Mathf.Clamp(pupilOffset.x, x_maxOffset.x, x_maxOffset.y);
        pupilOffset.y = Mathf.Clamp(pupilOffset.y, y_maxOffset.x, y_maxOffset.y);

        _playerData.PlayerLeftPupil.localPosition = new Vector3(pupilOffset.x, pupilOffset.y, _initialLeftPupilPos.z);
        _playerData.PlayerRightPupil.localPosition = new Vector3(pupilOffset.x, pupilOffset.y, _initialRightPupilPos.z);
    }
}
