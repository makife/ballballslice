using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    [Serializable]
    internal class OwnedItemSave
    {
        public string id;
        public int level;
        public int fragments;
    }

    [Serializable]
    internal class InventorySaveData
    {
        public List<OwnedItemSave> items = new List<OwnedItemSave>();
    }

    // Basit PlayerPrefs ile saklama; M6'da versiyonlu JSON save sistemine tasinacak (bkz. CoinWallet,
    // DECISIONS.md). Yeni oyuncu varsayilan olarak Klasik Tabanca'ya level 1'den sahip olur, boylece
    // AutoFire her zaman gecerli bir kusanilmis silaha sahip olur.
    public static class PlayerInventory
    {
        public const string StarterWeaponId = "wpn_classic";
        private const string PrefKey = "ballballslice.inventory";

        private static Dictionary<string, int> _levels;
        private static Dictionary<string, int> _fragments;

        public static event Action InventoryChanged;

        public static int GetLevel(string itemId)
        {
            EnsureLoaded();
            return _levels.TryGetValue(itemId, out var level) ? level : 0;
        }

        public static int GetFragments(string itemId)
        {
            EnsureLoaded();
            return _fragments.TryGetValue(itemId, out var frags) ? frags : 0;
        }

        public static bool IsOwned(string itemId)
        {
            return GetLevel(itemId) > 0;
        }

        // Seviye sonu odulu: gercek sandik/parca ekonomisi M6'da gelecek (bkz. PROMPT S6.2); su an
        // icin seviye tamamlaninca, seviye numarasina gore deterministik rastgele secilmis bir item'a
        // kucuk bir parca odulu veriliyor (bkz. DECISIONS.md, S4 "seed seviye numarasindan gelsin").
        public static void GrantFragmentsForLevelCompletion(int level)
        {
            var items = ItemsConfig.All;
            if (items.Count == 0)
            {
                return;
            }

            var rng = new System.Random(level);
            var item = items[rng.Next(items.Count)];
            AddFragments(item.Id, 2);
        }

        public static void AddFragments(string itemId, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            EnsureLoaded();
            _fragments[itemId] = GetFragments(itemId) + amount;
            Save();
            InventoryChanged?.Invoke();
        }

        public static bool CanLevelUp(string itemId)
        {
            var item = ItemsConfig.GetById(itemId);
            if (item == null)
            {
                return false;
            }

            var currentLevel = GetLevel(itemId);
            if (currentLevel >= item.MaxLevel)
            {
                return false;
            }

            var targetLevel = currentLevel + 1;
            var neededFragments = ItemUpgradeMath.FragmentsNeededForLevel(item.BaseFragmentsPerLevel, targetLevel);
            var neededCoin = ItemUpgradeMath.CoinCostForLevel(item.BaseCoinCost, targetLevel, item.Rarity);

            return GetFragments(itemId) >= neededFragments
                   && BallBallSlice.Core.CoinWallet.Instance != null
                   && BallBallSlice.Core.CoinWallet.Instance.Coins >= neededCoin;
        }

        // Basari durumunda parca + coin'i dusup level'i 1 artirir; aksi halde hicbir sey degismez.
        public static bool TryLevelUp(string itemId)
        {
            if (!CanLevelUp(itemId))
            {
                return false;
            }

            var item = ItemsConfig.GetById(itemId);
            var currentLevel = GetLevel(itemId);
            var targetLevel = currentLevel + 1;
            var neededFragments = ItemUpgradeMath.FragmentsNeededForLevel(item.BaseFragmentsPerLevel, targetLevel);
            var neededCoin = ItemUpgradeMath.CoinCostForLevel(item.BaseCoinCost, targetLevel, item.Rarity);

            if (!BallBallSlice.Core.CoinWallet.Instance.TrySpend(neededCoin))
            {
                return false;
            }

            _fragments[itemId] = GetFragments(itemId) - neededFragments;
            _levels[itemId] = targetLevel;
            Save();
            InventoryChanged?.Invoke();
            return true;
        }

        private static void EnsureLoaded()
        {
            if (_levels != null)
            {
                return;
            }

            _levels = new Dictionary<string, int>();
            _fragments = new Dictionary<string, int>();

            var json = PlayerPrefs.GetString(PrefKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                var data = JsonUtility.FromJson<InventorySaveData>(json);
                if (data?.items != null)
                {
                    foreach (var saved in data.items)
                    {
                        _levels[saved.id] = saved.level;
                        _fragments[saved.id] = saved.fragments;
                    }
                }
            }

            if (!_levels.ContainsKey(StarterWeaponId))
            {
                _levels[StarterWeaponId] = 1;
                _fragments[StarterWeaponId] = 0;
                Save();
            }
        }

        private static void Save()
        {
            var data = new InventorySaveData();
            foreach (var kvp in _levels)
            {
                data.items.Add(new OwnedItemSave
                {
                    id = kvp.Key,
                    level = kvp.Value,
                    fragments = GetFragments(kvp.Key)
                });
            }

            PlayerPrefs.SetString(PrefKey, JsonUtility.ToJson(data));
        }
    }
}
