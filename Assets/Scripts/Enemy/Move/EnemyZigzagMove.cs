using UnityEngine;
using UnityEngine.Rendering;

public class EnemyZigzagMove : EnemyMove
{
    // 좌우 스피드.
    [SerializeField]
    private float _sideSpeed = 2f;

    // 좌우 턴 하는 시간 딜레이.
    [SerializeField]
    private float _turnDelay = 1f;

    private float _timer = 0;
    private bool _isRight = true;

    protected override void Move()
    {
        // 아래로 내려가는 기능이 이미 만들어져 있음 부모에.
        base.Move();

        // 좌우로 움직이는 기능만 만들면 끝!!!!!.
        if (_isRight)
        {
            transform.position += Vector3.right * _sideSpeed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.left * _sideSpeed * Time.deltaTime;
        }

        _timer += Time.deltaTime;
        if (_timer >= _turnDelay)
        {
            _isRight = !_isRight;
            _timer = 0;
        }

    }
}
