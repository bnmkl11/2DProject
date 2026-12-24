using UnityEngine;

public class EnemyCircleShoot : EnemyShoot
{
    [SerializeField]
    private int _bulletCount = 12;

    protected override void FireBullet()
    {
        float angleStep = 360.0f / _bulletCount;
        //CreateBullet(Quaternion.Euler(0, 0, 30));
        //CreateBullet(Quaternion.Euler(0, 0, 60));
        //CreateBullet(Quaternion.Euler(0, 0, 90));
        //CreateBullet(Quaternion.Euler(0, 0, 120));
        //CreateBullet(Quaternion.Euler(0, 0, 150));
        //CreateBullet(Quaternion.Euler(0, 0, 180));
        //CreateBullet(Quaternion.Euler(0, 0, 210));
        //CreateBullet(Quaternion.Euler(0, 0, 240));
        //CreateBullet(Quaternion.Euler(0, 0, 270));
        //CreateBullet(Quaternion.Euler(0, 0, 300));
        //CreateBullet(Quaternion.Euler(0, 0, 330));
        //CreateBullet(Quaternion.Euler(0, 0, 0));

        for (int i = 0; i < _bulletCount; i++)
        {
            // i = 0, ¾Þ±Û½ºÅÜ = (0µµ = 360µµ)
            // i = 1, ¾Þ±Û½ºÅÜ = 30µµ
            // i = 2, ¾Þ±Û½ºÅÜ = 60µµ
            // ...
            // i = 11 ¾Þ±Û½ºÅÜ == 330µµ
            CreateBullet(Quaternion.Euler(0, 0, i * angleStep));
        }
    }
}
