using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour, IPoolable
{
    [SerializeField]
    private BulletData _data;

    private Coroutine _coroutine;

    public int AttackPoint
    {
        get
        {
            return _data.AttackPoint;
        }
    }

    private IEnumerator LifeRoutine()
    {
        yield return new WaitForSeconds(_data.LifeTime);
        PoolManager.Instance.Despawn(gameObject);
    }

    private void Update()
    {
        transform.position += transform.up * _data.MoveSpeed * Time.deltaTime;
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
