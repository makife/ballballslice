using BallBallSlice.Data;
using UnityEngine;

namespace BallBallSlice.Modes.BouncingBalls
{
    public class BouncingBallsSpawner : MonoBehaviour
    {
        [SerializeField] private BallTarget ballPrefab;
        [SerializeField] private float halfRangeX = 3.2f;

        public void SpawnLevel(int level)
        {
            if (ballPrefab == null)
            {
                return;
            }

            var config = BalanceConfig.Data.bouncingBalls;
            var count = BalanceConfig.BouncingBallCountForLevel(level);
            var totalHp = BalanceConfig.TotalHpForLevel(level);
            var hpPerBall = Mathf.Max(1, totalHp / Mathf.Max(1, count));
            var levelSpeedMultiplier = Mathf.Min(1f + config.speedPerLevel * level, config.speedLevelCap);

            // Seed seviye numarasindan geliyor: ayni seviye her oynanista deterministik spawn eder.
            var rng = new System.Random(level);

            for (var i = 0; i < count; i++)
            {
                SpawnBall(hpPerBall, rng, config, levelSpeedMultiplier);
            }
        }

        private void SpawnBall(int hp, System.Random rng, BouncingBallsConfig config, float levelSpeedMultiplier)
        {
            var fromLeft = rng.Next(2) == 0;
            var spawnX = fromLeft ? -halfRangeX : halfRangeX;
            var spawnY = 1f + (float)rng.NextDouble() * 2f;
            var spawnPos = new Vector3(spawnX, spawnY, 0f);

            var ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
            ball.Initialize(hp, hp, 0, ballPrefab);

            var horizontalSpeed = (fromLeft ? 1f : -1f)
                * Mathf.Lerp(config.horizontalSpeedMin, config.horizontalSpeedMax, (float)rng.NextDouble())
                * levelSpeedMultiplier;

            // Her topun kendine ait, sekmeler boyunca tam korunan bir ziplama yuksekligi var
            // (bkz. BallTarget.OnCollisionEnter'daki enerji-koruyan aynalama).
            var bounceHeight = Mathf.Lerp(config.bounceHeightMin, config.bounceHeightMax, (float)rng.NextDouble());
            var verticalSpeed = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * bounceHeight);

            ball.LaunchVelocity(new Vector3(horizontalSpeed, verticalSpeed, 0f));
        }
    }
}
