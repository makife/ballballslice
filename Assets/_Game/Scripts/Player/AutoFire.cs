using BallBallSlice.Data;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Player
{
    public class AutoFire : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 4f;
        [SerializeField] private float bulletSpeed = 14f;

        private int _damage;
        private float _cooldown;

        private void Awake()
        {
            var cfg = BalanceConfig.Data.player;
            fireRate = cfg.fireRate;
            bulletSpeed = cfg.bulletSpeed;
            _damage = cfg.bulletDamage;
        }

        private void Update()
        {
            var fastShot = PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.FastShotActive;
            var effectiveRate = fastShot ? fireRate * 2f : fireRate;

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            Fire();
            _cooldown = 1f / effectiveRate;
        }

        private void Fire()
        {
            if (bulletPrefab == null)
            {
                return;
            }

            var spawnPoint = firePoint != null ? firePoint.position : transform.position;
            var doubleShot = PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.DoubleShotActive;

            if (doubleShot)
            {
                FireBullet(spawnPoint + Vector3.right * 0.25f);
                FireBullet(spawnPoint + Vector3.left * 0.25f);
            }
            else
            {
                FireBullet(spawnPoint);
            }
        }

        private void FireBullet(Vector3 position)
        {
            var bullet = Instantiate(bulletPrefab, position, Quaternion.identity);
            bullet.Launch(Vector3.up * bulletSpeed, _damage);
        }
    }
}
