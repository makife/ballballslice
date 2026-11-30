using BallBallSlice.Core;
using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Gameplay
{
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] private float fallSpeed = 2f;
        [SerializeField] private float baseMagnetRadius = 1.5f;
        [SerializeField] private float magnetSpeed = 6f;

        private Transform _player;

        private void Start()
        {
            var playerHealth = FindFirstObjectByType<PlayerHealth>();
            _player = playerHealth != null ? playerHealth.transform : null;
        }

        private void Update()
        {
            if (_player == null)
            {
                transform.position += Vector3.down * fallSpeed * Time.deltaTime;
                return;
            }

            var toPlayer = _player.position - transform.position;
            var magnetActive = PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.MagnetActive;
            var droneBonus = PlayerStats.IsDroneEquipped(DroneType.Coin) ? 1.5f : 0f;
            var radius = (magnetActive ? baseMagnetRadius * 4f : baseMagnetRadius) + PlayerStats.MagnetRangeBonus + droneBonus;

            if (toPlayer.magnitude <= radius)
            {
                transform.position += toPlayer.normalized * magnetSpeed * Time.deltaTime;
            }
            else
            {
                transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerHealth>() == null)
            {
                return;
            }

            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.Add(1);
            }

            Destroy(gameObject);
        }
    }
}
