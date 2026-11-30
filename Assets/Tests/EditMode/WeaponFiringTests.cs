using BallBallSlice.Equipment;
using BallBallSlice.Equipment.Weapons;
using NUnit.Framework;

namespace BallBallSlice.Tests.EditMode
{
    public class WeaponFiringTests
    {
        [Test]
        public void BuildShots_Shotgun_PelletCountGrowsWithExtraBullets()
        {
            var baseShots = WeaponFiring.BuildShots(WeaponType.Shotgun, 0);
            var boostedShots = WeaponFiring.BuildShots(WeaponType.Shotgun, 2);

            Assert.Greater(boostedShots.Count, baseShots.Count);
        }

        [Test]
        public void BuildShots_Saw_IsPiercing()
        {
            var shots = WeaponFiring.BuildShots(WeaponType.Saw, 0);

            Assert.IsTrue(shots[0].Piercing);
        }

        [Test]
        public void BuildShots_Rocket_HasExplosionRadius()
        {
            var shots = WeaponFiring.BuildShots(WeaponType.Rocket, 0);

            Assert.Greater(shots[0].ExplosionRadius, 0f);
        }

        [Test]
        public void BuildShots_Boomerang_HasReverseDistance()
        {
            var shots = WeaponFiring.BuildShots(WeaponType.Boomerang, 0);

            Assert.Greater(shots[0].ReverseAfterDistance, 0f);
        }

        [Test]
        public void BuildShots_Classic_SingleStraightShot()
        {
            var shots = WeaponFiring.BuildShots(WeaponType.Classic, 0);

            Assert.AreEqual(1, shots.Count);
            Assert.IsFalse(shots[0].Piercing);
            Assert.AreEqual(0f, shots[0].ExplosionRadius);
        }
    }
}
