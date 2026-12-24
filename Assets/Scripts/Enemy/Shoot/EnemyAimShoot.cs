using UnityEngine;

public class EnemyAimShoot : EnemyShoot
{
    protected override void FireBullet()
    {
        // 플레이어를 향해서 쏘게끔 만든다!! 
        var player = PlayerManager.Instance.MyPlayer;
        if (player == null)
            return;

        // 게임 수학.
        // 방향 벡터 공식 = (도착 지점(플레이어) - 내 위치)
        // ex) 부산역 위치 - 서울 위치 = 내 위치에서 부산역까지의 방향이 나옵니다.
        // 내 위치에서 도착지점까지의 방향 벡터가 만들어집니다.
        Vector3 dir = player.transform.position - _firePoint.transform.position;
        dir.z = 0;

        // 총알 생성할때 총알의 회전 쿼터니온을 미리 만들어둔다.
        var rotation = Quaternion.LookRotation(Vector3.forward ,dir);
        CreateBullet(rotation);
    }
}
