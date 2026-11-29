using BallBallSlice.Data;
using NUnit.Framework;

namespace BallBallSlice.Tests.EditMode
{
    public class BalanceFormulaTests
    {
        [Test]
        public void TotalHpForLevel_GrowsWithLevel()
        {
            var hp1 = BalanceConfig.TotalHpForLevel(1);
            var hp10 = BalanceConfig.TotalHpForLevel(10);

            Assert.Greater(hp10, hp1);
        }

        [Test]
        public void BouncingBallCountForLevel_NeverExceedsMax()
        {
            var count = BalanceConfig.BouncingBallCountForLevel(1000);

            Assert.LessOrEqual(count, BalanceConfig.Data.bouncingBalls.countMax);
        }

        [Test]
        public void SpeedMultiplierForLevel_NeverExceedsCap()
        {
            var speedConfig = BalanceConfig.Data.speed;
            var speed = BalanceConfig.SpeedMultiplierForLevel(1000);

            Assert.LessOrEqual(speed, speedConfig.@base * speedConfig.max + 0.001f);
        }
    }
}
