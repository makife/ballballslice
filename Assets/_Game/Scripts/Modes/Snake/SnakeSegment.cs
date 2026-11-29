using BallBallSlice.Core;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Modes.Snake
{
    public class SnakeSegment : MonoBehaviour, IDamageable
    {
        private int _hp;
        private int _maxHp;
        private Renderer _renderer;
        private Color _fullColor;
        private TextMesh _hpLabel;
        private GameObject _rewardPrefab;
        private PowerUpType _rewardPowerUpType;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _fullColor = _renderer.sharedMaterial.color;

            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(transform);
            labelGo.transform.localPosition = Vector3.up * 0.5f;
            _hpLabel = labelGo.AddComponent<TextMesh>();
            _hpLabel.alignment = TextAlignment.Center;
            _hpLabel.anchor = TextAnchor.MiddleCenter;
            _hpLabel.characterSize = 0.1f;
            _hpLabel.fontSize = 48;
            _hpLabel.color = Color.white;
        }

        public void Initialize(int hp, GameObject rewardPrefab, PowerUpType rewardPowerUpType)
        {
            _hp = Mathf.Max(1, hp);
            _maxHp = _hp;
            _rewardPrefab = rewardPrefab;
            _rewardPowerUpType = rewardPowerUpType;
            UpdateVisual();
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
