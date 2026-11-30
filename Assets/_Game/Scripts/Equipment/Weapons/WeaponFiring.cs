using System.Collections.Generic;
using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Equipment.Weapons
{
    public struct ShotPlan
    {
        public Vector3 Direction;
        public float SpawnOffsetX;
        public bool Piercing;
        public float ExplosionRadius;
        public float ReverseAfterDistance;
    }

    // Her silah turunun atis sekli (PROMPT S5): Klasik=duz, Pompali=yelpaze, Bumerang=geri donen,
    // Testere=delici, Roket=alan hasari. Lazer surekli bir isin oldugu icin burada degil
    // LaserBeam.cs'te ele alinir (AutoFire bu tur icin mermi dogurmaz).
    public static class WeaponFiring
    {
        private const float ShotgunSpreadDegrees = 40f;
        private const float BoomerangReverseDistance = 4f;
        private const float RocketExplosionRadius = 1.5f;
        private const float ParallelOffsetSpacing = 0.28f;

        public static List<ShotPlan> BuildShots(WeaponType weaponType, int extraBulletCount)
        {
            var extra = Mathf.Max(0, extraBulletCount);

            switch (weaponType)
            {
                case WeaponType.Shotgun:
                    return BuildShotgunFan(3 + extra);
                case WeaponType.Boomerang:
                    return BuildParallel(1 + extra, piercing: false, explosionRadius: 0f, reverseAfterDistance: BoomerangReverseDistance);
                case WeaponType.Saw:
                    return BuildParallel(1 + extra, piercing: true, explosionRadius: 0f, reverseAfterDistance: 0f);
                case WeaponType.Rocket:
                    return BuildParallel(1 + extra, piercing: false, explosionRadius: RocketExplosionRadius, reverseAfterDistance: 0f);
                default:
                    return BuildParallel(1 + extra, piercing: false, explosionRadius: 0f, reverseAfterDistance: 0f);
            }
        }

        private static List<ShotPlan> BuildShotgunFan(int pelletCount)
        {
            var plans = new List<ShotPlan>();
            for (var i = 0; i < pelletCount; i++)
            {
                var t = pelletCount == 1 ? 0.5f : (float)i / (pelletCount - 1);
                var angle = Mathf.Lerp(-ShotgunSpreadDegrees * 0.5f, ShotgunSpreadDegrees * 0.5f, t);
                var direction = Quaternion.Euler(0f, 0f, -angle) * Vector3.up;
                plans.Add(new ShotPlan { Direction = direction });
            }

            return plans;
        }

        private static List<ShotPlan> BuildParallel(int count, bool piercing, float explosionRadius, float reverseAfterDistance)
        {
            var plans = new List<ShotPlan>();
            for (var i = 0; i < count; i++)
            {
                var offset = (i - (count - 1) * 0.5f) * ParallelOffsetSpacing;
                plans.Add(new ShotPlan
                {
                    Direction = Vector3.up,
                    SpawnOffsetX = offset,
                    Piercing = piercing,
                    ExplosionRadius = explosionRadius,
                    ReverseAfterDistance = reverseAfterDistance
                });
            }

            return plans;
        }
    }
}
