using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 10f;

    [SerializeField]
    private float _lifeTime = 3f;

    [SerializeField]
    private int _attackPoint = 1;

    public int AttackPoint
    {
        get
        {
            return _attackPoint;
        }
    }

    private void Start()
    {
        Destroy(gameObject, _lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector2.up * _moveSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 적에게 데미지를 입히는 기능.
            // 총알이 사라지는 기능도 만들어야만 합니다!!!!
        }
    }
}
