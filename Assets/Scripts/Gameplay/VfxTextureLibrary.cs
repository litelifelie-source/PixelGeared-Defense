using UnityEngine;

namespace PixelRandomDefense
{
    /// <summary>
    /// High-resolution (256x256) procedural additive VFX texture library.
    /// Automatically loads Assets/Resources/Vfx/fx_*.png if present (so Nano Banana
    /// textures can be dropped in later with zero code changes).
    /// </summary>
    public static class VfxTextureLibrary
    {
        private static Material _additiveMat;
        private static Material _alphaMat;

        private static Sprite _magicCircle;
        private static Sprite _slashArc;
        private static Sprite _vortex;
        private static Sprite _starFlare;
        private static Sprite _glowRing;
        private static Sprite _softGlow;

        public static Material AdditiveMaterial
        {
            get
            {
                if (_additiveMat != null) return _additiveMat;
                string[] candidates =
                {
                    "Legacy Shaders/Particles/Additive",
                    "Particles/Additive",
                    "Mobile/Particles/Additive",
                    "Sprites/Default"
                };
                Shader sh = null;
                foreach (var name in candidates)
                {
                    sh = Shader.Find(name);
                    if (sh != null) break;
                }
                _additiveMat = new Material(sh);
                if (_additiveMat.HasProperty("_TintColor"))
                    _additiveMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
                return _additiveMat;
            }
        }

        public static Material AlphaMaterial => _alphaMat ??= new Material(Shader.Find("Sprites/Default"));

        public static Sprite MagicCircle => _magicCircle ??= LoadOrBuild("fx_magic_circle", BuildMagicCircle, 256);
        public static Sprite SlashArc    => _slashArc    ??= LoadOrBuild("fx_slash_arc",    BuildSlashArc,    256);
        public static Sprite Vortex      => _vortex      ??= LoadOrBuild("fx_vortex",       BuildVortex,      256);
        public static Sprite StarFlare   => _starFlare   ??= LoadOrBuild("fx_star_flare",   BuildStarFlare,   256);
        public static Sprite GlowRing    => _glowRing    ??= LoadOrBuild("fx_glow_ring",    BuildGlowRing,    256);
        public static Sprite SoftGlow    => _softGlow    ??= LoadOrBuild("fx_soft_glow",    BuildSoftGlow,    128);

        private static Sprite LoadOrBuild(string resourceName, System.Func<int, Texture2D> builder, int size)
        {
            var custom = Resources.Load<Texture2D>($"Vfx/{resourceName}");
            if (custom != null)
            {
                custom.filterMode = FilterMode.Bilinear;
                custom.wrapMode = TextureWrapMode.Clamp;
                return Sprite.Create(custom, new Rect(0, 0, custom.width, custom.height), new Vector2(0.5f, 0.5f), Mathf.Max(custom.width, custom.height));
            }
            var tex = builder(size);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        }

        private static float GlowBand(float dist, float radius, float coreWidth, float haloWidth)
        {
            float d = Mathf.Abs(dist - radius);
            float core = Mathf.Clamp01(1f - d / coreWidth);
            float halo = Mathf.Exp(-(d * d) / (haloWidth * haloWidth)) * 0.58f;
            return Mathf.Clamp01(core * core + halo);
        }

