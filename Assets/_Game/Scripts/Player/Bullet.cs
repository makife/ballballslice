using BallBallSlice.Core;
using BallBallSlice.Equipment;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Player
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private int damage = 8;

        private Vector3 _velocity;
        private bool _weaponPiercing;
        private float _explosionRadius;
        private float _reverseAfterDistance;
        private Vector3 _startPosition;
        private bool _reversed;

        public void Launch(Vector3 velocity, int damageOverride = -1)
        {
            Launch(velocity, damageOverride, false, 0f, 0f);
        }

        // Testere (piercing), Roket (alan hasari) ve Bumerang (reverseAfterDistance'ta dusey hizi
        // aynalar) gibi silaha ozgu mermi davranislari icin (bkz. WeaponFiring).
        public void Launch(Vector3 velocity, int damageOverride, bool piercing, float explosionRadius, float reverseAfterDistance)
        {
            _velocity = velocity;
            if (damageOverride > 0)
            {
                damage = damageOverride;
            }

            _weaponPiercing = piercing;
            _explosionRadius = explosionRadius;
            _reverseAfterDistance = reverseAfterDistance;
            _startPosition = transform.position;

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            if (!_reversed && _reverseAfterDistance > 0f
                && Vector3.Distance(_startPosition, transform.position) >= _reverseAfterDistance)
            {
                _velocity.y = -_velocity.y;
                _reversed = true;
            }

            transform.position += _velocity * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponent<IDamageable>();
            if (target == null)
            {
                return;
            }

            target.TakeDamage(damage);
            UltimateController.Instance?.AddCharge(damage);

            if (_explosionRadius > 0f)
            {
                Explode(other);
            }

            var piercing = _weaponPiercing || (PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.PiercingActive);
            if (!piercing)
            {
                Destroy(gameObject);
            }
        }

        private void Explode(Collider primaryTarget)
        {
            var hits = Physics.OverlapSphere(transform.position, _explosionRadius);
            foreach (var hit in hits)
            {
                if (hit == primaryTarget)
                {
                    continue;
                }

                var splashTarget = hit.GetComponent<IDamageable>();
                splashTarget?.TakeDamage(damage);
            }
        }
    }
}
