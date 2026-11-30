using System;
using System.Collections.Generic;
using UnityEngine;

namespace BallBallSlice.Equipment
{
    // Her slotta en fazla 1 item kusanilabilir. Basit PlayerPrefs saklama (bkz. PlayerInventory).
    public static class EquippedLoadout
    {
        private const string PrefKey = "ballballslice.equipped";

        private static Dictionary<EquipmentSlot, string> _equipped;

        public static event Action EquippedChanged;

        public static string GetEquipped(EquipmentSlot slot)
        {
            EnsureLoaded();
            return _equipped.TryGetValue(slot, out var id) ? id : null;
        }

        // Yalnizca sahip olunan ve slotuyla eslesen bir item kusanilabilir.
        public static bool TryEquip(string itemId)
        {
            var item = ItemsConfig.GetById(itemId);
            if (item == null || !PlayerInventory.IsOwned(itemId))
            {
                return false;
            }

            EnsureLoaded();
            _equipped[item.Slot] = itemId;
            Save();
            EquippedChanged?.Invoke();
            return true;
        }

        public static void Unequip(EquipmentSlot slot)
        {
            EnsureLoaded();
            if (_equipped.Remove(slot))
            {
                Save();
                EquippedChanged?.Invoke();
            }
        }

        private static void EnsureLoaded()
        {
            if (_equipped != null)
            {
                return;
            }

            _equipped = new Dictionary<EquipmentSlot, string>();

            var raw = PlayerPrefs.GetString(PrefKey, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                foreach (var pair in raw.Split(';'))
                {
                    var parts = pair.Split('=');
                    if (parts.Length == 2 && Enum.TryParse(parts[0], out EquipmentSlot slot))
                    {
                        _equipped[slot] = parts[1];
                    }
                }
            }

            if (!_equipped.ContainsKey(EquipmentSlot.Weapon))
            {
                _equipped[EquipmentSlot.Weapon] = PlayerInventory.StarterWeaponId;
                Save();
            }
        }

        private static void Save()
        {
            var entries = new List<string>();
            foreach (var kvp in _equipped)
            {
                entries.Add(kvp.Key + "=" + kvp.Value);
            }

            PlayerPrefs.SetString(PrefKey, string.Join(";", entries));
        }
    }
}
