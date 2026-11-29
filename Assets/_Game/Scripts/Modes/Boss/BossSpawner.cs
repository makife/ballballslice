using BallBallSlice.Data;
using BallBallSlice.Modes.BouncingBalls;
using UnityEngine;

namespace BallBallSlice.Modes.Boss
{
    public class BossSpawner : MonoBehaviour
    {
        [SerializeField] private BossTarget bossPrefab;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private BallTarget minionBallPrefab;
        [SerializeField] private float halfRangeX = 3.2f;

        private BossTarget _activeBoss;
        private bool _spawned;

        public bool IsLevelComplete => _spawned && _activeBoss == null;

        public void SpawnLevel(int level)
        {
            _spawned = false;

            if (bossPrefab == null)
            {
                return;
            }

            var isMini = level % 10 != 0;
            var baseHp = BalanceConfig.TotalHpForLevel(level);
            var hpConfig = BalanceConfig.Data.totalHp;
            var multiplier = isMini ? hpConfig.miniBossMultiplier : hpConfig.bossMultiplier;
            var hp = Mathf.Max(10, Mathf.RoundToInt(baseHp * multiplier));

            // Seviye ilerledikce boss tasarimlari donusumlu gelir (PROMPT S2.4).
            var cycle = isMini ? level / 5 : level / 10;
            var design = (BossDesign)(cycle % 4);
            var spawnY = isMini ? 2.2f : 3f;

            _activeBoss = Instantiate(bossPrefab, new Vector3(0f, spawnY, 0f), Quaternion.identity);
            _activeBoss.Initialize(hp, design, isMini, halfRangeX, projectilePrefab, minionBallPrefab);

            _spawned = true;
        }
    }
}
