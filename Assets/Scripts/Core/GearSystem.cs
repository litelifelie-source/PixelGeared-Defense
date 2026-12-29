using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public enum GearSlot
    {
        Weapon,    // 무기
        Armor,     // 방어구
        Accessory  // 장신구
    }

    public class GearItem
    {
        public string Name;
        public GearSlot Slot;
        public UnitTier Tier;
        public float DamageBonusPct;   // e.g. 0.15 = +15%
        public float FireRateBonusPct; // e.g. 0.10 = +10%
        public float CritBonus;        // e.g. 0.08 = +8%

        public string GetSummary() => Loc.GearSummary(this);
    }

    public static class GearSystem
    {
        public const int MaxInventory = 18;
        public const int RollCostGold = 50;
        public const int PremiumRollCostGold = 240;
        public const int JackpotRollCostGold = 1000;

        private readonly struct GearTemplate
        {
            public readonly GearSlot Slot;
            public readonly string Name;
            public readonly float DmgBase;
            public readonly float SpdBase;
            public readonly float CritBase;
            public readonly UnitTier MinTier;

            public GearTemplate(GearSlot slot, string name, float dmg, float spd, float crit, UnitTier minTier = UnitTier.Common)
            {
                Slot = slot;
                Name = name;
                DmgBase = dmg;
                SpdBase = spd;
                CritBase = crit;
                MinTier = minTier;
            }
        }

        private static readonly GearTemplate[] Catalog =
        {
            // Weapons (무기) - 6종
            new(GearSlot.Weapon, "강철 대검",     0.16f, 0.00f, 0.00f),
            new(GearSlot.Weapon, "질풍 단검",     0.06f, 0.08f, 0.03f),
            new(GearSlot.Weapon, "암살자의 비수", 0.09f, 0.00f, 0.06f),
            new(GearSlot.Weapon, "룬 블레이드",   0.11f, 0.06f, 0.00f, UnitTier.Rare),
            new(GearSlot.Weapon, "용멸의 창",     0.14f, 0.00f, 0.05f, UnitTier.Epic),
            new(GearSlot.Weapon, "성창 심판검",   0.13f, 0.05f, 0.05f, UnitTier.Legend),

            // Armors (방어구) - 6종
            new(GearSlot.Armor, "가죽 전투복",   0.02f, 0.09f, 0.00f),
            new(GearSlot.Armor, "기사의 판금갑", 0.07f, 0.07f, 0.00f),
            new(GearSlot.Armor, "그림자 망토",   0.00f, 0.07f, 0.05f),
            new(GearSlot.Armor, "수호자의 흉갑", 0.10f, 0.04f, 0.00f, UnitTier.Rare),
            new(GearSlot.Armor, "발키리 윙아머", 0.06f, 0.07f, 0.04f, UnitTier.Epic),
            new(GearSlot.Armor, "천상의 성갑",   0.09f, 0.08f, 0.04f, UnitTier.Legend),

            // Accessories (장신구) - 6종
            new(GearSlot.Accessory, "청동 부적",     0.02f, 0.00f, 0.07f),
            new(GearSlot.Accessory, "루비 목걸이",   0.08f, 0.00f, 0.05f),
            new(GearSlot.Accessory, "바람의 귀걸이", 0.00f, 0.06f, 0.05f),
            new(GearSlot.Accessory, "비전의 반지",   0.07f, 0.05f, 0.00f, UnitTier.Rare),
            new(GearSlot.Accessory, "별빛 브로치",   0.06f, 0.04f, 0.04f, UnitTier.Epic),
            new(GearSlot.Accessory, "황제의 왕관",   0.09f, 0.05f, 0.06f, UnitTier.Legend),
        };

        private static readonly Dictionary<UnitTier, int> GearSalvageGold = new()
        {
            { UnitTier.Common, 10 },
            { UnitTier.Uncommon, 16 },
            { UnitTier.Rare, 30 },
            { UnitTier.Epic, 55 },
            { UnitTier.Legend, 95 },
            { UnitTier.Mythic, 165 },
            { UnitTier.Transcendent, 260 },
            { UnitTier.Immortal, 420 },
            { UnitTier.Eternal, 650 },
        };

        public static readonly List<GearItem> Inventory = new();
        public static event System.Action OnGearChanged;

        public static string SlotName(GearSlot slot) => Loc.GearSlotName(slot);

        public static string GetBaseName(GearItem item)
        {
            if (item == null || string.IsNullOrEmpty(item.Name)) return "";
            string koTier = GameData.TierNames.TryGetValue(item.Tier, out var kt) ? kt : "";
            if (!string.IsNullOrEmpty(koTier) && item.Name.StartsWith(koTier + " "))
                return item.Name.Substring(koTier.Length + 1);
            return item.Name;
        }

        public static void Reset()
        {
            Inventory.Clear();
            OnGearChanged?.Invoke();
        }

        public static GearItem RollRandomGear()
        {
            if (Inventory.Count >= MaxInventory) return null;

            float r = Random.value;
            UnitTier tier = r < 0.05f ? UnitTier.Legend
                : r < 0.18f ? UnitTier.Epic
                : r < 0.40f ? UnitTier.Rare
                : r < 0.68f ? UnitTier.Uncommon
                : UnitTier.Common;

            return CreateAndAddGear(tier);
        }

        public static GearItem RollPremiumGear()
        {
            if (Inventory.Count >= MaxInventory) return null;

            float r = Random.value;
            UnitTier tier = r < 0.03f ? UnitTier.Transcendent
                : r < 0.12f ? UnitTier.Mythic
                : r < 0.32f ? UnitTier.Legend
                : r < 0.66f ? UnitTier.Epic
                : UnitTier.Rare;

            return CreateAndAddGear(tier);
        }

        public static GearItem RollBlessingGear()
        {
            if (Inventory.Count >= MaxInventory) return null;

            float r = Random.value;
            UnitTier tier = r < 0.15f ? UnitTier.Mythic
                : r < 0.50f ? UnitTier.Legend
                : UnitTier.Epic;

            return CreateAndAddGear(tier);
        }

        public static GearItem RollJackpotGear()
        {
            if (Inventory.Count >= MaxInventory) return null;

            float r = Random.value;
            UnitTier tier = r < 0.01f ? UnitTier.Eternal
                : r < 0.06f ? UnitTier.Immortal
                : r < 0.20f ? UnitTier.Transcendent
                : r < 0.48f ? UnitTier.Mythic
                : UnitTier.Legend;

            return CreateAndAddGear(tier);
        }

        private static GearItem CreateAndAddGear(UnitTier tier)
        {
            GearSlot slot = (GearSlot)Random.Range(0, 3);
            var pool = new List<GearTemplate>();
            foreach (var t in Catalog)
            {
                if (t.Slot == slot && tier >= t.MinTier)
                    pool.Add(t);
            }
            var chosen = pool[Random.Range(0, pool.Count)];

            float tierMult = tier switch
            {
                UnitTier.Eternal => 8.0f,
                UnitTier.Immortal => 6.5f,
                UnitTier.Transcendent => 5.2f,
                UnitTier.Mythic => 4.0f,
                UnitTier.Legend => 3.0f,
                UnitTier.Epic => 2.1f,
                UnitTier.Rare => 1.5f,
                UnitTier.Uncommon => 1.2f,
                _ => 1.0f,
            };

            var item = new GearItem
            {
                Name = $"{GameData.TierNames[tier]} {chosen.Name}",
                Slot = slot,
                Tier = tier,
                DamageBonusPct = chosen.DmgBase * tierMult,
                FireRateBonusPct = chosen.SpdBase * tierMult,
                CritBonus = chosen.CritBase * tierMult,
            };

            Inventory.Add(item);
            OnGearChanged?.Invoke();
            return item;
        }

        public static bool Equip(UnitActor unit, GearItem item)
        {
            if (unit == null || item == null) return false;
            var prev = unit.GetEquipped(item.Slot);
            Inventory.Remove(item);
            if (prev != null) Inventory.Add(prev);
            unit.SetEquipped(item.Slot, item);
            OnGearChanged?.Invoke();
            return true;
        }

        public static bool Unequip(UnitActor unit, GearSlot slot)
        {
            if (unit == null) return false;
            var prev = unit.GetEquipped(slot);
            if (prev == null || Inventory.Count >= MaxInventory) return false;
            unit.SetEquipped(slot, null);
            Inventory.Add(prev);
            OnGearChanged?.Invoke();
            return true;
        }

        // Safely return any gear equipped on a unit before it is sold / merged / consumed
        public static void ReturnUnitGear(UnitActor unit)
        {
            if (unit == null) return;
            bool changed = false;
            GearSlot[] slots = { GearSlot.Weapon, GearSlot.Armor, GearSlot.Accessory };
            foreach (var slot in slots)
            {
                var item = unit.GetEquipped(slot);
                if (item != null)
                {
                    unit.SetEquipped(slot, null);
                    Inventory.Add(item);
                    changed = true;
                }
            }
            if (changed) OnGearChanged?.Invoke();
        }

        public static void Salvage(GearItem item, out int goldRefund)
        {
            goldRefund = GearSalvageGold.TryGetValue(item.Tier, out int v) ? v : 10;
            Inventory.Remove(item);
            OnGearChanged?.Invoke();
        }
    }
}
