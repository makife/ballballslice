using BallBallSlice.Modes.BouncingBalls;
using NUnit.Framework;

namespace BallBallSlice.Tests.EditMode
{
    public class BallSplitMathTests
    {
        [Test]
        public void ComputeChildHp_IsAboutHalfOfParentStart()
        {
            var childHp = BallSplitMath.ComputeChildHp(100, 0.5f);

            Assert.AreEqual(50, childHp);
        }

        [Test]
        public void ShouldSplit_FalseWhenGenerationAtMax()
        {
            var result = BallSplitMath.ShouldSplit(generation: 3, maxGenerations: 3, childHp: 10, minHpToSplit: 1);

            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldSplit_FalseWhenBelowMinHp()
        {
            var result = BallSplitMath.ShouldSplit(generation: 0, maxGenerations: 3, childHp: 1, minHpToSplit: 3);

            Assert.IsFalse(result);
        }

        [Test]
        public void ShouldSplit_TrueWhenWithinLimits()
        {
            var result = BallSplitMath.ShouldSplit(generation: 1, maxGenerations: 3, childHp: 10, minHpToSplit: 3);

            Assert.IsTrue(result);
        }

        [Test]
        public void MaxGenerationsForStartHp_UsesSmallCapBelowThreshold()
        {
            var max = BallSplitMath.MaxGenerationsForStartHp(startHp: 50, smallThreshold: 64, maxGenerationsSmall: 3, maxGenerationsLarge: 4);

            Assert.AreEqual(3, max);
        }

        [Test]
        public void MaxGenerationsForStartHp_UsesLargeCapAtOrAboveThreshold()
        {
            var max = BallSplitMath.MaxGenerationsForStartHp(startHp: 64, smallThreshold: 64, maxGenerationsSmall: 3, maxGenerationsLarge: 4);

            Assert.AreEqual(4, max);
        }
    }
}
