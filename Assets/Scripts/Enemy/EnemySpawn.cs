using System.Collections;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    private GameObject _enemyPrefab;

    [SerializeField]
    private float _spawnDelay = 1f;

    [SerializeField]
    private float _minX = -8.0f;

    [SerializeField]
    private float _maxX = 8.0f;

    private void Start()
    {
        _enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy");
        StartCoroutine(SpawnRoutine());
    }

    private void Spawn()
    {
        float x = Random.Range(_minX, _maxX);
        Vector3 spawnPos = new Vector3(x, transform.position.y, 0f);

        Instantiate(_enemyPrefab, spawnPos, Quaternion.identity);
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
