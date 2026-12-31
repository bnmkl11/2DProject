using UnityEngine;

public enum MoveType
{
    Straight,
    Zigzag,
    Stop
}

public enum ShootType
{
    Straight, // 앞에만 쏘는 패턴,
    Aim, // 조준해서 플레이어 패턴,
    Circle, // 원으로 쏘는 패턴,
    Fan, // 부채꼴 모양으로 쏘는 패턴,
    Spiral // 스파이럴 패턴.
}

// Enmey 컴포넌트를 인스펙처 상에서 추가하면, 
// RequireComponent에 넣은 컴포넌트도 자동으로 추가가 된다!!!!!!!
//[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : DamageableObject
{
    [SerializeField]
    private EnemyData _data;

    // 미사일이 나가는 위치의 트랜스폼.
    [SerializeField]
    private Transform _firePoint;

    [SerializeField]
    private string _bulletPath;

    private void Awake()
    {
        _bulletCollsionTag = "PlayerBullet";
        _hp = _data.Hp;
        InitMove();
        InitShoot();
    }

    // 적이 총알을 쏘는 패턴 초기화.
    private void InitShoot()
    {
        var shootComponent =  gameObject.GetComponent<EnemyShoot>();
        if (shootComponent != null)
            return;

        foreach(ShootType type in _data.ShootType)
        {
            switch (type)
            {
                case ShootType.Straight:
                    shootComponent = gameObject.AddComponent<EnemyShoot>();
                    break;
                case ShootType.Aim:
                    shootComponent = gameObject.AddComponent<EnemyAimShoot>();
                    break;
                case ShootType.Circle:
                    shootComponent = gameObject.AddComponent<EnemyCircleShoot>();
                    break;
                case ShootType.Fan:
                    shootComponent = gameObject.AddComponent<EnemyFanShoot>();
                    break;
                case ShootType.Spiral:
                    shootComponent = gameObject.AddComponent<EnemySpiralShoot>();
                    break;

            }
        }

        if (shootComponent == null)
            return;

        shootComponent.Init(_firePoint, _bulletPath, _data.FireDelay);
    }

    // 움직임관련 초기화해주는 메소드.
    private void InitMove()
    {
        // 이미 에너미 무브가 있다? 그럼 굳이 컴포넌트 추가안함!!.
        // 심지어 자식클래스도 포함해서 가져옴!! ex EnemyZigzagMove도 가져옴.
        var moveComponent = gameObject.GetComponent<EnemyMove>();
        if (moveComponent != null)
            return;

        // Awake에는 타입에 따라 컴포넌트를 추가하거나, 아니면 데이터에 따라 셋팅을 한다.
        switch (_data.MoveType)
        {
            case MoveType.Straight:
                moveComponent = gameObject.AddComponent<EnemyMove>();
                break;
            case MoveType.Zigzag:
                moveComponent = gameObject.AddComponent<EnemyZigzagMove>();
                break;
            case MoveType.Stop:
                moveComponent = gameObject.AddComponent<EnemyStopMove>();
                break;
            default:
                break;
        }

        moveComponent.Init(_data.MoveSpeed);
    }

}
