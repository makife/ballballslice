using BallBallSlice.Data;

namespace BallBallSlice.Core
{
    // Mod rotasyonu (PROMPT S4): L1-3 sadece Toplar, sonrasi agirlikli rastgele
    // (Toplar/Bloklar/Yilan), ayni mod ust uste en fazla "maxRepeat" kez gelebilir.
    // Saf fonksiyon: ayni level numarasi her zaman ayni modu dondurur (level 1'den
    // o seviyeye kadar deterministik olarak yeniden hesaplanir).
    public static class ModeSelector
    {
        public static GameplayMode GetModeForLevel(int level)
        {
            var rotation = BalanceConfig.Data.modeRotation;
            var current = GameplayMode.BouncingBalls;
            var previous = GameplayMode.BouncingBalls;
            var repeatStreak = 0;

            for (var l = 1; l <= level; l++)
            {
                if (l <= rotation.forcedBallsUntilLevel)
                {
                    current = GameplayMode.BouncingBalls;
                }
                else
                {
                    var rng = new System.Random(l * 7919 + 13);
                    current = PickWeighted(rng, rotation, previous, repeatStreak);
                }

                repeatStreak = current == previous ? repeatStreak + 1 : 1;
                previous = current;
            }

            return current;
        }

        private static GameplayMode PickWeighted(System.Random rng, ModeRotationConfig rotation, GameplayMode previous, int repeatStreak)
        {
            for (var attempt = 0; attempt < 10; attempt++)
            {
                var roll = rng.NextDouble();
                GameplayMode candidate;

                if (roll < rotation.ballsWeight)
                {
                    candidate = GameplayMode.BouncingBalls;
                }
                else if (roll < rotation.ballsWeight + rotation.blocksWeight)
                {
                    candidate = GameplayMode.FallingBlocks;
                }
                else
                {
                    candidate = GameplayMode.Snake;
                }

                if (candidate != previous || repeatStreak < rotation.maxRepeat)
                {
                    return candidate;
                }
            }

            return previous == GameplayMode.BouncingBalls ? GameplayMode.FallingBlocks : GameplayMode.BouncingBalls;
        }
    }
}
