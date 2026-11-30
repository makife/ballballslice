using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    // JsonUtility enum alanlarini guvenilir sekilde parse etmiyor (surume gore degisken davranis),
    // bu yuzden JSON'da enum'lar string olarak tutulup burada Enum.Parse ile elle cevriliyor.
    [Serializable]
    internal class StatBonusDto
    {
        public string stat;
        public float perLevel;
    }

    [Serializable]
    internal class ItemDto
    {
        public string id;
        public string slot;
        public string rarity = "Common";
        public string weaponType = "None";
        public string droneType = "None";
        public string nameTr;
        public string nameEn;
        public int maxLevel = 10;
        public int baseFragmentsPerLevel = 5;
        public int baseCoinCost = 20;
        public List<StatBonusDto> statBonuses = new List<StatBonusDto>();
    }

    [Serializable]
    internal class ItemsData
    {
        public List<ItemDto> items = new List<ItemDto>();
    }

    // Tum kusanma item'lari Assets/Resources/Config/items.json'dan okunur (bkz. PROMPT S5, S9.1).
    public static class ItemsConfig
    {
        private static Dictionary<string, ItemDefinition> _byId;

        public static IReadOnlyList<ItemDefinition> All
        {
            get
            {
                EnsureLoaded();
                return _byId.Values.ToList();
            }
        }

        public static ItemDefinition GetById(string id)
        {
            EnsureLoaded();
            return id != null && _byId.TryGetValue(id, out var item) ? item : null;
        }

        public static IEnumerable<ItemDefinition> GetBySlot(EquipmentSlot slot)
        {
            EnsureLoaded();
            return _byId.Values.Where(i => i.Slot == slot);
        }

        private static void EnsureLoaded()
        {
            if (_byId != null)
            {
                return;
            }

            _byId = new Dictionary<string, ItemDefinition>();

            var json = Resources.Load<TextAsset>("Config/items");
            if (json == null)
            {
                return;
            }

            var data = JsonUtility.FromJson<ItemsData>(json.text);
            if (data?.items == null)
            {
                return;
            }

            foreach (var dto in data.items)
            {
                var item = new ItemDefinition
                {
                    Id = dto.id,
                    Slot = ParseEnum(dto.slot, EquipmentSlot.Weapon),
                    Rarity = ParseEnum(dto.rarity, ItemRarity.Common),
                    WeaponType = ParseEnum(dto.weaponType, WeaponType.None),
                    DroneType = ParseEnum(dto.droneType, DroneType.None),
                    NameTr = dto.nameTr,
                    NameEn = dto.nameEn,
                    MaxLevel = dto.maxLevel,
                    BaseFragmentsPerLevel = dto.baseFragmentsPerLevel,
                    BaseCoinCost = dto.baseCoinCost
                };

                if (dto.statBonuses != null)
                {
                    foreach (var bonusDto in dto.statBonuses)
                    {
                        item.StatBonuses.Add(new StatBonus
                        {
                            Stat = ParseEnum(bonusDto.stat, StatType.Damage),
                            PerLevel = bonusDto.perLevel
                        });
                    }
                }

                _byId[item.Id] = item;
            }
        }

        private static T ParseEnum<T>(string value, T fallback) where T : struct
        {
            if (string.IsNullOrEmpty(value))
            {
                return fallback;
            }

            return Enum.TryParse(value, true, out T result) ? result : fallback;
        }
    }
}
