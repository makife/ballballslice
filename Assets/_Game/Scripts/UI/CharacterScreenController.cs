using System;
using System.Collections.Generic;
using System.Linq;
using BallBallSlice.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    // Karakter / kusanma ekrani (PROMPT S5, S6.5): 7 slot sekmesi, item kartlari (kusan/yukselt),
    // stat paneli (onceki degere gore fark) ve donen bir 3D onizleme. Gercek asset'ler henuz
    // taranmadigindan onizlemedeki parcalar rarity rengine gore boyanmis primitive'ler (bkz. DECISIONS.md).
    public class CharacterScreenController : MonoBehaviour
    {
        private static readonly Color CommonColor = new Color(0.75f, 0.75f, 0.78f);
        private static readonly Color RareColor = new Color(0.25f, 0.55f, 0.95f);
        private static readonly Color EpicColor = new Color(0.65f, 0.25f, 0.85f);
        private static readonly Color LegendaryColor = new Color(0.95f, 0.75f, 0.15f);
        private static readonly Color PositiveColor = new Color(0.35f, 0.85f, 0.4f);
        private static readonly Color NegativeColor = new Color(0.9f, 0.3f, 0.3f);

        [SerializeField] private RectTransform tabsContainer;
        [SerializeField] private RectTransform listContent;
        [SerializeField] private Text slotTitleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Transform previewAnchor;

        private EquipmentSlot _currentSlot = EquipmentSlot.Weapon;
        private StatsSnapshot _previousSnapshot;
        private readonly Dictionary<EquipmentSlot, Renderer> _previewParts = new Dictionary<EquipmentSlot, Renderer>();

        private void Awake()
        {
            BuildPreviewVisual();
            BuildTabs();
        }

        private void Start()
        {
            _previousSnapshot = StatsSnapshot.Capture();
            SelectSlot(EquipmentSlot.Weapon);
        }

        private void Update()
        {
            if (previewAnchor != null)
            {
                previewAnchor.Rotate(Vector3.up, 30f * Time.deltaTime, Space.World);
            }
        }

        private void BuildTabs()
        {
            foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
            {
                var button = UiFactory.CreateButton(tabsContainer, SlotDisplayName(slot), new Color(0.2f, 0.22f, 0.3f), out _);
                var layoutElement = button.gameObject.AddComponent<LayoutElement>();
                layoutElement.preferredWidth = 150f;
                layoutElement.preferredHeight = 90f;

                var captured = slot;
                button.onClick.AddListener(() => SelectSlot(captured));
            }
        }

        private void SelectSlot(EquipmentSlot slot)
        {
            _currentSlot = slot;
            if (slotTitleText != null)
            {
                slotTitleText.text = SlotDisplayName(slot);
            }

            for (var i = listContent.childCount - 1; i >= 0; i--)
            {
                Destroy(listContent.GetChild(i).gameObject);
            }

            var items = ItemsConfig.GetBySlot(slot)
                .OrderByDescending(i => (int)i.Rarity)
                .ThenBy(i => i.NameTr);

            foreach (var item in items)
            {
                BuildItemCard(item);
            }

            RefreshStatsAndPreview();
        }

        private void BuildItemCard(ItemDefinition item)
        {
            var card = new GameObject("Card_" + item.Id);
            card.transform.SetParent(listContent, false);
            card.AddComponent<RectTransform>();
            var layoutElement = card.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 170f;
            layoutElement.minHeight = 170f;

            var bg = card.AddComponent<Image>();
            bg.color = RarityColor(item.Rarity) * new Color(0.6f, 0.6f, 0.6f, 1f);

            var level = PlayerInventory.GetLevel(item.Id);
            var owned = level > 0;

            var nameRect = UiFactory.CreateText(card.transform, BuildTitle(item, level, owned), 30, TextAnchor.UpperLeft, Color.white).rectTransform;
            UiFactory.PositionRect(nameRect, new Vector2(0f, 1f), new Vector2(0.6f, 1f), new Vector2(24f, -70f), new Vector2(0f, -10f));

            var progressText = UiFactory.CreateText(card.transform, BuildProgressLabel(item, level, owned), 22, TextAnchor.UpperLeft, new Color(0.85f, 0.85f, 0.85f));
            UiFactory.PositionRect(progressText.rectTransform, new Vector2(0f, 1f), new Vector2(0.6f, 1f), new Vector2(24f, -130f), new Vector2(0f, -72f));

            var equippedId = EquippedLoadout.GetEquipped(item.Slot);
            var isEquipped = owned && equippedId == item.Id;

            var equipButton = UiFactory.CreateButton(card.transform, isEquipped ? "Kusanildi" : "Kusan",
                isEquipped ? new Color(0.25f, 0.55f, 0.3f) : new Color(0.2f, 0.45f, 0.75f), out _);
            UiFactory.PositionRect((RectTransform)equipButton.transform, new Vector2(0.62f, 0.52f), new Vector2(0.98f, 0.92f), Vector2.zero, Vector2.zero);
            equipButton.interactable = owned && !isEquipped;
            equipButton.onClick.AddListener(() =>
            {
                EquippedLoadout.TryEquip(item.Id);
                SelectSlot(_currentSlot);
            });

            var canLevelUp = owned && PlayerInventory.CanLevelUp(item.Id);
            var upgradeButton = UiFactory.CreateButton(card.transform, owned ? "Yukselt" : "Kilitli",
                new Color(0.75f, 0.55f, 0.15f), out _);
            UiFactory.PositionRect((RectTransform)upgradeButton.transform, new Vector2(0.62f, 0.08f), new Vector2(0.98f, 0.48f), Vector2.zero, Vector2.zero);
            upgradeButton.interactable = canLevelUp;
            upgradeButton.onClick.AddListener(() =>
            {
                PlayerInventory.TryLevelUp(item.Id);
                SelectSlot(_currentSlot);
            });
        }

        private static string BuildTitle(ItemDefinition item, int level, bool owned)
        {
            var rarityTag = item.Rarity.ToString();
            return owned
                ? $"{item.NameTr} [{rarityTag}]\nSeviye {level}/{item.MaxLevel}"
                : $"{item.NameTr} [{rarityTag}]\n(Kilitli)";
        }

        private static string BuildProgressLabel(ItemDefinition item, int level, bool owned)
        {
            if (!owned)
            {
                return "Acmak icin parca topla";
            }

            if (level >= item.MaxLevel)
            {
                return "Maksimum seviye";
            }

            var target = level + 1;
            var neededFragments = ItemUpgradeMath.FragmentsNeededForLevel(item.BaseFragmentsPerLevel, target);
            var neededCoin = ItemUpgradeMath.CoinCostForLevel(item.BaseCoinCost, target, item.Rarity);
            var fragments = PlayerInventory.GetFragments(item.Id);
            return $"{fragments}/{neededFragments} parca - {neededCoin} coin";
        }

        private static Color RarityColor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare:
                    return RareColor;
                case ItemRarity.Epic:
                    return EpicColor;
                case ItemRarity.Legendary:
                    return LegendaryColor;
                default:
                    return CommonColor;
            }
        }

        private static string SlotDisplayName(EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.Weapon:
                    return "Silah";
                case EquipmentSlot.Hat:
                    return "Sapka";
                case EquipmentSlot.Jacket:
                    return "Mont";
                case EquipmentSlot.Pants:
                    return "Pantolon";
                case EquipmentSlot.Shoes:
                    return "Ayakkabi";
                case EquipmentSlot.Accessory:
                    return "Aksesuar";
                case EquipmentSlot.Drone:
                    return "Drone";
                default:
                    return slot.ToString();
            }
        }

        private void BuildPreviewVisual()
        {
            if (previewAnchor == null)
            {
                return;
            }

            CreatePreviewPart(EquipmentSlot.Jacket, PrimitiveType.Capsule, new Vector3(0f, 0f, 0f), new Vector3(0.8f, 1f, 0.8f));
            CreatePreviewPart(EquipmentSlot.Hat, PrimitiveType.Sphere, new Vector3(0f, 1.1f, 0f), Vector3.one * 0.45f);
            CreatePreviewPart(EquipmentSlot.Weapon, PrimitiveType.Cube, new Vector3(0.6f, 0.2f, 0f), new Vector3(0.2f, 0.6f, 0.2f));
            CreatePreviewPart(EquipmentSlot.Pants, PrimitiveType.Cube, new Vector3(0f, -0.9f, 0f), new Vector3(0.7f, 0.4f, 0.7f));
            CreatePreviewPart(EquipmentSlot.Shoes, PrimitiveType.Cube, new Vector3(0f, -1.3f, 0f), new Vector3(0.75f, 0.2f, 0.9f));
            CreatePreviewPart(EquipmentSlot.Accessory, PrimitiveType.Sphere, new Vector3(-0.6f, 0.3f, 0f), Vector3.one * 0.3f);
            CreatePreviewPart(EquipmentSlot.Drone, PrimitiveType.Sphere, new Vector3(1f, 0.8f, -0.3f), Vector3.one * 0.3f);
        }

        private void CreatePreviewPart(EquipmentSlot slot, PrimitiveType primitive, Vector3 localPosition, Vector3 localScale)
        {
            var go = GameObject.CreatePrimitive(primitive);
            go.name = "Preview_" + slot;
            go.transform.SetParent(previewAnchor, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            Destroy(go.GetComponent<Collider>());

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            go.GetComponent<Renderer>().material = new Material(shader);
            _previewParts[slot] = go.GetComponent<Renderer>();
        }

        private void RefreshStatsAndPreview()
        {
            foreach (var kvp in _previewParts)
            {
                var equippedId = EquippedLoadout.GetEquipped(kvp.Key);
                var item = equippedId != null ? ItemsConfig.GetById(equippedId) : null;
                var owned = item != null && PlayerInventory.GetLevel(equippedId) > 0;
                kvp.Value.gameObject.SetActive(kvp.Key == EquipmentSlot.Jacket || owned);
                kvp.Value.material.color = owned ? RarityColor(item.Rarity) : new Color(0.4f, 0.4f, 0.4f);
            }

            var current = StatsSnapshot.Capture();
            if (statsText != null)
            {
                statsText.text = BuildStatsText(current, _previousSnapshot);
            }

            _previousSnapshot = current;
        }

        private static string BuildStatsText(StatsSnapshot current, StatsSnapshot previous)
        {
            var lines = new List<string>
            {
                FormatLine("Hasar", current.Damage, previous.Damage, v => "+" + Mathf.RoundToInt(v)),
                FormatLine("Ates Hizi", current.FireRateMultiplier, previous.FireRateMultiplier, v => "x" + v.ToString("0.00")),
                FormatLine("Mermi", current.ExtraBulletCount, previous.ExtraBulletCount, v => "+" + Mathf.RoundToInt(v)),
                FormatLine("Kritik Sans", current.CritChance, previous.CritChance, v => Mathf.RoundToInt(v * 100f) + "%"),
                FormatLine("Hareket Hizi", current.MoveSpeedMultiplier, previous.MoveSpeedMultiplier, v => "x" + v.ToString("0.00")),
                FormatLine("Coin Bonusu", current.CoinBonusMultiplier, previous.CoinBonusMultiplier, v => "+" + Mathf.RoundToInt((v - 1f) * 100f) + "%"),
                FormatLine("Miknatis", current.MagnetRangeBonus, previous.MagnetRangeBonus, v => "+" + v.ToString("0.0") + "m"),
                FormatLine("Can", current.BonusLives, previous.BonusLives, v => "+" + Mathf.RoundToInt(v))
            };

            return string.Join("\n", lines);
        }

        private static string FormatLine(string label, float value, float previousValue, Func<float, string> format)
        {
            var text = $"{label}: {format(value)}";
            var delta = value - previousValue;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                var color = delta > 0f ? PositiveColor : NegativeColor;
                var hex = ColorUtility.ToHtmlStringRGB(color);
                var sign = delta > 0f ? "+" : "";
                text += $"  <color=#{hex}>({sign}{delta:0.##})</color>";
            }

            return text;
        }

        private struct StatsSnapshot
        {
            public int Damage;
            public float FireRateMultiplier;
            public int ExtraBulletCount;
            public float CritChance;
            public float MoveSpeedMultiplier;
            public float CoinBonusMultiplier;
            public float MagnetRangeBonus;
            public int BonusLives;

            public static StatsSnapshot Capture()
            {
                return new StatsSnapshot
                {
                    Damage = PlayerStats.DamageBonus,
                    FireRateMultiplier = PlayerStats.FireRateMultiplier,
                    ExtraBulletCount = PlayerStats.ExtraBulletCount,
                    CritChance = PlayerStats.CritChance,
                    MoveSpeedMultiplier = PlayerStats.MoveSpeedMultiplier,
                    CoinBonusMultiplier = PlayerStats.CoinBonusMultiplier,
                    MagnetRangeBonus = PlayerStats.MagnetRangeBonus,
                    BonusLives = PlayerStats.BonusLives
                };
            }
        }
    }
}
