using UnityEngine;

public interface IDamageable
{
    int Hp { get; }

    void TakeDamage(int damage);

    void Die();
}