using UnityEngine;

public class EnemySpiralShoot : EnemyShoot
{
    [SerializeField]
    private float _angleStep = 20f;

    //  여기다가 각도를 누적해서 총알을 쏴야 합니다.
    private float _angle = 0;

    protected override void FireBullet()
    {
        CreateBullet(Quaternion.Euler(0, 0, _angle));
        _angle += _angleStep;
    }

}
