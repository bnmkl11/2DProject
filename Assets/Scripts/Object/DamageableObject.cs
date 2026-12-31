using UnityEngine;

public abstract class DamageableObject : MonoBehaviour, IDamageable
{
    [SerializeField]
    private int _hp = 3;

    [SerializeField]
    protected string _bulletCollsionTag;

    public int Hp
    {
        get
        {
            return _hp;
        }
    }

    // 데미지를 받았을때의 메소드.
    public void TakeDamage(int damage)
    {
        _hp -= damage;
        if (_hp <= 0)
        {
            Die();
        }
    }

    // 죽어!! 메소드.
    public void Die()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(_bulletCollsionTag))
        {
            var bullet = collision.GetComponent<Bullet>();
            if (bullet == null)
                return;

            TakeDamage(bullet.AttackPoint);
            PoolManager.Instance.Despawn(collision.gameObject);
        }
    }
}
