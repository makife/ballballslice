using System.Collections.Generic;

namespace BallBallSlice.Equipment
{
    public class StatBonus
    {
        public StatType Stat;
        public float PerLevel;
    }

    // Runtime temsili; JSON'dan ItemsConfig tarafindan parse edilip uretilir (bkz. ItemsConfig.cs).
    public class ItemDefinition
    {
        public string Id;
        public EquipmentSlot Slot;
        public ItemRarity Rarity;
        public WeaponType WeaponType = WeaponType.None;
        public DroneType DroneType = DroneType.None;
        public string NameTr;
        public string NameEn;
        public int MaxLevel = 10;
        public int BaseFragmentsPerLevel = 5;
        public int BaseCoinCost = 20;
        public List<StatBonus> StatBonuses = new List<StatBonus>();

        public float GetStatBonusAtLevel(StatType stat, int level)
        {
            var total = 0f;
            foreach (var bonus in StatBonuses)
            {
                if (bonus.Stat == stat)
                {
                    total += bonus.PerLevel * level;
                }
            }

            return total;
        }
    }
}
