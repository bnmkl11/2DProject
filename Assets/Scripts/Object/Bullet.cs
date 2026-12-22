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
        transform.position += transform.up * _moveSpeed * Time.deltaTime;
    }
}
