using UnityEngine;

public class EnemyFanShoot : EnemyShoot
{
    [SerializeField]
    private int _bulletCount = 5;

    [SerializeField]
    private float _angleStep = 15f;

    protected override void FireBullet()
    {
        // 원리 그림은 이 url 보세요.
        // https://docs.google.com/presentation/d/12gv9Ld5VB0cM99HNLe72pdIlpMqPXbW3/edit?slide=id.p7#slide=id.p7
        // 전체 부채꼴의 각도를 계산함.
        float totalAngle = (_bulletCount - 1) * _angleStep;
        // 부채꼴 총알을 쏠 맨 왼쪽 시작 각도를 계산함.
        float startAngle = 180f - (totalAngle / 2);

        for (int i = 0; i < _bulletCount; i++)
        {
            // i = 0, 일때 시작 각도부터 쏨!
            // i = 1, 시작 각도의 + 15도로 쏨!
            // i = 2, 시작 각도의 + 30도로 쏨!!
            var angle = startAngle + _angleStep * i;
            CreateBullet(Quaternion.Euler(0, 0, angle));
        }
    }
}
