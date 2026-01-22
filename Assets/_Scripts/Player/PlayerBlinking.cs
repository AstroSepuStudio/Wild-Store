using UnityEngine;

public class PlayerBlinking : MonoBehaviour
{
    [SerializeField] PlayerData _playerData;
    [SerializeField] float _minTime;
    [SerializeField] float _maxTime;

    float timer;

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            _playerData.PlayerAnimator.SetTrigger("Blink");
            timer = Random.Range(_minTime, _maxTime);
        }
    }
}
