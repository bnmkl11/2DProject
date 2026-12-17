using System.Threading;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    // 코드 컨벤션.
    // 개발자끼리 간에 코드에 대한 규칙을 정해놓고 사용하는것이 코드 컨벤션.
    // 멤버변수는 _ (언더바)를 붙여서 접두사로 붙여서 쓸거다!!
    // 언더바 다음 변수명은 소문자로 시작하고 다음 단어는 대문자로 구별해서 쓴다.
    private GameObject _playerBulletPrefab;

    // 공격 주기.
    [SerializeField]
    private float _fireDelay = 0.5f;

    // 미사일이 나가는 위치의 트랜스폼.
    [SerializeField]
    private Transform _firePoint;

    // 공격 주기를 위한 타이머 변수.
    private float _timer = 0f;

    // 상수는 k 로 시작하고 대문자로만 쓰되 단어 사이 사이는 언더바를 집어넣는다.
    private const float kSPEED_BULLET = 2f;

    private void Start()
    {
        _playerBulletPrefab = Resources.Load<GameObject>("Prefabs/Missile");
    }

    // 메소드 명은 무조건 대문자로 시작을 할것이며 단어의 구별은 대문자로 한다.
    void FireBullet()
    {
        Instantiate(_playerBulletPrefab, _firePoint.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime; 
        // 메소드내에서 임시 변수를 만들어서 쓸때는 소문자로 일단 시작하고 단어 구별은 대문자로 한다.
        if (Input.GetKey(KeyCode.Space) && _timer >= _fireDelay)
        {
            FireBullet();
            _timer = 0f;
        }

    }
}
