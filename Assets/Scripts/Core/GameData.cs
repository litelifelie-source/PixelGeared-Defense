using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public enum UnitTier
    {
        Common,       // 일반
        Uncommon,     // 고급
        Rare,         // 희귀
        Epic,         // 영웅
        Legend,       // 전설
        Mythic,       // 신화
        Transcendent, // 초월
        Immortal,     // 불멸
        Eternal,      // 영원
        Mystic,       // 신비
        Divine        // 신성 (규격 외 최상위)
    }

    public enum ProjectileKind
    {
        Slash,
        Arrow,
        Orb,
        Spear,
        Fire,
        Ice,
        Dagger,
        Holy,
        Lightning,
        Bullet,
        Shuriken,
        Bomb,
        Arcane,
        Flame,
        Judgment,
        Dragon,
        Tempest,
        KingShot
    }

    public class UnitDef
    {
        public string Id;
        public string Name;
        public UnitTier Tier;
        public float Damage;
        public float FireRate;
        public float Range;
        public Color Color;
        public ProjectileKind ProjKind;
        public float SplashRadius;
        public float SlowAmount;
        public float SlowDuration;
        public float CritChance;
        public int ChainCount;
        public int MultiCount = 1;
        public string Description;
    }

    public class MythicRecipe
    {
        public string ResultId;
        public string[] MaterialIds;
        public int[] HiddenIndices; // indices in MaterialIds displayed as "???"
        public int HiddenRevealCost = 500; // 500 = grey ???, 1000+ = golden ???

        public bool IsHiddenIndex(int idx)
        {
            if (HiddenIndices == null) return false;
            for (int i = 0; i < HiddenIndices.Length; i++)
                if (HiddenIndices[i] == idx) return true;
            return false;
        }

        public bool HasHiddenMaterials => HiddenIndices != null && HiddenIndices.Length > 0;
    }

    public static class GameData
    {
        public const int GridCols = 8;
        public const int GridRows = 5;
        public const int MaxWaves = 20;
        public const int MaxMonsters = 40;
        public const float WaveDuration = 25f;

        public static readonly Dictionary<UnitTier, string> TierNames = new()
        {
            { UnitTier.Common, "일반" },
            { UnitTier.Uncommon, "고급" },
            { UnitTier.Rare, "희귀" },
            { UnitTier.Epic, "영웅" },
            { UnitTier.Legend, "전설" },
            { UnitTier.Mythic, "신화" },
            { UnitTier.Transcendent, "초월" },
            { UnitTier.Immortal, "불멸" },
            { UnitTier.Eternal, "영원" },
            { UnitTier.Mystic, "신비" },
            { UnitTier.Divine, "신성" },
        };

        public static readonly Dictionary<UnitTier, Color> TierColors = new()
        {
            { UnitTier.Common, Hex("#b6c2d9") },
            { UnitTier.Uncommon, Hex("#22a852") },
            { UnitTier.Rare, Hex("#4da3ff") },
            { UnitTier.Epic, Hex("#c278ff") },
            { UnitTier.Legend, Hex("#ffb830") },
            { UnitTier.Mythic, Hex("#ff5c8a") },
            { UnitTier.Transcendent, Hex("#00f59b") },
            { UnitTier.Immortal, Hex("#ff4d4d") },
            { UnitTier.Eternal, Hex("#38bdf8") },
            { UnitTier.Mystic, Hex("#e879f9") },
            { UnitTier.Divine, Hex("#fff7b2") },
        };

        public static readonly Dictionary<UnitTier, Color> TierBgColors = new()
        {
            { UnitTier.Common, Hex("#1b2435") },
            { UnitTier.Uncommon, Hex("#0f2b18") },
            { UnitTier.Rare, Hex("#142742") },
            { UnitTier.Epic, Hex("#2b1940") },
            { UnitTier.Legend, Hex("#3b290f") },
            { UnitTier.Mythic, Hex("#3d1425") },
            { UnitTier.Transcendent, Hex("#0d3326") },
            { UnitTier.Immortal, Hex("#3b121c") },
            { UnitTier.Eternal, Hex("#0f2e3b") },
            { UnitTier.Mystic, Hex("#341240") },
            { UnitTier.Divine, Hex("#3d3108") },
        };

        public static readonly Dictionary<UnitTier, int> TierSellGold = new()
        {
            { UnitTier.Common, 5 },
            { UnitTier.Uncommon, 10 },
            { UnitTier.Rare, 20 },
            { UnitTier.Epic, 45 },
            { UnitTier.Legend, 100 },
            { UnitTier.Mythic, 220 },
            { UnitTier.Transcendent, 450 },
            { UnitTier.Immortal, 900 },
            { UnitTier.Eternal, 1800 },
            { UnitTier.Mystic, 3500 },
            { UnitTier.Divine, 10000 },
        };

        public static readonly Dictionary<string, UnitDef> Units = new()
        {
            // Common (일반)
            ["knight"] = new UnitDef { Id = "knight", Name = "기사", Tier = UnitTier.Common, Damage = 14, FireRate = 1.15f, Range = 2.8f, Color = Hex("#cbd5e1"), ProjKind = ProjectileKind.Slash, Description = "균형 잡힌 근거리 기사" },
            ["archer"] = new UnitDef { Id = "archer", Name = "궁수", Tier = UnitTier.Common, Damage = 11, FireRate = 1.45f, Range = 4.2f, Color = Hex("#86efac"), ProjKind = ProjectileKind.Arrow, Description = "빠른 속도의 원거리 궁수" },
            ["shieldbearer"] = new UnitDef { Id = "shieldbearer", Name = "방패병", Tier = UnitTier.Common, Damage = 10, FireRate = 0.90f, Range = 2.7f, Color = Hex("#94a3b8"), ProjKind = ProjectileKind.Slash, SplashRadius = 0.7f, SlowAmount = 0.25f, SlowDuration = 1.4f, Description = "방패 충격 · 주변 타격 + 둔화 25%" },
            ["militia"] = new UnitDef { Id = "militia", Name = "민병대", Tier = UnitTier.Common, Damage = 12, FireRate = 1.25f, Range = 3.1f, Color = Hex("#d6bfa0"), ProjKind = ProjectileKind.Spear, CritChance = 0.12f, Description = "마을 의용군 · 긴 창 찌르기 + 치명 12%" },
            ["slinger"] = new UnitDef { Id = "slinger", Name = "투석병", Tier = UnitTier.Common, Damage = 13, FireRate = 1.05f, Range = 3.8f, Color = Hex("#a8a29e"), ProjKind = ProjectileKind.Bomb, SplashRadius = 0.6f, SlowAmount = 0.15f, SlowDuration = 1.0f, Description = "물매 돌팔매 · 원거리 소형 충격 + 둔화 15%" },
            ["acolyte"] = new UnitDef { Id = "acolyte", Name = "수습 사제", Tier = UnitTier.Common, Damage = 11, FireRate = 1.15f, Range = 4.0f, Color = Hex("#fde68a"), ProjKind = ProjectileKind.Holy, SplashRadius = 0.55f, SlowAmount = 0.15f, SlowDuration = 1.2f, Description = "작은 성광 · 원거리 빛 충격 + 둔화 15%" },

            // Uncommon (고급)
            ["apprentice"] = new UnitDef { Id = "apprentice", Name = "견습 마법사", Tier = UnitTier.Uncommon, Damage = 17, FireRate = 0.95f, Range = 3.8f, Color = Hex("#22a852"), ProjKind = ProjectileKind.Orb, Description = "마력 구체를 발사" },
            ["spearman"] = new UnitDef { Id = "spearman", Name = "창병", Tier = UnitTier.Uncommon, Damage = 21, FireRate = 1.00f, Range = 3.2f, Color = Hex("#fca5a5"), ProjKind = ProjectileKind.Spear, Description = "묵직한 단발 찌르기" },
            ["scout"] = new UnitDef { Id = "scout", Name = "정찰병", Tier = UnitTier.Uncommon, Damage = 15, FireRate = 1.45f, Range = 4.9f, Color = Hex("#86efac"), ProjKind = ProjectileKind.Arrow, CritChance = 0.20f, Description = "망원경 정찰수 · 장거리 빠른 화살 + 치명 20%" },
            ["crossbowman"] = new UnitDef { Id = "crossbowman", Name = "석궁병", Tier = UnitTier.Uncommon, Damage = 26, FireRate = 0.85f, Range = 4.6f, Color = Hex("#cbd5e1"), ProjKind = ProjectileKind.Bullet, CritChance = 0.25f, Description = "강철 석궁 볼트 · 묵직한 장거리 한 방 + 치명 25%" },
            ["healer"] = new UnitDef { Id = "healer", Name = "치유사", Tier = UnitTier.Uncommon, Damage = 18, FireRate = 1.05f, Range = 4.2f, Color = Hex("#86efac"), ProjKind = ProjectileKind.Holy, SplashRadius = 0.85f, SlowAmount = 0.25f, SlowDuration = 1.8f, Description = "치유의 빛 · 광역 성광 타격 + 둔화 25%" },

            // Rare
            ["pyromancer"] = new UnitDef { Id = "pyromancer", Name = "화염술사", Tier = UnitTier.Rare, Damage = 28, FireRate = 0.85f, Range = 3.9f, Color = Hex("#fb923c"), ProjKind = ProjectileKind.Fire, SplashRadius = 1.05f, Description = "범위 폭발 화염구" },
            ["cryomancer"] = new UnitDef { Id = "cryomancer", Name = "얼음술사", Tier = UnitTier.Rare, Damage = 20, FireRate = 1.00f, Range = 4.0f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Ice, SlowAmount = 0.45f, SlowDuration = 2.2f, Description = "적을 둔화시키는 빙결탄" },
            ["rogue"] = new UnitDef { Id = "rogue", Name = "도적", Tier = UnitTier.Rare, Damage = 20, FireRate = 1.90f, Range = 3.4f, Color = Hex("#e2e8f0"), ProjKind = ProjectileKind.Dagger, CritChance = 0.28f, Description = "높은 치명타와 공속" },
            ["paladin"] = new UnitDef { Id = "paladin", Name = "성기사", Tier = UnitTier.Rare, Damage = 32, FireRate = 1.10f, Range = 3.2f, Color = Hex("#fde047"), ProjKind = ProjectileKind.Holy, SplashRadius = 0.8f, Description = "신성 충격파로 주변 타격" },
            ["cleric"] = new UnitDef { Id = "cleric", Name = "클레릭", Tier = UnitTier.Rare, Damage = 26, FireRate = 1.15f, Range = 4.2f, Color = Hex("#fef08a"), ProjKind = ProjectileKind.Holy, SplashRadius = 0.95f, SlowAmount = 0.25f, SlowDuration = 1.6f, Description = "성스러운 빛 · 범위 타격 + 둔화 25%" },
            ["spellblade"] = new UnitDef { Id = "spellblade", Name = "마검사", Tier = UnitTier.Rare, Damage = 30, FireRate = 1.30f, Range = 3.8f, Color = Hex("#60a5fa"), ProjKind = ProjectileKind.Arcane, ChainCount = 2, CritChance = 0.22f, Description = "룬 마검 · 빠른 2연쇄 비전 참격 + 치명 22%" },

            // Epic
            ["storm_mage"] = new UnitDef { Id = "storm_mage", Name = "번개술사", Tier = UnitTier.Epic, Damage = 48, FireRate = 1.05f, Range = 4.3f, Color = Hex("#c084fc"), ProjKind = ProjectileKind.Lightning, ChainCount = 3, Description = "최대 3마리 연쇄 번개" },
            ["sniper"] = new UnitDef { Id = "sniper", Name = "저격수", Tier = UnitTier.Epic, Damage = 92, FireRate = 0.68f, Range = 6.0f, Color = Hex("#f8fafc"), ProjKind = ProjectileKind.Bullet, CritChance = 0.35f, Description = "초장거리 강력한 치명타" },
            ["assassin"] = new UnitDef { Id = "assassin", Name = "암살자", Tier = UnitTier.Epic, Damage = 42, FireRate = 2.10f, Range = 3.6f, Color = Hex("#f472b6"), ProjKind = ProjectileKind.Shuriken, CritChance = 0.40f, Description = "초고속 연타 암살자" },
            ["cannon"] = new UnitDef { Id = "cannon", Name = "포병", Tier = UnitTier.Epic, Damage = 68, FireRate = 0.72f, Range = 4.5f, Color = Hex("#fbbf24"), ProjKind = ProjectileKind.Bomb, SplashRadius = 1.4f, Description = "광역 폭발 대포" },
            ["bard"] = new UnitDef { Id = "bard", Name = "바드", Tier = UnitTier.Epic, Damage = 40, FireRate = 1.35f, Range = 4.6f, Color = Hex("#f0abfc"), ProjKind = ProjectileKind.Orb, MultiCount = 2, ChainCount = 2, SlowAmount = 0.30f, SlowDuration = 2.0f, Description = "선율의 음파 · 2대상 2연쇄 + 둔화 30%" },
            ["berserker"] = new UnitDef { Id = "berserker", Name = "광전사", Tier = UnitTier.Epic, Damage = 58, FireRate = 1.70f, Range = 3.6f, Color = Hex("#ef4444"), ProjKind = ProjectileKind.Flame, SplashRadius = 1.15f, CritChance = 0.36f, Description = "쌍도끼 광란 · 고속 화염 광역 난무 + 치명 36%" },

            // Legend
            ["archmage"] = new UnitDef { Id = "archmage", Name = "대마법사", Tier = UnitTier.Legend, Damage = 105, FireRate = 1.10f, Range = 5.1f, Color = Hex("#a855f7"), ProjKind = ProjectileKind.Arcane, SplashRadius = 1.2f, ChainCount = 2, Description = "연쇄 + 광역 비전 마법" },
            ["dragon_slayer"] = new UnitDef { Id = "dragon_slayer", Name = "드래곤 슬레이어", Tier = UnitTier.Legend, Damage = 135, FireRate = 1.25f, Range = 4.0f, Color = Hex("#f97316"), ProjKind = ProjectileKind.Flame, SplashRadius = 1.1f, CritChance = 0.30f, Description = "폭발적 화염 검기" },
            ["inquisitor"] = new UnitDef { Id = "inquisitor", Name = "심판관", Tier = UnitTier.Legend, Damage = 95, FireRate = 1.50f, Range = 4.9f, Color = Hex("#facc15"), ProjKind = ProjectileKind.Judgment, MultiCount = 2, Description = "동시에 2마리 심판 광선" },
            ["high_priest"] = new UnitDef { Id = "high_priest", Name = "고위 사제", Tier = UnitTier.Legend, Damage = 100, FireRate = 1.25f, Range = 5.2f, Color = Hex("#fbbf24"), ProjKind = ProjectileKind.Judgment, MultiCount = 2, SplashRadius = 1.3f, SlowAmount = 0.40f, SlowDuration = 2.2f, Description = "성광의 등불 · 2대상 광역 심판 + 둔화 40%" },
            ["arc_ranger"] = new UnitDef { Id = "arc_ranger", Name = "아크레인저", Tier = UnitTier.Legend, Damage = 115, FireRate = 1.75f, Range = 6.2f, Color = Hex("#4ade80"), ProjKind = ProjectileKind.Arrow, MultiCount = 3, CritChance = 0.40f, Description = "질풍의 명궁 · 장거리 3연발 치명 40%" },
            ["sword_saint"] = new UnitDef { Id = "sword_saint", Name = "검성", Tier = UnitTier.Legend, Damage = 125, FireRate = 1.85f, Range = 4.4f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Arcane, MultiCount = 2, CritChance = 0.45f, Description = "청풍 검기 · 초고속 2연속 비전 참격 + 치명 45%" },

            // Mythic (신화) - Recipe only
            ["dragon_knight"] = new UnitDef { Id = "dragon_knight", Name = "용의 기사", Tier = UnitTier.Mythic, Damage = 250, FireRate = 1.45f, Range = 4.8f, Color = Hex("#ff5c8a"), ProjKind = ProjectileKind.Dragon, SplashRadius = 1.7f, CritChance = 0.35f, Description = "전장을 불태우는 광역 용염" },
            ["tempest_sage"] = new UnitDef { Id = "tempest_sage", Name = "폭풍 마도사", Tier = UnitTier.Mythic, Damage = 175, FireRate = 1.60f, Range = 5.4f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Tempest, ChainCount = 5, SlowAmount = 0.55f, SlowDuration = 2.5f, SplashRadius = 1.1f, Description = "5연쇄 번개 + 빙결 폭풍" },
            ["deadeye_king"] = new UnitDef { Id = "deadeye_king", Name = "저격왕", Tier = UnitTier.Mythic, Damage = 220, FireRate = 1.85f, Range = 7.0f, Color = Hex("#fde047"), ProjKind = ProjectileKind.KingShot, MultiCount = 3, CritChance = 0.45f, Description = "전 맵급 3발 동시 치명 저격" },
            ["shadow_phantom"] = new UnitDef { Id = "shadow_phantom", Name = "쉐도우팬텀", Tier = UnitTier.Mythic, Damage = 165, FireRate = 2.80f, Range = 4.6f, Color = Hex("#c026d3"), ProjKind = ProjectileKind.Shuriken, MultiCount = 3, CritChance = 0.55f, Description = "그림자 3연 표창 · 초고속 치명 55%" },
            ["holy_lance_inquisitor"] = new UnitDef { Id = "holy_lance_inquisitor", Name = "성창심판관", Tier = UnitTier.Mythic, Damage = 235, FireRate = 1.60f, Range = 5.3f, Color = Hex("#fef08a"), ProjKind = ProjectileKind.Judgment, MultiCount = 3, CritChance = 0.35f, Description = "성창의 심판 · 3대상 신성 관통 광선(치명 35%)" },
            ["light_phalanx"] = new UnitDef { Id = "light_phalanx", Name = "빛의 팔랑크스", Tier = UnitTier.Mythic, Damage = 245, FireRate = 1.50f, Range = 5.0f, Color = Hex("#fef08a"), ProjKind = ProjectileKind.Judgment, MultiCount = 3, SplashRadius = 1.5f, SlowAmount = 0.45f, SlowDuration = 2.4f, CritChance = 0.30f, Description = "성광의 방진 · 3대상 광역 심판 + 둔화 45%" },
            ["cannon_lancer"] = new UnitDef { Id = "cannon_lancer", Name = "캐논랜서", Tier = UnitTier.Mythic, Damage = 290, FireRate = 1.20f, Range = 5.6f, Color = Hex("#fbbf24"), ProjKind = ProjectileKind.Bomb, MultiCount = 2, SplashRadius = 2.0f, CritChance = 0.30f, Description = "폭렬 건랜스 · 2연발 광역 포격(반경 2.0)" },
            ["demon_blade"] = new UnitDef { Id = "demon_blade", Name = "데몬 블레이드", Tier = UnitTier.Mythic, Damage = 265, FireRate = 2.05f, Range = 4.9f, Color = Hex("#ff5c8a"), ProjKind = ProjectileKind.Arcane, MultiCount = 3, SplashRadius = 1.45f, CritChance = 0.50f, Description = "마검의 화신 · 3연속 마염 광역 참격 + 치명 50%" },
            ["emperor_blade"] = new UnitDef { Id = "emperor_blade", Name = "패검황", Tier = UnitTier.Mythic, Damage = 280, FireRate = 1.95f, Range = 5.2f, Color = Hex("#ef4444"), ProjKind = ProjectileKind.Arcane, MultiCount = 3, SplashRadius = 1.55f, CritChance = 0.52f, Description = "패왕의 검기 · 3연속 흑적 검강 광역 참격 + 치명 52%" },
            ["silver_cantor"] = new UnitDef { Id = "silver_cantor", Name = "백은의 찬양관", Tier = UnitTier.Mythic, Damage = 195, FireRate = 1.65f, Range = 5.8f, Color = Hex("#a5f3fc"), ProjKind = ProjectileKind.Orb, MultiCount = 3, ChainCount = 3, SplashRadius = 1.4f, SlowAmount = 0.55f, SlowDuration = 2.8f, CritChance = 0.30f, Description = "백은의 성가 · 3대상 3연쇄 둔화 55% + 주변 3×3 버프(공+15%·속+30%·치+18%)" },

            // Transcendent (초월) - Recipe only
            ["elperto"] = new UnitDef { Id = "elperto", Name = "엘페르토", Tier = UnitTier.Transcendent, Damage = 420, FireRate = 1.95f, Range = 6.8f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Tempest, MultiCount = 2, ChainCount = 6, SlowAmount = 0.60f, SlowDuration = 3.0f, SplashRadius = 1.6f, CritChance = 0.40f, Description = "전설의 소환술사 · 2대상 6연쇄 광역 폭풍" },
            ["dragonbane_knight"] = new UnitDef { Id = "dragonbane_knight", Name = "용멸기사", Tier = UnitTier.Transcendent, Damage = 520, FireRate = 1.65f, Range = 5.6f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Dragon, SplashRadius = 2.2f, CritChance = 0.45f, Description = "용멸의 화염 검기 · 광역 폭발 + 치명 45%" },
            ["poseidon"] = new UnitDef { Id = "poseidon", Name = "포세이돈", Tier = UnitTier.Transcendent, Damage = 540, FireRate = 1.85f, Range = 6.5f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Tempest, MultiCount = 3, ChainCount = 5, SplashRadius = 1.8f, SlowAmount = 0.65f, SlowDuration = 3.0f, CritChance = 0.40f, Description = "해신의 삼지창 · 3대상 5연쇄 해일 + 둔화 65%" },
            ["celestial_sniper"] = new UnitDef { Id = "celestial_sniper", Name = "천궁저격수", Tier = UnitTier.Transcendent, Damage = 620, FireRate = 2.05f, Range = 7.5f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.KingShot, MultiCount = 4, SplashRadius = 1.4f, CritChance = 0.55f, Description = "천궁 포격 저격 · 전 맵 4연발 폭발 치명 55%" },
            ["phantom_reaper"] = new UnitDef { Id = "phantom_reaper", Name = "팬텀리퍼", Tier = UnitTier.Transcendent, Damage = 390, FireRate = 3.10f, Range = 5.2f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Shuriken, MultiCount = 4, CritChance = 0.65f, Description = "사신의 쌍낫 · 초고속 4연타 치명 65%" },
            ["seraphim"] = new UnitDef { Id = "seraphim", Name = "세라핌", Tier = UnitTier.Transcendent, Damage = 560, FireRate = 1.90f, Range = 6.7f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Judgment, MultiCount = 4, SplashRadius = 1.9f, SlowAmount = 0.65f, SlowDuration = 3.2f, CritChance = 0.42f, Description = "천상의 대천사 · 4대상 광역 성광 심판 + 둔화 65%" },
            ["frost_saint"] = new UnitDef { Id = "frost_saint", Name = "동결의 성녀", Tier = UnitTier.Transcendent, Damage = 440, FireRate = 2.00f, Range = 6.9f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Tempest, MultiCount = 4, ChainCount = 5, SplashRadius = 2.1f, SlowAmount = 0.72f, SlowDuration = 3.6f, CritChance = 0.42f, Description = "동결의 찬가 · 4대상 5연쇄 빙결 72% + 주변 3×3 버프(공+25%·속+42%·치+25%)" },
            ["wuji_sword_emperor"] = new UnitDef { Id = "wuji_sword_emperor", Name = "무극검제", Tier = UnitTier.Transcendent, Damage = 585, FireRate = 2.45f, Range = 6.2f, Color = Hex("#00f59b"), ProjKind = ProjectileKind.Arcane, MultiCount = 4, SplashRadius = 2.0f, SlowAmount = 0.55f, SlowDuration = 2.8f, CritChance = 0.62f, Description = "무극의 검황 · 4연속 어검술 흑적 광역 참격 + 둔화 55% + 치명 62%" },

            // Immortal (불멸) - Ultimate Evolution Recipe only
            ["starlight_elperto"] = new UnitDef { Id = "starlight_elperto", Name = "성휘현자 엘페르토", Tier = UnitTier.Immortal, Damage = 1150, FireRate = 2.35f, Range = 7.6f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Tempest, MultiCount = 3, ChainCount = 8, SlowAmount = 0.75f, SlowDuration = 4.0f, SplashRadius = 2.4f, CritChance = 0.55f, Description = "원소의 지배자 · 3대상 8연쇄 성휘 폭풍 + 빙결 75%" },
            ["celestial_apollo"] = new UnitDef { Id = "celestial_apollo", Name = "천궁 아폴론", Tier = UnitTier.Immortal, Damage = 1450, FireRate = 2.40f, Range = 8.6f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.KingShot, MultiCount = 5, SplashRadius = 1.9f, CritChance = 0.65f, Description = "천궁의 태양신 · 전 맵 5연발 성광 폭발 치명 65%" },
            ["ascended_seraphim"] = new UnitDef { Id = "ascended_seraphim", Name = "일어선 자 세라핌", Tier = UnitTier.Immortal, Damage = 1280, FireRate = 2.30f, Range = 7.9f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Judgment, MultiCount = 5, SplashRadius = 2.6f, SlowAmount = 0.75f, SlowDuration = 4.0f, CritChance = 0.58f, Description = "각성한 대천사 · 5대상 광역 성창 심판 + 둔화 75%" },
            ["nightmare_reaper"] = new UnitDef { Id = "nightmare_reaper", Name = "악몽의 사신", Tier = UnitTier.Immortal, Damage = 1080, FireRate = 3.25f, Range = 6.2f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Shuriken, MultiCount = 5, SplashRadius = 2.0f, CritChance = 0.72f, Description = "악몽의 지배자 · 초고속 5연참 사신 낫 + 치명 72%" },
            ["dragon_sovereign"] = new UnitDef { Id = "dragon_sovereign", Name = "드래곤 소버린", Tier = UnitTier.Immortal, Damage = 1360, FireRate = 2.25f, Range = 7.4f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Dragon, MultiCount = 3, SplashRadius = 2.8f, SlowAmount = 0.55f, SlowDuration = 3.2f, CritChance = 0.62f, Description = "용의 제왕 · 3대상 용염 + 주변 3×3 버프(공+35%·속+25%·치+15%)" },
            ["eternal_frost_saint"] = new UnitDef { Id = "eternal_frost_saint", Name = "영빙의 성녀", Tier = UnitTier.Immortal, Damage = 1180, FireRate = 2.40f, Range = 7.9f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Tempest, MultiCount = 5, ChainCount = 7, SplashRadius = 2.6f, SlowAmount = 0.80f, SlowDuration = 4.2f, CritChance = 0.60f, Description = "영빙의 대성녀 · 5대상 7연쇄 빙결 80% + 주변 3×3 버프(공+35%·속+55%·치+32%)" },
            ["peerless_sword_master"] = new UnitDef { Id = "peerless_sword_master", Name = "무쌍검존", Tier = UnitTier.Immortal, Damage = 1420, FireRate = 2.75f, Range = 7.4f, Color = Hex("#ff4d4d"), ProjKind = ProjectileKind.Arcane, MultiCount = 5, SplashRadius = 2.5f, SlowAmount = 0.68f, SlowDuration = 3.6f, CritChance = 0.72f, Description = "무쌍의 검존 · 5연속 만검어검 흑적 패왕참 + 둔화 68% + 치명 72%" },

            // Eternal (영원) - Genesis Evolution Recipe only
            ["genesis_elperto"] = new UnitDef { Id = "genesis_elperto", Name = "창세현자 엘페르토", Tier = UnitTier.Eternal, Damage = 2600, FireRate = 2.65f, Range = 8.4f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Tempest, MultiCount = 4, ChainCount = 10, SlowAmount = 0.80f, SlowDuration = 4.5f, SplashRadius = 2.9f, CritChance = 0.65f, Description = "만물의 창조주 · 전 맵 4대상 10연쇄 창세 폭풍 + 빙결 80%" },
            ["celestial_sea_seraphim"] = new UnitDef { Id = "celestial_sea_seraphim", Name = "천해의 세라핌", Tier = UnitTier.Eternal, Damage = 2750, FireRate = 2.60f, Range = 8.6f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Judgment, MultiCount = 5, SplashRadius = 3.0f, SlowAmount = 0.82f, SlowDuration = 4.5f, CritChance = 0.68f, Description = "천해의 여신 · 5대상 삼지창 천해 심판 + 둔화 82%" },
            ["solar_tidal_archer"] = new UnitDef { Id = "solar_tidal_archer", Name = "솔라 타이달 아처", Tier = UnitTier.Eternal, Damage = 2950, FireRate = 2.70f, Range = 9.0f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.KingShot, MultiCount = 6, SplashRadius = 2.8f, SlowAmount = 0.80f, SlowDuration = 4.4f, CritChance = 0.72f, Description = "태양과 해일의 명궁 · 전 맵 6연발 일식 해일 시위 + 둔화 80% + 치명 72%" },
            ["sacred_flame_kairos"] = new UnitDef { Id = "sacred_flame_kairos", Name = "성염의 군주 카이로스", Tier = UnitTier.Eternal, Damage = 3100, FireRate = 2.55f, Range = 8.4f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Dragon, MultiCount = 5, SplashRadius = 3.2f, SlowAmount = 0.82f, SlowDuration = 4.6f, CritChance = 0.72f, Description = "성염의 군주 · 5대상 성염 폭발 + 주변 3×3 강화 버프(공+50%·속+35%·치+22%)" },
            ["absolute_zero_aria"] = new UnitDef { Id = "absolute_zero_aria", Name = "절대영도의 아리아", Tier = UnitTier.Eternal, Damage = 2850, FireRate = 2.75f, Range = 8.9f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Tempest, MultiCount = 6, ChainCount = 10, SplashRadius = 3.2f, SlowAmount = 0.86f, SlowDuration = 4.8f, CritChance = 0.72f, Description = "절대영도의 여제 · 6대상 10연쇄 빙결 86% + 주변 3×3 버프(공+48%·속+70%·치+40%)" },
            ["azrael_of_the_end"] = new UnitDef { Id = "azrael_of_the_end", Name = "종언의 아즈라엘", Tier = UnitTier.Eternal, Damage = 2480, FireRate = 3.55f, Range = 7.8f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Shuriken, MultiCount = 6, SplashRadius = 2.6f, SlowAmount = 0.78f, SlowDuration = 4.2f, CritChance = 0.82f, Description = "종언의 사신 천사 · 초고속 6연참 사신 낫 + 둔화 78% + 치명 82%" },
            ["myriad_sword_sovereign"] = new UnitDef { Id = "myriad_sword_sovereign", Name = "만검지존", Tier = UnitTier.Eternal, Damage = 3050, FireRate = 2.95f, Range = 8.4f, Color = Hex("#38bdf8"), ProjKind = ProjectileKind.Arcane, MultiCount = 6, SplashRadius = 3.1f, SlowAmount = 0.80f, SlowDuration = 4.4f, CritChance = 0.80f, Description = "만검의 지존 · 6연속 흑적 어검 만검참 + 둔화 80% + 치명 80%" },

            // Mystic (신비) - Final Apex Evolution Recipe only
            ["nirvana_elperto"] = new UnitDef { Id = "nirvana_elperto", Name = "무아의 엘페르토", Tier = UnitTier.Mystic, Damage = 6500, FireRate = 3.00f, Range = 9.5f, Color = Hex("#e879f9"), ProjKind = ProjectileKind.Tempest, MultiCount = 5, ChainCount = 12, SlowAmount = 0.88f, SlowDuration = 5.0f, SplashRadius = 3.5f, CritChance = 0.75f, Description = "무아의 경지 · 전 맵 5대상 12연쇄 허공 폭풍 + 정지급 둔화 88%" },
            ["benevolent_seraphim"] = new UnitDef { Id = "benevolent_seraphim", Name = "자애의 세라핌", Tier = UnitTier.Mystic, Damage = 6900, FireRate = 2.95f, Range = 9.6f, Color = Hex("#f9a8d4"), ProjKind = ProjectileKind.Judgment, MultiCount = 6, SplashRadius = 3.6f, SlowAmount = 0.89f, SlowDuration = 5.2f, CritChance = 0.78f, Description = "자애의 여신 · 6대상 성광 자애 심판 + 둔화 89%" },
            ["hymn_frost_aria"] = new UnitDef { Id = "hymn_frost_aria", Name = "성가영빙의 아리아", Tier = UnitTier.Mystic, Damage = 6700, FireRate = 3.05f, Range = 9.7f, Color = Hex("#e879f9"), ProjKind = ProjectileKind.Tempest, MultiCount = 6, ChainCount = 13, SplashRadius = 3.6f, SlowAmount = 0.90f, SlowDuration = 5.4f, CritChance = 0.80f, Description = "성가영빙의 여신 · 6대상 13연쇄 빙결 90% + 주변 3×3 버프(공+65%·속+90%·치+50%)" },
            ["annihilation_azrael"] = new UnitDef { Id = "annihilation_azrael", Name = "적멸의 아즈라엘", Tier = UnitTier.Mystic, Damage = 5800, FireRate = 3.85f, Range = 8.8f, Color = Hex("#e879f9"), ProjKind = ProjectileKind.Shuriken, MultiCount = 7, SplashRadius = 3.4f, SlowAmount = 0.88f, SlowDuration = 5.0f, CritChance = 0.86f, Description = "적멸의 사신 여신 · 초고속 7연참 적멸 낫 + 둔화 88% + 치명 86%" },
            ["radiant_wave_apollo"] = new UnitDef { Id = "radiant_wave_apollo", Name = "광랑의 아폴론", Tier = UnitTier.Mystic, Damage = 7200, FireRate = 3.10f, Range = 10.2f, Color = Hex("#22d3ee"), ProjKind = ProjectileKind.KingShot, MultiCount = 7, SplashRadius = 3.6f, SlowAmount = 0.88f, SlowDuration = 5.2f, CritChance = 0.86f, Description = "광랑의 태양 해신궁 · 전 맵 7연발 일식 광랑 시위 + 둔화 88% + 치명 86%" },
            ["origin_sword_god"] = new UnitDef { Id = "origin_sword_god", Name = "귀원검신", Tier = UnitTier.Mystic, Damage = 7050, FireRate = 3.20f, Range = 9.5f, Color = Hex("#dc2626"), ProjKind = ProjectileKind.Arcane, MultiCount = 7, SplashRadius = 3.6f, SlowAmount = 0.89f, SlowDuration = 5.2f, CritChance = 0.86f, Description = "귀원의 검신 · 7연속 흑백혈 태극검강 + 둔화 89% + 치명 86%" },
            ["hellfire_kairos"] = new UnitDef { Id = "hellfire_kairos", Name = "업화의 카이로스", Tier = UnitTier.Mystic, Damage = 7150, FireRate = 2.95f, Range = 9.6f, Color = Hex("#dc2626"), ProjKind = ProjectileKind.Dragon, MultiCount = 7, SplashRadius = 3.7f, SlowAmount = 0.89f, SlowDuration = 5.2f, CritChance = 0.85f, Description = "업화의 용왕 · 7대상 업화 폭발 + 둔화 89% + 주변 3×3 강화 버프(공+68%·속+48%·치+30%)" },

            // Divine (신성) - Out-of-spec supreme god tier (signature colors match each sprite's contrast)
            ["god_elperto"] = new UnitDef { Id = "god_elperto", Name = "신 엘페르토", Tier = UnitTier.Divine, Damage = 15000, FireRate = 3.50f, Range = 10.5f, Color = Hex("#22d3ee"), ProjKind = ProjectileKind.Tempest, MultiCount = 6, ChainCount = 14, SlowAmount = 0.92f, SlowDuration = 5.5f, SplashRadius = 4.2f, CritChance = 0.85f, Description = "규격 외 신성 · 전 맵 6대상 14연쇄 창세 신벌 + 치명 85%" },
            ["archangel_seraphim"] = new UnitDef { Id = "archangel_seraphim", Name = "대천사 세라핌", Tier = UnitTier.Divine, Damage = 16500, FireRate = 3.45f, Range = 10.6f, Color = Hex("#be123c"), ProjKind = ProjectileKind.Judgment, MultiCount = 7, SplashRadius = 4.4f, SlowAmount = 0.93f, SlowDuration = 5.8f, CritChance = 0.88f, Description = "규격 외 대천사 · 7대상 천상 신창 심판 + 둔화 93%" },
            ["winter_dream_aria"] = new UnitDef { Id = "winter_dream_aria", Name = "겨울과 꿈의 아리아", Tier = UnitTier.Divine, Damage = 15800, FireRate = 3.55f, Range = 10.8f, Color = Hex("#67e8f9"), ProjKind = ProjectileKind.Tempest, MultiCount = 7, ChainCount = 15, SplashRadius = 4.5f, SlowAmount = 0.94f, SlowDuration = 6.0f, CritChance = 0.90f, Description = "규격 외 신성 · 7대상 15연쇄 몽환빙결 94% + 주변 3×3 버프(공+90%·속+120%·치+65%)" },
            ["twilight_azrael"] = new UnitDef { Id = "twilight_azrael", Name = "황혼과 종언의 아즈라엘", Tier = UnitTier.Divine, Damage = 14800, FireRate = 4.20f, Range = 10.4f, Color = Hex("#f97316"), ProjKind = ProjectileKind.Shuriken, MultiCount = 8, SplashRadius = 4.4f, SlowAmount = 0.94f, SlowDuration = 6.0f, CritChance = 0.92f, Description = "규격 외 신성 · 초고속 8연참 황혼 적멸 낫 + 둔화 94% + 치명 92%" },
            ["celestial_god_apollo"] = new UnitDef { Id = "celestial_god_apollo", Name = "천궁신 아폴론", Tier = UnitTier.Divine, Damage = 17200, FireRate = 3.50f, Range = 11.4f, Color = Hex("#fbbf24"), ProjKind = ProjectileKind.KingShot, MultiCount = 8, SplashRadius = 4.5f, SlowAmount = 0.93f, SlowDuration = 5.8f, CritChance = 0.92f, Description = "규격 외 신성 · 전 맵 8연발 천궁 성좌시위 + 둔화 93% + 치명 92%" },
            ["supreme_wuji_sword_god"] = new UnitDef { Id = "supreme_wuji_sword_god", Name = "무극신검천존", Tier = UnitTier.Divine, Damage = 17800, FireRate = 3.65f, Range = 10.6f, Color = Hex("#dc2626"), ProjKind = ProjectileKind.Arcane, MultiCount = 8, SplashRadius = 4.6f, SlowAmount = 0.94f, SlowDuration = 6.0f, CritChance = 0.93f, Description = "규격 외 신성 · 전 맵 8연참 무극용검 흑적신뇌 + 둔화 94% + 치명 93%" },
            ["crimson_ruin_kairos"] = new UnitDef { Id = "crimson_ruin_kairos", Name = "홍련과 멸세의 카이로스", Tier = UnitTier.Divine, Damage = 17600, FireRate = 3.55f, Range = 10.8f, Color = Hex("#ef4444"), ProjKind = ProjectileKind.Dragon, MultiCount = 8, SplashRadius = 4.6f, SlowAmount = 0.94f, SlowDuration = 6.0f, CritChance = 0.93f, Description = "규격 외 신성 · 8대상 홍련 멸세염 + 둔화 94% + 주변 3×3 버프(공+95%·속+65%·치+42%)" },
        };

        public static readonly Dictionary<UnitTier, List<string>> UnitsByTier = new()
        {
            { UnitTier.Common, new List<string> { "knight", "archer", "shieldbearer", "militia", "slinger", "acolyte" } },
            { UnitTier.Uncommon, new List<string> { "apprentice", "spearman", "scout", "crossbowman", "healer" } },
            { UnitTier.Rare, new List<string> { "pyromancer", "cryomancer", "rogue", "paladin", "cleric", "spellblade" } },
            { UnitTier.Epic, new List<string> { "storm_mage", "sniper", "assassin", "cannon", "bard", "berserker" } },
            { UnitTier.Legend, new List<string> { "archmage", "dragon_slayer", "inquisitor", "high_priest", "arc_ranger", "sword_saint" } },
            { UnitTier.Mythic, new List<string> { "dragon_knight", "tempest_sage", "deadeye_king", "shadow_phantom", "holy_lance_inquisitor", "light_phalanx", "cannon_lancer", "demon_blade", "emperor_blade", "silver_cantor" } },
            { UnitTier.Transcendent, new List<string> { "elperto", "dragonbane_knight", "poseidon", "celestial_sniper", "phantom_reaper", "seraphim", "frost_saint", "wuji_sword_emperor" } },
            { UnitTier.Immortal, new List<string> { "starlight_elperto", "celestial_apollo", "ascended_seraphim", "nightmare_reaper", "dragon_sovereign", "eternal_frost_saint", "peerless_sword_master" } },
            { UnitTier.Eternal, new List<string> { "genesis_elperto", "celestial_sea_seraphim", "solar_tidal_archer", "sacred_flame_kairos", "absolute_zero_aria", "azrael_of_the_end", "myriad_sword_sovereign" } },
            { UnitTier.Mystic, new List<string> { "nirvana_elperto", "benevolent_seraphim", "hymn_frost_aria", "annihilation_azrael", "radiant_wave_apollo", "origin_sword_god", "hellfire_kairos" } },
            { UnitTier.Divine, new List<string> { "god_elperto", "archangel_seraphim", "winter_dream_aria", "twilight_azrael", "celestial_god_apollo", "supreme_wuji_sword_god", "crimson_ruin_kairos" } },
        };

        public static readonly List<MythicRecipe> MythicRecipes = new()
        {
            // Uncommon (고급) - crafted from Common (일반)
            new MythicRecipe { ResultId = "apprentice", MaterialIds = new[] { "acolyte", "slinger" } },
            new MythicRecipe { ResultId = "spearman", MaterialIds = new[] { "knight", "militia" } },
            new MythicRecipe { ResultId = "scout", MaterialIds = new[] { "archer", "militia" } },
            new MythicRecipe { ResultId = "crossbowman", MaterialIds = new[] { "archer", "slinger" } },
            new MythicRecipe { ResultId = "healer", MaterialIds = new[] { "acolyte", "shieldbearer" } },

            // Rare (희귀) - crafted from Uncommon / Common
            new MythicRecipe { ResultId = "pyromancer", MaterialIds = new[] { "apprentice", "slinger" } },
            new MythicRecipe { ResultId = "cryomancer", MaterialIds = new[] { "apprentice", "healer" } },
            new MythicRecipe { ResultId = "rogue", MaterialIds = new[] { "scout", "crossbowman" } },
            new MythicRecipe { ResultId = "paladin", MaterialIds = new[] { "knight", "healer" } },
            new MythicRecipe { ResultId = "cleric", MaterialIds = new[] { "healer", "acolyte" } },
            new MythicRecipe { ResultId = "spellblade", MaterialIds = new[] { "apprentice", "spearman" } },

            // Epic (영웅) - crafted from Rare / Uncommon
            new MythicRecipe { ResultId = "storm_mage", MaterialIds = new[] { "pyromancer", "cryomancer" } },
            new MythicRecipe { ResultId = "sniper", MaterialIds = new[] { "rogue", "crossbowman" } },
            new MythicRecipe { ResultId = "assassin", MaterialIds = new[] { "rogue", "spellblade" } },
            new MythicRecipe { ResultId = "cannon", MaterialIds = new[] { "pyromancer", "crossbowman" } },
            new MythicRecipe { ResultId = "bard", MaterialIds = new[] { "cleric", "cryomancer" } },
            new MythicRecipe { ResultId = "berserker", MaterialIds = new[] { "paladin", "pyromancer" } },

            // Legend (전설) - crafted from Epic / Rare / Uncommon
            new MythicRecipe { ResultId = "archmage", MaterialIds = new[] { "storm_mage", "bard", "pyromancer" } },
            new MythicRecipe { ResultId = "dragon_slayer", MaterialIds = new[] { "berserker", "cannon", "paladin" } },
            new MythicRecipe { ResultId = "inquisitor", MaterialIds = new[] { "storm_mage", "paladin", "cleric" } },
            new MythicRecipe { ResultId = "high_priest", MaterialIds = new[] { "bard", "cleric", "healer" } },
            new MythicRecipe { ResultId = "arc_ranger", MaterialIds = new[] { "sniper", "assassin", "scout" } },
            new MythicRecipe { ResultId = "sword_saint", MaterialIds = new[] { "assassin", "berserker", "spellblade" } },

            // Mythic ~ Divine (신화 ~ 신성)
            new MythicRecipe { ResultId = "dragon_knight", MaterialIds = new[] { "knight", "spearman", "dragon_slayer" } },
            new MythicRecipe { ResultId = "tempest_sage", MaterialIds = new[] { "pyromancer", "cryomancer", "storm_mage" } },
            new MythicRecipe { ResultId = "deadeye_king", MaterialIds = new[] { "archer", "rogue", "sniper" } },
            new MythicRecipe { ResultId = "elperto", MaterialIds = new[] { "tempest_sage", "archmage", "dragon_slayer" } },
            new MythicRecipe { ResultId = "dragonbane_knight", MaterialIds = new[] { "dragon_knight", "dragon_slayer", "dragon_slayer" } },
            new MythicRecipe { ResultId = "dragon_sovereign", MaterialIds = new[] { "dragonbane_knight", "dragon_knight", "arc_ranger", "dragon_slayer", "bard" } },
            new MythicRecipe { ResultId = "sacred_flame_kairos", MaterialIds = new[] { "dragon_sovereign", "dragonbane_knight", "poseidon", "celestial_sniper", "light_phalanx", "inquisitor" } },
            new MythicRecipe { ResultId = "hellfire_kairos", MaterialIds = new[] { "sacred_flame_kairos", "dragon_sovereign", "dragonbane_knight", "dragon_knight", "dragon_slayer", "pyromancer" }, HiddenIndices = new[] { 4, 5 } },
            new MythicRecipe { ResultId = "shadow_phantom", MaterialIds = new[] { "assassin", "assassin", "rogue" } },
            new MythicRecipe { ResultId = "holy_lance_inquisitor", MaterialIds = new[] { "inquisitor", "spearman", "knight", "paladin" } },
            new MythicRecipe { ResultId = "light_phalanx", MaterialIds = new[] { "shieldbearer", "spearman", "cleric", "inquisitor" } },
            new MythicRecipe { ResultId = "seraphim", MaterialIds = new[] { "light_phalanx", "high_priest", "high_priest", "paladin" } },
            new MythicRecipe { ResultId = "ascended_seraphim", MaterialIds = new[] { "seraphim", "holy_lance_inquisitor", "inquisitor", "paladin", "knight" } },
            new MythicRecipe { ResultId = "celestial_sea_seraphim", MaterialIds = new[] { "ascended_seraphim", "light_phalanx", "light_phalanx", "inquisitor", "inquisitor", "poseidon", "dragon_knight" } },
            new MythicRecipe { ResultId = "poseidon", MaterialIds = new[] { "holy_lance_inquisitor", "archmage", "archmage", "storm_mage" } },
            new MythicRecipe { ResultId = "cannon_lancer", MaterialIds = new[] { "cannon", "cannon", "spearman" } },
            new MythicRecipe { ResultId = "demon_blade", MaterialIds = new[] { "sword_saint", "berserker", "spellblade", "rogue", "scout" } },
            new MythicRecipe { ResultId = "emperor_blade", MaterialIds = new[] { "militia", "spellblade", "berserker", "scout", "sword_saint" } },
            new MythicRecipe { ResultId = "wuji_sword_emperor", MaterialIds = new[] { "emperor_blade", "demon_blade", "spellblade", "sword_saint" } },
            new MythicRecipe { ResultId = "peerless_sword_master", MaterialIds = new[] { "wuji_sword_emperor", "emperor_blade", "sword_saint", "sword_saint", "berserker", "scout" } },
            new MythicRecipe { ResultId = "myriad_sword_sovereign", MaterialIds = new[] { "peerless_sword_master", "wuji_sword_emperor", "demon_blade", "emperor_blade", "spellblade" } },
            new MythicRecipe { ResultId = "origin_sword_god", MaterialIds = new[] { "myriad_sword_sovereign", "peerless_sword_master", "wuji_sword_emperor", "emperor_blade", "sword_saint", "demon_blade" }, HiddenIndices = new[] { 3, 4, 5 } },
            new MythicRecipe { ResultId = "silver_cantor", MaterialIds = new[] { "high_priest", "bard", "cryomancer", "cleric", "acolyte" } },
            new MythicRecipe { ResultId = "frost_saint", MaterialIds = new[] { "silver_cantor", "bard", "bard", "high_priest", "cleric", "healer" } },
            new MythicRecipe { ResultId = "eternal_frost_saint", MaterialIds = new[] { "frost_saint", "silver_cantor", "bard", "cleric", "cryomancer", "cryomancer", "high_priest", "sword_saint" } },
            new MythicRecipe { ResultId = "absolute_zero_aria", MaterialIds = new[] { "eternal_frost_saint", "frost_saint", "silver_cantor", "silver_cantor", "high_priest", "cleric", "archmage" } },
            new MythicRecipe { ResultId = "hymn_frost_aria", MaterialIds = new[] { "absolute_zero_aria", "eternal_frost_saint", "frost_saint", "silver_cantor", "silver_cantor", "high_priest", "cleric", "archmage" }, HiddenIndices = new[] { 5, 6, 7 } },
            new MythicRecipe { ResultId = "celestial_sniper", MaterialIds = new[] { "cannon_lancer", "deadeye_king", "archer" } },
            new MythicRecipe { ResultId = "celestial_apollo", MaterialIds = new[] { "celestial_sniper", "deadeye_king", "deadeye_king" } },
            new MythicRecipe { ResultId = "solar_tidal_archer", MaterialIds = new[] { "celestial_apollo", "poseidon", "celestial_sniper", "arc_ranger", "bard" } },
            new MythicRecipe { ResultId = "radiant_wave_apollo", MaterialIds = new[] { "solar_tidal_archer", "celestial_apollo", "poseidon", "deadeye_king", "deadeye_king", "cannon_lancer", "arc_ranger" }, HiddenIndices = new[] { 5, 6 } },
            new MythicRecipe { ResultId = "starlight_elperto", MaterialIds = new[] { "elperto", "tempest_sage", "tempest_sage", "archmage", "pyromancer", "cryomancer", "storm_mage" } },
            new MythicRecipe { ResultId = "phantom_reaper", MaterialIds = new[] { "shadow_phantom", "assassin", "rogue", "rogue" } },
            new MythicRecipe { ResultId = "nightmare_reaper", MaterialIds = new[] { "phantom_reaper", "shadow_phantom", "shadow_phantom", "assassin", "rogue" } },
            new MythicRecipe { ResultId = "azrael_of_the_end", MaterialIds = new[] { "nightmare_reaper", "phantom_reaper", "demon_blade", "demon_blade", "shadow_phantom", "sword_saint", "assassin" } },
            new MythicRecipe { ResultId = "annihilation_azrael", MaterialIds = new[] { "azrael_of_the_end", "nightmare_reaper", "phantom_reaper", "demon_blade", "demon_blade", "shadow_phantom", "sword_saint" }, HiddenIndices = new[] { 5, 6 } },
            new MythicRecipe { ResultId = "genesis_elperto", MaterialIds = new[] { "starlight_elperto", "elperto", "elperto", "archmage", "dragon_slayer", "inquisitor", "tempest_sage" } },
            new MythicRecipe { ResultId = "nirvana_elperto", MaterialIds = new[] { "genesis_elperto", "starlight_elperto", "elperto", "shadow_phantom", "archmage", "inquisitor" }, HiddenIndices = new[] { 4, 5 } },
            new MythicRecipe { ResultId = "benevolent_seraphim", MaterialIds = new[] { "celestial_sea_seraphim", "holy_lance_inquisitor", "holy_lance_inquisitor", "celestial_apollo", "high_priest", "seraphim" }, HiddenIndices = new[] { 3, 4, 5 } },
            new MythicRecipe { ResultId = "god_elperto", MaterialIds = new[] { "nirvana_elperto", "genesis_elperto", "starlight_elperto", "elperto", "inquisitor", "dragonbane_knight", "phantom_reaper" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "archangel_seraphim", MaterialIds = new[] { "benevolent_seraphim", "ascended_seraphim", "ascended_seraphim", "seraphim", "knight", "paladin", "cleric", "light_phalanx", "inquisitor", "high_priest" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "winter_dream_aria", MaterialIds = new[] { "hymn_frost_aria", "absolute_zero_aria", "eternal_frost_saint", "frost_saint", "silver_cantor", "silver_cantor", "high_priest", "archmage", "bard" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "twilight_azrael", MaterialIds = new[] { "annihilation_azrael", "azrael_of_the_end", "nightmare_reaper", "phantom_reaper", "demon_blade", "demon_blade", "shadow_phantom", "sword_saint", "assassin" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "celestial_god_apollo", MaterialIds = new[] { "radiant_wave_apollo", "solar_tidal_archer", "celestial_apollo", "celestial_sniper", "poseidon", "deadeye_king", "cannon_lancer", "arc_ranger", "sniper" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "supreme_wuji_sword_god", MaterialIds = new[] { "origin_sword_god", "myriad_sword_sovereign", "peerless_sword_master", "wuji_sword_emperor", "emperor_blade", "sword_saint", "spellblade", "berserker", "militia" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, HiddenRevealCost = 1000 },
            new MythicRecipe { ResultId = "crimson_ruin_kairos", MaterialIds = new[] { "hellfire_kairos", "sacred_flame_kairos", "dragon_sovereign", "dragonbane_knight", "dragon_knight", "dragon_slayer", "poseidon", "berserker", "pyromancer" }, HiddenIndices = new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, HiddenRevealCost = 1000 },
        };

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var col)) return col;
            return Color.white;
        }
    }
}
