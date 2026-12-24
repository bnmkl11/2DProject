using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    // 코드 컨벤션.
    // 개발자끼리 간에 코드에 대한 규칙을 정해놓고 사용하는것이 코드 컨벤션.
    // 멤버변수는 _ (언더바)를 붙여서 접두사로 붙여서 쓸거다!!
    // 언더바 다음 변수명은 소문자로 시작하고 다음 단어는 대문자로 구별해서 쓴다.
    private GameObject _bulletPrefab;

    // 공격 주기.
    [SerializeField]
    private float _fireDelay = 0.005f;

    // 미사일이 나가는 위치의 트랜스폼.
    [SerializeField]
    protected Transform _firePoint;

    [SerializeField]
    private string _bulletPath;

    // 공격 주기를 위한 타이머 변수.
    private float _timer = 0f;

    private void Start()
    {
        _bulletPrefab = Resources.Load<GameObject>(_bulletPath);
    }

    // 초기화 매소드.
    public void Init(Transform firePoint, string bulletPath)
    {
        _firePoint = firePoint;
        _bulletPath = bulletPath;
        _bulletPrefab = Resources.Load<GameObject>(_bulletPath);
    }

    // 메소드 명은 무조건 대문자로 시작을 할것이며 단어의 구별은 대문자로 한다.
    protected virtual void FireBullet()
    {
        CreateBullet(Quaternion.Euler(0, 0, 180));
    }

    // 총알을 만드는 메소드.
    protected void CreateBullet(Quaternion quat)
    {
        Instantiate(_bulletPrefab, _firePoint.position, quat);
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        // 메소드내에서 임시 변수를 만들어서 쓸때는 소문자로 일단 시작하고 단어 구별은 대문자로 한다.
        if (_timer >= _fireDelay)
        {
            FireBullet();
            _timer = 0f;
        }
    }
}
