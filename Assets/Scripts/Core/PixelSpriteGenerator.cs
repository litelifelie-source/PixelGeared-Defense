using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public static class PixelSpriteGenerator
    {
        private static readonly Dictionary<char, Color> Palette = new()
        {
            ['K'] = GameData.Hex("#11131a"),
            ['W'] = GameData.Hex("#f4f7ff"),
            ['G'] = GameData.Hex("#98a2b3"),
            ['D'] = GameData.Hex("#475467"),
            ['S'] = GameData.Hex("#ffcf9e"),
            ['B'] = GameData.Hex("#3b82f6"),
            ['b'] = GameData.Hex("#1d4ed8"),
            ['C'] = GameData.Hex("#38bdf8"),
            ['R'] = GameData.Hex("#ef4444"),
            ['r'] = GameData.Hex("#991b1b"),
            ['O'] = GameData.Hex("#f97316"),
            ['Y'] = GameData.Hex("#facc15"),
            ['P'] = GameData.Hex("#a855f7"),
            ['p'] = GameData.Hex("#6b21a8"),
            ['M'] = GameData.Hex("#ff5c8a"),
            ['m'] = GameData.Hex("#9f1239"),
            ['E'] = GameData.Hex("#22c55e"),
            ['e'] = GameData.Hex("#15803d"),
            ['L'] = GameData.Hex("#84cc16"),
            ['T'] = GameData.Hex("#8b5a2b"),
            ['V'] = GameData.Hex("#1e293b"),
        };

        private static readonly Dictionary<string, string[]> UnitPatterns = new()
        {
            ["knight"] = new[] { "....GGGG....","...GWWWWG...","...GKKKKG...","...GKSKSG...","..KKBBBBKK..",".KGGBBBBGGK.",".K.KBBBBK.K.","...KGGGGK...","...KGGGGK...","...K.KK.K...","..KK....KK..","..KK....KK.." },
            ["archer"] = new[] { "....EEEE....","...EEEEEE...","...EEKKKE...","...KSSSSE...","..T.KSSK..K.",".T.KEEKK.K..","T..KEEEEK...","T..KTTTTK...",".T..KTTK....","..T.K..K....","...KK..KK...","...KK..KK..." },
            ["apprentice"] = new[] { ".....BB.....","....BBBB....","...BBBBBB...","..KKKKKKKK..","...KSSKSK...","...KSSKSK..C","...KBBBBK.T.","..KBBBBBBKT.","...KBBBBK...","...Kb..bK...","..KK....KK..","..KK....KK.." },
            ["spearman"] = new[] { "....DDDD..W.","...DGGGGD.G.","...DKSSKD.G.","...KSSSSK.T.","..KGRRRRGKT.","..KGRRRRGKT.","...KGGGGK.T.","...KDDDDK.T.","...K.KK.K.T.","...K....K...","..KK....KK..","..KK....KK.." },
            ["pyromancer"] = new[] { "....OYYO....","...OORROO...","..OORRRROO..","...KSSKSK..Y","...KSSKSK.OY","..KKRRRRKK.T",".KRRRRRRRRKT",".KRRROORRRKT","...KRRRRK..T","...Kr..rK...","..KK....KK..","..KK....KK.." },
            ["cryomancer"] = new[] { "....WCCW....","...WCCCCW...","..CCCCCCCC..","...KSSKSK..W","...KSSKSK.CC","..KKCCCCKK.C",".KCCBBBBCCKT",".KCCBBBBCCKT","...KBBBBK..T","...Kb..bK...","..KK....KK..","..KK....KK.." },
            ["rogue"] = new[] { "....DDDD....","...DDVVDD...","...KVRRVK...","...KSSSSK...","..KKVVVVKKW.",".KVVGGGGVKG.",".K.KVVVVK...","...KDDDDK...","...K.KK.K...","...K....K...","..KK....KK..","..KK....KK.." },
            ["paladin"] = new[] { "...Y.YY.Y...","...YYYYYY...","...GWWWWG...","...GKSSKG...","..YYBBBBYY..",".YWBBBBBBWY.",".YYBBBBBBYY.","...YGGGGY...","...YYYYYY...","...K.KK.K...","..YY....YY..","..KK....KK.." },
            ["storm_mage"] = new[] { "..Y..PP..Y..","...PPPPPP...","..PPCCCCPP..","...KSSKSK.YY","...KSSKSK.CY","..KKPPPPKK.P",".KPPCCCCPPKP",".KPPCCCCPPKP","...KPPPPK..P","...Kp..pK...","..KK....KK..","..KK....KK.." },
            ["sniper"] = new[] { "....VVVV....","...VVGGVV...","...KSRRSK...","...KSSSSK...","..KKDDDDKK..",".KDDGGGGGGGG",".KDDGGGGDKKK","...KDDDDK...","...K.KK.K...","...K....K...","..KK....KK..","..KK....KK.." },
            ["assassin"] = new[] { "....pppp....","...pPPPPp...","...KMRRMK...","...KVVVVK...","..KKppppKKM.",".KMpVVVVpKM.",".K.KppppK...","...KVVVVK...","...K.KK.K...","...K....K...","..KK....KK..","..KK....KK.." },
            ["cannon"] = new[] { "............","....DDDDDD..","...DGGGGGGDK","..DGGGGGGGOK","..DGGGGGGGDK","...DTTTTTTD.","..TTTDDDDTTT",".TTK.KKKK.KT",".TKK.K..K.KK",".TTK.KKKK.KT","..TT......TT","............" },
            ["archmage"] = new[] { "..Y.YYYY.Y..","..PPPPPPPP..",".PPYYYYYYPP.","...KCCKCK..Y","...KSSKSK.CY","..KKPPPPKK.P",".KPPYYYYPPKP",".KPPCCCCPPKP",".KPPPPPPPPK.","...Kp..pK...","..YY....YY..","..KK....KK.." },
            ["dragon_slayer"] = new[] { ".Y..RRRR..Y.","..YRRRRRRY..","..RKWKKWKR..","...KSSSSK..W","..YYRRRRYY.O",".YRRRRRRRRYO",".YRRYYYYRRYR","...YRRRRR...","...YYYYYY...","...K.KK.K...","..YY....YY..","..KK....KK.." },
            ["inquisitor"] = new[] { "....YYYY....","...YWWWWY...","...WKSSKW...","...KSSSSK.Y.","..YYWWWWYYWY",".YWWYYYYWWWY",".YWWYYYYWW.Y","...YYYYYY..Y","...W.KK.W...","...W....W...","..YY....YY..","..KK....KK.." },
            ["dragon_knight"] = new[] { "Y..MMYYMM..Y","YYMMMMMMMMYY",".MKWWWWWWKM.","..MKMRRMKM.W",".YYMMMMMMYYY","YOMMRRRRMMYO","YOMMYYYYMMYR",".YMMMMMMMMY.","..YYMMMMYY..","..YK.KK.KY..",".YYY....YYY.",".KKK....KKK." },
            ["tempest_sage"] = new[] { "C.Y.CCCC.Y.C",".CCCCCCCCCC.",".CCPPYYPPCC.","..CKWWKWKC.Y","..CKSSKSKCYY",".CCPPPPPPCCC","CPPCYYYYCPPC","CPPCMMMMCPPC",".CCPPPPPPCC.","..CC.KK.CC..",".YYC....CYY.",".KKK....KKK." },
            ["deadeye_king"] = new[] { "...Y.YY.Y...","..YYYYYYYY..","..VVMMMMVV..","..VKRMMRKV..",".VVMMMMMMVV.","KVVGGGGGGYYY","KVVGGGGGGMMY",".VVYYYYYYVV.","..VV.KK.VV..","..VV....VV..",".YYY....YYY.",".KKK....KKK." },
            ["elperto"] = new[] { "Y.C.YYYY.C.Y",".YYPPPPPPYY.",".CPPMMMMPPC.","..CKWWKWKC.Y","..CKSSKSKCYY",".YPPPPPPPPYC","YPPCYYYYCPPY","YPPCMMMMCPPY",".YYPPPPPPYY.","..PP.KK.PP..",".YYC....CYY.",".KKK....KKK." },
        };

        private static readonly Dictionary<string, string[]> EnemyPatterns = new()
        {
            ["slime"] = new[] { "............","............","............","....EEEE....","..EELLLLEE..",".ELLLLLLLLE.",".ELWKLLKWLE.",".ELKKLLKKLE.",".ELLLLLLLLE.","..EEEEEEEE..","...EEEEEE...","............" },
            ["goblin"] = new[] { "............","..E.EEEE.E..",".EELLLLLLEE.","..KLKLLKLK..","..ELLLLLLE..","...TTTTTT...","..TTTEEETT..","..T.EEEE.T..","...E.EE.E...","...T....T...","..TT....TT..","............" },
            ["skeleton"] = new[] { "....WWWW....","...WWWWWW...","...WKWWKW...","...WWWWWW...","....WKKW....","..WWWWWWWW..","...W.WW.W...","...WWWWWW...","...W.WW.W...","...W....W...","..WW....WW..","............" },
            ["orc"] = new[] { "...eEEEEe...","..EEEEEEEE..","..EKREERKE..","..EWWEEWWE..",".rrTTTTTTrr.",".rTTEEEETTr.",".rTTEEEETTr.","..TTGGGGTT..","..T.TTTT.T..","..T......T..",".KKK....KKK.","............" },
            ["dark_knight"] = new[] { "..R.DDDD.R..","...DDDDDD...","..DVVVVVVD..","..DKRKKRKD..",".rrDDDDDDrr.",".rDDDDDDGGr.",".rDDDDDDDGr.","..DVRRRRVD..","..D.KKKK.D..","..D......D..",".KKK....KKK.","............" },
            ["boss"] = new[] { "Y..Y.YY.Y..Y",".YYRRRRRRYY.","RRRRRRRRRRRR","RRKYRRRRRKRR","RRKKRRRRKKRR","RROOYYYYOORR","RRRRRRRRRRRR",".RRmMMMMmRR.",".RRmMMMMmRR.","..RRr..rRR..",".KKK....KKK.",".KKK....KKK." },
        };

        private static readonly Dictionary<string, Sprite> UnitCache = new();
        private static readonly Dictionary<string, Sprite> PortraitCache = new();
        private static readonly Dictionary<string, Sprite> EnemyCache = new();
        private static readonly Dictionary<string, Sprite> EquipCache = new();
        private static readonly Dictionary<string, string> EquipIconMap = new()
        {
            // Weapons (6)
            ["강철 대검"] = "eq_steel_greatsword",
            ["질풍 단검"] = "eq_gale_dagger",
            ["암살자의 비수"] = "eq_assassin_dirk",
            ["룬 블레이드"] = "eq_rune_blade",
            ["용멸의 창"] = "eq_dragonbane_spear",
            ["성창 심판검"] = "eq_sacred_judgment_sword",
            // Armors (6)
            ["가죽 전투복"] = "eq_leather_tunic",
            ["기사의 판금갑"] = "eq_knight_plate",
            ["그림자 망토"] = "eq_shadow_cloak",
            ["수호자의 흉갑"] = "eq_guardian_chestplate",
            ["발키리 윙아머"] = "eq_valkyrie_wingarmor",
            ["천상의 성갑"] = "eq_celestial_armor",
            // Accessories (6)
            ["청동 부적"] = "eq_bronze_amulet",
            ["루비 목걸이"] = "eq_ruby_necklace",
            ["바람의 귀걸이"] = "eq_wind_earring",
            ["비전의 반지"] = "eq_arcane_ring",
            ["별빛 브로치"] = "eq_starlight_brooch",
            ["황제의 왕관"] = "eq_emperor_crown",
        };
        private static Sprite _squareSprite;
        private static Sprite _circleSprite;
        private static Sprite _runeRingSprite;
        private static Sprite _diamondSprite;

        public static Sprite GetUnitSprite(string id)
        {
            if (UnitCache.TryGetValue(id, out var sp)) return sp;
            var tex = Resources.Load<Texture2D>($"Sprites/{id}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height) * 1.08f);
                UnitCache[id] = sp;
                return sp;
            }
            if (!UnitPatterns.TryGetValue(id, out var rows)) return GetSquareSprite();
            sp = BuildSprite(rows, 12f);
            UnitCache[id] = sp;
            return sp;
        }

        // High-res transparent original portrait for Inspector zoom modal (falls back to 128x128 sprite)
        public static Sprite GetPortraitSprite(string id)
        {
            if (string.IsNullOrEmpty(id)) return GetSquareSprite();
            if (PortraitCache.TryGetValue(id, out var sp) && sp != null) return sp;
            var tex = Resources.Load<Texture2D>($"Portraits/{id}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                PortraitCache[id] = sp;
                return sp;
            }
            return GetUnitSprite(id);
        }

        public static Sprite GetEquipSprite(GearItem item) => GetEquipSprite(GearSystem.GetBaseName(item));

        public static Sprite GetEquipSprite(string koBaseName)
        {
            if (string.IsNullOrEmpty(koBaseName)) return null;
            if (!EquipIconMap.TryGetValue(koBaseName, out var iconId)) return null;
            if (EquipCache.TryGetValue(iconId, out var sp) && sp != null) return sp;
            var tex = Resources.Load<Texture2D>($"Equip/{iconId}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                EquipCache[iconId] = sp;
                return sp;
            }
            return null;
        }

        public static Sprite GetEnemySprite(string id)
        {
            if (EnemyCache.TryGetValue(id, out var sp)) return sp;
            var tex = Resources.Load<Texture2D>($"Sprites/{id}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                float div = id.StartsWith("boss") ? 0.72f : 1.15f;
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height) * div);
                EnemyCache[id] = sp;
                return sp;
            }
            if (!EnemyPatterns.TryGetValue(id, out var rows)) return GetSquareSprite();
            sp = BuildSprite(rows, id == "boss" ? 9f : 13f);
            EnemyCache[id] = sp;
            return sp;
        }

        public static Sprite GetSquareSprite()
        {
            if (_squareSprite != null) return _squareSprite;
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            _squareSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            return _squareSprite;
        }

        public static Sprite GetCircleSprite()
        {
            if (_circleSprite != null) return _circleSprite;
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            float r = size * 0.48f;
            Vector2 c = new(size * 0.5f, size * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                    float a = d <= r ? (d >= r - 2.5f ? 0.85f : 0.14f) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _circleSprite;
        }

        public static Sprite GetRuneRingSprite()
        {
            if (_runeRingSprite != null) return _runeRingSprite;
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Vector2 c = new(size * 0.5f, size * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c.x;
                    float dy = y + 0.5f - c.y;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float a = 0f;

                    // Crisp outer ring
                    if (d >= 26.5f && d <= 29.0f) a = 0.92f;
                    // Dashed inner rune ring
                    else if (d >= 19.5f && d <= 21.5f)
                    {
                        float seg = Mathf.Repeat((ang + Mathf.PI) / (Mathf.PI * 2f) * 16f, 1f);
                        if (seg < 0.55f) a = 0.72f;
                    }
                    // 8 cardinal arcane spikes
                    float spike = Mathf.Abs(Mathf.Cos(ang * 4f));
                    if (d >= 21f && d <= 30.5f && spike > 0.92f) a = 1f;
                    // Inner diamond star points
                    float manh = Mathf.Abs(dx) + Mathf.Abs(dy);
                    if (manh >= 12.5f && manh <= 14.5f) a = Mathf.Max(a, 0.55f);

                    tex.SetPixel(x, y, a > 0f ? new Color(1f, 1f, 1f, a) : Color.clear);
                }
            }
            tex.Apply();
            _runeRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _runeRingSprite;
        }

        public static Sprite GetDiamondSprite()
        {
            if (_diamondSprite != null) return _diamondSprite;
            const int size = 9;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            int mid = size / 2;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int manh = Mathf.Abs(x - mid) + Mathf.Abs(y - mid);
                    if (manh == 0) tex.SetPixel(x, y, Color.white);
                    else if (manh <= 2) tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.85f));
                    else if (manh == 3 && (x == mid || y == mid)) tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.5f));
                    else tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            _diamondSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _diamondSprite;
        }

        private static Sprite BuildSprite(string[] rows, float ppu)
        {
            int h = rows.Length;
            int w = rows[0].Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y];
                for (int x = 0; x < w; x++)
                {
                    char ch = row[x];
                    tex.SetPixel(x, y, Palette.TryGetValue(ch, out var col) ? col : Color.clear);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }
    }
}
