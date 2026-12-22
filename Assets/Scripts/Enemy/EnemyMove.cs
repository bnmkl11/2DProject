using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 2f;

    [SerializeField]
    private float _destoryY = -8f;

    private void Update()
    {
        Move();
        CheckOutofScreen();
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
