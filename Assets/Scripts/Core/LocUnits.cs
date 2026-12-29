using System.Collections.Generic;

namespace PixelRandomDefense
{
    public static class LocUnits
    {
        private readonly struct Entry
        {
            public readonly string EnName, JaName, ZhName;
            public readonly string EnDesc, JaDesc, ZhDesc;
            public Entry(string enN, string jaN, string zhN, string enD, string jaD, string zhD)
            {
                EnName = enN; JaName = jaN; ZhName = zhN;
                EnDesc = enD; JaDesc = jaD; ZhDesc = zhD;
            }
        }

        private static readonly Dictionary<string, Entry> Map = new()
        {
            // Common (일반)
            ["knight"] = new("Knight", "騎士", "骑士",
                "Balanced melee knight", "バランスの取れた近接騎士", "均衡的近战骑士"),
            ["archer"] = new("Archer", "弓兵", "弓箭手",
                "Fast ranged archer", "攻撃速度の速い遠距離弓兵", "高速远程弓箭手"),
            ["shieldbearer"] = new("Shieldbearer", "盾兵", "盾兵",
                "Shield bash · AoE + 25% Slow", "盾衝撃・範囲攻撃＋鈍化25%", "盾击·范围伤害＋减速25%"),
            ["militia"] = new("Militia", "民兵", "民兵",
                "Long spear thrust + 12% Crit", "義勇兵・長槍突き＋会心12%", "村镇义勇·长矛突刺＋暴击12%"),
            ["slinger"] = new("Slinger", "投石兵", "投石兵",
                "Stone sling · small AoE + 15% Slow", "投石・範囲小衝撃＋鈍化15%", "投石·小范围冲击＋减速15%"),
            ["acolyte"] = new("Acolyte", "見習い司祭", "见习祭司",
                "Minor holy light · AoE + 15% Slow", "小聖光・範囲衝撃＋鈍化15%", "微弱圣光·范围冲击＋减速15%"),

            // Uncommon (고급)
            ["apprentice"] = new("Apprentice Mage", "見習い魔道士", "见习法师",
                "Fires arcane energy orbs", "魔力球を放つ", "发射魔力法球"),
            ["spearman"] = new("Spearman", "槍兵", "枪兵",
                "Heavy single-target spear thrust", "重厚な単発槍突き", "沉重单体枪刺"),
            ["scout"] = new("Scout", "偵察兵", "侦察兵",
                "Long-range rapid arrows + 20% Crit", "望遠偵察・長距離速射＋会心20%", "远程快速箭矢＋暴击20%"),
            ["crossbowman"] = new("Crossbowman", "石弓兵", "弩手",
                "Steel bolt · heavy long shot + 25% Crit", "鋼石弓・重厚長射＋会心25%", "精钢弩箭·重型远射＋暴击25%"),
            ["healer"] = new("Healer", "治癒師", "治疗师",
                "Healing light · AoE + 25% Slow", "治癒の光・範囲聖光＋鈍化25%", "治愈之光·范围圣光＋减速25%"),

            // Rare (희귀)
            ["pyromancer"] = new("Pyromancer", "炎術師", "烈焰法师",
                "Explosive AoE fireball", "範囲爆発の火炎弾", "范围爆炸火球"),
            ["cryomancer"] = new("Cryomancer", "氷術師", "寒冰法师",
                "Frostbolt that slows enemies", "敵を鈍化させる氷結弾", "减速敌人的寒冰弹"),
            ["rogue"] = new("Rogue", "盗賊", "盗贼",
                "High crit chance & attack speed", "高会心・高速攻撃", "高暴击与高攻速"),
            ["paladin"] = new("Paladin", "聖騎士", "圣骑士",
                "Holy shockwave hits nearby foes", "神聖衝撃波で周囲を攻撃", "神圣冲击波打击周围"),
            ["cleric"] = new("Cleric", "クレリック", "牧师",
                "Sacred light · AoE + 25% Slow", "聖なる光・範囲打撃＋鈍化25%", "神圣之光·范围打击＋减速25%"),
            ["spellblade"] = new("Spellblade", "魔剣士", "魔剑士",
                "Rune blade · 2-chain arcane slash + 22% Crit", "ルーン魔剣・2連鎖秘術斬＋会心22%", "符文魔剑·2连锁奥术斩＋暴击22%"),

            // Epic (영웅)
            ["storm_mage"] = new("Storm Mage", "雷術師", "风暴法师",
                "Chain lightning up to 3 targets", "最大3体の連鎖落雷", "最多3目标连锁闪电"),
            ["sniper"] = new("Sniper", "狙撃手", "狙击手",
                "Ultra-long-range lethal crit shot", "超長距離の強力会心射撃", "超远程强力暴击狙击"),
            ["assassin"] = new("Assassin", "暗殺者", "刺客",
                "Blazing multi-hit shadow striker", "超高速連撃の暗殺者", "超高速连击刺客"),
            ["cannon"] = new("Cannoneer", "砲兵", "炮兵",
                "Heavy AoE explosive cannon", "広範囲爆発の大砲", "范围爆炸大炮"),
            ["bard"] = new("Bard", "吟遊詩人", "吟游诗人",
                "Sonic wave · 2 targets, 2-chain + 30% Slow", "旋律音波・2体2連鎖＋鈍化30%", "旋律音波·2目标2连锁＋减速30%"),
            ["berserker"] = new("Berserker", "狂戦士", "狂战士",
                "Twin-axe frenzy · fast flame AoE + 36% Crit", "双斧狂乱・高速炎範囲＋会心36%", "双斧狂乱·高速烈焰范围＋暴击36%"),

            // Legend (전설)
            ["archmage"] = new("Archmage", "大魔道士", "大法师",
                "Chain + AoE arcane sorcery", "連鎖＋広範囲の秘術魔法", "连锁＋范围奥术魔法"),
            ["dragon_slayer"] = new("Dragon Slayer", "ドラゴンスレイヤー", "屠龙者",
                "Explosive flame sword wave", "爆発的な火炎剣気", "爆发性烈焰剑气"),
            ["inquisitor"] = new("Inquisitor", "審問官", "审判官",
                "Dual judgment beams at once", "2体同時の審判光線", "同时发射2道审判光束"),
            ["high_priest"] = new("High Priest", "高位司祭", "高阶祭司",
                "Lantern of light · 2-target AoE + 40% Slow", "聖光灯・2体範囲審判＋鈍化40%", "圣光提灯·2目标范围审判＋减速40%"),
            ["arc_ranger"] = new("Arc Ranger", "アークレンジャー", "疾风游侠",
                "Gale bow · long-range 3-burst + 40% Crit", "疾風の名弓・3連射＋会心40%", "疾风神弓·远程3连射＋暴击40%"),
            ["sword_saint"] = new("Sword Saint", "剣聖", "剑圣",
                "Azure gale · fast 2-hit arcane slash + 45% Crit", "青風剣気・2連秘術斬＋会心45%", "青风剑气·高速2连奥术斩＋暴击45%"),

            // Mythic (신화)
            ["dragon_knight"] = new("Dragon Knight", "竜の騎士", "龙骑士",
                "AoE dragonfire scorching the field", "戦場を焼く広範囲竜炎", "焚烧战场的范围龙焰"),
            ["tempest_sage"] = new("Tempest Sage", "嵐の魔導師", "风暴贤者",
                "5-chain lightning + freezing gale", "5連鎖落雷＋氷結嵐", "5连锁雷电＋冰霜风暴"),
            ["deadeye_king"] = new("Deadeye King", "狙撃王", "狙击王",
                "Map-wide 3-shot crit snipe", "全画面級・3連会心狙撃", "全图级3连暴击狙击"),
            ["shadow_phantom"] = new("Shadow Phantom", "シャドウファントム", "暗影幻灵",
                "Triple shadow shuriken + 55% Crit", "影3連手裏剣・超高速会心55%", "暗影3连飞镖·超高速暴击55%"),
            ["holy_lance_inquisitor"] = new("Holy Lance Inquisitor", "聖槍審問官", "圣枪审判官",
                "Holy lance · 3-target pierce + 35% Crit", "聖槍審判・3体貫通光線(会心35%)", "圣枪审判·3目标贯通光束(暴击35%)"),
            ["light_phalanx"] = new("Light Phalanx", "光のファランクス", "光之方阵",
                "Radiant wall · 3-target AoE + 45% Slow", "聖光方陣・3体範囲審判＋鈍化45%", "圣光方阵·3目标范围审判＋减速45%"),
            ["cannon_lancer"] = new("Cannon Lancer", "キャノンランサー", "炮枪骑士",
                "Blast gunlance · 2-shot AoE (R 2.0)", "爆裂銃槍・2連広範囲砲撃(半径2.0)", "爆裂铳枪·2连范围炮击(半径2.0)"),
            ["demon_blade"] = new("Demon Blade", "デーモンブレード", "魔剑修罗",
                "Demonic blade · 3-hit flame AoE + 50% Crit", "魔剣の化身・3連魔炎斬＋会心50%", "魔剑化身·3连魔焰范围斩＋暴击50%"),
            ["emperor_blade"] = new("Emperor Blade", "覇剣皇", "霸剑皇",
                "Crimson-obsidian qi · 3-hit AoE + 52% Crit", "覇王の剣気・3連黒赤斬＋会心52%", "霸王剑气·3连黑红范围斩＋暴击52%"),
            ["silver_cantor"] = new("Silver Cantor", "白銀の賛歌官", "白银赞礼官",
                "3x3 chained hymn · 55% Slow + Buff(ATK+15%/SPD+30%/CRIT+18%)", "白銀聖歌・3体3連鎖鈍化55%＋3×3強化(攻+15%·速+30%·会+18%)", "白银圣歌·3目标3连锁减速55%＋3×3增益(攻+15%·速+30%·暴+18%)"),

            // Transcendent (초월)
            ["elperto"] = new("Elperto", "エルペルト", "艾尔佩托",
                "Legendary summoner · 2-target 6-chain storm", "伝説の召喚士・2体6連鎖嵐", "传说召唤师·2目标6连锁风暴"),
            ["dragonbane_knight"] = new("Dragonbane Knight", "竜滅騎士", "灭龙骑士",
                "Dragonbane flame slash · AoE + 45% Crit", "竜滅の炎剣気・広範囲＋会心45%", "灭龙焰剑气·范围爆发＋暴击45%"),
            ["poseidon"] = new("Poseidon", "ポセイドン", "波塞冬",
                "Sea trident · 3-target 5-chain + 65% Slow", "海神の三叉槍・3体5連鎖＋鈍化65%", "海神三叉戟·3目标5连锁海啸＋减速65%"),
            ["celestial_sniper"] = new("Celestial Sniper", "天弓狙撃手", "天穹狙击手",
                "Map-wide 4-shot blast snipe + 55% Crit", "天弓砲撃・全画面4連爆＋会心55%", "天穹炮击·全图4连爆击＋暴击55%"),
            ["phantom_reaper"] = new("Phantom Reaper", "ファントムリーパー", "幻影死神",
                "Twin scythes · ultra-fast 4-hit + 65% Crit", "死神の双鎌・超高速4連撃＋会心65%", "死神双镰·超高速4连击＋暴击65%"),
            ["seraphim"] = new("Seraphim", "セラフィム", "炽天使",
                "Heavenly seraph · 4-target AoE + 65% Slow", "天上の大天使・4体範囲審判＋鈍化65%", "天界炽天使·4目标范围审判＋减速65%"),
            ["frost_saint"] = new("Frost Saint", "凍結の聖女", "冰结圣女",
                "4-target 5-chain 72% Slow + Buff(ATK+25%/SPD+42%/CRIT+25%)", "凍結賛歌・4体5連鎖72%＋3×3強化(攻+25%·速+42%·会+25%)", "冰结赞歌·4目标5连锁减速72%＋3×3增益(攻+25%·速+42%·暴+25%)"),
            ["wuji_sword_emperor"] = new("Wuji Sword Emperor", "無極剣帝", "无极剑帝",
                "4-hit flying swords · 55% Slow + 62% Crit", "無極の剣皇・4連御剣黒赤斬＋鈍化55%＋会心62%", "无极剑皇·4连御剑黑红斩＋减速55%＋暴击62%"),

            // Immortal (불멸)
            ["starlight_elperto"] = new("Starlight Elperto", "星輝賢者エルペルト", "星辉贤者·艾尔佩托",
                "3-target 8-chain astral storm + 75% Slow", "元素支配者・3体8連鎖星輝嵐＋75%", "元素支配者·3目标8连锁星辉风暴＋减速75%"),
            ["celestial_apollo"] = new("Celestial Apollo", "天弓アポロン", "天穹阿波罗",
                "Sun god · map-wide 5-shot solar blast + 65% Crit", "天弓太陽神・全画面5連聖光＋会心65%", "天穹太阳神·全图5连圣光爆发＋暴击65%"),
            ["ascended_seraphim"] = new("Ascended Seraphim", "覚醒セラフィム", "觉醒炽天使",
                "Awakened seraph · 5-target lance + 75% Slow", "覚醒大天使・5体聖槍審判＋鈍化75%", "觉醒炽天使·5目标圣枪审判＋减速75%"),
            ["nightmare_reaper"] = new("Nightmare Reaper", "悪夢の死神", "噩梦死神",
                "Nightmare lord · fast 5-hit scythe + 72% Crit", "悪夢支配者・超高速5連鎌＋会心72%", "噩梦支配者·超高速5连镰＋暴击72%"),
            ["dragon_sovereign"] = new("Dragon Sovereign", "ドラゴンソブリン", "龙之主宰",
                "3-target dragonfire + 3x3 Buff(ATK+35%/SPD+25%/CRIT+15%)", "竜の帝王・3体竜炎＋3×3強化(攻+35%·速+25%·会+15%)", "龙之帝王·3目标龙焰＋3×3增益(攻+35%·速+25%·暴+15%)"),
            ["eternal_frost_saint"] = new("Eternal Frost Saint", "永氷の聖女", "永冰圣女",
                "5-target 7-chain 80% Slow + Buff(ATK+35%/SPD+55%/CRIT+32%)", "永氷大聖女・5体7連鎖80%＋3×3強化(攻+35%·速+55%·会+32%)", "永冰大圣女·5目标7连锁减速80%＋3×3增益(攻+35%·速+55%·暴+32%)"),
            ["peerless_sword_master"] = new("Peerless Sword Master", "無双剣尊", "无双剑尊",
                "5-hit myriad blades · 68% Slow + 72% Crit", "無双の剣尊・5連万剣覇王斬＋鈍化68%＋会心72%", "无双剑尊·5连万剑霸王斩＋减速68%＋暴击72%"),

            // Eternal (영원)
            ["genesis_elperto"] = new("Genesis Elperto", "創世賢者エルペルト", "创世贤者·艾尔佩托",
                "Map-wide 4-target 10-chain storm + 80% Slow", "万物創造主・4体10連鎖創世嵐＋80%", "万物创造主·全图4目标10连锁风暴＋减速80%"),
            ["celestial_sea_seraphim"] = new("Celestial Sea Seraphim", "天海のセラフィム", "天海炽天使",
                "Sea goddess · 5-target trident + 82% Slow", "天海女神・5体三叉槍審判＋鈍化82%", "天海女神·5目标三叉戟审判＋减速82%"),
            ["solar_tidal_archer"] = new("Solar Tidal Archer", "ソーラータイダルアーチャー", "日潮神弓",
                "Map-wide 6-shot eclipse wave + 80% Slow + 72% Crit", "太陽海神弓・全画面6連日食波＋80%＋会心72%", "日潮神弓·全图6连日蚀海啸＋减速80%＋暴击72%"),
            ["sacred_flame_kairos"] = new("Kairos, Sacred Flame", "聖炎の君主カイロス", "圣焰君主·凯罗斯",
                "5-target sacred flame + Buff(ATK+50%/SPD+35%/CRIT+22%)", "聖炎君主・5体聖炎＋3×3強化(攻+50%·速+35%·会+22%)", "圣焰君主·5目标圣焰＋3×3增益(攻+50%·速+35%·暴+22%)"),
            ["absolute_zero_aria"] = new("Aria of Absolute Zero", "絶対零度のアリア", "绝对零度·艾莉亚",
                "6-target 10-chain 86% Slow + Buff(ATK+48%/SPD+70%/CRIT+40%)", "絶対零度女帝・6体10連鎖86%＋3×3強化(攻+48%·速+70%·会+40%)", "绝对零度女帝·6目标10连锁减速86%＋3×3增益(攻+48%·速+70%·暴+40%)"),
            ["azrael_of_the_end"] = new("Azrael of the End", "終焉のアズラエル", "终焉之阿兹瑞尔",
                "End angel · 6-hit scythe + 78% Slow + 82% Crit", "終焉死神天使・6連鎌＋鈍化78%＋会心82%", "终焉死神天使·6连镰＋减速78%＋暴击82%"),
            ["myriad_sword_sovereign"] = new("Myriad Sword Sovereign", "万剣至尊", "万剑至尊",
                "6-hit myriad swords · 80% Slow + 80% Crit", "万剣の至尊・6連黒赤万剣斬＋鈍化80%＋会心80%", "万剑至尊·6连黑红御剑斩＋减速80%＋暴击80%"),

            // Mystic (신비)
            ["nirvana_elperto"] = new("Nirvana Elperto", "無我のエルペルト", "无我·艾尔佩托",
                "Map-wide 5-target 12-chain void storm + 88% Slow", "無我の境地・5体12連鎖虚空嵐＋88%", "无我之境·全图5目标12连锁虚空风暴＋减速88%"),
            ["benevolent_seraphim"] = new("Benevolent Seraphim", "慈愛のセラフィム", "慈爱炽天使",
                "Mercy goddess · 6-target judgment + 89% Slow", "慈愛女神・6体聖光審判＋鈍化89%", "慈爱女神·6目标圣光审判＋减速89%"),
            ["hymn_frost_aria"] = new("Hymn Frost Aria", "聖歌永氷のアリア", "圣歌永冰·艾莉亚",
                "6-target 13-chain 90% Slow + Buff(ATK+65%/SPD+90%/CRIT+50%)", "聖歌永氷女神・6体13連鎖90%＋3×3強化(攻+65%·速+90%·会+50%)", "圣歌永冰女神·6目标13连锁减速90%＋3×3增益(攻+65%·速+90%·暴+50%)"),
            ["annihilation_azrael"] = new("Annihilation Azrael", "寂滅のアズラエル", "寂灭之阿兹瑞尔",
                "Void reaper · 7-hit scythe + 88% Slow + 86% Crit", "寂滅死神女神・7連鎌＋鈍化88%＋会心86%", "寂灭死神女神·7连镰＋减速88%＋暴击86%"),
            ["radiant_wave_apollo"] = new("Radiant Wave Apollo", "光浪のアポロン", "光浪阿波罗",
                "Map-wide 7-shot eclipse wave + 88% Slow + 86% Crit", "光浪太陽海神弓・7連日食＋88%＋会心86%", "光浪太阳海神弓·全图7连日蚀＋减速88%＋暴击86%"),
            ["origin_sword_god"] = new("Origin Sword God", "帰元剣神", "归元剑神",
                "7-hit Taiji ink-crimson qi + 89% Slow + 86% Crit", "帰元剣神・7連黒白血太極剣＋鈍化89%＋会心86%", "归元剑神·7连黑白血太极剑＋减速89%＋暴击86%"),
            ["hellfire_kairos"] = new("Hellfire Kairos", "業火のカイロス", "业火之主·凯罗斯",
                "7-target hellfire + 89% Slow + Buff(ATK+68%/SPD+48%/CRIT+30%)", "業火竜王・7体業火爆発＋89%＋3×3強化(攻+68%·速+48%·会+30%)", "业火龙王·7目标业火＋减速89%＋3×3增益(攻+68%·速+48%·暴+30%)"),

            // Divine (신성)
            ["god_elperto"] = new("God Elperto", "神エルペルト", "神·艾尔佩托",
                "DIVINE · map-wide 6-target 14-chain + 85% Crit", "規格外神性・全画面6体14連鎖＋会心85%", "超规格神性·全图6目标14连锁神罚＋暴击85%"),
            ["archangel_seraphim"] = new("Archangel Seraphim", "大天使セラフィム", "大天使炽天使",
                "DIVINE · 7-target heavenly lance + 93% Slow", "規格外大天使・7体神槍審判＋鈍化93%", "超规格大天使·7目标天界神枪审判＋减速93%"),
            ["winter_dream_aria"] = new("Aria of Winter & Dream", "冬と夢のアリア", "冬与梦之艾莉亚",
                "DIVINE · 7-target 15-chain 94% Slow + Buff(90/120/65%)", "規格外神性・7体15連鎖94%＋3×3強化(攻+90%·速+120%·会+65%)", "超规格神性·7目标15连锁减速94%＋3×3增益(攻+90%·速+120%·暴+65%)"),
            ["twilight_azrael"] = new("Twilight Azrael", "黄昏と終焉のアズラエル", "黄昏与终焉·阿兹瑞尔",
                "DIVINE · 8-hit twilight scythe + 94% Slow + 92% Crit", "規格外神性・8連黄昏寂滅鎌＋94%＋会心92%", "超规格神性·8连黄昏寂灭镰＋减速94%＋暴击92%"),
            ["celestial_god_apollo"] = new("Celestial God Apollo", "天弓神アポロン", "天穹神·阿波罗",
                "DIVINE · map-wide 8-shot star bow + 93% Slow + 92% Crit", "規格外神性・全画面8連星弓＋93%＋会心92%", "超规格神性·全图8连星穹弓＋减速93%＋暴击92%"),
            ["supreme_wuji_sword_god"] = new("Supreme Wuji Sword God", "無極神剣天尊", "无极神剑天尊",
                "DIVINE · 8-hit dragon-sword + 94% Slow + 93% Crit", "規格外神性・全画面8連無極竜剣＋94%＋会心93%", "超规格神性·全图8连无极龙剑＋减速94%＋暴击93%"),
            ["crimson_ruin_kairos"] = new("Kairos, Crimson Ruin", "紅蓮と滅世のカイロス", "红莲灭世·凯罗斯",
                "DIVINE · 8-target ruin flame + 94% Slow + Buff(ATK+95%/SPD+65%/CRIT+42%)", "規格外神性・8体紅蓮滅世炎＋94%＋3×3強化(攻+95%·速+65%·会+42%)", "超规格神性·8目标红莲灭世炎＋94%＋3×3增益(攻+95%·速+65%·暴+42%)"),
        };

        public static string GetName(string id, GameLang lang)
        {
            if (!Map.TryGetValue(id, out var e)) return null;
            return lang switch { GameLang.En => e.EnName, GameLang.Ja => e.JaName, GameLang.Zh => e.ZhName, _ => null };
        }

        public static string GetDesc(string id, GameLang lang)
        {
            if (!Map.TryGetValue(id, out var e)) return null;
            return lang switch { GameLang.En => e.EnDesc, GameLang.Ja => e.JaDesc, GameLang.Zh => e.ZhDesc, _ => null };
        }
    }
}
