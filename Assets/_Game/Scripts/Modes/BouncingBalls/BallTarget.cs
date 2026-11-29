using BallBallSlice.Core;
using BallBallSlice.Data;
using UnityEngine;

namespace BallBallSlice.Modes.BouncingBalls
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallTarget : MonoBehaviour, IDamageable
    {
        // LevelManager seviyenin bitip bitmedigini bu sayaci izleyerek anliyor.
        public static int ActiveCount;

        // Toplar birbirine fiziksel carpmasin diye ayri bir katmanda tutuluyor
        // (Physics.IgnoreLayerCollision ile sadece bu katmanin kendisiyle carpismasi kapatiliyor;
        // yer/duvarlarla (Default katman) carpisma etkilenmiyor).
        private const int BallLayer = 8;

        [SerializeField] private float baseVisualScale = 1f;
        [SerializeField] private float referenceHp = 60f;
        [SerializeField] private GameObject coinPickupPrefab;

        private int _startHp;
        private int _currentHp;
        private int _generation;
        private BallTarget _childPrefab;
        private Rigidbody _rigidbody;
        private TextMesh _hpLabel;

        private void Awake()
        {
            gameObject.layer = BallLayer;
            Physics.IgnoreLayerCollision(BallLayer, BallLayer, true);

            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.useGravity = true;
            _rigidbody.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;

            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(transform);
            labelGo.transform.localPosition = Vector3.up * 0.6f;
            _hpLabel = labelGo.AddComponent<TextMesh>();
            _hpLabel.alignment = TextAlignment.Center;
            _hpLabel.anchor = TextAnchor.MiddleCenter;
            _hpLabel.characterSize = 0.12f;
            _hpLabel.fontSize = 48;
            _hpLabel.color = Color.white;
        }

        private void OnEnable()
        {
            ActiveCount++;
        }

        private void OnDisable()
        {
            ActiveCount--;
        }

        public void Initialize(int startHp, int currentHp, int generation, BallTarget childPrefab)
        {
            _startHp = Mathf.Max(1, startHp);
            _currentHp = Mathf.Max(1, currentHp);
            _generation = generation;
            _childPrefab = childPrefab;
            UpdateVisual();
        }

        public void LaunchVelocity(Vector3 velocity)
        {
            _rigidbody.linearVelocity = velocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // ONEMLI: OnCollisionEnter cagrildiginda Unity'nin fizik cozucusu carpismayi ZATEN
            // cozmus (PhysicsMaterial.bounciness=0 oldugu icin hizi sifirlamis) oluyor. Bu yuzden
            // _rigidbody.linearVelocity'yi degil, carpma anindaki (cozumden once) gercek hizi veren
            // collision.relativeVelocity'yi kullanmak gerekiyor; aksi halde zaten sifirlanmis hizi
            // "aynalamis" oluyoruz ve top sekmeden dusup kaliyor.
            var normal = collision.GetContact(0).normal;
            var impactVelocity = collision.relativeVelocity;
            var velocity = _rigidbody.linearVelocity;

            if (Mathf.Abs(normal.y) >= Mathf.Abs(normal.x))
            {
                // Bu oyunda tek yatay yuzey yerdir (tavan yok); her zaman yukari zipla.
                velocity.y = Mathf.Abs(impactVelocity.y);
            }
            else
            {
                // Duvarlar sadece sol/sagda sabit konumda; merkeze dogru yansitmak icin normal'in
                // isaretine degil, topun kendi X konumuna gore yone bakiyoruz.
                velocity.x = Mathf.Abs(impactVelocity.x) * -Mathf.Sign(transform.position.x);
            }

            _rigidbody.linearVelocity = velocity;
        }

        public void TakeDamage(int amount)
        {
            _currentHp -= amount;
            if (_currentHp <= 0)
            {
                Die();
            }
            else
            {
                UpdateVisual();
            }
        }

        private void UpdateVisual()
        {
            var scale = baseVisualScale * Mathf.Sqrt(Mathf.Max(1, _startHp) / referenceHp);
            transform.localScale = Vector3.one * Mathf.Clamp(scale, 0.35f, 2.2f);

            if (_hpLabel != null)
            {
                _hpLabel.text = _currentHp.ToString();
            }
        }

        private void Die()
        {
            var config = BalanceConfig.Data.bouncingBalls;
            var childHp = BallSplitMath.ComputeChildHp(_startHp, config.splitHpFraction);
            var maxGenerations = BallSplitMath.MaxGenerationsForStartHp(
                _startHp, config.smallBallHpThreshold, config.maxSplitGenerationsSmall, config.maxSplitGenerationsLarge);

            if (_childPrefab != null && BallSplitMath.ShouldSplit(_generation, maxGenerations, childHp, config.minHpToSplit))
            {
                SpawnChild(childHp, -1f);
                SpawnChild(childHp, 1f);
            }

            if (coinPickupPrefab != null)
            {
                Instantiate(coinPickupPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }

        private void SpawnChild(int hp, float direction)
        {
            var child = Instantiate(_childPrefab, transform.position, Quaternion.identity);
            child.Initialize(hp, hp, _generation + 1, _childPrefab);
            child.LaunchVelocity(new Vector3(direction * 2.5f, 3f, 0f));
        }
    }
}
