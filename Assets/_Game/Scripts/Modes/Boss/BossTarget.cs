using System.Collections;
using BallBallSlice.Core;
using BallBallSlice.Data;
using BallBallSlice.Modes.BouncingBalls;
using UnityEngine;

namespace BallBallSlice.Modes.Boss
{
    // Hareket kaliplari (PROMPT S2.4): taban hareket olarak surekli yatay salinim,
    // bunun ustune donusumlu olarak asagi dalis / nisanli mermi yagmuru / minyon cagirma.
    // HP %66 ve %33'e dustugunde faz degisir ve hiz artar.
    public class BossTarget : MonoBehaviour, IDamageable
    {
        [SerializeField] private float halfRangeX = 3.2f;

        private int _hp;
        private int _maxHp;
        private int _phase;
        private bool _isMini;
        private float _speedMultiplier = 1f;
        private float _baseY;
        private float _diveOffset;
        private float _actionTimer;
        private int _actionIndex;
        private GameObject _projectilePrefab;
        private BallTarget _minionPrefab;
        private Transform _playerTransform;
        private Transform _hpBarFill;
        private Renderer _renderer;

        public bool IsDefeated { get; private set; }

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();

            var rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        public void Initialize(int hp, BossDesign design, bool isMini, float halfRange, GameObject projectilePrefab, BallTarget minionPrefab)
        {
            _hp = Mathf.Max(1, hp);
            _maxHp = _hp;
            _phase = 0;
            _isMini = isMini;
            _speedMultiplier = isMini ? 1.2f : 1f;
            halfRangeX = halfRange;
            _projectilePrefab = projectilePrefab;
            _minionPrefab = minionPrefab;
            _baseY = isMini ? 2.2f : 3f;
            _actionTimer = BalanceConfig.Data.boss.actionInterval;

            ApplyDesign(design, isMini);
            BuildHpBar();
            UpdateHpBar();
        }

        private void ApplyDesign(BossDesign design, bool isMini)
        {
            Color color;
            float scale;

            switch (design)
            {
                case BossDesign.Crimson:
                    color = new Color(0.85f, 0.15f, 0.2f);
                    scale = 1.6f;
                    break;
                case BossDesign.Violet:
                    color = new Color(0.5f, 0.2f, 0.85f);
                    scale = 1.5f;
                    break;
                case BossDesign.Ember:
                    color = new Color(0.95f, 0.5f, 0.1f);
                    scale = 1.7f;
                    break;
                default:
                    color = new Color(0.1f, 0.7f, 0.75f);
                    scale = 1.55f;
                    break;
            }

            if (isMini)
            {
                scale *= 0.6f;
            }

            if (_renderer != null)
            {
                _renderer.material = new Material(_renderer.sharedMaterial) { color = color };
            }

            transform.localScale = Vector3.one * scale;
        }

        private void BuildHpBar()
        {
            var bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bg.name = "HpBarBg";
            bg.transform.SetParent(transform);
            bg.transform.localPosition = new Vector3(0f, 1f, -0.1f);
            bg.transform.localScale = new Vector3(1.3f, 0.13f, 0.03f);
            Destroy(bg.GetComponent<Collider>());
            bg.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
            {
                color = new Color(0.1f, 0.1f, 0.1f)
            };

            var fg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fg.name = "HpBarFill";
            fg.transform.SetParent(transform);
            fg.transform.localPosition = new Vector3(0f, 1f, -0.12f);
            fg.transform.localScale = new Vector3(1.25f, 0.09f, 0.03f);
            Destroy(fg.GetComponent<Collider>());
            fg.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
            {
                color = new Color(0.85f, 0.15f, 0.2f)
            };

            _hpBarFill = fg.transform;
        }

        private void UpdateHpBar()
        {
            if (_hpBarFill == null)
            {
                return;
            }

            var fraction = _maxHp > 0 ? Mathf.Clamp01((float)_hp / _maxHp) : 0f;
            var scale = _hpBarFill.localScale;
            scale.x = 1.25f * fraction;
            _hpBarFill.localScale = scale;
        }

        private void Update()
        {
            if (_playerTransform == null)
            {
                var playerHealth = FindFirstObjectByType<PlayerHealth>();
                _playerTransform = playerHealth != null ? playerHealth.transform : null;
            }

            var oscillation = Mathf.Sin(Time.time * 1.2f * _speedMultiplier) * halfRangeX * 0.65f;
            transform.position = new Vector3(oscillation, _baseY + _diveOffset, 0f);

            _actionTimer -= Time.deltaTime;
            if (_actionTimer <= 0f)
            {
                TriggerNextAction();
                _actionTimer = Mathf.Max(1.2f, BalanceConfig.Data.boss.actionInterval / _speedMultiplier);
            }
        }

        private void TriggerNextAction()
        {
            _actionIndex = (_actionIndex + 1) % 3;
            switch (_actionIndex)
            {
                case 0:
                    StartCoroutine(DiveRoutine());
                    break;
                case 1:
                    FireBulletRain();
                    break;
                case 2:
                    SummonMinions();
                    break;
            }
        }

        private IEnumerator DiveRoutine()
        {
            const float duration = 0.4f;
            var t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                _diveOffset = Mathf.Lerp(0f, -1.5f, t / duration);
                yield return null;
            }

            t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                _diveOffset = Mathf.Lerp(-1.5f, 0f, t / duration);
                yield return null;
            }

            _diveOffset = 0f;
        }

        private void FireBulletRain()
        {
            if (_projectilePrefab == null || _playerTransform == null)
            {
                return;
            }

            for (var i = 0; i < 3; i++)
            {
                var projectileGo = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
                var direction = _playerTransform.position - transform.position;
                direction.z = 0f;
                direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.down;

                var projectile = projectileGo.GetComponent<BossProjectile>();
                if (projectile != null)
                {
                    projectile.Launch(direction * 6f);
                }
            }
        }

        private void SummonMinions()
        {
            if (_minionPrefab == null)
            {
                return;
            }

            for (var i = 0; i < 2; i++)
            {
                var direction = i == 0 ? -1f : 1f;
                var minion = Instantiate(_minionPrefab, transform.position + new Vector3(direction, -0.5f, 0f), Quaternion.identity);
                minion.Initialize(6, 6, 99, null);
                minion.LaunchVelocity(new Vector3(direction * 1.5f, 2f, 0f));
            }
        }

        public void TakeDamage(int amount)
        {
            _hp -= amount;
            var fraction = _maxHp > 0 ? (float)_hp / _maxHp : 0f;
            var phaseSpeedMultiplier = BalanceConfig.Data.boss.phaseSpeedMultiplier;

            if (_phase == 0 && fraction <= 0.66f)
            {
                _phase = 1;
                _speedMultiplier *= phaseSpeedMultiplier;
            }
            else if (_phase == 1 && fraction <= 0.33f)
            {
                _phase = 2;
                _speedMultiplier *= phaseSpeedMultiplier;
            }

            UpdateHpBar();

            if (_hp <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            var cfg = BalanceConfig.Data.boss;
            if (CoinWallet.Instance != null)
            {
                // Ekstra elmas ve sandik anahtari odulu M6'daki sandik sistemiyle gelecek;
                // simdilik bonus coin olarak karsilaniyor.
                CoinWallet.Instance.Add(_isMini ? cfg.coinRewardMini : cfg.coinRewardFull);
            }

            IsDefeated = true;
            Destroy(gameObject);
        }
    }
}
