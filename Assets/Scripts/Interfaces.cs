using UnityEngine;

public interface IDamageable
{
    int Hp { get; }

    void TakeDamage(int damage);

    void Die();
}

public interface IPoolable
{
    // 풀에서 오브젝트를 꺼낼때마다 실행하는 메소드.
    // 풀에서 오브젝트를 꺼낼때 새것처럼 초기화해주는 메소드.
    void OnSpawn();

    // 풀에다가 오브젝트를 집어넣을때 호출하는 메소드.
    void OnDespawn();
}