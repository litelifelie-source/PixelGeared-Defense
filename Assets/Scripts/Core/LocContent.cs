using System.Collections.Generic;

namespace PixelRandomDefense
{
    public static class LocContent
    {
        private static readonly Dictionary<UnitTier, (string En, string Ja, string Zh)> Tiers = new()
        {
            { UnitTier.Common,       ("Common",       "一般", "普通") },
            { UnitTier.Uncommon,     ("Uncommon",     "高級", "高级") },
            { UnitTier.Rare,         ("Rare",         "希少", "稀有") },
            { UnitTier.Epic,         ("Epic",         "英雄", "史诗") },
            { UnitTier.Legend,       ("Legend",       "伝説", "传说") },
            { UnitTier.Mythic,       ("Mythic",       "神話", "神话") },
            { UnitTier.Transcendent, ("Transcendent", "超越", "超越") },
            { UnitTier.Immortal,     ("Immortal",     "不滅", "不朽") },
            { UnitTier.Eternal,      ("Eternal",      "永遠", "永恒") },
            { UnitTier.Mystic,       ("Mystic",       "神秘", "神秘") },
            { UnitTier.Divine,       ("Divine",       "神性", "神圣") },
        };

        private static readonly (string En, string Ja, string Zh)[] Diffs =
        {
            ("Normal",       "ノーマル",   "普通"),
            ("Hard",         "ハード",     "困难"),
            ("Nightmare",    "ナイトメア", "噩梦"),
            ("Hell",         "ヘル",       "地狱"),
            ("Torment",      "トーメント", "折磨"),
            ("Mythic",       "神話",       "神话"),
            ("Transcendent", "超越",       "超越"),
            ("Immortal",     "不滅",       "不朽"),
            ("Eternal",      "永遠",       "永恒"),
            ("Divine",       "神性",       "神圣"),
        };

