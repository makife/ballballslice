using BallBallSlice.Modes.BouncingBalls;
using UnityEngine;

namespace BallBallSlice.Player
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private int damage = 8;

        private Vector3 _velocity;

        public void Launch(Vector3 velocity, int damageOverride = -1)
        {
            _velocity = velocity;
            if (damageOverride > 0)
            {
                damage = damageOverride;
            }

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponent<BallTarget>();
            if (target == null)
            {
                return;
            }

            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
