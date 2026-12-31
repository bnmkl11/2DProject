using UnityEngine;

[CreateAssetMenu(fileName = "BulletData", menuName = "Scriptable Objects/BulletData")]
public class BulletData : ScriptableObject
{
    [SerializeField]
    private float _moveSpeed = 10f;

    [SerializeField]
    private float _lifeTime = 3f;

    [SerializeField]
    private int _attackPoint = 1;

    public float MoveSpeed
    {
        get => _moveSpeed;
    }

    public float LifeTime
    {
        get => _lifeTime;
    }

    public int AttackPoint
    {
        get => _attackPoint;
    }

}
