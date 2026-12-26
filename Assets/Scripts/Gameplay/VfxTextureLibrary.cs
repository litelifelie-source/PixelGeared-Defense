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
        private static Sprite _waveCrest;
        private static Sprite _holyCross;
        private static Sprite _seaTrident;
        private static Sprite _angelWing;
        private static Sprite _tidalDragon;
        private static Sprite _sunHalo;
        private static Sprite _seraphFeather;
        private static Sprite _gracePetal;
        private static Sprite _archangelSpear;
        private static Sprite _sixWingEmblem;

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
        public static Sprite WaveCrest   => _waveCrest   ??= LoadOrBuild("fx_wave_crest",   BuildWaveCrest,   256);
        public static Sprite HolyCross   => _holyCross   ??= LoadOrBuild("fx_holy_cross",   BuildHolyCross,   256);
        public static Sprite SeaTrident  => _seaTrident  ??= LoadOrBuild("fx_sea_trident",  BuildSeaTrident,  256);
        public static Sprite AngelWing     => _angelWing     ??= LoadOrBuild("fx_angel_wing",     BuildAngelWing,     256);
        public static Sprite TidalDragon   => _tidalDragon   ??= LoadOrBuild("fx_tidal_dragon",   BuildTidalDragon,   256);
        public static Sprite SunHalo       => _sunHalo       ??= LoadOrBuild("fx_sun_halo",       BuildSunHalo,       256);
        public static Sprite SeraphFeather  => _seraphFeather  ??= LoadOrBuild("fx_seraph_feather",  BuildSeraphFeather,  256);
        public static Sprite GracePetal     => _gracePetal     ??= LoadOrBuild("fx_grace_petal",     BuildGracePetal,     256);
        public static Sprite ArchangelSpear => _archangelSpear ??= LoadOrBuild("fx_archangel_spear", BuildArchangelSpear, 256);
        public static Sprite SixWingEmblem  => _sixWingEmblem  ??= LoadOrBuild("fx_six_wing_emblem", BuildSixWingEmblem,  256);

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

        // 7. Sweeping Ocean Wave Crest / Tidal Current (256x256, travels toward +X)
        private static Texture2D BuildWaveCrest(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                float absY = Mathf.Abs(ny);
                if (absY > 0.96f) continue;

                // Vertical taper so top/bottom curve cleanly into sweeping foam tips
                float vTaper = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((0.94f - absY) / 0.34f));
                // Bowed leading wave edge with gentle organic ripple
                float ripple = Mathf.Sin(ny * 9.5f) * 0.025f + Mathf.Sin(ny * 19.0f + 0.8f) * 0.012f;
                float frontX = 0.58f - 0.54f * (ny * ny) + ripple;

                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float behind = frontX - nx;
                    if (behind < -0.10f || behind > 1.45f) continue;

                    // Leading foam crest lip (bright crisp white-cyan edge)
                    float crest = Mathf.Exp(-(behind * behind) / (0.060f * 0.060f));
                    // Secondary curling foam band right behind the lip
                    float subDist = behind - 0.16f - Mathf.Sin(ny * 14f) * 0.02f;
                    float subCrest = Mathf.Exp(-(subDist * subDist) / (0.048f * 0.048f)) * 0.58f;

                    // Smooth trailing current body with silky horizontal flow streaks
                    float body = 0f;
                    if (behind >= 0f)
                    {
                        float tailFade = Mathf.Exp(-behind * 1.95f) * Mathf.Clamp01((1.42f - behind) / 0.35f);
                        float streak1 = 0.55f + 0.45f * Mathf.Sin(ny * 18f + behind * 5.2f);
                        float streak2 = 0.65f + 0.35f * Mathf.Sin(ny * 31f - behind * 7.8f + 1.3f);
                        body = tailFade * (0.42f + 0.36f * streak1 + 0.22f * streak2);
                    }

                    // Soft leading spray ahead of the lip
                    float spray = behind < 0f ? Mathf.Exp(-(behind * behind) / (0.045f * 0.045f)) * 0.45f : 0f;

                    float alpha = Mathf.Clamp01((crest * 0.98f + subCrest + body * 0.78f + spray) * vTaper);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 8. Radiant Ornate Latin Holy Cross (256x256, matches Ascended Seraphim's staff)
        private static Texture2D BuildHolyCross(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            const float crossY = 0.24f;
            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float ay = Mathf.Abs(ny - crossY);

                    // Vertical tapered sword-like shaft (from -0.86 to +0.84) with smooth flared finials
                    float vMask = 0f;
                    {
                        float halfW;
                        float endDist = 0f;
                        if (ny >= crossY)
                        {
                            float t = Mathf.Clamp01((ny - crossY) / (0.84f - crossY));
                            float baseW = Mathf.Lerp(0.084f, 0.050f, t);
                            float flare = Mathf.Exp(-Mathf.Pow((t - 0.78f) / 0.14f, 2f)) * 0.044f;
                            halfW = (baseW + flare) * Mathf.Clamp01((1.0f - t) / 0.22f);
                            if (ny > 0.84f) endDist = ny - 0.84f;
                        }
                        else
                        {
                            float t = Mathf.Clamp01((crossY - ny) / (crossY + 0.86f));
                            float baseW = Mathf.Lerp(0.084f, 0.044f, t);
                            float flare = Mathf.Exp(-Mathf.Pow((t - 0.82f) / 0.11f, 2f)) * 0.036f;
                            halfW = (baseW + flare) * Mathf.Clamp01((1.0f - t) / 0.18f);
                            if (ny < -0.86f) endDist = -0.86f - ny;
                        }
                        float dx = Mathf.Max(0f, ax - halfW);
                        float d = Mathf.Sqrt(dx * dx + endDist * endDist);
                        float solid = (endDist <= 0f && ax <= halfW) ? 1f : Mathf.Exp(-(d * d) / (0.040f * 0.040f)) * 0.58f;
                        float spine = endDist <= 0f ? Mathf.Exp(-(ax * ax) / (0.025f * 0.025f)) * Mathf.Clamp01(halfW / 0.030f) * 0.92f : 0f;
                        vMask = Mathf.Clamp01(Mathf.Max(solid, spine));
                    }

                    // Horizontal tapered crossbar (centered at y = crossY, spanning -0.58 to +0.58)
                    float hMask = 0f;
                    {
                        float t = Mathf.Clamp01(ax / 0.58f);
                        float baseH = Mathf.Lerp(0.080f, 0.046f, t);
                        float flare = Mathf.Exp(-Mathf.Pow((t - 0.76f) / 0.14f, 2f)) * 0.040f;
                        float halfH = (baseH + flare) * Mathf.Clamp01((1.0f - t) / 0.22f);
                        float endDist = ax > 0.58f ? ax - 0.58f : 0f;
                        float dy = Mathf.Max(0f, ay - halfH);
                        float d = Mathf.Sqrt(dy * dy + endDist * endDist);
                        float solid = (endDist <= 0f && ay <= halfH) ? 1f : Mathf.Exp(-(d * d) / (0.040f * 0.040f)) * 0.58f;
                        float spine = endDist <= 0f ? Mathf.Exp(-(ay * ay) / (0.025f * 0.025f)) * Mathf.Clamp01(halfH / 0.030f) * 0.92f : 0f;
                        hMask = Mathf.Clamp01(Mathf.Max(solid, spine));
                    }

                    // Delicate halo ring & radiant core around the cross intersection
                    float distC = Mathf.Sqrt(nx * nx + (ny - crossY) * (ny - crossY));
                    float haloRing = GlowBand(distC, 0.25f, 0.016f, 0.036f) * 0.75f;
                    float core = Mathf.Exp(-(distC * distC) / (0.12f * 0.12f)) * 0.92f;
                    float softAura = Mathf.Exp(-(distC * distC) / (0.36f * 0.36f)) * 0.28f;

                    float alpha = Mathf.Clamp01(Mathf.Max(Mathf.Max(vMask, hMask), haloRing) + core * 0.55f + softAura);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 9. Bespoke Celestial-Sea Trident Spear (256x256, points downward toward -Y)
        private static Texture2D BuildSeaTrident(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    // Long central shaft (y from -0.60 up to +0.94)
                    if (ny >= -0.62f && ny <= 0.94f)
                    {
                        float sw = ny > 0.72f ? Mathf.Lerp(0.032f, 0.008f, (ny - 0.72f) / 0.22f) : 0.032f;
                        float d = Mathf.Max(0f, ax - sw);
                        v = Mathf.Max(v, d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.022f * 0.022f)) * 0.55f);
                    }

                    // Ornate collar crossbar at ny = -0.18
                    {
                        float cy = ny + 0.18f;
                        float t = Mathf.Clamp01(ax / 0.36f);
                        float ch = (0.056f + Mathf.Exp(-Mathf.Pow((t - 0.55f) / 0.20f, 2f)) * 0.024f) * Mathf.Clamp01((1f - t) / 0.25f);
                        float dy = Mathf.Max(0f, Mathf.Abs(cy) - ch);
                        float dx = Mathf.Max(0f, ax - 0.36f);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        v = Mathf.Max(v, d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.026f * 0.026f)) * 0.55f);
                    }

                    // Central crystal spearhead (pointing down from -0.18 to -0.94)
                    if (ny <= -0.14f && ny >= -0.95f)
                    {
                        float t = (-0.14f - ny) / 0.81f; // 0 at base, 1 at tip
                        float pw = t < 0.28f ? Mathf.Lerp(0.045f, 0.125f, t / 0.28f) : Mathf.Lerp(0.125f, 0.004f, (t - 0.28f) / 0.72f);
                        float d = Mathf.Max(0f, ax - pw);
                        float blade = d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.030f * 0.030f)) * 0.65f;
                        float ridge = Mathf.Exp(-(ax * ax) / (0.018f * 0.018f)) * (1f - t * 0.4f);
                        v = Mathf.Max(v, Mathf.Max(blade, ridge));
                    }

                    // Twin sweeping curved side prongs (symmetrical, razor-sharp downward tips)
                    if (ny <= -0.15f && ny >= -0.92f)
                    {
                        float t = Mathf.Clamp01((-0.15f - ny) / 0.69f);
                        float cx = 0.20f + Mathf.Sin(Mathf.Min(1f, t) * Mathf.PI * 0.72f) * 0.24f - t * 0.05f;
                        float halfW = t < 0.35f ? Mathf.Lerp(0.064f, 0.054f, t / 0.35f) : Mathf.Lerp(0.054f, 0.002f, Mathf.Clamp01((t - 0.35f) / 0.65f));
                        float endDist = ny < -0.84f ? -0.84f - ny : 0f;
                        float dx = Mathf.Max(0f, Mathf.Abs(ax - cx) - halfW);
                        float dSide = Mathf.Sqrt(dx * dx + endDist * endDist);
                        float prong = (endDist <= 0f && Mathf.Abs(ax - cx) <= halfW) ? 1f : Mathf.Exp(-(dSide * dSide) / (0.028f * 0.028f)) * 0.60f;
                        v = Mathf.Max(v, prong);
                    }

                    // Radiant pearl glow at trident crown (0, -0.18)
                    float distCrown = Mathf.Sqrt(nx * nx + (ny + 0.18f) * (ny + 0.18f));
                    float gem = Mathf.Exp(-(distCrown * distCrown) / (0.11f * 0.11f)) * 0.85f;
                    float aura = Mathf.Exp(-(distCrown * distCrown) / (0.28f * 0.28f)) * 0.28f;

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v + gem * 0.5f + aura));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 10. Bespoke Symmetrical Feathered Angel Wings Burst (256x256)
        private static Texture2D BuildAngelWing(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    // 6 layered sweeping curved angel feathers with silky rounded roots
                    for (int f = 0; f < 6; f++)
                    {
                        float fn = f / 5f;
                        float startX = 0.08f;
                        float span = Mathf.Lerp(0.95f, 0.54f, fn);
                        if (ax < startX - 0.06f || ax > span + 0.05f) continue;
                        float t = Mathf.Clamp01((ax - startX) / (span - startX));
                        float baseY = Mathf.Lerp(0.28f, -0.22f, fn);
                        float arch = Mathf.Sin(t * Mathf.PI * 0.85f) * Mathf.Lerp(0.36f, 0.12f, fn);
                        float tipDrop = t * t * Mathf.Lerp(0.18f, 0.34f, fn);
                        float cy = baseY + arch - tipDrop;
                        float width = Mathf.Sin(Mathf.Pow(t, 0.72f) * Mathf.PI) * Mathf.Lerp(0.082f, 0.048f, fn);
                        float endL = ax < startX ? startX - ax : 0f;
                        float endR = ax > span ? ax - span : 0f;
                        float dy = Mathf.Max(0f, Mathf.Abs(ny - cy) - width);
                        float d = Mathf.Sqrt(dy * dy + endL * endL + endR * endR);
                        float blade = (endL <= 0f && endR <= 0f && Mathf.Abs(ny - cy) <= width) ? 0.96f : Mathf.Exp(-(d * d) / (0.030f * 0.030f)) * 0.50f;
                        float edgeFade = Mathf.Clamp01((span - ax) / 0.10f) * Mathf.Clamp01((ax - 0.05f) / 0.14f);
                        v = Mathf.Max(v, blade * edgeFade * Mathf.Lerp(1f, 0.72f, fn));
                    }

                    // Soft radiant core orb connecting both wings gracefully
                    float dCore = Mathf.Sqrt(nx * nx * 1.5f + (ny - 0.08f) * (ny - 0.08f) * 2.1f);
                    v = Mathf.Max(v, Mathf.Exp(-(dCore * dCore) / (0.20f * 0.20f)) * 0.72f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 11. Bespoke Coiling Serpentine Tidal Dragon Arc (256x256)
        private static Texture2D BuildTidalDragon(int size)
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
                    if (r > 0.99f || r < 0.18f) { pixels[y * size + x] = Color.clear; continue; }

                    float ang = Mathf.Atan2(ny, nx); // -PI..PI
                    // Sweeping ascending dragon-body spiral wrapping ~260 deg
                    float normA = Mathf.Repeat(ang + Mathf.PI * 0.72f, Mathf.PI * 2f) / (Mathf.PI * 2f);
                    if (normA > 0.76f) { pixels[y * size + x] = Color.clear; continue; }

                    float u = normA / 0.76f; // 0 = tapered tail, 1 = fierce dragon head
                    float bodyR = Mathf.Lerp(0.42f, 0.74f, u) + Mathf.Sin(u * Mathf.PI * 3.0f) * 0.045f;
                    float halfW = (u < 0.80f ? Mathf.Lerp(0.025f, 0.110f, Mathf.Pow(u / 0.80f, 0.65f))
                                             : Mathf.Lerp(0.110f, 0.012f, (u - 0.80f) / 0.20f));
                    // Sharp undulating dragon dorsal fin crests along the outer spine
                    float dr = r - bodyR;
                    float finWave = dr > 0f ? Mathf.Pow(0.5f + 0.5f * Mathf.Sin(u * 44f), 2.2f) * 0.095f * Mathf.Clamp01(u * 2f) * (1f - Mathf.Clamp01((u - 0.80f) / 0.20f)) : 0f;
                    float dist = Mathf.Max(0f, Mathf.Abs(dr) - (halfW + finWave));
                    float body = dist <= 0f ? 0.98f : Mathf.Exp(-(dist * dist) / (0.040f * 0.040f)) * 0.58f;

                    // Luminous inner scale spine + sleek outer spray echo
                    float spine = Mathf.Exp(-(dr * dr) / (0.022f * 0.022f)) * Mathf.Clamp01(u * 1.6f);
                    float wakeDist = r - (bodyR - 0.15f);
                    float wake = Mathf.Exp(-(wakeDist * wakeDist) / (0.028f * 0.028f)) * Mathf.Clamp01(u * 1.2f) * (1f - u * 0.35f) * 0.45f;
                    float endFade = Mathf.Clamp01(u / 0.10f) * Mathf.Clamp01((1f - u) / 0.08f);

                    float v = Mathf.Clamp01((body * 0.88f + spine * 0.55f + wake) * endFade);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 12. Bespoke 12-Ray Golden Sun Halo Crown (256x256, matches Benevolent Seraphim's crown)
        private static Texture2D BuildSunHalo(int size)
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
                    if (r > 0.99f) continue;

                    float ang = Mathf.Atan2(ny, nx);
                    float ringOuter = GlowBand(r, 0.56f, 0.020f, 0.048f);
                    float ringInner = GlowBand(r, 0.44f, 0.012f, 0.030f) * 0.72f;

                    // 12 sharp alternating radiant sun spikes aligned symmetrically (0°, 30°, 60°, 90°...)
                    float spike = 0f;
                    if (r >= 0.50f)
                    {
                        float f = (ang + Mathf.PI) / (Mathf.PI * 2f) * 12f + 0.5f;
                        int idx = Mathf.FloorToInt(f) % 12;
                        float cell12 = Mathf.Repeat(f, 1f) - 0.5f;
                        float tipR = (idx % 2 == 0) ? 0.96f : 0.78f;
                        if (r <= tipR)
                        {
                            float t = Mathf.Clamp01((r - 0.54f) / (tipR - 0.54f));
                            float halfAng = Mathf.Lerp(0.115f, 0.004f, t);
                            float da = Mathf.Max(0f, Mathf.Abs(cell12) - halfAng);
                            spike = da <= 0f ? 0.95f : Mathf.Exp(-(da * da) / (0.045f * 0.045f)) * 0.55f;
                        }
                    }

                    // 12 pearl beads resting along inner halo ring
                    float beads = 0f;
                    for (int i = 0; i < 12; i++)
                    {
                        float ba = i * (Mathf.PI * 2f / 12f);
                        float dx = nx - Mathf.Cos(ba) * 0.50f;
                        float dy = ny - Mathf.Sin(ba) * 0.50f;
                        beads = Mathf.Max(beads, Mathf.Exp(-(dx * dx + dy * dy) / (0.032f * 0.032f)) * 0.85f);
                    }

                    float softFade = Mathf.Clamp01((0.99f - r) / 0.05f);
                    float v = Mathf.Clamp01(Mathf.Max(Mathf.Max(ringOuter, ringInner), Mathf.Max(spike, beads)) * softFade);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 13. Bespoke Glowing Seraph Feather (256x256, curved diagonal quill)
        private static Texture2D BuildSeraphFeather(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    // Gentle S-curve spine along vertical axis
                    if (ny < -0.92f || ny > 0.92f) continue;
                    float t = (ny + 0.92f) / 1.84f; // 0 = quill tip bottom, 1 = soft tip top
                    float curveX = Mathf.Sin(t * Mathf.PI) * 0.14f - (t - 0.5f) * 0.08f;
                    float dx = nx - curveX;
                    float adx = Mathf.Abs(dx);

                    // Quill shaft
                    float quillW = Mathf.Lerp(0.022f, 0.008f, t);
                    float quill = Mathf.Exp(-(dx * dx) / (quillW * quillW)) * Mathf.Clamp01((0.95f - t) / 0.12f);

                    // Soft feathered vane (wider around t=0.58, tapers gracefully at both ends)
                    float vaneEnv = t < 0.16f ? 0f : Mathf.Sin(Mathf.Pow(Mathf.Clamp01((t - 0.16f) / 0.84f), 0.72f) * Mathf.PI);
                    float vaneW = vaneEnv * (dx > 0f ? 0.25f : 0.19f);
                    float notch = 0.86f + 0.14f * Mathf.Sin(t * 52f - adx * 26f);
                    float dVane = Mathf.Max(0f, adx - vaneW * notch);
                    float vane = vaneEnv > 0f ? (dVane <= 0f ? 0.88f * (1f - adx / Mathf.Max(0.01f, vaneW * 1.35f) * 0.25f) : Mathf.Exp(-(dVane * dVane) / (0.042f * 0.042f)) * 0.52f) : 0f;

                    float alpha = Mathf.Clamp01(Mathf.Max(quill, vane * vaneEnv));
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 14. Bespoke 8-Petal Sacred Grace Blossom Seal (256x256)
        private static Texture2D BuildGracePetal(int size)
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
                    if (r > 0.99f) continue;

                    float ang = Mathf.Atan2(ny, nx);
                    // Outer 8 blooming lotus petals
                    float petalR = 0.58f + 0.30f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 4f)), 0.72f);
                    float outerRim = GlowBand(r, petalR, 0.022f, 0.060f);

                    // Rotated inner 8 smaller petals
                    float innerR = 0.32f + 0.22f * Mathf.Pow(Mathf.Abs(Mathf.Sin(ang * 4f)), 0.80f);
                    float innerRim = GlowBand(r, innerR, 0.016f, 0.042f) * 0.85f;

                    // Soft translucent petal body fill + radiant core
                    float fill = r < petalR ? Mathf.Clamp01(r / petalR) * 0.20f : 0f;
                    float core = Mathf.Exp(-(r * r) / (0.14f * 0.14f)) * 0.82f;
                    float edgeFade = Mathf.Clamp01((0.99f - r) / 0.05f);

                    float v = Mathf.Clamp01((Mathf.Max(outerRim, innerRim) + fill + core * 0.5f) * edgeFade);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 15. Bespoke Winged Archangel Divine Lance (256x256, points downward toward -Y)
        private static Texture2D BuildArchangelSpear(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    // Long radiant lance shaft (y from -0.25 up to +0.96)
                    if (ny >= -0.28f && ny <= 0.96f)
                    {
                        float sw = ny > 0.72f ? Mathf.Lerp(0.032f, 0.006f, (ny - 0.72f) / 0.24f) : 0.032f;
                        float d = Mathf.Max(0f, ax - sw);
                        v = Mathf.Max(v, d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.024f * 0.024f)) * 0.58f);
                    }

                    // Razor double-edged diamond spearhead (pointing down from -0.18 to -0.96)
                    if (ny <= -0.16f && ny >= -0.96f)
                    {
                        float t = (-0.16f - ny) / 0.80f;
                        float pw = t < 0.26f ? Mathf.Lerp(0.045f, 0.145f, t / 0.26f) : Mathf.Lerp(0.145f, 0.003f, (t - 0.26f) / 0.74f);
                        float d = Mathf.Max(0f, ax - pw);
                        float blade = d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.032f * 0.032f)) * 0.65f;
                        float spine = Mathf.Exp(-(ax * ax) / (0.018f * 0.018f));
                        v = Mathf.Max(v, Mathf.Max(blade, spine));
                    }

                    // Twin upturned angel guard-wings flanking the spear collar (centered around ny = -0.16)
                    for (int w = 0; w < 3; w++)
                    {
                        float wn = w / 2f;
                        float span = Mathf.Lerp(0.62f, 0.36f, wn);
                        if (ax < 0.06f || ax > span + 0.04f) continue;
                        float t = Mathf.Clamp01((ax - 0.06f) / (span - 0.06f));
                        float cy = -0.16f + Mathf.Pow(t, 0.85f) * Mathf.Lerp(0.42f, 0.16f, wn) - wn * 0.08f;
                        float hw = Mathf.Sin(Mathf.Pow(t, 0.7f) * Mathf.PI) * Mathf.Lerp(0.065f, 0.042f, wn);
                        float dy = Mathf.Max(0f, Mathf.Abs(ny - cy) - hw);
                        float dx = ax > span ? ax - span : 0f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float wing = (dx <= 0f && Mathf.Abs(ny - cy) <= hw) ? 0.96f : Mathf.Exp(-(d * d) / (0.028f * 0.028f)) * 0.55f;
                        v = Mathf.Max(v, wing * Mathf.Clamp01((ax - 0.04f) / 0.10f));
                    }

                    // Blazing diamond gem at the winged collar
                    float dc = Mathf.Sqrt(nx * nx + (ny + 0.16f) * (ny + 0.16f));
                    v = Mathf.Max(v, Mathf.Exp(-(dc * dc) / (0.11f * 0.11f)) * 0.92f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 16. Bespoke Six-Winged Seraphim Divine Emblem (256x256)
        private static Texture2D BuildSixWingEmblem(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            // Three symmetrical wing-pair angles: upper (+36°), middle (0°), lower (-34°)
            float[] baseAngles = { 0.62f, 0.00f, -0.58f };
            float[] wingLengths = { 0.88f, 0.96f, 0.82f };

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    for (int p = 0; p < 3; p++)
                    {
                        float ca = Mathf.Cos(baseAngles[p]);
                        float sa = Mathf.Sin(baseAngles[p]);
                        // Rotate into wing-local frame (+lx outward, ly perpendicular)
                        float lx = ax * ca + ny * sa;
                        float ly = -ax * sa + ny * ca;
                        float len = wingLengths[p];
                        if (lx < 0.08f || lx > len + 0.05f) continue;

                        float t = Mathf.Clamp01((lx - 0.08f) / (len - 0.08f));
                        // 3 feathered sub-blades per wing for crisp majestic silhouette
                        for (int b = 0; b < 3; b++)
                        {
                            float bn = b / 2f;
                            float bLen = Mathf.Lerp(1.0f, 0.72f, bn);
                            if (t > bLen) continue;
                            float bt = t / bLen;
                            float cy = Mathf.Sin(bt * Mathf.PI * 0.80f) * 0.07f - bn * 0.075f * (0.4f + 0.6f * bt);
                            float hw = Mathf.Sin(Mathf.Pow(bt, 0.68f) * Mathf.PI) * Mathf.Lerp(0.068f, 0.044f, bn);
                            float dy = Mathf.Max(0f, Mathf.Abs(ly - cy) - hw);
                            float blade = dy <= 0f ? 0.96f : Mathf.Exp(-(dy * dy) / (0.026f * 0.026f)) * 0.52f;
                            v = Mathf.Max(v, blade * Mathf.Clamp01((lx - 0.07f) / 0.12f) * Mathf.Lerp(1f, 0.78f, bn));
                        }
                    }

                    // Radiant central divine star-core uniting all 6 wings
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float rayH = Mathf.Exp(-(ny * ny) / (0.022f * 0.022f)) * Mathf.Exp(-ax * 2.8f) * 0.88f;
                    float rayV = Mathf.Exp(-(nx * nx) / (0.022f * 0.022f)) * Mathf.Exp(-Mathf.Abs(ny) * 2.6f) * 0.92f;
                    float core = Mathf.Exp(-(r * r) / (0.17f * 0.17f)) * 0.95f;
                    float ring = GlowBand(r, 0.28f, 0.014f, 0.032f) * 0.75f;

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(v, Mathf.Max(ring, Mathf.Max(rayH, rayV))) + core * 0.55f));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }
}
