using UnityEngine;

public enum MoveType
{
    Straight,
    Zigzag,
    Stop
}

// Enmey 컴포넌트를 인스펙처 상에서 추가하면, 
// RequireComponent에 넣은 컴포넌트도 자동으로 추가가 된다!!!!!!!
//[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : DamageableObject
{
    [SerializeField]
    private MoveType _moveType;

    private void Awake()
    {
        _bulletCollsionTag = "PlayerBullet";

        // 이미 에너미 무브가 있다? 그럼 굳이 컴포넌트 추가안함!!.
        // 심지어 자식클래스도 포함해서 가져옴!! ex EnemyZigzagMove도 가져옴.
        var moveComponent =  gameObject.GetComponent<EnemyMove>();
        if (moveComponent != null)
            return;

        // Awake에는 타입에 따라 컴포넌트를 추가하거나, 아니면 데이터에 따라 셋팅을 한다.
        switch (_moveType)
        {
            case MoveType.Straight:
                gameObject.AddComponent<EnemyMove>();
                break;
            case MoveType.Zigzag:
                gameObject.AddComponent<EnemyZigzagMove>();
                break;
            case MoveType.Stop:
                gameObject.AddComponent<EnemyStopMove>();
                break;
            default:
                break;
        }
    }

}
