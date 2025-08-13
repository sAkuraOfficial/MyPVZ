using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter : Plant
{
    public float shootDuration = 2;// 射击间隔时间
    private float shootTimer = 0;
    public Transform shootPointTransform;
    public PeaBullet peaBulletPrefab;

    public float bulletSpeed = 5;// 子弹速度
    public int atkValue = 20;// 攻击力

    protected override void EnableUpdate()
    {
        shootTimer += Time.deltaTime;
        if (shootTimer > shootDuration && HasZombieAhead())
        {
            Shoot();
            if (this.plantType == PlantType.DoublePeaShooter)
            {
                //延迟
                Invoke(nameof(Shoot), 0.15f); 
            }
            if (this.plantType == PlantType.GatPeaShooter)
            {
                float interval = 0.09f;
                int count = 5;
                for (int i = 1; i <= count; i++)
                {
                    Invoke(nameof(Shoot), i * interval);
                }
            }

            shootTimer = 0;
        }
    }

    private bool HasZombieAhead()
    {
        if (ZombieManager.Instance == null) return false;
        foreach (var zombie in ZombieManager.Instance.zombieList)
        {
            if (zombie == null) continue;
            // 判断y坐标是否接近（同一行），x是否在前方
            if (Mathf.Abs(zombie.transform.position.y - transform.position.y) < 0.6f &&
                zombie.transform.position.x > transform.position.x &&
                zombie.transform.position.x<7.11f //僵尸必须进入范围内才允许
                )
            {
                return true;
            }
        }
        return false;
    }

    void Shoot()
    {
        if(plantType == PlantType.DoublePeaShooter)
        {
            AudioManager.Instance.PlayClip(Config.shoot);
            Vector3 vec3 = shootPointTransform.position;
            vec3.y += 0.35f; // 上移一点
            vec3.x += 0.6f; // 向右移一点
            PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, vec3, Quaternion.identity);
            pb.SetSpeed(bulletSpeed);
            pb.SetATKValue(atkValue);
        }
        else if(plantType==PlantType.PeaShooter)
        {
            AudioManager.Instance.PlayClip(Config.shoot);
            PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
            pb.SetSpeed(bulletSpeed);
            pb.SetATKValue(atkValue);
        }
        else if (plantType==PlantType.GatPeaShooter)
        {
            AudioManager.Instance.PlayClip(Config.shoot);
            PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
            pb.SetSpeed(bulletSpeed);
            pb.SetATKValue(atkValue);
        }
        else if (plantType == PlantType.SnowPeaShooter)
        {
            AudioManager.Instance.PlayClip(Config.shoot);
            Vector3 vec3 = shootPointTransform.position;
            vec3.y += 0.35f; // 上移一点
            vec3.x += 0.6f; // 向右移一点
            PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, vec3, Quaternion.identity);
            pb.SetSpeed(bulletSpeed);
            pb.SetATKValue(atkValue);
        }
        else
        {
            AudioManager.Instance.PlayClip(Config.shoot);
            PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
            pb.SetSpeed(bulletSpeed);
            pb.SetATKValue(atkValue);
        }
        
    }
}
