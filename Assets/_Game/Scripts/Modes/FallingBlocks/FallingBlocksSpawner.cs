using BallBallSlice.Data;
using BallBallSlice.Gameplay;
using UnityEngine;

namespace BallBallSlice.Modes.FallingBlocks
{
    public class FallingBlocksSpawner : MonoBehaviour
    {
        [SerializeField] private FallingBlockTarget blockPrefab;
        [SerializeField] private GameObject coinPickupPrefab;
        [SerializeField] private GameObject powerUpPickupPrefab;
        [SerializeField] private float halfRangeX = 3.2f;
        [SerializeField] private float spawnY = 7f;

        private int _targetCount;
        private int _spawnedCount;
        private int _hpPerBlock;
        private float _speed;
        private float _rowTimer;
        private System.Random _rng;
        private bool _active;

        public bool IsLevelComplete => _active && _spawnedCount >= _targetCount && FallingBlockTarget.ActiveCount <= 0;

        public void SpawnLevel(int level)
        {
            _targetCount = BalanceConfig.FallingBlockCountForLevel(level);
            _hpPerBlock = Mathf.Max(3, BalanceConfig.TotalHpForLevel(level) / Mathf.Max(1, _targetCount));
            _speed = BalanceConfig.SpeedMultiplierForLevel(level);
            _spawnedCount = 0;
            _rowTimer = 0f;
            _rng = new System.Random(level);
            FallingBlockTarget.ActiveCount = 0;
            _active = true;
        }

        private void Update()
        {
            if (!_active || _spawnedCount >= _targetCount)
            {
                return;
            }

            _rowTimer -= Time.deltaTime;
            if (_rowTimer <= 0f)
            {
                SpawnRow();
                _rowTimer = BalanceConfig.Data.fallingBlocks.rowInterval;
            }
        }

        private void SpawnRow()
        {
            const int columns = 3;
            for (var c = 0; c < columns && _spawnedCount < _targetCount; c++)
            {
                var x = Mathf.Lerp(-halfRangeX * 0.75f, halfRangeX * 0.75f, c / (float)(columns - 1));
                SpawnBlock(new Vector3(x, spawnY, 0f));
                _spawnedCount++;
            }
        }

        private void SpawnBlock(Vector3 position)
        {
            if (blockPrefab == null)
            {
                return;
            }

            var config = BalanceConfig.Data.fallingBlocks;
            var isIceBox = _rng.NextDouble() < config.iceBoxChance;

            GameObject rewardPrefab = null;
            var rewardType = PowerUpType.FastShot;

            if (isIceBox)
            {
                if (_rng.NextDouble() < 0.4)
                {
                    rewardPrefab = coinPickupPrefab;
                }
                else
                {
                    rewardPrefab = powerUpPickupPrefab;
                    var roll = _rng.NextDouble();
                    rewardType = roll < 0.3 ? PowerUpType.Bomb
                        : roll < 0.6 ? PowerUpType.FastShot
                        : roll < 0.8 ? PowerUpType.DoubleShot
                        : PowerUpType.Magnet;
                }
            }

            var block = Instantiate(blockPrefab, position, Quaternion.identity);
            var hp = isIceBox ? Mathf.Max(2, _hpPerBlock / 3) : _hpPerBlock;
            block.Initialize(hp, _speed, config.dangerLineY, rewardPrefab, rewardType);
        }
    }
}
