using BallBallSlice.Core;
using UnityEngine;

namespace BallBallSlice.Modes.Boss
{
    public class BossProjectile : MonoBehaviour
    {
        [SerializeField] private float lifetime = 4f;

        private Vector3 _velocity;

        public void Launch(Vector3 velocity)
        {
            _velocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<PlayerHealth>();
            if (player == null)
            {
                return;
            }

            player.TakeHit();
            Destroy(gameObject);
        }
    }
}
