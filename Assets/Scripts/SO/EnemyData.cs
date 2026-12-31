using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    [SerializeField]
    private int _hp = 3;

    [SerializeField]
    private float _moveSpeed = 2f;

    [SerializeField]
    private float _fireDelay = 1f;

    [SerializeField]
    private MoveType _moveType;

    [SerializeField]
    private List<ShootType> _shootType;




    public float FireDelay
    {
        get => _fireDelay;
    }

    public float MoveSpeed
    {
        get => _moveSpeed;
    }

    public int Hp
    {
        get => _hp;
    }

    public MoveType MoveType
    {
        get => _moveType;
    }

    public List<ShootType> ShootType
    {
        get => _shootType;
    }

}
