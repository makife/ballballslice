using BallBallSlice.Data;
using BallBallSlice.Equipment;
using BallBallSlice.Equipment.Weapons;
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

        private const float CritDamageMultiplier = 2f;

        private int _baseDamage;
        private float _cooldown;
        private LaserBeam _laserBeam;

        private void Awake()
        {
            var cfg = BalanceConfig.Data.player;
            fireRate = cfg.fireRate;
            bulletSpeed = cfg.bulletSpeed;
            _baseDamage = cfg.bulletDamage;

            var laserGo = new GameObject("LaserBeam");
            laserGo.transform.SetParent(transform, false);
            _laserBeam = laserGo.AddComponent<LaserBeam>();
        }

        private void Update()
        {
            var weaponType = CurrentWeaponType();

            if (weaponType == WeaponType.Laser)
            {
                _laserBeam.SetActiveState(true);
                _laserBeam.Configure(firePoint != null ? firePoint : transform, EffectiveDamage(), EffectiveFireRate());
                return;
            }

            _laserBeam.SetActiveState(false);

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            Fire(weaponType);
            _cooldown = 1f / EffectiveFireRate();
        }

        private static WeaponType CurrentWeaponType()
        {
            var equippedId = EquippedLoadout.GetEquipped(EquipmentSlot.Weapon);
            var item = equippedId != null ? ItemsConfig.GetById(equippedId) : null;
            return item != null ? item.WeaponType : WeaponType.Classic;
        }

        private int EffectiveDamage()
        {
            var damage = _baseDamage + PlayerStats.DamageBonus;
            var isCrit = Random.value < PlayerStats.CritChance;
            return isCrit ? Mathf.RoundToInt(damage * CritDamageMultiplier) : damage;
        }

        private float EffectiveFireRate()
        {
            var fastShot = PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.FastShotActive;
            var rate = fireRate * PlayerStats.FireRateMultiplier;
            return fastShot ? rate * 2f : rate;
        }

        private void Fire(WeaponType weaponType)
        {
            if (bulletPrefab == null)
            {
                return;
            }

            var doubleShot = PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.DoubleShotActive;
            var extraBullets = PlayerStats.ExtraBulletCount + (doubleShot ? 1 : 0);
            var damage = EffectiveDamage();
            var spawnPoint = firePoint != null ? firePoint.position : transform.position;

            foreach (var shot in WeaponFiring.BuildShots(weaponType, extraBullets))
            {
                var bullet = Instantiate(bulletPrefab, spawnPoint + Vector3.right * shot.SpawnOffsetX, Quaternion.identity);
                bullet.Launch(shot.Direction.normalized * bulletSpeed, damage, shot.Piercing, shot.ExplosionRadius, shot.ReverseAfterDistance);
            }
        }
    }
}
