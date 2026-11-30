using System;
using BallBallSlice.Core;
using BallBallSlice.Data;
using BallBallSlice.Player;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    // PROMPT S5: "Ulti: Hasar verdikce dolan bir bar. Dolunca bir butona basarak super saldiri
    // yapiliyor." Ulti slotu kusanma sistemi (silah/kiyafet/drone) disinda, basit bir secim olarak
    // tutuluyor cunku S5'teki slot listesinde ("Silah/Sapka/Mont/Pantolon/Ayakkabi/Aksesuar/Drone")
    // Ulti yer almiyor (bkz. DECISIONS.md).
    public class UltimateController : MonoBehaviour
    {
        public static UltimateController Instance { get; private set; }

        private const string SelectedUltiPrefKey = "ballballslice.selectedUlti";
        private const float ChargePerDamage = 0.15f;
        private const float MaxCharge = 100f;
        private const float GiantLaserBaseDamage = 60f;
        private const int BulletStormCount = 16;
        private const float BulletStormSpreadDegrees = 70f;

        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float halfRangeX = 3.2f;

        private float _charge;

        public event Action<float> ChargeChanged;

        public float ChargeFraction => _charge / MaxCharge;
        public bool IsReady => _charge >= MaxCharge;

        public static UltimateType SelectedUltimate
        {
            get
            {
                var raw = PlayerPrefs.GetString(SelectedUltiPrefKey, UltimateType.GiantLaser.ToString());
                return Enum.TryParse(raw, out UltimateType type) ? type : UltimateType.GiantLaser;
            }
            set => PlayerPrefs.SetString(SelectedUltiPrefKey, value.ToString());
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void AddCharge(float damageDealt)
        {
            if (damageDealt <= 0f || IsReady)
            {
                return;
            }

            _charge = Mathf.Min(MaxCharge, _charge + damageDealt * ChargePerDamage);
            ChargeChanged?.Invoke(ChargeFraction);
        }

        public bool TryActivate()
        {
            if (!IsReady)
            {
                return false;
            }

            switch (SelectedUltimate)
            {
                case UltimateType.GiantLaser:
                    ActivateGiantLaser();
                    break;
                case UltimateType.BulletStorm:
                    ActivateBulletStorm();
                    break;
            }

            _charge = 0f;
            ChargeChanged?.Invoke(ChargeFraction);
            return true;
        }

        private void ActivateGiantLaser()
        {
            var damage = Mathf.RoundToInt(GiantLaserBaseDamage + PlayerStats.DamageBonus * 5f);
            var center = new Vector3(0f, 5f, 0f);
            var halfExtents = new Vector3(halfRangeX + 1f, 15f, 5f);

            foreach (var hit in Physics.OverlapBox(center, halfExtents))
            {
                var target = hit.GetComponent<IDamageable>();
                target?.TakeDamage(damage);
            }
        }

        private void ActivateBulletStorm()
        {
            if (bulletPrefab == null)
            {
                return;
            }

            var damage = BalanceConfig.Data.player.bulletDamage + PlayerStats.DamageBonus;
            var spawnPoint = firePoint != null ? firePoint.position : transform.position;

            for (var i = 0; i < BulletStormCount; i++)
            {
                var t = (float)i / (BulletStormCount - 1);
                var angle = Mathf.Lerp(-BulletStormSpreadDegrees * 0.5f, BulletStormSpreadDegrees * 0.5f, t);
                var direction = Quaternion.Euler(0f, 0f, -angle) * Vector3.up;

                var bullet = Instantiate(bulletPrefab, spawnPoint, Quaternion.identity);
                bullet.Launch(direction.normalized * 20f, damage);
            }
        }
    }
}