        private static readonly (string En, string Ja, string Zh)[] Bosses =
        {
            ("King Slime",             "キングスライム",     "史莱姆王"),
            ("Goblin King",            "ゴブリンキング",     "哥布林王"),
            ("Skeleton Lord",          "スケルトンロード",   "骷髅领主"),
            ("Orc Warchief",           "オーク大族長",       "兽人大酋长"),
            ("Dark Knight Captain",    "暗黒騎士団長",       "暗黑骑士团长"),
            ("Frost Lich King",        "氷結の死霊王",       "冰霜死灵王"),
            ("Infernal Warlord",       "地獄の戦争君主",     "地狱战争领主"),
            ("Void Dark Knight",       "虚空の黒魔騎士",     "虚空黑魔骑士"),
            ("Abyssal Archdemon",      "深淵の大魔王",       "深渊大魔王"),
            ("Ancient Rune Golem",     "古代ルーンゴーレム王","远古符文魔像王"),
            ("Frost Colossus King",    "霜の巨神王",         "寒霜巨神王"),
            ("Flame Adjudicator",      "火炎の審判者",       "烈焰审判者"),
            ("Twilight Lich Emperor",  "黄昏の死霊大帝",     "黄昏死灵大帝"),
            ("Lord of the Abyss",      "深淵の君主",         "深渊君主"),
            ("Void Breaker",           "虚空の破砕者",       "虚空粉碎者"),
            ("Immortal Tyrant",        "不滅の暴君",         "不朽暴君"),
            ("Eternal Rune Emperor",   "永遠のルーン皇帝",   "永恒符文皇帝"),
            ("Mystic World Eater",     "神秘の世界捕食者",   "神秘噬界者"),
            ("Transcendent Ruin God",  "超越の破滅神",       "超越破灭神"),
            ("Divine Destroyer",       "神性の破壊神",       "神圣破坏神"),
            ("Hellfire Warden",        "地獄火の番人",       "地狱火守卫"),
            ("Bloodmoon Sword Emperor","血月の剣帝",         "血月剑帝"),
            ("Nether Golem Emperor",   "黄泉のゴーレム帝",   "黄泉魔像帝"),
            ("Blackflame Lich Lord",   "黒炎の死霊君",       "黑焰死灵君"),
            ("Purgatory Overlord",     "煉獄の大君主",       "炼狱大君主"),
            ("Abyssal Leviathan",      "深海のリヴァイアサン","深海利维坦"),
            ("Annihilation Knight King","寂滅の騎士王",      "寂灭骑士王"),
            ("Thunder Executioner",    "雷電の執行者",       "雷电处刑者"),
            ("Chaos God of War",       "混沌の戦争神",       "混沌战神"),
            ("Archfiend of Agony",     "苦痛の大魔神",       "痛苦大魔神"),
            ("Nebula Colossus",        "星雲の巨神兵",       "星云巨神兵"),
            ("Glacier Astral King",    "氷河の星座王",       "冰川星宿王"),
            ("Crimson Beast Sovereign","紅蓮の覇王獣",       "红莲霸王兽"),
            ("Obsidian Judgment God",  "漆黒の審判神",       "漆黑审判神"),
            ("Mythic Genesis Beast",   "神話の創世獣",       "神话创世兽"),
            ("Rift Sovereign",         "次元の亀裂王",       "次元裂隙王"),
            ("Primordial Titan God",   "太初の巨岩神",       "太初巨岩神"),
            ("Void Reaper King",       "虚空の死神王",       "虚空死神王"),
            ("Radiant Flame Deity",    "光輝の聖炎神",       "光辉圣炎神"),
            ("Transcendent Doom Wyrm", "超越の終末竜",       "超越终末龙"),
            ("Samsara Lich Emperor",   "輪廻の死霊皇",       "轮回死灵皇"),
            ("Crimson Undying King",   "赤血の不死王",       "赤血不死王"),
            ("Immortal Blade Emperor", "不滅の聖剣皇",       "不朽圣剑皇"),
            ("Scarlet Ruin Emperor",   "真紅の破滅帝",       "真红破灭帝"),
            ("Immortal Elder God",     "不滅の太古神",       "不朽太古神"),
            ("Guardian of Time",       "時間の守護神",       "时间守护神"),
            ("Galaxy Devourer",        "銀河の捕食者",       "银河吞噬者"),
            ("Sky Abyss Emperor",      "蒼穹の深淵皇",       "苍穹深渊皇"),
            ("Astral Absolute",        "星座の絶対者",       "星宿绝对者"),
            ("Eternal Creator God",    "永遠の創造神",       "永恒创造神"),
            ("Twilight End Deity",     "黄昏の終焉神",       "黄昏终焉神"),
            ("Eternal Frost Empress",  "永氷の女帝神",       "永冰女帝神"),
            ("Divine Myriad Emperor",  "万剣の神性皇",       "万剑神圣皇"),
            ("Celestial Radiance King","天弓の聖光帝",       "天穹圣光帝"),
            ("God of Absolute Wuji",   "絶対無極の神",       "绝对无极之神"),
        };

        private static readonly Dictionary<string, (string En, string Ja, string Zh)> Ores = new()
        {
            { "ore_iron",      ("Iron Ore",      "鉄鉱石",       "铁矿石") },
            { "ore_copper",    ("Copper Ore",    "銅鉱石",       "铜矿石") },
            { "ore_silver",    ("Silver Ore",    "銀鉱石",       "银矿石") },
            { "ore_gold",      ("Gold Ore",      "金鉱石",       "黄金矿") },
            { "ore_emerald",   ("Emerald",       "エメラルド",   "绿宝石") },
            { "ore_sapphire",  ("Sapphire",      "サファイア",   "蓝宝石") },
            { "ore_ruby",      ("Ruby Ore",      "ルビー鉱石",   "红宝石") },
            { "ore_amethyst",  ("Amethyst",      "アメジスト",   "紫水晶") },
            { "ore_mythril",   ("Mythril",       "ミスリル",     "秘银矿") },
            { "ore_celestial", ("Starlight Ore", "星座鉱石",     "星辰矿") },
        };

