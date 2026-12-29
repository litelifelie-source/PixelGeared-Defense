using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class BlessingDef
    {
        public string Id;
        public string Tag;          // Short ASCII badge (works cleanly in all 4 Noto fonts)
        public string AccentHex;
        public string BgHex;
        public bool IsOneShot;      // Triggers reward once on first assembly onto Gear Board
        public Vector2Int[] Shape;  // 4~5 cell polyomino shape normalized to min (0,0)
        public string NameKo, NameEn, NameJa, NameZh;
        public string DescKo, DescEn, DescJa, DescZh;

        public string GetName() => Loc.Text(NameKo, NameEn, NameJa, NameZh);
        public string GetDesc(int wave)
        {
            string fmt = Loc.Text(DescKo, DescEn, DescJa, DescZh);
            int goldAmt = 300 + wave * 60;
            int gemAmt = 10 + wave / 5;
            return string.Format(fmt, goldAmt, gemAmt);
        }
        public Color Accent => GameData.Hex(AccentHex);
        public Color CardBg => GameData.Hex(BgHex);
    }

    public class GearInstance
    {
        public int Uid;
        public BlessingDef Def;
        public int WaveAcquired;
        public bool IsPlaced;
        public int GridX;
        public int GridY;
        public int Rotation; // 0..3 (90 deg CW steps)
        public bool OneShotClaimed;
    }

    public static class BlessingSystem
    {
        public const int GearBoardCols = 8;
        public const int GearBoardRows = 6;
        public const int TotalGearBoardSlots = GearBoardCols * GearBoardRows; // 48
        public const int InitialUnlockedGearSlots = 12; // Central 4x3 block

        // Deterministic unlock order: first 12 are the central 4x3 block, then spiral outward per Boss kill
        public static readonly Vector2Int[] GearUnlockOrder = BuildUnlockOrder();

        private static Vector2Int[] BuildUnlockOrder()
        {
            var start = new List<Vector2Int>();
            var rest = new List<Vector2Int>();
            for (int y = 0; y < GearBoardRows; y++)
            {
                for (int x = 0; x < GearBoardCols; x++)
                {
                    if (x >= 2 && x <= 5 && y >= 1 && y <= 3)
                        start.Add(new Vector2Int(x, y));
                    else
                        rest.Add(new Vector2Int(x, y));
                }
            }
            rest.Sort((a, b) =>
            {
                float da = (a.x - 3.5f) * (a.x - 3.5f) + (a.y - 2.0f) * (a.y - 2.0f);
                float db = (b.x - 3.5f) * (b.x - 3.5f) + (b.y - 2.0f) * (b.y - 2.0f);
                int cmp = da.CompareTo(db);
                if (cmp != 0) return cmp;
                return a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x);
            });
            start.AddRange(rest);
            return start.ToArray();
        }

        public static Vector2Int[] GetRotatedShape(Vector2Int[] baseShape, int rotation)
        {
            int rot = ((rotation % 4) + 4) % 4;
            var res = new Vector2Int[baseShape.Length];
            int minX = int.MaxValue;
            int minY = int.MaxValue;
            for (int i = 0; i < baseShape.Length; i++)
            {
                int x = baseShape[i].x;
                int y = baseShape[i].y;
                for (int r = 0; r < rot; r++)
                {
                    int nx = y;
                    int ny = -x;
                    x = nx;
                    y = ny;
                }
                res[i] = new Vector2Int(x, y);
                if (x < minX) minX = x;
                if (y < minY) minY = y;
            }
            for (int i = 0; i < res.Length; i++)
                res[i] = new Vector2Int(res[i].x - minX, res[i].y - minY);
            return res;
        }

        public static readonly BlessingDef[] Pool =
        {
            new()
            {
                Id = "atk_boost", Tag = "ATK", AccentHex = "#f87171", BgHex = "#2a1218",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(1,1) }, // 4 (T)
                NameKo = "전쟁의 맹세", NameEn = "Oath of War", NameJa = "戦いの誓い", NameZh = "战争誓言",
                DescKo = "모든 유닛 공격력 +25%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "All units ATK +25%\n(Active while assembled · Stacks)",
                DescJa = "全ユニット攻撃力 +25%\n(組立中発動 · 重複可)",
                DescZh = "全单位攻击力 +25%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "spd_boost", Tag = "SPD", AccentHex = "#38bdf8", BgHex = "#0f2233",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(3,0) }, // 4 (I)
                NameKo = "질풍의 가호", NameEn = "Gale Grace", NameJa = "疾風の加護", NameZh = "疾风之佑",
                DescKo = "모든 유닛 공격속도 +20%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "All units ATK SPD +20%\n(Active while assembled · Stacks)",
                DescJa = "全ユニット攻撃速度 +20%\n(組立中発動 · 重複可)",
                DescZh = "全单位攻速 +20%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "crit_boost", Tag = "CRIT", AccentHex = "#fde047", BgHex = "#2b240c",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) }, // 4 (O)
                NameKo = "매의 눈", NameEn = "Hawkeye", NameJa = "鷹の目", NameZh = "鹰眼",
                DescKo = "모든 유닛 치명타 확률 +12%\n(조립 시 발동 · 치명 1.8배)",
                DescEn = "All units Crit Chance +12%\n(Active while assembled · 1.8x)",
                DescJa = "全ユニット会心率 +12%\n(組立中発動 · 会心1.8倍)",
                DescZh = "全单位暴击率 +12%\n(装配后生效 · 1.8倍)",
            },
            new()
            {
                Id = "gold_rain", Tag = "GOLD", AccentHex = "#fbbf24", BgHex = "#2c200b", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(0,2), new Vector2Int(1,0) }, // 4 (L)
                NameKo = "황금의 비", NameEn = "Golden Rain", NameJa = "黄金の雨", NameZh = "黄金之雨",
                DescKo = "조립 시 즉시 골드 +{0}G 획득\n(발동과 동시에 소멸)",
                DescEn = "Gain +{0}G on assemble\n(Consumed on trigger)",
                DescJa = "組立で即 +{0}G 獲得\n(発動と同時に消滅)",
                DescZh = "装配立即 +{0}G\n(触发后同时消散)",
            },
            new()
            {
                Id = "gem_trove", Tag = "GEM", AccentHex = "#67e8f9", BgHex = "#0c262d", IsOneShot = true,
                Shape = new[] { new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(0,1), new Vector2Int(1,1) }, // 4 (S)
                NameKo = "별빛 보석함", NameEn = "Starlight Trove", NameJa = "星屑の宝石箱", NameZh = "星光宝箱",
                DescKo = "조립 시 즉시 젬 +{1}◆ 획득\n(발동과 동시에 소멸)",
                DescEn = "Gain +{1}◆ on assemble\n(Consumed on trigger)",
                DescJa = "組立で即 +{1}◆ 獲得\n(発動と同時に消滅)",
                DescZh = "装配立即 +{1}◆\n(触发后同时消散)",
            },
            new()
            {
                Id = "summon_discount", Tag = "COST", AccentHex = "#34d399", BgHex = "#0d2a20",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1), new Vector2Int(2,1) }, // 4 (Z)
                NameKo = "소환의 비전", NameEn = "Summon Pact", NameJa = "召喚の秘儀", NameZh = "召唤秘约",
                DescKo = "유닛 소환 골드 비용 -20%\n(조립 시 발동 · 최대 -60%)",
                DescEn = "Summon cost -20%\n(Active while assembled · max -60%)",
                DescJa = "ユニット召喚コスト -20%\n(組立中発動 · 最大-60%)",
                DescZh = "单位召唤费用 -20%\n(装配后生效 · 最高-60%)",
            },
            new()
            {
                Id = "bounty_master", Tag = "LOOT", AccentHex = "#fb923c", BgHex = "#2d1a0d",
                Shape = new[] { new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(1,2) }, // 5 (Plus)
                NameKo = "황금 수확", NameEn = "Golden Harvest", NameJa = "黄金の収穫", NameZh = "黄金丰收",
                DescKo = "모든 처치 골드 보상 +30%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "All Gold rewards +30%\n(Active while assembled · Stacks)",
                DescJa = "全撃破ゴールド報酬 +30%\n(組立中発動 · 重複可)",
                DescZh = "全部击杀金币奖励 +30%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "free_legend", Tag = "UNIT", AccentHex = "#facc15", BgHex = "#2c230a", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(2,1) }, // 5 (U)
                NameKo = "전설의 부름", NameEn = "Legend Call", NameJa = "伝説の呼び声", NameZh = "传说呼唤",
                DescKo = "조립 시 무작위 전설 유닛 8기\n(발동과 동시에 소멸)",
                DescEn = "Get 8 random Legends on assemble\n(Consumed on trigger)",
                DescJa = "組立で伝説ユニット8体獲得\n(発動と同時に消滅)",
                DescZh = "装配获得8名传说单位\n(触发后同时消散)",
            },
            new()
            {
                Id = "lucky_gear", Tag = "EQUIP", AccentHex = "#e879f9", BgHex = "#2a1230", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(0,2) }, // 5 (P)
                NameKo = "대장장이의 선물", NameEn = "Forgemaster Gift", NameJa = "鍛冶師の贈り物", NameZh = "铁匠赠礼",
                DescKo = "조립 시 영웅~신화 장비 3개\n(발동 후 소멸 · 만석 개당 +300G)",
                DescEn = "Get 3 Epic~Mythic equips\n(Consumed · +300G each if full)",
                DescJa = "組立で英雄〜神話装備3個\n(消滅 · 満員時1個+300G)",
                DescZh = "装配获得史诗~神话装备3件\n(消散 · 满包每件+300G)",
            },
            new()
            {
                Id = "benevolence", Tag = "MERCY", AccentHex = "#f9a8d4", BgHex = "#2f1428", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(0,2), new Vector2Int(0,3), new Vector2Int(1,0) }, // 5 (L5)
                NameKo = "자애", NameEn = "Benevolence", NameJa = "慈愛", NameZh = "慈爱",
                DescKo = "조립 시 [초월] 세라핌 1기 +500G\n(초과 시 +2000G · 소멸)",
                DescEn = "Get Transcendent Seraphim +500G\n(+2000G if full · Consumed)",
                DescJa = "[超越] セラフィム1体 +500G\n(満員時+2000G · 消滅)",
                DescZh = "[超越] 炽天使1名 +500G\n(满位+2000G · 消散)",
            },
            // --- 10 New Clever Gears (7 Passive + 3 One-Shot) ---
            new()
            {
                Id = "crit_dmg", Tag = "CDMG", AccentHex = "#fb7185", BgHex = "#2f111a",
                Shape = new[] { new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(1,2) }, // 5 (F5)
                NameKo = "파멸의 칼날", NameEn = "Executioner Edge", NameJa = "破滅の刃", NameZh = "破灭之刃",
                DescKo = "치명타 배율 +0.5배 (1.8배→2.3배)\n(조립 시 발동 · 중첩 가능)",
                DescEn = "Crit Damage +0.5x (base 1.8x)\n(Active while assembled · Stacks)",
                DescJa = "会心倍率 +0.5倍 (基本1.8倍)\n(組立中発動 · 重複可)",
                DescZh = "暴击倍率 +0.5倍 (基础1.8倍)\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "double_strike", Tag = "ECHO", AccentHex = "#a78bfa", BgHex = "#1d1433",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(1,2), new Vector2Int(2,2) }, // 5 (W5)
                NameKo = "쌍둥이 톱니", NameEn = "Twin Cog", NameJa = "双子の歯車", NameZh = "双子齿轮",
                DescKo = "기본 공격 시 18% 확률로 2연타\n(조립 시 발동 · 최대 54%)",
                DescEn = "18% chance to double-strike\n(Active while assembled · max 54%)",
                DescJa = "通常攻撃時 18%で2連撃\n(組立中発動 · 最大54%)",
                DescZh = "普攻18%概率触发二连击\n(装配后生效 · 最高54%)",
            },
            new()
            {
                Id = "lucky_summon", Tag = "LUCK", AccentHex = "#2dd4bf", BgHex = "#0c2926",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(3,0), new Vector2Int(1,1) }, // 5 (Y5)
                NameKo = "행운의 주사위", NameEn = "Lucky Die", NameJa = "幸運のダイス", NameZh = "幸运骰子",
                DescKo = "골드 소환: 전설+2%·영웅+6%·희귀+8%\n(조립 시 발동 · 최대 3중첩)",
                DescEn = "Summon odds: Leg+2/Epi+6/Rare+8%\n(Active while assembled · max 3)",
                DescJa = "召喚確率: 伝説+2·英雄+6·希少+8%\n(組立中発動 · 最大3重複)",
                DescZh = "召唤概率: 传说+2/史诗+6/稀有+8%\n(装配后生效 · 最高3层)",
            },
            new()
            {
                Id = "execute_mark", Tag = "EXEC", AccentHex = "#7dd3fc", BgHex = "#0e2436",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(0,1), new Vector2Int(0,2) }, // 5 (V5)
                NameKo = "처형인의 인장", NameEn = "Execution Seal", NameJa = "処刑人の印章", NameZh = "处刑之印",
                DescKo = "체력 35% 이하 대상 피해 +55%\n(보스·현상·광석 포함 · 중첩 가능)",
                DescEn = "DMG +55% vs targets ≤35% HP\n(Boss/Bounty/Ore · Stacks)",
                DescJa = "HP35%以下の敵へダメ +55%\n(ボス·賞金·鉱石含 · 重複可)",
                DescZh = "对生命≤35%目标伤害 +55%\n(含首领/通缉/矿石 · 可叠加)",
            },
            new()
            {
                Id = "boss_slayer", Tag = "BOSS", AccentHex = "#f97316", BgHex = "#2d160b",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(1,1), new Vector2Int(1,2) }, // 5 (T5)
                NameKo = "거인 사냥꾼", NameEn = "Giant Slayer", NameJa = "巨人狩り", NameZh = "巨人猎手",
                DescKo = "보스·현상범·광석 피해 +35%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "Boss/Bounty/Ore DMG +35%\n(Active while assembled · Stacks)",
                DescJa = "ボス·賞金·鉱石ダメ +35%\n(組立中発動 · 重複可)",
                DescZh = "首领/通缉/矿石伤害 +35%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "wave_interest", Tag = "BANK", AccentHex = "#eab308", BgHex = "#2b2109",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(3,1) }, // 5 (N5)
                NameKo = "황금 금고", NameEn = "Compound Vault", NameJa = "黄金の金庫", NameZh = "黄金金库",
                DescKo = "웨이브 종료 시 보유 골드 10% 이자\n(개당 최대 +1,000G · 중첩 가능)",
                DescEn = "10% Gold interest each wave\n(Cap +1,000G each · Stacks)",
                DescJa = "ウェーブ毎に所持金10%利子\n(1個最大+1,000G · 重複可)",
                DescZh = "每波结算获10%金币利息\n(单个上限+1,000G · 可叠加)",
            },
            new()
            {
                Id = "upgrade_discount", Tag = "UPG", AccentHex = "#94a3b8", BgHex = "#18202c",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1), new Vector2Int(1,2), new Vector2Int(2,2) }, // 5 (Z5)
                NameKo = "대장간의 풀무", NameEn = "Forge Bellows", NameJa = "鍛冶のふいご", NameZh = "铁匠风箱",
                DescKo = "강화·변환 골드 -15%\n(조립 시 발동 · 최대 -45%)",
                DescEn = "Upgrade/Swap Gold -15%\n(Active while assembled · max -45%)",
                DescJa = "強化·変換コスト -15%\n(組立中発動 · 最大-45%)",
                DescZh = "强化/转换金币 -15%\n(装配后生效 · 最高-45%)",
            },
            new()
            {
                Id = "expand_slots", Tag = "SLOT", AccentHex = "#4ade80", BgHex = "#0d291a", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(0,1) }, // 4 (J4)
                NameKo = "확장 톱니", NameEn = "Expansion Cog", NameJa = "拡張の歯車", NameZh = "扩展齿轮",
                DescKo = "조립 가능 기어칸 +6 영구 개방\n(초과 칸당 +250G · 소멸)",
                DescEn = "Unlock +6 Gear Slots permanently\n(+250G/overflow · Consumed)",
                DescJa = "組立枠を永久に +6 拡張\n(超過枠+250G · 消滅)",
                DescZh = "永久解锁 +6 齿轮格\n(溢出每格+250G · 消散)",
            },
            new()
            {
                Id = "all_upgrade", Tag = "UPG+", AccentHex = "#c084fc", BgHex = "#241433", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(1,2) }, // 5 (P5m)
                NameKo = "장인의 비약", NameEn = "Master Elixir", NameJa = "匠の霊薬", NameZh = "匠师灵药",
                DescKo = "모든 공격력 강화(일반~신성) +3Lv\n(발동과 동시에 소멸)",
                DescEn = "All ATK Upgrades +3 Lv instantly\n(Consumed on trigger)",
                DescJa = "全攻撃力強化(一般〜神性) +3Lv\n(発動と同時に消滅)",
                DescZh = "全部攻击强化(普通~神性) +3Lv\n(触发后同时消散)",
            },
            new()
            {
                Id = "recipe_bundle", Tag = "PACK", AccentHex = "#60a5fa", BgHex = "#102038", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(3,0), new Vector2Int(0,1) }, // 5 (L5m)
                NameKo = "현자의 서고", NameEn = "Sage Library", NameJa = "賢者の書庫", NameZh = "贤者书库",
                DescKo = "전설 2기 + 영웅 5기 + 희귀 5기\n(발동과 동시에 소멸)",
                DescEn = "Get 2 Legend + 5 Epic + 5 Rare\n(Consumed on trigger)",
                DescJa = "伝説2+英雄5+希少5体獲得\n(発動と同時に消滅)",
                DescZh = "获得传说2+史诗5+稀有5名\n(触发后同时消散)",
            },
            // --- 10 Additional Gears (6 Passive + 4 One-Shot => Total 30) ---
            new()
            {
                Id = "first_strike", Tag = "OPNR", AccentHex = "#f43f5e", BgHex = "#2f111c",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(1,2) }, // 5 (F5m)
                NameKo = "선제의 쐐기", NameEn = "First Strike", NameJa = "先制の楔", NameZh = "先制之楔",
                DescKo = "체력 80% 이상 대상 피해 +45%\n(보스·현상·광석 포함 · 중첩 가능)",
                DescEn = "DMG +45% vs targets ≥80% HP\n(Boss/Bounty/Ore · Stacks)",
                DescJa = "HP80%以上の敵へダメ +45%\n(ボス·賞金·鉱石含 · 重複可)",
                DescZh = "对生命≥80%目标伤害 +45%\n(含首领/通缉/矿石 · 可叠加)",
            },
            new()
            {
                Id = "sell_refund", Tag = "SCRP", AccentHex = "#f59e0b", BgHex = "#2c1f09",
                Shape = new[] { new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(3,0), new Vector2Int(0,1), new Vector2Int(1,1) }, // 5 (N5m)
                NameKo = "연금술 도가니", NameEn = "Alchemy Crucible", NameJa = "錬金のるつぼ", NameZh = "炼金坩埚",
                DescKo = "유닛 판매 골드 +50%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "Unit sell Gold +50%\n(Active while assembled · Stacks)",
                DescJa = "ユニット売却ゴールド +50%\n(組立中発動 · 重複可)",
                DescZh = "单位出售金币 +50%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "gem_prism", Tag = "PRSM", AccentHex = "#22d3ee", BgHex = "#0a262e",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(3,0), new Vector2Int(2,1) }, // 5 (Y5m)
                NameKo = "마력 프리즘", NameEn = "Mana Prism", NameJa = "魔力プリズム", NameZh = "魔力棱镜",
                DescKo = "웨이브 종료 시 50%로 젬 +1◆\n(개당 판정 · 중첩 가능)",
                DescEn = "50% chance for +1◆ per wave\n(Rolls per Gear · Stacks)",
                DescJa = "ウェーブ毎に50%でジェム+1◆\n(個別に判定 · 重複可)",
                DescZh = "每波结束50%概率宝石+1◆\n(逐个判定 · 可叠加)",
            },
            new()
            {
                Id = "mythic_might", Tag = "APEX", AccentHex = "#e879f9", BgHex = "#2a1130",
                Shape = new[] { new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(1,1), new Vector2Int(0,2), new Vector2Int(1,2) }, // 5 (Z5m)
                NameKo = "초월의 왕관", NameEn = "Sovereign Crown", NameJa = "超越の王冠", NameZh = "超越之冠",
                DescKo = "신화 이상 유닛 공격력 +40%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "Mythic+ units ATK +40%\n(Active while assembled · Stacks)",
                DescJa = "神話以上ユニット攻撃力 +40%\n(組立中発動 · 重複可)",
                DescZh = "神话及以上单位攻击 +40%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "bounty_haste", Tag = "HUNT", AccentHex = "#fb923c", BgHex = "#2c180b",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1) }, // 3 (L3)
                NameKo = "사냥꾼의 나팔", NameEn = "Hunter Horn", NameJa = "狩人の角笛", NameZh = "猎人号角",
                DescKo = "현상범 쿨타임 -20%\n(조립 시 발동 · 최대 -60%)",
                DescEn = "Bounty cooldown -20%\n(Active while assembled · max -60%)",
                DescJa = "賞金首クールタイム -20%\n(組立中発動 · 最大-60%)",
                DescZh = "通缉冷却 -20%\n(装配后生效 · 最高-60%)",
            },
            new()
            {
                Id = "mine_drill", Tag = "DRIL", AccentHex = "#38bdf8", BgHex = "#0f2233",
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) }, // 3 (I3)
                NameKo = "채굴 드릴", NameEn = "Mine Drill", NameJa = "採掘ドリル", NameZh = "采掘钻头",
                DescKo = "광산 광석 피해 +80%\n(조립 시 발동 · 중첩 가능)",
                DescEn = "Mine Ore DMG +80%\n(Active while assembled · Stacks)",
                DescJa = "鉱山の鉱石ダメージ +80%\n(組立中発動 · 重複可)",
                DescZh = "矿山矿石伤害 +80%\n(装配后生效 · 可叠加)",
            },
            new()
            {
                Id = "scroll_chest", Tag = "SCRL", AccentHex = "#a78bfa", BgHex = "#1e1433", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,1) }, // 6 (O6)
                NameKo = "두루마리의 궤짝", NameEn = "Scroll Chest", NameJa = "巻物の宝箱", NameZh = "卷轴宝箱",
                DescKo = "두루마리 전1·영3·희3·고2 지급\n(발동과 동시에 소멸)",
                DescEn = "Scrolls: 1L + 3E + 3R + 2U\n(Consumed on trigger)",
                DescJa = "巻物: 伝1·英3·希3·高2 獲得\n(発動と同時に消滅)",
                DescZh = "卷轴: 传1·史3·稀3·高2\n(触发后同时消散)",
            },
            new()
            {
                Id = "legend_scroll", Tag = "LSCR", AccentHex = "#fbbf24", BgHex = "#2c200a", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(1,2) }, // 6 (T6)
                NameKo = "왕가의 인장서", NameEn = "Royal Writ", NameJa = "王家の印章書", NameZh = "王室印书",
                DescKo = "[전설] 선택 두루마리 ×3 지급\n(발동과 동시에 소멸)",
                DescEn = "Get 3 Legend Select Scrolls\n(Consumed on trigger)",
                DescJa = "[伝説] 選択巻物 ×3 獲得\n(発動と同時に消滅)",
                DescZh = "获得 [传说] 自选卷轴 ×3\n(触发后同时消散)",
            },
            new()
            {
                Id = "mine_surge", Tag = "MINE", AccentHex = "#34d399", BgHex = "#0c291e", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(2,0), new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(0,2) }, // 6 (H6)
                NameKo = "광맥의 대폭발", NameEn = "Vein Surge", NameJa = "鉱脈の大爆発", NameZh = "矿脉大爆发",
                DescKo = "광산 3층 즉시 채굴 완료 보상\n(초과 층당 +500G +6◆ · 소멸)",
                DescEn = "Clear 3 Mine floors instantly\n(+500G +6◆/extra · Consumed)",
                DescJa = "鉱山3層を即座に採掘完了\n(超過層+500G+6◆ · 消滅)",
                DescZh = "立即通关矿山3层\n(溢出每层+500G+6◆ · 消散)",
            },
            new()
            {
                Id = "epic_upgrade", Tag = "HONE", AccentHex = "#f472b6", BgHex = "#2e1226", IsOneShot = true,
                Shape = new[] { new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1), new Vector2Int(2,1), new Vector2Int(2,2), new Vector2Int(3,2) }, // 6 (S6)
                NameKo = "신화의 숫돌", NameEn = "Mythic Whetstone", NameJa = "神話の砥石", NameZh = "神话磨石",
                DescKo = "신화~신성 공격력 강화 +5Lv\n(발동과 동시에 소멸)",
                DescEn = "Mythic+ ATK Upgrade +5 Lv\n(Consumed on trigger)",
                DescJa = "神話〜神性 攻撃力強化 +5Lv\n(発動と同時に消滅)",
                DescZh = "神话~神性 攻击强化 +5Lv\n(触发后同时消散)",
            },
        };

        public static BlessingDef[] PickThree()
        {
            var indices = new List<int>(Pool.Length);
            for (int i = 0; i < Pool.Length; i++) indices.Add(i);

            // Fisher-Yates partial shuffle for 3 distinct Gears
            var result = new BlessingDef[3];
            for (int i = 0; i < 3; i++)
            {
                int j = Random.Range(i, indices.Count);
                (indices[i], indices[j]) = (indices[j], indices[i]);
                result[i] = Pool[indices[i]];
            }
            return result;
        }
    }
}
