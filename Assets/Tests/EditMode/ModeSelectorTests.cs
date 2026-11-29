using BallBallSlice.Core;
using NUnit.Framework;

namespace BallBallSlice.Tests.EditMode
{
    public class ModeSelectorTests
    {
        [Test]
        public void GetModeForLevel_ForcesBouncingBallsForEarlyLevels()
        {
            Assert.AreEqual(GameplayMode.BouncingBalls, ModeSelector.GetModeForLevel(1));
            Assert.AreEqual(GameplayMode.BouncingBalls, ModeSelector.GetModeForLevel(2));
            Assert.AreEqual(GameplayMode.BouncingBalls, ModeSelector.GetModeForLevel(3));
        }

        [Test]
        public void GetModeForLevel_IsDeterministicForSameLevel()
        {
            var a = ModeSelector.GetModeForLevel(37);
            var b = ModeSelector.GetModeForLevel(37);

            Assert.AreEqual(a, b);
        }

        [Test]
        public void GetModeForLevel_NeverRepeatsMoreThanConfiguredMax()
        {
            var maxRepeat = BallBallSlice.Data.BalanceConfig.Data.modeRotation.maxRepeat;
            var streak = 1;
            var previous = ModeSelector.GetModeForLevel(4);

            for (var level = 5; level <= 200; level++)
            {
                var current = ModeSelector.GetModeForLevel(level);
                streak = current == previous ? streak + 1 : 1;

                Assert.LessOrEqual(streak, maxRepeat, $"Level {level} asti maxRepeat sinirini.");

                previous = current;
            }
        }
    }
}
