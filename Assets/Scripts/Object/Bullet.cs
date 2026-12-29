using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour, IPoolable
{
    [SerializeField]
    private float _moveSpeed = 10f;

    [SerializeField]
    private float _lifeTime = 3f;

    [SerializeField]
    private int _attackPoint = 1;

    private Coroutine _coroutine;

    public int AttackPoint
    {
        get
        {
            return _attackPoint;
        }
    }

    private IEnumerator LifeRoutine()
    {
        yield return new WaitForSeconds(_lifeTime);
        PoolManager.Instance.Despawn(gameObject);
    }

    private void Update()
    {
        transform.position += transform.up * _moveSpeed * Time.deltaTime;
    }

    public void OnDespawn()
    {
        Debug.Log("총알을 풀링에 집어넣음.");
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    public void OnSpawn()
    {
        Debug.Log("새롭게 총알이 스폰되었음!!!");
        _coroutine = StartCoroutine(LifeRoutine());
    }
}
