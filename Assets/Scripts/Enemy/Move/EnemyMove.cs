using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    private float _moveSpeed = 2f;

    [SerializeField]
    private float _destoryY = -8f;

    private void Update()
    {
        Move();
        CheckOutofScreen();
    }

    // 초기화 메소드를 통해 무브 스피드를 제어가 가능.
    public void Init(float moveSpeed)
    {
        _moveSpeed = moveSpeed;
    }

    protected virtual void Move()
    {
        transform.position += Vector3.down * _moveSpeed * Time.deltaTime;
    }

    private void CheckOutofScreen()
    {
        if (transform.position.y < _destoryY)
        {
            Destroy(gameObject);
        }

    }
}
