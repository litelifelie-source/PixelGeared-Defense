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

        public string GetSummary()
        {
            var parts = new List<string>();
            if (DamageBonusPct > 0f) parts.Add($"공+{Mathf.RoundToInt(DamageBonusPct * 100f)}%");
            if (FireRateBonusPct > 0f) parts.Add($"속+{Mathf.RoundToInt(FireRateBonusPct * 100f)}%");
            if (CritBonus > 0f) parts.Add($"치+{Mathf.RoundToInt(CritBonus * 100f)}%");
            return string.Join(" ", parts);
        }
    }

    public static class GearSystem
    {
        public const int MaxInventory = 18;
        public const int RollCostGold = 30;

        public static readonly List<GearItem> Inventory = new();
        public static event System.Action OnGearChanged;

        public static string SlotName(GearSlot slot) => slot switch
        {
            GearSlot.Weapon => "무기",
            GearSlot.Armor => "방어구",
            _ => "장신구",
        };

        public static void Reset()
        {
            Inventory.Clear();
            OnGearChanged?.Invoke();
        }

        public static GearItem RollRandomGear()
        {
            if (Inventory.Count >= MaxInventory) return null;

            float r = Random.value;
            UnitTier tier = r < 0.04f ? UnitTier.Legend
                : r < 0.14f ? UnitTier.Epic
                : r < 0.34f ? UnitTier.Rare
                : r < 0.64f ? UnitTier.Uncommon
                : UnitTier.Common;

            GearSlot slot = (GearSlot)Random.Range(0, 3);
            float tierMult = tier switch
            {
                UnitTier.Legend => 3.0f,
                UnitTier.Epic => 2.1f,
                UnitTier.Rare => 1.5f,
                UnitTier.Uncommon => 1.2f,
                _ => 1.0f,
            };

            string baseName = slot switch
            {
                GearSlot.Weapon => tier >= UnitTier.Legend ? "성검" : tier >= UnitTier.Epic ? "룬 블레이드" : "강철 검",
                GearSlot.Armor => tier >= UnitTier.Legend ? "천상의 갑옷" : tier >= UnitTier.Epic ? "기사의 갑주" : "가죽 갑옷",
                _ => tier >= UnitTier.Legend ? "황제의 반지" : tier >= UnitTier.Epic ? "비전의 목걸이" : "청동 부적",
            };

            var item = new GearItem
            {
                Name = $"{GameData.TierNames[tier]} {baseName}",
                Slot = slot,
                Tier = tier,
                DamageBonusPct = slot == GearSlot.Weapon ? 0.15f * tierMult : 0.06f * tierMult,
                FireRateBonusPct = slot == GearSlot.Armor ? 0.08f * tierMult : 0f,
                CritBonus = slot == GearSlot.Accessory ? 0.06f * tierMult : 0f,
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
            goldRefund = GameData.TierSellGold[item.Tier] + 5;
            Inventory.Remove(item);
            OnGearChanged?.Invoke();
        }
    }
}
