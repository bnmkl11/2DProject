using UnityEngine;

public class EnemyStopMove : EnemyMove
{
    [SerializeField]
    private float _stopY = 3f;

    [SerializeField]
    private float _stayTime = 4f;

    private float _timer = 0f;

    protected override void Move()
    {
        // 멈출 위치보다 위에 있는 경우.
        if (transform.position.y > _stopY)
        {
            base.Move();
        }
        // 멈출 높이보다 이하인 경우.
        else
        {
            _timer += Time.deltaTime;
            if (_timer >= _stayTime)
            {
                base.Move();
            }
        }
    }

}
