using UnityEngine;
using UnityEngine.UI;

namespace PixelRandomDefense
{
    /// <summary>
    /// Procedural 9-sliced UI sprites and styling helpers for the remodeled HUD.
    /// Zero external textures required; keeps crisp pixel-fantasy / forged-slate aesthetics.
    /// </summary>
    public static class HudSkin
    {
        private static Sprite _panelFill;
        private static Sprite _pillFill;
        private static Sprite _frameThin;
        private static Sprite _frameThick;
        private static Sprite _frameDouble;
        private static Sprite _dot;
        private static Sprite _topGloss;
        private static Sprite _gradientBar;
        private static Sprite _cornerBracket;
        private static Sprite _gearIcon;

        public static readonly Color BgDeep       = GameData.Hex("#080d18");
        public static readonly Color BgBar        = GameData.Hex("#0d1424");
        public static readonly Color BgPanel      = GameData.Hex("#10182a");
        public static readonly Color BgCard       = GameData.Hex("#162138");
        public static readonly Color BgCardHover  = GameData.Hex("#1d2b48");
        public static readonly Color BgWell       = GameData.Hex("#0a101d");
        public static readonly Color BgOverlay    = new(0.03f, 0.05f, 0.09f, 0.86f);

        public static readonly Color BorderSubtle = GameData.Hex("#21304b");
        public static readonly Color BorderDefault= GameData.Hex("#304468");
        public static readonly Color BorderGold   = GameData.Hex("#d9a226");
        public static readonly Color GoldBright   = GameData.Hex("#ffd152");
        public static readonly Color GoldDark     = GameData.Hex("#b47612");
        public static readonly Color Emerald      = GameData.Hex("#10b981");
        public static readonly Color EmeraldDark  = GameData.Hex("#0f5e48");
        public static readonly Color Crimson      = GameData.Hex("#f43f5e");
        public static readonly Color CrimsonDark  = GameData.Hex("#7f1d32");
        public static readonly Color Sky          = GameData.Hex("#38bdf8");
        public static readonly Color SkyDark      = GameData.Hex("#0c4a6e");
        public static readonly Color Violet       = GameData.Hex("#8b5cf6");
        public static readonly Color VioletDark   = GameData.Hex("#4c1d95");

        public static readonly Color TextPrimary  = GameData.Hex("#eef3ff");
        public static readonly Color TextBody     = GameData.Hex("#c4d2eb");
        public static readonly Color TextMuted    = GameData.Hex("#8598ba");
        public static readonly Color TextDim      = GameData.Hex("#5c6e8f");

        public static Sprite PanelFill => _panelFill ??= BuildRoundedFill(16, 3, new Vector4(4, 4, 4, 4));
        public static Sprite PillFill => _pillFill ??= BuildRoundedFill(16, 6, new Vector4(7, 7, 7, 7));
        public static Sprite FrameThin => _frameThin ??= BuildRoundedFrame(16, 3, 1, new Vector4(4, 4, 4, 4), false);
        public static Sprite FrameThick => _frameThick ??= BuildRoundedFrame(20, 3, 2, new Vector4(5, 5, 5, 5), true);
        public static Sprite FrameDouble => _frameDouble ??= BuildDoubleFrame(24, new Vector4(6, 6, 6, 6));
        public static Sprite Dot => _dot ??= BuildDot(24);
        public static Sprite TopGloss => _topGloss ??= BuildVerticalGradient(8, 16, new Color(1, 1, 1, 1), new Color(1, 1, 1, 0));
        public static Sprite GradientBar => _gradientBar ??= BuildHorizontalGradient(64, 4, new Color(0.85f, 0.85f, 0.85f, 1f), new Color(1f, 1f, 1f, 1f));
        public static Sprite CornerBracket => _cornerBracket ??= BuildCornerBracket(16);
        public static Sprite GearIcon => _gearIcon ??= BuildGearIcon(20);

        private static Sprite MakeSprite(Texture2D tex, Vector4 border)
        {
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        }

        private static Sprite BuildRoundedFill(int size, int radius, Vector4 border)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x < radius ? radius - x - 0.5f : (x >= size - radius ? x - (size - radius) + 0.5f : 0f);
                    float dy = y < radius ? radius - y - 0.5f : (y >= size - radius ? y - (size - radius) + 0.5f : 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(radius - dist + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return MakeSprite(tex, border);
        }

        private static Sprite BuildRoundedFrame(int size, int radius, int thickness, Vector4 border, bool brightCorners)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x < radius ? radius - x - 0.5f : (x >= size - radius ? x - (size - radius) + 0.5f : 0f);
                    float dy = y < radius ? radius - y - 0.5f : (y >= size - radius ? y - (size - radius) + 0.5f : 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float outer = Mathf.Clamp01(radius - dist + 0.5f);

                    int innerEdge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                    bool inCorner = (x < radius || x >= size - radius) && (y < radius || y >= size - radius);
                    float inner = inCorner ? Mathf.Clamp01((radius - thickness) - dist + 0.5f) : (innerEdge >= thickness ? 1f : 0f);

                    float a = Mathf.Clamp01(outer - inner);
                    float lum = 1f;
                    if (brightCorners && inCorner) lum = 1.15f;
                    tex.SetPixel(x, y, new Color(Mathf.Min(1f, lum), Mathf.Min(1f, lum), Mathf.Min(1f, lum), a));
                }
            }
            tex.Apply();
            return MakeSprite(tex, border);
        }

