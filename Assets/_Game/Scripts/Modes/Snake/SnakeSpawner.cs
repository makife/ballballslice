using System.Collections.Generic;
using BallBallSlice.Core;
using BallBallSlice.Data;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Modes.Snake
{
    public class SnakeSpawner : MonoBehaviour
    {
        [SerializeField] private SnakeSegment segmentPrefab;
        [SerializeField] private GameObject coinPickupPrefab;
        [SerializeField] private GameObject powerUpPickupPrefab;
        [SerializeField] private float spawnY = 8f;
        [SerializeField] private float segmentSpacing = 0.65f;

        private readonly List<SnakeSegment> _segments = new List<SnakeSegment>();
        private float _headY;
        private float _speed;
        private float _zigzagAmplitude;
        private float _dangerLineY;
        private bool _active;

        public bool IsLevelComplete { get; private set; }

        public void SpawnLevel(int level)
        {
            foreach (var segment in _segments)
            {
                if (segment != null)
                {
                    Destroy(segment.gameObject);
                }
            }

            _segments.Clear();
            IsLevelComplete = false;

            var config = BalanceConfig.Data.snake;
            var count = BalanceConfig.SnakeSegmentCountForLevel(level);
            var totalHp = BalanceConfig.TotalHpForLevel(level);
            var hpPerSegment = Mathf.Max(1, totalHp / Mathf.Max(1, count));

            _speed = BalanceConfig.SpeedMultiplierForLevel(level);
            _zigzagAmplitude = config.zigzagAmplitude;
            _dangerLineY = config.dangerLineY;
            _headY = spawnY;

            var rng = new System.Random(level);

            for (var i = 0; i < count; i++)
            {
                if (segmentPrefab == null)
                {
                    break;
                }

                var segment = Instantiate(segmentPrefab);

                GameObject rewardPrefab = null;
                var rewardType = PowerUpType.FastShot;
                if (rng.NextDouble() < config.specialSegmentChance)
                {
                    if (rng.NextDouble() < 0.5)
                    {
                        rewardPrefab = coinPickupPrefab;
                    }
                    else
                    {
                        rewardPrefab = powerUpPickupPrefab;
                        var roll = rng.NextDouble();
                        rewardType = roll < 0.3 ? PowerUpType.Bomb
                            : roll < 0.6 ? PowerUpType.FastShot
                            : roll < 0.8 ? PowerUpType.DoubleShot
                            : PowerUpType.Magnet;
                    }
                }

                segment.Initialize(hpPerSegment, rewardPrefab, rewardType);
                _segments.Add(segment);
            }

            _active = true;
        }

        private void Update()
        {
            if (!_active)
            {
                return;
            }

            _segments.RemoveAll(s => s == null);

            _headY -= _speed * Time.deltaTime;

            for (var i = 0; i < _segments.Count; i++)
            {
                var y = _headY - i * segmentSpacing;
                var x = Mathf.Sin(y * 1.3f) * _zigzagAmplitude;
                _segments[i].transform.position = new Vector3(x, y, 0f);

                if (y <= _dangerLineY)
                {
                    _active = false;
                    LevelManager.Instance?.TriggerGameOver();
                    return;
                }
            }

            if (_segments.Count == 0)
            {
                _active = false;
                IsLevelComplete = true;
            }
        }
    }
}
