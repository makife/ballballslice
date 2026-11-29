using BallBallSlice.Data;
using UnityEngine;

namespace BallBallSlice.Modes.BouncingBalls
{
    public class BouncingBallsSpawner : MonoBehaviour
    {
        [SerializeField] private BallTarget ballPrefab;
        [SerializeField] private float halfRangeX = 3.2f;
        [SerializeField] private float spawnHeight = 6f;

        public void SpawnLevel(int level)
        {
            if (ballPrefab == null)
            {
                return;
            }

            var count = BalanceConfig.BouncingBallCountForLevel(level);
            var totalHp = BalanceConfig.TotalHpForLevel(level);
            var speedMultiplier = BalanceConfig.SpeedMultiplierForLevel(level);
            var hpPerBall = Mathf.Max(1, totalHp / Mathf.Max(1, count));

            // Seed seviye numarasindan geliyor: ayni seviye her oynanista deterministik spawn eder.
            var rng = new System.Random(level);

            for (var i = 0; i < count; i++)
            {
                SpawnBall(hpPerBall, rng, speedMultiplier);
            }
        }

        private void SpawnBall(int hp, System.Random rng, float speedMultiplier)
        {
            var fromLeft = rng.Next(2) == 0;
            var spawnX = fromLeft ? -halfRangeX : halfRangeX;
            var spawnY = spawnHeight * 0.3f + (float)rng.NextDouble() * spawnHeight * 0.4f;
            var spawnPos = new Vector3(spawnX, spawnY, 0f);

            var ball = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
            ball.Initialize(hp, hp, 0, ballPrefab);

            var horizontalSpeed = (fromLeft ? 1f : -1f) * (1.5f + (float)rng.NextDouble()) * speedMultiplier;
            var verticalSpeed = (1f + (float)rng.NextDouble()) * speedMultiplier;
            ball.LaunchVelocity(new Vector3(horizontalSpeed, verticalSpeed, 0f));
        }
    }
}
