using BallBallSlice.Core;
using BallBallSlice.Data;
using UnityEngine;

namespace BallBallSlice.Modes.BouncingBalls
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallTarget : MonoBehaviour
    {
        // LevelManager seviyenin bitip bitmedigini bu sayaci izleyerek anliyor.
        public static int ActiveCount;

        [SerializeField] private float baseVisualScale = 1f;
        [SerializeField] private float referenceHp = 60f;

        private int _startHp;
        private int _currentHp;
        private int _generation;
        private BallTarget _childPrefab;
        private Rigidbody _rigidbody;
        private TextMesh _hpLabel;

        private void Awake()
        {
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

            if (_childPrefab != null && BallSplitMath.ShouldSplit(_generation, config.maxSplitGenerations, childHp, config.minHpToSplit))
            {
                SpawnChild(childHp, -1f);
                SpawnChild(childHp, 1f);
            }

            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.Add(1);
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