        private static readonly Dictionary<string, (string En, string Ja, string Zh)> Bounties = new()
        {
            { "bounty_goblin",          ("Wanted: Goblin",          "賞金首ゴブリン",       "通缉: 哥布林") },
            { "bounty_skeleton",        ("Wanted: Skeleton Knight", "賞金首骸骨騎士",       "通缉: 骷髅骑士") },
            { "bounty_orc",             ("Wanted: Orc Raider",      "賞金首オーク略奪者",   "通缉: 兽人掠夺者") },
            { "bounty_dark_knight",     ("S-Class: Dark Knight",    "特級手配: 黒騎士",     "特级通缉: 黑骑士") },
            { "bounty_abyss_warden",    ("High Bounty: Abyss Warden","指名手配: 深淵の番人","重金通缉: 深渊守卫") },
            { "bounty_crimson_warlord", ("Disaster: Crimson Lord",  "災厄手配: 血炎君主",   "灾厄通缉: 血焰君主") },
            { "bounty_chaos_overlord",  ("Mythic: Chaos Overlord",  "神話手配: 混沌魔王",   "神话通缉: 混沌魔王") },
        };

        private static readonly Dictionary<string, (string En, string Ja, string Zh)> Gears = new()
        {
            { "강철 대검",     ("Steel Greatsword", "鋼の大剣",       "精钢大剑") },
            { "질풍 단검",     ("Gale Dagger",      "疾風の短剣",     "疾风短剑") },
            { "암살자의 비수", ("Assassin Blade",   "暗殺者の匕首",   "刺客匕首") },
            { "룬 블레이드",   ("Rune Blade",       "ルーンブレード", "符文之刃") },
            { "용멸의 창",     ("Dragonbane Spear", "竜滅の槍",       "灭龙之枪") },
            { "성창 심판검",   ("Judgment Lance",   "聖槍審判剣",     "圣枪审判剑") },
            { "가죽 전투복",   ("Leather Armor",    "革の戦闘服",     "皮质战甲") },
            { "기사의 판금갑", ("Knight Plate",     "騎士の板金鎧",   "骑士板甲") },
            { "그림자 망토",   ("Shadow Cloak",     "影のマント",     "暗影披风") },
            { "수호자의 흉갑", ("Guardian Mail",    "守護者の胸甲",   "守护者胸甲") },
            { "발키리 윙아머", ("Valkyrie Armor",   "戦乙女の翼鎧",   "女武神翼甲") },
            { "천상의 성갑",   ("Celestial Armor",  "天上の聖鎧",     "天界圣甲") },
            { "청동 부적",     ("Bronze Charm",     "青銅の護符",     "青铜护符") },
            { "루비 목걸이",   ("Ruby Necklace",    "ルビーの首飾り", "红宝石项链") },
            { "바람의 귀걸이", ("Wind Earrings",    "風の耳飾り",     "疾风耳环") },
            { "비전의 반지",   ("Arcane Ring",      "秘術の指輪",     "奥术之戒") },
            { "별빛 브로치",   ("Starlight Brooch", "星光のブローチ", "星光胸针") },
            { "황제의 왕관",   ("Emperor Crown",    "皇帝の王冠",     "帝王之冠") },
        };

        public static string GetTier(UnitTier t, GameLang lang)
        {
            if (!Tiers.TryGetValue(t, out var v)) return t.ToString();
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => t.ToString() };
        }

        public static string GetDiff(int idx, GameLang lang, string fallback)
        {
            if (idx < 0 || idx >= Diffs.Length) return fallback;
            var v = Diffs[idx];
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => fallback };
        }

        public static string GetBoss(int idx, GameLang lang, string fallback)
        {
            if (idx < 0 || idx >= Bosses.Length) return fallback;
            var v = Bosses[idx];
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => fallback };
        }

        public static string GetOre(string spriteId, GameLang lang, string fallback)
        {
            if (!Ores.TryGetValue(spriteId, out var v)) return fallback;
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => fallback };
        }

        public static string GetBounty(string id, GameLang lang, string fallback)
        {
            if (!Bounties.TryGetValue(id, out var v)) return fallback;
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => fallback };
        }

        public static string GetGearBase(string koName, GameLang lang)
        {
            if (!Gears.TryGetValue(koName, out var v)) return koName;
            return lang switch { GameLang.En => v.En, GameLang.Ja => v.Ja, GameLang.Zh => v.Zh, _ => koName };
        }
    }
}
