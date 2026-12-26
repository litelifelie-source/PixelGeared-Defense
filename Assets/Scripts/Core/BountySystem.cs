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
            new() { Id = "bounty_goblin", Name = "현상범 고블린", SpriteId = "goblin", BaseHp = 450f, Speed = 1.9f, Cooldown = 20f, RewardGold = 45, RewardGem = 1, Accent = GameData.Hex("#4ade80") },
            new() { Id = "bounty_skeleton", Name = "현상범 해골 기사", SpriteId = "skeleton", BaseHp = 1400f, Speed = 1.65f, Cooldown = 30f, RewardGold = 95, RewardGem = 2, Accent = GameData.Hex("#e2e8f0") },
            new() { Id = "bounty_orc", Name = "현상범 오크 약탈자", SpriteId = "orc", BaseHp = 3600f, Speed = 1.45f, Cooldown = 40f, RewardGold = 180, RewardGem = 3, Accent = GameData.Hex("#fb923c") },
            new() { Id = "bounty_dark_knight", Name = "특급 수배: 흑기사", SpriteId = "dark_knight", BaseHp = 9000f, Speed = 1.35f, Cooldown = 55f, RewardGold = 350, RewardGem = 6, Accent = GameData.Hex("#ff4d6d") },
        };

        private static readonly Dictionary<string, float> Cooldowns = new();

        public static void Reset()
        {
            Cooldowns.Clear();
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

        public static void StartCooldown(BountyDef def)
        {
            Cooldowns[def.Id] = def.Cooldown;
        }
    }
}
