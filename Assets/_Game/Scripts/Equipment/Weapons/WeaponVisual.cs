using System;
using System.Collections.Generic;
using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Equipment.Weapons
{
    [Serializable]
    public struct WeaponVisualEntry
    {
        public WeaponType type;
        public GameObject model;
    }

    // Kusanilmis silaha gore dogru 3D prop'u (Kenney Blaster Kit, CC0, bkz. ASSETS.md) gosterir.
    // Karakterin eli/kemigi olmadigi icin (statik model, bkz. DECISIONS.md) sabit bir "WeaponHold"
    // noktasina parentleniyor; gercek el-tutma animasyonu ileride karakter rigine bagli olarak
    // eklenebilir.
    public class WeaponVisual : MonoBehaviour
    {
        [SerializeField] private WeaponVisualEntry[] entries;
        [SerializeField] private Material sharedMaterial;

        private readonly Dictionary<WeaponType, GameObject> _instances = new Dictionary<WeaponType, GameObject>();
        private WeaponType _activeType = WeaponType.None;
        private bool _initialized;

        private void Awake()
        {
            foreach (var entry in entries)
            {
                if (entry.model == null)
                {
                    continue;
                }

                var instance = Instantiate(entry.model, transform);
                instance.name = "Weapon_" + entry.type;
                ApplyMaterial(instance);
                instance.SetActive(false);
                _instances[entry.type] = instance;
            }
        }

        private void ApplyMaterial(GameObject instance)
        {
            if (sharedMaterial == null)
            {
                return;
            }

            foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>())
            {
                var slots = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                for (var i = 0; i < slots.Length; i++)
                {
                    slots[i] = sharedMaterial;
                }

                renderer.sharedMaterials = slots;
            }
        }

        private void Update()
        {
            var equippedId = EquippedLoadout.GetEquipped(EquipmentSlot.Weapon);
            var item = equippedId != null ? ItemsConfig.GetById(equippedId) : null;
            var type = item != null ? item.WeaponType : WeaponType.Classic;

            if (_initialized && type == _activeType)
            {
                return;
            }

            if (_instances.TryGetValue(_activeType, out var oldGo))
            {
                oldGo.SetActive(false);
            }

            if (_instances.TryGetValue(type, out var newGo))
            {
                newGo.SetActive(true);
            }

            _activeType = type;
            _initialized = true;
        }
    }
}
