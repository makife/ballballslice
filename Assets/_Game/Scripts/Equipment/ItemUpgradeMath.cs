using UnityEngine;

namespace BallBallSlice.Equipment
{
    // Parca/coin yukseltme maliyeti formulleri. Saf fonksiyonlar (PlayerPrefs/durum yok) -> EditMode'da
    // test edilebilir (bkz. PROMPT S4'teki cost(n) = 20 * 1.15^n formulunun item'lara genellenmesi,
    // DECISIONS.md'de varsayim olarak kayitli).
    public static class ItemUpgradeMath
    {
        public static float RarityMultiplier(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare:
                    return 1.5f;
                case ItemRarity.Epic:
                    return 2.25f;
                case ItemRarity.Legendary:
                    return 3.375f;
                default:
                    return 1f;
            }
        }

        // targetLevel'a ulasmak icin (targetLevel-1 -> targetLevel) gereken parca sayisi.
        public static int FragmentsNeededForLevel(int baseFragmentsPerLevel, int targetLevel)
        {
            var level = Mathf.Max(1, targetLevel);
            return baseFragmentsPerLevel + (level - 1) * 2;
        }

        // targetLevel'a ulasmak icin (targetLevel-1 -> targetLevel) gereken coin miktari.
        public static int CoinCostForLevel(int baseCoinCost, int targetLevel, ItemRarity rarity)
        {
            var level = Mathf.Max(1, targetLevel);
            var raw = baseCoinCost * Mathf.Pow(1.15f, level - 1) * RarityMultiplier(rarity);
            return Mathf.Max(1, Mathf.RoundToInt(raw));
        }
    }
}
