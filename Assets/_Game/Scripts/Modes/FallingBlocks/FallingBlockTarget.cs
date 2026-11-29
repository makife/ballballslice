using BallBallSlice.Core;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Modes.FallingBlocks
{
    public class FallingBlockTarget : MonoBehaviour, IDamageable
    {
        public static int ActiveCount;

        private int _hp;
        private int _maxHp;
        private float _speed;
        private float _dangerLineY;
        private GameObject _rewardPrefab;
        private PowerUpType _rewardPowerUpType;
        private Renderer _renderer;
        private Color _fullColor;
        private TextMesh _hpLabel;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _fullColor = _renderer.sharedMaterial.color;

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

        public void Initialize(int hp, float speed, float dangerLineY, GameObject rewardPrefab, PowerUpType rewardPowerUpType)
        {
            _hp = Mathf.Max(1, hp);
            _maxHp = _hp;
            _speed = speed;
            _dangerLineY = dangerLineY;
            _rewardPrefab = rewardPrefab;
            _rewardPowerUpType = rewardPowerUpType;
            UpdateVisual();
        }

        private void Update()
        {
            transform.position += Vector3.down * _speed * Time.deltaTime;

            if (transform.position.y <= _dangerLineY)
            {
                LevelManager.Instance?.TriggerGameOver();
                Destroy(gameObject);
            }
        }

        public void TakeDamage(int amount)
        {
            _hp -= amount;
            if (_hp <= 0)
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
            if (_renderer != null)
            {
                // Hasar aldikca rengi koyulastirarak "catlama" hissi veriyor; gercek catlak
                // dokusu asset taramasi fazinda eklenecek (bkz. DECISIONS.md).
                var t = 1f - Mathf.Clamp01((float)_hp / _maxHp);
                _renderer.material.color = Color.Lerp(_fullColor, _fullColor * 0.35f, t);
            }

            if (_hpLabel != null)
            {
                _hpLabel.text = _hp.ToString();
            }
        }

        private void Die()
        {
            if (_rewardPrefab != null)
            {
                var reward = Instantiate(_rewardPrefab, transform.position, Quaternion.identity);
                var powerUp = reward.GetComponent<PowerUpPickup>();
                if (powerUp != null)
                {
                    powerUp.Configure(_rewardPowerUpType);
                }
            }

            Destroy(gameObject);
        }
    }
}
