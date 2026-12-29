using System;
using UnityEngine;

namespace PixelRandomDefense
{
    public enum GameLang
    {
        Ko = 0,
        En = 1,
        Ja = 2,
        Zh = 3
    }

    public static class Loc
    {
        private const string PrefKey = "PixelRandomDefense.Lang";

        private static bool _initialized;
        private static GameLang _current = GameLang.Ko;
        private static readonly System.Collections.Generic.Dictionary<GameLang, Font> _fontCache = new();

        public static event Action OnLanguageChanged;

        public static GameLang Current
        {
            get
            {
                EnsureInit();
                return _current;
            }
        }

        public static void EnsureInit()
        {
            if (_initialized) return;
            _initialized = true;

            if (PlayerPrefs.HasKey(PrefKey))
            {
                _current = (GameLang)Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, 3);
            }
            else
            {
                _current = Application.systemLanguage switch
                {
                    SystemLanguage.Korean => GameLang.Ko,
                    SystemLanguage.Japanese => GameLang.Ja,
                    SystemLanguage.Chinese or SystemLanguage.ChineseSimplified or SystemLanguage.ChineseTraditional => GameLang.Zh,
                    SystemLanguage.English => GameLang.En,
                    _ => GameLang.En,
                };
            }
        }

        public static void SetLang(GameLang lang)
        {
            EnsureInit();
            if (_current == lang) return;
            _current = lang;
            PlayerPrefs.SetInt(PrefKey, (int)lang);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke();
        }

        public static string LangNativeName(GameLang lang) => lang switch
        {
            GameLang.Ko => "한국어",
            GameLang.En => "English",
            GameLang.Ja => "日本語",
            GameLang.Zh => "简体中文",
            _ => "English",
        };

        public static string LangShortCode(GameLang lang) => lang switch
        {
            GameLang.Ko => "KO",
            GameLang.En => "EN",
            GameLang.Ja => "JA",
            GameLang.Zh => "ZH",
            _ => "EN",
        };

        // Drop commercial-free TTFs into Assets/Resources/Fonts/ (font_ko, font_en, font_ja, font_zh or font_cjk)
        // for guaranteed glyph coverage on SteamOS / Linux / non-CJK Windows builds.
        public static Font GetFont()
        {
            EnsureInit();
            return GetFont(_current);
        }

        public static Font GetFont(GameLang lang)
        {
            if (_fontCache.TryGetValue(lang, out var cached) && cached != null)
                return cached;

            string code = lang switch
            {
                GameLang.Ko => "ko",
                GameLang.Ja => "ja",
                GameLang.Zh => "zh",
                _ => "en",
            };
            var font = Resources.Load<Font>($"Fonts/font_{code}");
            if (font == null && lang != GameLang.En)
                font = Resources.Load<Font>("Fonts/font_cjk");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _fontCache[lang] = font;
            return font;
        }

        public static void ApplyFont(TextMesh tm)
        {
            if (tm == null) return;
            var f = GetFont();
            if (f == null || tm.font == f) return;
            tm.font = f;
            var mr = tm.GetComponent<MeshRenderer>();
            if (mr != null && f.material != null)
                mr.sharedMaterial = f.material;
        }

        public static string Text(string ko, string en, string ja, string zh)
        {
            return Current switch
            {
                GameLang.En => en,
                GameLang.Ja => ja,
                GameLang.Zh => zh,
                _ => ko,
            };
        }

        public static string F(string ko, string en, string ja, string zh, params object[] args)
        {
            string fmt = Text(ko, en, ja, zh);
            return (args == null || args.Length == 0) ? fmt : string.Format(fmt, args);
        }

        public static string Tier(UnitTier tier)
        {
            if (Current == GameLang.Ko)
                return GameData.TierNames.TryGetValue(tier, out var k) ? k : tier.ToString();
            return LocContent.GetTier(tier, Current);
        }

        public static string Diff(int idx, string koFallback)
        {
            if (Current == GameLang.Ko) return koFallback;
            return LocContent.GetDiff(idx, Current, koFallback);
        }

        public static string UnitName(string unitId)
        {
            if (Current != GameLang.Ko)
            {
                string localized = LocUnits.GetName(unitId, Current);
                if (localized != null) return localized;
            }
            return GameData.Units.TryGetValue(unitId, out var def) ? def.Name : unitId;
        }

        public static string UnitDesc(string unitId)
        {
            if (Current != GameLang.Ko)
            {
                string localized = LocUnits.GetDesc(unitId, Current);
                if (localized != null) return localized;
            }
            return GameData.Units.TryGetValue(unitId, out var def) ? def.Description : "";
        }

        public static string Boss(int stageIdx, string koFallback)
        {
            if (Current == GameLang.Ko) return koFallback;
            return LocContent.GetBoss(stageIdx, Current, koFallback);
        }

        public static string Ore(string spriteId, string koFallback)
        {
            if (Current == GameLang.Ko) return koFallback;
            return LocContent.GetOre(spriteId, Current, koFallback);
        }

        public static string Bounty(string bountyId, string koFallback)
        {
            if (Current == GameLang.Ko) return koFallback;
            return LocContent.GetBounty(bountyId, Current, koFallback);
        }

        public static string GearSlotName(GearSlot slot) => slot switch
        {
            GearSlot.Weapon => Text("무기", "Weapon", "武器", "武器"),
            GearSlot.Armor => Text("방어구", "Armor", "防具", "防具"),
            _ => Text("장신구", "Accessory", "装飾品", "饰品"),
        };

        public static string GearBaseName(string koBaseName)
        {
            if (Current == GameLang.Ko) return koBaseName;
            return LocContent.GetGearBase(koBaseName, Current);
        }

        public static string GearItemName(GearItem item)
        {
            if (item == null) return "";
            if (Current == GameLang.Ko) return item.Name;
            // Item.Name format is "{koTierName} {koBaseName}"
            string koTier = GameData.TierNames.TryGetValue(item.Tier, out var kt) ? kt : "";
            string baseKo = item.Name;
            if (!string.IsNullOrEmpty(koTier) && baseKo.StartsWith(koTier + " "))
                baseKo = baseKo.Substring(koTier.Length + 1);
            return $"{Tier(item.Tier)} {GearBaseName(baseKo)}";
        }

        public static string GearSummary(GearItem item)
        {
            if (item == null) return "";
            string atk = Text("공", "ATK", "攻", "攻");
            string spd = Text("속", "SPD", "速", "速");
            string crit = Text("치", "CRIT", "会", "暴");
            var parts = new System.Collections.Generic.List<string>();
            if (item.DamageBonusPct > 0f) parts.Add($"{atk}+{Mathf.RoundToInt(item.DamageBonusPct * 100f)}%");
            if (item.FireRateBonusPct > 0f) parts.Add($"{spd}+{Mathf.RoundToInt(item.FireRateBonusPct * 100f)}%");
            if (item.CritBonus > 0f) parts.Add($"{crit}+{Mathf.RoundToInt(item.CritBonus * 100f)}%");
            return string.Join(" ", parts);
        }

        public static string Skill(string koText)
        {
            if (Current == GameLang.Ko || string.IsNullOrEmpty(koText)) return koText;
            return LocSkills.Get(koText, Current);
        }
    }
}
