using BallBallSlice.Data;
using BallBallSlice.Gameplay;
using BallBallSlice.Player;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    // Drone, kusanma slotlarindan biri (bkz. PROMPT S5). Her turun kendine ozgu bir yetenegi var:
    // Gun = otomatik ates eden ikinci bir namlu, Shield = periyodik kisa sureli kalkan, Coin = pasif
    // (coin bonusu zaten PlayerStats'tan geliyor, ekstra olarak miknatis menzilini biraz artirir;
    // bkz. PlayerStats.IsDroneEquipped kullanimi CoinPickup'ta).
    public class DroneController : MonoBehaviour
    {
        private const float GunFireRateMultiplier = 0.5f;
        private const float GunDamageMultiplier = 0.5f;
        private const float ShieldInterval = 10f;

        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Vector3 orbitOffset = new Vector3(0.9f, 0.6f, 0f);

        private Transform _visual;
        private DroneType _activeType = DroneType.None;
        private float _gunCooldown;
        private float _shieldCooldown;

        private void Awake()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "DroneVisual";
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * 0.35f;
            go.transform.localPosition = orbitOffset;
            Destroy(go.GetComponent<Collider>());
            _visual = go.transform;
            _visual.gameObject.SetActive(false);
        }

        private void Update()
        {
            var droneId = EquippedLoadout.GetEquipped(EquipmentSlot.Drone);
            var item = droneId != null ? ItemsConfig.GetById(droneId) : null;
            _activeType = item != null && PlayerInventory.IsOwned(droneId) ? item.DroneType : DroneType.None;

            _visual.gameObject.SetActive(_activeType != DroneType.None);
            if (_activeType == DroneType.None)
            {
                return;
            }

            _visual.position = transform.position + orbitOffset;

            switch (_activeType)
            {
                case DroneType.Gun:
                    UpdateGunDrone();
                    break;
                case DroneType.Shield:
                    UpdateShieldDrone();
                    break;
            }
        }

        private void UpdateGunDrone()
        {
            if (bulletPrefab == null)
            {
                return;
            }

            _gunCooldown -= Time.deltaTime;
            if (_gunCooldown > 0f)
            {
                return;
            }

            var cfg = BalanceConfig.Data.player;
            var damage = Mathf.Max(1, Mathf.RoundToInt((cfg.bulletDamage + PlayerStats.DamageBonus) * GunDamageMultiplier));
            var bullet = Instantiate(bulletPrefab, _visual.position, Quaternion.identity);
            bullet.Launch(Vector3.up * cfg.bulletSpeed, damage);

            _gunCooldown = 1f / Mathf.Max(0.01f, cfg.fireRate * PlayerStats.FireRateMultiplier * GunFireRateMultiplier);
        }

        private void UpdateShieldDrone()
        {
            _shieldCooldown -= Time.deltaTime;
            if (_shieldCooldown > 0f)
            {
                return;
            }

            PlayerPowerUps.Instance?.Activate(PowerUpType.Shield);
            _shieldCooldown = ShieldInterval;
        }
    }
}