        private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Mathf.Max(0.0001f, Vector2.Dot(ba, ba)));
            return (pa - ba * h).magnitude;
        }

        // 1. Intricate Celestial Rune Mandala (256x256)
        private static Texture2D BuildMagicCircle(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            Vector2[] hexA = new Vector2[3];
            Vector2[] hexB = new Vector2[3];
            for (int i = 0; i < 3; i++)
            {
                float a1 = i * Mathf.PI * 2f / 3f + Mathf.PI * 0.5f;
                float a2 = a1 + Mathf.PI / 3f;
                hexA[i] = new Vector2(Mathf.Cos(a1) * 0.72f, Mathf.Sin(a1) * 0.72f);
                hexB[i] = new Vector2(Mathf.Cos(a2) * 0.72f, Mathf.Sin(a2) * 0.72f);
            }

            Vector2[] octA = new Vector2[4];
            Vector2[] octB = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                float a1 = i * Mathf.PI * 0.5f;
                float a2 = a1 + Mathf.PI * 0.25f;
                octA[i] = new Vector2(Mathf.Cos(a1) * 0.50f, Mathf.Sin(a1) * 0.50f);
                octB[i] = new Vector2(Mathf.Cos(a2) * 0.50f, Mathf.Sin(a2) * 0.50f);
            }

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    Vector2 p = new(nx, ny);
                    float r = p.magnitude;
                    if (r > 0.99f) { pixels[y * size + x] = Color.clear; continue; }

                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    // Outer twin concentric circles
                    v = Mathf.Max(v, GlowBand(r, 0.88f, 0.018f, 0.036f));
                    v = Mathf.Max(v, GlowBand(r, 0.74f, 0.014f, 0.030f));
                    v = Mathf.Max(v, GlowBand(r, 0.52f, 0.013f, 0.026f));
                    v = Mathf.Max(v, GlowBand(r, 0.24f, 0.011f, 0.024f));

                    // Rune dashes between outer twin rings (24 rhythmic glyphs)
                    if (r > 0.755f && r < 0.865f)
                    {
                        float cell = Mathf.Repeat((ang + Mathf.PI) / (Mathf.PI * 2f) * 24f, 1f);
                        bool bar = cell > 0.22f && cell < 0.78f && Mathf.Abs(r - 0.81f) < 0.018f;
                        bool tick = cell > 0.44f && cell < 0.56f;
                        if (bar || tick) v = Mathf.Max(v, 0.88f);
                    }

                    // 12 zodiac node orbs on the outer ring
                    for (int i = 0; i < 12; i++)
                    {
                        float na = i * Mathf.PI * 2f / 12f;
                        Vector2 node = new(Mathf.Cos(na) * 0.88f, Mathf.Sin(na) * 0.88f);
                        float nd = (p - node).magnitude;
                        float orb = Mathf.Exp(-(nd * nd) / (0.042f * 0.042f));
                        v = Mathf.Max(v, orb * 0.95f);
                    }

                    // Inscribed hexagram (two glowing triangles)
                    for (int i = 0; i < 3; i++)
                    {
                        float d1 = DistToSegment(p, hexA[i], hexA[(i + 1) % 3]);
                        float d2 = DistToSegment(p, hexB[i], hexB[(i + 1) % 3]);
                        float d = Mathf.Min(d1, d2);
                        float line = Mathf.Clamp01(1f - d / 0.014f);
                        float halo = Mathf.Exp(-(d * d) / (0.024f * 0.024f)) * 0.45f;
                        v = Mathf.Max(v, line * line + halo);
                    }

                    // Inner rotated squares (8-point arcane star)
                    for (int i = 0; i < 4; i++)
                    {
                        float d1 = DistToSegment(p, octA[i], octA[(i + 1) % 4]);
                        float d2 = DistToSegment(p, octB[i], octB[(i + 1) % 4]);
                        float d = Mathf.Min(d1, d2);
                        v = Mathf.Max(v, Mathf.Exp(-(d * d) / (0.018f * 0.018f)) * 0.75f);
                    }

                    // Cardinal radiant spikes extending past the ring
                    float spike = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 4f)), 24f);
                    if (r > 0.22f && r < 0.97f)
                        v = Mathf.Max(v, spike * (1f - Mathf.Clamp01((r - 0.86f) / 0.12f)) * 0.85f);

                    // Soft core star
                    float centerGlow = Mathf.Exp(-(r * r) / (0.14f * 0.14f)) * 0.75f;
                    v = Mathf.Clamp01(v + centerGlow);

                    float edgeFade = Mathf.Clamp01((0.99f - r) / 0.06f);
                    float a = v * edgeFade;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 2. Razor-Sharp Crescent Slash Wave (256x256)
        private static Texture2D BuildSlashArc(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float ang = Mathf.Atan2(ny, nx); // Centered around +X (0 rad)

                    // Arc spans roughly -125 deg to +125 deg
                    float arcSpan = 2.15f;
                    float angNorm = Mathf.Abs(ang) / arcSpan;
                    if (angNorm > 1f || r > 0.99f) { pixels[y * size + x] = Color.clear; continue; }

                    // Taper width cleanly from thick center to razor tips
                    float taper = Mathf.Pow(1f - angNorm * angNorm, 0.75f);
                    float targetR = 0.74f - (1f - taper) * 0.06f;
                    float dr = r - targetR;

                    // Asymmetric crescent: razor-sharp outer edge, soft trailing energy inside
                    float outerFalloff = dr > 0f ? Mathf.Exp(-(dr * dr) / (0.045f * 0.045f * Mathf.Max(0.18f, taper))) : 1f;
                    float innerFalloff = dr <= 0f ? Mathf.Exp(-(dr * dr) / (0.18f * 0.18f * Mathf.Max(0.18f, taper))) : 1f;
                    float crescent = outerFalloff * innerFalloff;

                    // Razor-bright spine along the leading edge
                    float spine = Mathf.Exp(-((r - (targetR + 0.015f)) * (r - (targetR + 0.015f))) / (0.018f * 0.018f));
                    float v = Mathf.Clamp01(crescent * 0.85f + spine * 0.95f) * taper;

                    // Subtle fibrous energy streaks along the arc
                    float streak = 0.85f + 0.15f * Mathf.Sin(r * 65f + ang * 6f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v * streak));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 3. Swirling Spiral Vortex / Maelstrom / Nebula (256x256)
        private static Texture2D BuildVortex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 0.99f) { pixels[y * size + x] = Color.clear; continue; }

                    float ang = Mathf.Atan2(ny, nx);
                    // 4 logarithmic spiral arms + secondary wisps
                    float spiral4 = 0.5f + 0.5f * Mathf.Sin(ang * 4f - r * 11.5f);
                    float spiral8 = 0.5f + 0.5f * Mathf.Sin(ang * 8f - r * 19.0f + 1.1f);
                    float arms = Mathf.Pow(spiral4, 2.2f) * 0.85f + Mathf.Pow(spiral8, 3.0f) * 0.40f;

                    float ring = GlowBand(r, 0.48f, 0.03f, 0.11f) * 0.45f;
                    float core = Mathf.Exp(-(r * r) / (0.20f * 0.20f)) * 0.95f;
                    float fadeOuter = Mathf.Clamp01(1f - Mathf.Pow(r, 1.85f));
                    float hole = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - 0.03f) / 0.12f));

                    float v = Mathf.Clamp01((arms * fadeOuter * (0.4f + 0.6f * hole)) + ring + core * 0.65f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 4. Blinding 8-Point Radiant Star Flare (256x256)
        private static Texture2D BuildStarFlare(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 0.99f) { pixels[y * size + x] = Color.clear; continue; }

                    // Sharp horizontal & vertical cross beams
                    float rayH = Mathf.Exp(-(ny * ny) / (0.022f * 0.022f)) * Mathf.Exp(-Mathf.Abs(nx) * 2.1f);
                    float rayV = Mathf.Exp(-(nx * nx) / (0.022f * 0.022f)) * Mathf.Exp(-Mathf.Abs(ny) * 2.1f);

                    // Shorter diagonal rays (45 deg)
                    float d1 = (nx + ny) * 0.7071f;
                    float d2 = (nx - ny) * 0.7071f;
                    float rayD1 = Mathf.Exp(-(d1 * d1) / (0.020f * 0.020f)) * Mathf.Exp(-Mathf.Abs(d2) * 3.6f) * 0.72f;
                    float rayD2 = Mathf.Exp(-(d2 * d2) / (0.020f * 0.020f)) * Mathf.Exp(-Mathf.Abs(d1) * 3.6f) * 0.72f;

                    float core = Mathf.Exp(-(r * r) / (0.14f * 0.14f));
                    float bloom = Mathf.Exp(-(r * r) / (0.38f * 0.38f)) * 0.42f;
                    float edgeFade = Mathf.Clamp01((0.99f - r) / 0.08f);

                    float v = Mathf.Clamp01((rayH + rayV + rayD1 + rayD2 + core + bloom) * edgeFade);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 5. Crisp Glowing Shockwave Ring (256x256)
        private static Texture2D BuildGlowRing(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 0.99f) { pixels[y * size + x] = Color.clear; continue; }

                    float mainRing = GlowBand(r, 0.80f, 0.028f, 0.095f);
                    float innerEcho = GlowBand(r, 0.66f, 0.012f, 0.038f) * 0.40f;
                    float fill = r < 0.80f ? Mathf.Pow(r / 0.80f, 3.2f) * 0.22f : 0f;
                    float edgeFade = Mathf.Clamp01((0.99f - r) / 0.04f);

                    float v = Mathf.Clamp01((mainRing + innerEcho + fill) * edgeFade);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 6. Smooth Radial Bloom Orb (128x128)
        private static Texture2D BuildSoftGlow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float v = r >= 1f ? 0f : Mathf.Pow(1f - r, 2.1f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }
}
