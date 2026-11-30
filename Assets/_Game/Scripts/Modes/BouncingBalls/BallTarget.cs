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
        private Vector3 _launchVelocity;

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
            _launchVelocity = velocity;
            _rigidbody.linearVelocity = velocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // ONEMLI: OnCollisionEnter cagrildiginda Unity'nin fizik cozucusu carpismayi ZATEN
            // cozmus oluyor (PhysicsMaterial.bounciness=0 hizi sifirliyor, surtunme de yatay hizi
            // kademeli azaltiyor). Bu yuzden _rigidbody.linearVelocity'yi degil, carpma anindaki
            // (cozumden once, surtunmesiz/kayipsiz) gercek hizi veren collision.relativeVelocity'yi
            // temel aliyoruz; HER IKI ekseni de bundan geri yukleyerek (sadece sekme eksenini
            // ters cevirerek) surtunmenin zamanla yatay hizi sifirlamasini (ve topun "oldugu yerde
            // zipla maya baslamasini") onluyoruz.
            var normal = collision.GetContact(0).normal;
            var velocity = collision.relativeVelocity;

            if (Mathf.Abs(normal.y) >= Mathf.Abs(normal.x))
            {
                // Bu oyunda tek yatay yuzey yerdir (tavan yok); her zaman yukari zipla. Yukseklige
                // kucuk bir rastgelelik (her zipla ayni tam yukseklige cikmasin), yatay hiza ise
                // (hem buyukluk hem -nadiren- yon degisimiyle) daha belirgin bir rastgelelik
                // ekliyoruz; aksi halde top iki duvar arasinda hep ayni yayi/noktalari izleyip
                // "donguye sikismis" gibi gorunuyordu (oyuncu geri bildirimi).
                velocity.y = Mathf.Abs(velocity.y) * Random.Range(0.92f, 1.08f);
                var directionFlip = Random.value < 0.3f ? -1f : 1f;
                velocity.x *= directionFlip * Random.Range(0.55f, 1.45f);
            }
            else
            {
                // Duvarlar sadece sol/sagda sabit konumda; merkeze dogru yansitmak icin normal'in
                // isaretine degil, topun kendi X konumuna gore yone bakiyoruz.
                velocity.x = Mathf.Abs(velocity.x) * -Mathf.Sign(transform.position.x) * Random.Range(0.7f, 1.3f);
            }

            // Rastgelelik zamanla asiri yavaslama/hizlanmaya savrulmasin diye, topun kendi
            // firlatma hizina gore makul bir aralikta tutuluyor.
            var minSpeed = Mathf.Abs(_launchVelocity.x) * 0.5f;
            var maxSpeed = Mathf.Abs(_launchVelocity.x) * 1.5f;
            if (maxSpeed > 0.01f)
            {
                velocity.x = Mathf.Sign(velocity.x) * Mathf.Clamp(Mathf.Abs(velocity.x), minSpeed, maxSpeed);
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

            // Cocuklar, bolundukleri topun ziplama yuksekligini (dikey firlatma hizini) devralir;
            // boylece bir toptan dogan tum parcalar surekli ayni yuksekliga zipliyor.
            var verticalSpeed = Mathf.Abs(_launchVelocity.y);
            var horizontalSpeed = Mathf.Max(Mathf.Abs(_launchVelocity.x), 0.5f);
            child.LaunchVelocity(new Vector3(direction * horizontalSpeed, verticalSpeed, 0f));
        }
    }
}
