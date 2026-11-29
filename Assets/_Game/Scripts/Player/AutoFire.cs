using UnityEngine;

namespace BallBallSlice.Player
{
    public class AutoFire : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 4f;
        [SerializeField] private float bulletSpeed = 14f;

        private float _cooldown;

        private void Update()
        {
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            Fire();
            _cooldown = 1f / fireRate;
        }

        private void Fire()
        {
            if (bulletPrefab == null)
            {
                return;
            }

            var spawnPoint = firePoint != null ? firePoint.position : transform.position;
            var bullet = Instantiate(bulletPrefab, spawnPoint, Quaternion.identity);
            bullet.Launch(Vector3.up * bulletSpeed);
        }
    }
}
