using System;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    // Kusanilmis her item'in stat bonuslarini toplayan tek yer (bkz. PROMPT S5). AutoFire,
    // PlayerController, PlayerHealth ve CoinWallet/CoinPickup buradan okur; hicbir sistem
    // EquippedLoadout/PlayerInventory'e dogrudan erismez.
    public static class PlayerStats
    {
        public static int DamageBonus => Mathf.RoundToInt(SumStat(StatType.Damage));

        public static float FireRateMultiplier => 1f + SumStat(StatType.FireRate);

        public static int ExtraBulletCount => Mathf.FloorToInt(SumStat(StatType.BulletCount));

        public static float CritChance => Mathf.Clamp01(SumStat(StatType.CritChance));

        public static float MoveSpeedMultiplier => 1f + SumStat(StatType.MoveSpeed);

        public static float CoinBonusMultiplier => 1f + SumStat(StatType.CoinBonus);

        public static float MagnetRangeBonus => SumStat(StatType.MagnetRange);

        public static int BonusLives => Mathf.RoundToInt(SumStat(StatType.Health));

        // Para Drone'u pasif yetenegi: miknatis menzilini sabit bir miktar daha artirir (bkz. DroneController).
        public static bool IsDroneEquipped(DroneType droneType)
        {
            var itemId = EquippedLoadout.GetEquipped(EquipmentSlot.Drone);
            if (itemId == null || PlayerInventory.GetLevel(itemId) <= 0)
            {
                return false;
            }

            var item = ItemsConfig.GetById(itemId);
            return item != null && item.DroneType == droneType;
        }

        private static float SumStat(StatType stat)
        {
            var total = 0f;

            foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
            {
                var itemId = EquippedLoadout.GetEquipped(slot);
                if (itemId == null)
                {
                    continue;
                }

                var level = PlayerInventory.GetLevel(itemId);
                if (level <= 0)
                {
                    continue;
                }

                var item = ItemsConfig.GetById(itemId);
                if (item == null)
                {
                    continue;
                }

                total += item.GetStatBonusAtLevel(stat, level);
            }

            return total;
        }
    }
}
