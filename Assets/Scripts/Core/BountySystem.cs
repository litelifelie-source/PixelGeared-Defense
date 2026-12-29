using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class BountyDef
    {
        public string Id;
        public string Name;
        public string SpriteId;
        public float BaseHp;
        public float Speed;
        public float Cooldown;
        public int RewardGold;
        public int RewardGem;
        public Color Accent;
    }

    public static class BountySystem
    {
        public static readonly BountyDef[] Targets =
        {
            new() { Id = "bounty_goblin",          Name = "현상범 고블린",       SpriteId = "goblin",      BaseHp = 450f,    Speed = 1.90f, Cooldown = 75f,  RewardGold = 55,   RewardGem = 2,  Accent = GameData.Hex("#4ade80") },
            new() { Id = "bounty_skeleton",        Name = "현상범 해골 기사",    SpriteId = "skeleton",    BaseHp = 1400f,   Speed = 1.65f, Cooldown = 80f,  RewardGold = 105,  RewardGem = 4,  Accent = GameData.Hex("#e2e8f0") },
            new() { Id = "bounty_orc",             Name = "현상범 오크 약탈자",  SpriteId = "orc",         BaseHp = 3600f,   Speed = 1.45f, Cooldown = 90f,  RewardGold = 180,  RewardGem = 7,  Accent = GameData.Hex("#fb923c") },
            new() { Id = "bounty_dark_knight",     Name = "특급 수배: 흑기사",   SpriteId = "dark_knight", BaseHp = 9000f,   Speed = 1.35f, Cooldown = 95f,  RewardGold = 320,  RewardGem = 12, Accent = GameData.Hex("#ff4d6d") },
            new() { Id = "bounty_abyss_warden",    Name = "지명 수배: 심연 파수꾼", SpriteId = "boss2",    BaseHp = 26000f,  Speed = 1.25f, Cooldown = 105f, RewardGold = 600,  RewardGem = 20, Accent = GameData.Hex("#38bdf8") },
            new() { Id = "bounty_crimson_warlord", Name = "재앙 수배: 혈염 군주", SpriteId = "boss3",      BaseHp = 75000f,  Speed = 1.20f, Cooldown = 120f, RewardGold = 1150, RewardGem = 36, Accent = GameData.Hex("#f97316") },
            new() { Id = "bounty_chaos_overlord",  Name = "신화 수배: 혼돈 마왕", SpriteId = "boss5",      BaseHp = 220000f, Speed = 1.15f, Cooldown = 135f, RewardGold = 2200, RewardGem = 65, Accent = GameData.Hex("#e879f9") },
        };

        private static readonly Dictionary<string, float> Cooldowns = new();
        private static readonly HashSet<string> AutoEnabled = new();

        public static void Reset()
        {
            Cooldowns.Clear();
            AutoEnabled.Clear();
        }

        public static bool IsAutoEnabled(string id) => AutoEnabled.Contains(id);

        public static bool ToggleAuto(string id)
        {
            if (AutoEnabled.Contains(id))
            {
                AutoEnabled.Remove(id);
                return false;
            }
            AutoEnabled.Add(id);
            return true;
        }

        public static void Tick(float dt)
        {
            if (Cooldowns.Count == 0) return;
            var keys = new List<string>(Cooldowns.Keys);
            foreach (var k in keys)
            {
                float v = Mathf.Max(0f, Cooldowns[k] - dt);
                if (v <= 0f) Cooldowns.Remove(k);
                else Cooldowns[k] = v;
            }
        }

        public static float GetCooldown(string id) => Cooldowns.TryGetValue(id, out var v) ? v : 0f;
        public static bool IsReady(string id) => GetCooldown(id) <= 0f;

        public static float GetEffectiveCooldown(BountyDef def)
        {
            float disc = GameManager.Instance != null ? Mathf.Clamp(GameManager.Instance.BlessingBountyCdPct, 0f, 0.60f) : 0f;
            return Mathf.Max(5f, def.Cooldown * (1f - disc));
        }

        public static void StartCooldown(BountyDef def)
        {
            Cooldowns[def.Id] = GetEffectiveCooldown(def);
        }
    }
}
