using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private int _hp = 3;

    // 데미지를 받았을때의 메소드.
    private void TakeDamage(int damage)
    {
        _hp -= damage;
        if (_hp <= 0)
        {
            Die();
        }
    }

    // 죽어!! 메소드.
    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
            if (bullet == null)
            {
                Debug.LogError("Bullet 컴포넌트가 안붙었어!!! 빨랑 붙여!!!!");
                return;
            }

            TakeDamage(bullet.AttackPoint);
            // 총알을 삭제!!!
            Destroy(collision.gameObject);
        }
    }

}
