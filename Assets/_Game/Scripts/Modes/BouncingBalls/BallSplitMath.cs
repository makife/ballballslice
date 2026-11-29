using UnityEngine;

namespace BallBallSlice.Modes.BouncingBalls
{
    // Saf/test edilebilir bolunme matematigi (bkz. PROMPT S2.1 ve S4).
    public static class BallSplitMath
    {
        public static int ComputeChildHp(int parentStartHp, float splitFraction)
        {
            return Mathf.Max(1, Mathf.RoundToInt(parentStartHp * splitFraction));
        }

        public static bool ShouldSplit(int generation, int maxGenerations, int childHp, int minHpToSplit)
        {
            return generation < maxGenerations && childHp >= minHpToSplit;
        }

        // Kucuk sayilar (startHp < smallThreshold) en fazla "maxGenerationsSmall" kere bolunebilir,
        // buyuk sayilar en fazla "maxGenerationsLarge" kere (oynanis geri bildirimi: PROMPT serbest
        // birakmisti, kullanici buyuklugun belirlemesini istedi). minHpToSplit esigi, bu tavanin
        // altinda kalanlarin da rastgele daha az bolunup kaybolmasini (dogal varyasyon) sagliyor.
        public static int MaxGenerationsForStartHp(int startHp, int smallThreshold, int maxGenerationsSmall, int maxGenerationsLarge)
        {
            return startHp < smallThreshold ? maxGenerationsSmall : maxGenerationsLarge;
        }
    }
}