        private static Sprite BuildDoubleFrame(int size, Vector4 border)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int edge = Mathf.Min(Mathf.Min(x, size - 1 - x), Mathf.Min(y, size - 1 - y));
                    bool cutOuter = (x == 0 || x == size - 1) && (y == 0 || y == size - 1);
                    if (cutOuter)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }
                    if (edge == 0 || edge == 1)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, 1f));
                    else if (edge == 3)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.42f));
                    else
                        tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        }

        private static Sprite BuildDot(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                    float a = Mathf.Clamp01(half - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return MakeSprite(tex, Vector4.zero);
        }

        private static Sprite BuildVerticalGradient(int w, int h, Color top, Color bottom)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                var c = Color.Lerp(bottom, top, t);
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, c);
            }
            tex.Apply();
            return MakeSprite(tex, Vector4.zero);
        }

        private static Sprite BuildHorizontalGradient(int w, int h, Color left, Color right)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int x = 0; x < w; x++)
            {
                float t = x / (float)(w - 1);
                var c = Color.Lerp(left, right, t);
                for (int y = 0; y < h; y++)
                    tex.SetPixel(x, y, c);
            }
            tex.Apply();
            return MakeSprite(tex, Vector4.zero);
        }

        private static Sprite BuildCornerBracket(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool draw = (y >= size - 3 && x < size - 2) || (x <= 2 && y > 1)
                        || (y >= size - 6 && y <= size - 4 && x <= 5);
                    tex.SetPixel(x, y, draw ? Color.white : Color.clear);
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildGearIcon(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - c;
                    float dy = y - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float toothWave = Mathf.Cos(ang * 8f);
                    float outerR = toothWave > 0.25f ? size * 0.47f : size * 0.35f;
                    bool inRing = r <= outerR && r >= size * 0.16f;
                    tex.SetPixel(x, y, inRing ? Color.white : Color.clear);
                }
            }
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Image AddBorder(Transform parent, Color color, bool thick = false, bool doubleLine = false)
        {
            var go = new GameObject("FrameBorder");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = doubleLine ? FrameDouble : (thick ? FrameThick : FrameThin);
            img.type = Image.Type.Sliced;
            img.color = color;
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return img;
        }

        public static void AddTopGloss(Transform parent, float alpha = 0.14f, float heightRatio = 0.45f)
        {
            var go = new GameObject("TopGloss");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = TopGloss;
            img.color = new Color(1f, 1f, 1f, alpha);
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f - heightRatio);
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(2f, 0f);
            rt.offsetMax = new Vector2(-2f, -2f);
        }

        public static void AddOrnateCorners(Transform parent, Color color, float size = 18f, float inset = 3f)
        {
            Vector2[] anchors = { new(0, 1), new(1, 1), new(0, 0), new(1, 0) };
            Vector3[] scales = { new(1, 1, 1), new(-1, 1, 1), new(1, -1, 1), new(-1, -1, 1) };
            Vector2[] offsets = { new(inset, -inset), new(-inset, -inset), new(inset, inset), new(-inset, inset) };
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject($"Corner_{i}");
                go.transform.SetParent(parent, false);
                var img = go.AddComponent<Image>();
                img.sprite = CornerBracket;
                img.color = color;
                img.raycastTarget = false;
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = anchors[i];
                rt.anchorMax = anchors[i];
                // CornerBracket sprite's outer corner is at UV (0, 1) (top-left).
                // Keep pivot at (0, 1) so localScale flips inward inside the panel bounds.
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = offsets[i];
                rt.sizeDelta = new Vector2(size, size);
                rt.localScale = scales[i];
            }
        }

        public static string FormatCompact(double value)
        {
            if (value >= 1_000_000_000_000d) return $"{value / 1_000_000_000_000d:0.##}T";
            if (value >= 1_000_000_000d) return $"{value / 1_000_000_000d:0.##}B";
            if (value >= 1_000_000d) return $"{value / 1_000_000d:0.##}M";
            if (value >= 10_000d) return $"{value / 1_000d:0.#}K";
            return $"{value:N0}";
        }
    }
}
