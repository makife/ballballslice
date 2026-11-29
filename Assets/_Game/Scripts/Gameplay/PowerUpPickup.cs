using BallBallSlice.Core;
using UnityEngine;

namespace BallBallSlice.Gameplay
{
    public class PowerUpPickup : MonoBehaviour
    {
        [SerializeField] private PowerUpType type;
        [SerializeField] private float fallSpeed = 2f;

        public void Configure(PowerUpType powerUpType)
        {
            type = powerUpType;
        }

        private void Update()
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerHealth>() == null)
            {
                return;
            }

            if (PlayerPowerUps.Instance != null)
            {
                PlayerPowerUps.Instance.Activate(type);
            }

            Destroy(gameObject);
        }
    }
}
