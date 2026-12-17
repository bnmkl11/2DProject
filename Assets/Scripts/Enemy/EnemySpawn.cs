using System.Collections;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    private GameObject _enemyPrefab;

    [SerializeField]
    private float _spawnDelay = 1f;

    private void Start()
    {
        _enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy");
        StartCoroutine(SpawnRoutine());
    }

    private void Spawn()
    {
        Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(_spawnDelay);
        }
    }

}
