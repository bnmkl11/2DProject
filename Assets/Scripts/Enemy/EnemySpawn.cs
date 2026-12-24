using System.Collections;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    private GameObject _enemyPrefab;
    private GameObject _enemyZigzagPrefab;
    private GameObject _enemyStopPrefab;

    [SerializeField]
    private float _spawnDelay = 1f;

    [SerializeField]
    private float _minX = -8.0f;

    [SerializeField]
    private float _maxX = 8.0f;

    private void Start()
    {
        _enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy");
        _enemyZigzagPrefab = Resources.Load<GameObject>("Prefabs/ZigzagEnemy");
        _enemyStopPrefab = Resources.Load<GameObject>("Prefabs/StopEnemy");
        StartCoroutine(SpawnRoutine());
    }

    private void Spawn()
    {
        float x = Random.Range(_minX, _maxX);
        Vector3 spawnPos = new Vector3(x, transform.position.y, 0f);

        // 0,1값을 뱉어야하는대, 랜덤 int형 매소드는  맥스값을 안포함하고 뱉어준다.
        int random = Random.Range(0, 3);
        if (random == 0)
        {
            Instantiate(_enemyZigzagPrefab, spawnPos, Quaternion.identity);
        }
        else if (random == 1)
        {
            Instantiate(_enemyZigzagPrefab, spawnPos, Quaternion.identity);
        }
        else if (random == 2)
        {
            Instantiate(_enemyZigzagPrefab, spawnPos, Quaternion.identity);
        }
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
