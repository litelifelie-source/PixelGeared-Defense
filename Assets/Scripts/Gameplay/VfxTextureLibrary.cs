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
        private static Sprite _solarArrow;
        private static Sprite _celestialBow;
        private static Sprite _reaperScythe;
        private static Sprite _shadowClaw;
        private static Sprite _nightmareEye;
        private static Sprite _dragonCrown;
        private static Sprite _dragonFangSlash;
        private static Sprite _emberDragon;
        private static Sprite _tidalArrow;
        private static Sprite _eclipseCrest;
        private static Sprite _sacredHalo;
        private static Sprite _sacredFlameBlade;
        private static Sprite _snowflakeCrest;
        private static Sprite _frostCrystal;
        private static Sprite _frostGreatsword;
        private static Sprite _iceLotus;
        private static Sprite _starHarpEmblem;
        private static Sprite _moonPhaseHalo;
        private static Sprite _dreamButterfly;
        private static Sprite _doomHalo;
        private static Sprite _annihilationSigil;
        private static Sprite _annihilationScythe;
        private static Sprite _twilightMoonHalo;
        private static Sprite _dimensionalRift;
        private static Sprite _soulChain;
        private static Sprite _soulLantern;
        private static Sprite _obsidianFeather;
        private static Sprite _twilightScytheSlash;
        private static Sprite _voidScytheSlash;
        private static Sprite _cosmicVortex;
        private static Sprite _lightningBolt;
        private static Sprite _seraphHalo;
        private static Sprite _celestialStarArrow;
        private static Sprite _murimSpiritSword;
        private static Sprite _wujiDragonBlade;
        private static Sprite _taijiSwordArray;
        private static Sprite _inkCrimsonSlash;
        private static Sprite _goldenInkDragon;
        private static Sprite _crimsonEclipseHalo;
        private static Sprite _hellfireDragon;
        private static Sprite _hellfireSlash;
        private static Sprite _magmaCrater;
        private static Sprite _ruinMeteor;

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
        public static Sprite SolarArrow     => _solarArrow     ??= LoadOrBuild("fx_solar_arrow",     BuildSolarArrow,     256);
        public static Sprite CelestialBow   => _celestialBow   ??= LoadOrBuild("fx_celestial_bow",   BuildCelestialBow,   256);
        public static Sprite ReaperScythe   => _reaperScythe   ??= LoadOrBuild("fx_reaper_scythe",   BuildReaperScythe,   256);
        public static Sprite ShadowClaw     => _shadowClaw     ??= LoadOrBuild("fx_shadow_claw",     BuildShadowClaw,     256);
        public static Sprite NightmareEye    => _nightmareEye    ??= LoadOrBuild("fx_nightmare_eye",    BuildNightmareEye,    256);
        public static Sprite DragonCrown     => _dragonCrown     ??= LoadOrBuild("fx_dragon_crown",     BuildDragonCrown,     256);
        public static Sprite DragonFangSlash => _dragonFangSlash ??= LoadOrBuild("fx_dragon_fang_slash", BuildDragonFangSlash, 256);
        public static Sprite EmberDragon     => _emberDragon     ??= LoadOrBuild("fx_ember_dragon",     BuildEmberDragon,     256);
        public static Sprite TidalArrow      => _tidalArrow      ??= LoadOrBuild("fx_tidal_arrow",      BuildTidalArrow,      256);
        public static Sprite EclipseCrest     => _eclipseCrest     ??= LoadOrBuild("fx_eclipse_crest",     BuildEclipseCrest,     256);
        public static Sprite SacredHalo       => _sacredHalo       ??= LoadOrBuild("fx_sacred_halo",       BuildSacredHalo,       256);
        public static Sprite SacredFlameBlade => _sacredFlameBlade ??= LoadOrBuild("fx_sacred_flame_blade", BuildSacredFlameBlade, 256);
        public static Sprite SnowflakeCrest   => _snowflakeCrest   ??= LoadOrBuild("fx_snowflake_crest",    BuildSnowflakeCrest,   256);
        public static Sprite FrostCrystal     => _frostCrystal     ??= LoadOrBuild("fx_frost_crystal",      BuildFrostCrystal,     256);
        public static Sprite FrostGreatsword  => _frostGreatsword  ??= LoadOrBuild("fx_frost_greatsword",   BuildFrostGreatsword,  256);
        public static Sprite IceLotus         => _iceLotus         ??= LoadOrBuild("fx_ice_lotus",          BuildIceLotus,         256);
        public static Sprite StarHarpEmblem   => _starHarpEmblem   ??= LoadOrBuild("fx_star_harp_emblem",   BuildStarHarpEmblem,   256);
        public static Sprite MoonPhaseHalo    => _moonPhaseHalo    ??= LoadOrBuild("fx_moon_phase_halo",    BuildMoonPhaseHalo,    256);
        public static Sprite DreamButterfly   => _dreamButterfly   ??= LoadOrBuild("fx_dream_butterfly",    BuildDreamButterfly,   256);
        public static Sprite DoomHalo         => _doomHalo         ??= LoadOrBuild("fx_doom_halo",          BuildDoomHalo,         256);
        public static Sprite AnnihilationSigil  => _annihilationSigil  ??= LoadOrBuild("fx_annihilation_sigil",  BuildAnnihilationSigil,  256);
        public static Sprite AnnihilationScythe => _annihilationScythe ??= LoadOrBuild("fx_annihilation_scythe", BuildAnnihilationScythe, 256);
        public static Sprite TwilightMoonHalo   => _twilightMoonHalo   ??= LoadOrBuild("fx_twilight_moon_halo",  BuildTwilightMoonHalo,   256);
        public static Sprite DimensionalRift    => _dimensionalRift    ??= LoadOrBuild("fx_dimensional_rift",    BuildDimensionalRift,    256);
        public static Sprite SoulChain          => _soulChain          ??= LoadOrBuild("fx_soul_chain",          BuildSoulChain,          256);
        public static Sprite SoulLantern        => _soulLantern        ??= LoadOrBuild("fx_soul_lantern",        BuildSoulLantern,        256);
        public static Sprite ObsidianFeather     => _obsidianFeather     ??= LoadOrBuild("fx_obsidian_feather",      BuildObsidianFeather, 256);
        public static Sprite TwilightScytheSlash => _twilightScytheSlash ??= LoadOrBuild("fx_twilight_scythe_slash", BuildAnnihilationScythe, 256);
        public static Sprite VoidScytheSlash     => _voidScytheSlash     ??= LoadOrBuild("fx_void_scythe_slash",     BuildAnnihilationScythe, 256);
        public static Sprite CosmicVortex        => _cosmicVortex        ??= LoadOrBuild("fx_cosmic_vortex",         BuildVortex, 256);
        public static Sprite LightningBolt       => _lightningBolt       ??= LoadOrBuild("fx_lightning_bolt",        BuildSoftGlow, 256);
        public static Sprite SeraphHalo          => _seraphHalo          ??= LoadOrBuild("fx_seraph_halo",           BuildSunHalo,  256);
        public static Sprite CelestialStarArrow  => _celestialStarArrow  ??= LoadOrBuild("fx_celestial_star_arrow",  BuildSolarArrow, 256);
        public static Sprite MurimSpiritSword    => _murimSpiritSword    ??= LoadOrBuild("fx_murim_spirit_sword",    BuildSacredFlameBlade, 256);
        public static Sprite WujiDragonBlade     => _wujiDragonBlade     ??= LoadOrBuild("fx_wuji_dragon_blade",     BuildSacredFlameBlade, 256);
        public static Sprite TaijiSwordArray     => _taijiSwordArray     ??= LoadOrBuild("fx_taiji_sword_array",     BuildMagicCircle, 256);
        public static Sprite InkCrimsonSlash     => _inkCrimsonSlash     ??= LoadOrBuild("fx_ink_crimson_slash",     BuildDragonFangSlash, 256);
        public static Sprite GoldenInkDragon     => _goldenInkDragon     ??= LoadOrBuild("fx_golden_ink_dragon",     BuildEmberDragon, 256);
        public static Sprite CrimsonEclipseHalo  => _crimsonEclipseHalo  ??= LoadOrBuild("fx_crimson_eclipse_halo",  BuildSacredHalo, 256);
        public static Sprite HellfireDragon      => _hellfireDragon      ??= LoadOrBuild("fx_hellfire_dragon",       BuildEmberDragon, 256);
        public static Sprite HellfireSlash       => _hellfireSlash       ??= LoadOrBuild("fx_hellfire_slash",        BuildDragonFangSlash, 256);
        public static Sprite MagmaCrater         => _magmaCrater         ??= LoadOrBuild("fx_magma_crater",          BuildMagicCircle, 256);
        public static Sprite RuinMeteor          => _ruinMeteor          ??= LoadOrBuild("fx_ruin_meteor",           BuildSacredFlameBlade, 256);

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

        // 17. Bespoke Celestial Solar Arrow (256x256, points downward toward -Y)
        private static Texture2D BuildSolarArrow(int size)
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

                    // Slender glowing arrow shaft (-0.42 to +0.86)
                    if (ny >= -0.46f && ny <= 0.88f)
                    {
                        float d = Mathf.Max(0f, ax - 0.024f);
                        v = Mathf.Max(v, d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.022f * 0.022f)) * 0.62f);
                    }

                    // Razor barbed crystal arrowhead (-0.34 to -0.96)
                    if (ny <= -0.34f && ny >= -0.96f)
                    {
                        float t = (-0.34f - ny) / 0.62f;
                        float pw = t < 0.22f ? Mathf.Lerp(0.155f, 0.130f, t / 0.22f) : Mathf.Lerp(0.130f, 0.002f, (t - 0.22f) / 0.78f);
                        // Slight inward barb notch right at the rear
                        if (t < 0.14f && ax < 0.055f) pw = 0.025f;
                        float d = Mathf.Max(0f, ax - pw);
                        float head = d <= 0f ? 1f : Mathf.Exp(-(d * d) / (0.030f * 0.030f)) * 0.68f;
                        float spine = Mathf.Exp(-(ax * ax) / (0.020f * 0.020f));
                        v = Mathf.Max(v, Mathf.Max(head, spine));
                    }

                    // Swept twin feathered fletching tail (+0.48 to +0.94)
                    if (ny >= 0.44f && ny <= 0.94f)
                    {
                        float t = (ny - 0.44f) / 0.50f;
                        float cx = Mathf.Lerp(0.03f, 0.18f, t);
                        float hw = Mathf.Sin(t * Mathf.PI) * 0.058f;
                        float df = Mathf.Max(0f, Mathf.Abs(ax - cx) - hw);
                        float fin = df <= 0f ? 0.94f : Mathf.Exp(-(df * df) / (0.026f * 0.026f)) * 0.55f;
                        v = Mathf.Max(v, fin);
                    }

                    // Bright solar star glint at the arrowhead collar
                    float dc = Mathf.Sqrt(nx * nx + (ny + 0.42f) * (ny + 0.42f));
                    v = Mathf.Max(v, Mathf.Exp(-(dc * dc) / (0.10f * 0.10f)) * 0.85f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 18. Bespoke Astral Recurve Bow Arc (256x256, aims toward +X)
        private static Texture2D BuildCelestialBow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                float ay = Mathf.Abs(ny);
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float v = 0f;

                    // Ornate recurve bow limbs bowing outward toward +X
                    if (ay <= 0.90f)
                    {
                        float t = ay / 0.90f;
                        float limbX = 0.42f - t * t * 0.72f + Mathf.Pow(Mathf.Max(0f, t - 0.65f), 2f) * 1.4f;
                        float hw = Mathf.Lerp(0.068f, 0.022f, t) + Mathf.Exp(-Mathf.Pow((t - 0.12f) / 0.08f, 2f)) * 0.028f;
                        float dx = Mathf.Max(0f, Mathf.Abs(nx - limbX) - hw);
                        float endCap = ay > 0.86f ? (ay - 0.86f) * 2f : 0f;
                        float d = Mathf.Sqrt(dx * dx + endCap * endCap);
                        v = Mathf.Max(v, d <= 0f ? 0.98f : Mathf.Exp(-(d * d) / (0.032f * 0.032f)) * 0.60f);

                        // Taut drawn energy bowstring locked directly into both limb tips (-0.1285, ±0.90)
                        if (ay <= 0.89f)
                        {
                            float strX = Mathf.Lerp(-0.52f, -0.1285f, t);
                            float ds = Mathf.Abs(nx - strX);
                            v = Mathf.Max(v, Mathf.Exp(-(ds * ds) / (0.015f * 0.015f)) * 0.78f);
                        }
                    }

                    // Radiant arrow-nock flare at bowstring center (-0.52, 0)
                    float dn = Mathf.Sqrt((nx + 0.52f) * (nx + 0.52f) + ny * ny);
                    v = Mathf.Max(v, Mathf.Exp(-(dn * dn) / (0.11f * 0.11f)) * 0.92f);

                    // Golden grip jewel at front center (0.42, 0)
                    float dg = Mathf.Sqrt((nx - 0.42f) * (nx - 0.42f) + ny * ny);
                    v = Mathf.Max(v, Mathf.Exp(-(dg * dg) / (0.09f * 0.09f)) * 0.85f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 19. Bespoke Curved War-Scythe Blade (256x256, sweeping crescent sickle)
        private static Texture2D BuildReaperScythe(int size)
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
                    if (r > 0.99f || r < 0.25f) continue;

                    float ang = Mathf.Atan2(ny, nx);
                    // Deep sickle arc sweeping from -10° around to +165°
                    float span = Mathf.Repeat(ang + 0.20f, Mathf.PI * 2f);
                    if (span > 3.15f) continue;
                    float t = span / 3.15f; // 0 = collar hilt, 1 = razor hooked tip

                    float outerR = Mathf.Lerp(0.76f, 0.88f, Mathf.Sin(t * Mathf.PI * 0.7f));
                    float bladeThick = Mathf.Lerp(0.24f, 0.015f, Mathf.Pow(t, 0.82f));
                    // Sharp inner curved hook notch near the blade tip
                    if (t > 0.72f) bladeThick *= Mathf.Lerp(1f, 0.45f, (t - 0.72f) / 0.28f);
                    float innerR = outerR - bladeThick;

                    float midR = (outerR + innerR) * 0.5f;
                    float halfT = bladeThick * 0.5f;
                    float d = Mathf.Max(0f, Mathf.Abs(r - midR) - halfT);
                    float body = d <= 0f ? 0.96f : Mathf.Exp(-(d * d) / (0.042f * 0.042f)) * 0.58f;

                    // Blazing razor edge along the INNER concave cutting curve
                    float edgeD = Mathf.Abs(r - innerR);
                    float razor = Mathf.Exp(-(edgeD * edgeD) / (0.022f * 0.022f)) * Mathf.Clamp01(t * 2.2f);
                    float tipFade = Mathf.Clamp01(t / 0.06f) * Mathf.Clamp01((1f - t) / 0.05f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(body, razor) * tipFade));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 20. Bespoke Triple Jagged Shadow Claw Rips (256x256, diagonal slashes)
        private static Texture2D BuildShadowClaw(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            float[] offsets = { -0.26f, 0.0f, 0.26f };
            float[] lengths = { 0.76f, 0.92f, 0.74f };
            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    // Rotate 45° so slashes rip diagonally bottom-left -> top-right
                    float u = (nx + ny) * 0.7071f;
                    float w = (-nx + ny) * 0.7071f;
                    float v = 0f;

                    for (int i = 0; i < 3; i++)
                    {
                        float len = lengths[i];
                        if (Mathf.Abs(u) > len) continue;
                        float tu = u / len; // -1..1
                        float taper = Mathf.Pow(1f - tu * tu, 0.85f);
                        float bend = offsets[i] + Mathf.Sin(tu * 2.4f) * 0.032f;
                        float dw = Mathf.Abs(w - bend);
                        float hw = 0.064f * taper;
                        float d = Mathf.Max(0f, dw - hw);
                        float gash = d <= 0f ? 0.98f : Mathf.Exp(-(d * d) / (0.032f * 0.032f)) * 0.56f;
                        v = Mathf.Max(v, gash * taper);
                    }
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 21. Bespoke Menacing Twin Nightmare Eyes (256x256)
        private static Texture2D BuildNightmareEye(int size)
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
                    // Symmetrical sharp angry slanted eyes at (±0.38, 0.02)
                    float ex = ax - 0.38f;
                    float ey = ny - 0.02f - (ax - 0.38f) * 0.34f; // fierce downward inner slant
                    float eyeShape = Mathf.Sqrt((ex * ex) / (0.28f * 0.28f) + (ey * ey) / (0.11f * 0.11f));
                    float iris = eyeShape <= 1f ? Mathf.Pow(1f - eyeShape * 0.55f, 0.7f) : 0f;
                    float glow = Mathf.Exp(-(eyeShape * eyeShape) / (1.35f * 1.35f)) * 0.62f;

                    // Vertical fiery eye-streak flare tail
                    float flare = Mathf.Exp(-(ex * ex) / (0.10f * 0.10f)) * Mathf.Exp(-(ey * ey) / (0.22f * 0.22f)) * 0.48f;
                    float v = Mathf.Clamp01(Mathf.Max(iris, glow) + flare * 0.55f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static float DistToSegmentTaper(Vector2 p, Vector2 a, Vector2 b, float r0, float r1)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Mathf.Max(0.0001f, Vector2.Dot(ba, ba)));
            return (pa - ba * h).magnitude - Mathf.Lerp(r0, r1, h);
        }

        // 22. Bespoke Dragon Sovereign Royal Horn Crown Emblem (256x256)
        private static Texture2D BuildDragonCrown(int size)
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
                    Vector2 p = new Vector2(ax, ny);
                    float core = 0f;
                    float glow = 0f;

                    // Sweeping lower crown band
                    float bandY = -0.34f + 0.14f * (ax * ax);
                    if (ax <= 0.66f)
                    {
                        float dBand = Mathf.Abs(ny - bandY);
                        float bw = Mathf.Lerp(0.088f, 0.044f, ax / 0.66f);
                        float sdf = dBand - bw;
                        if (sdf <= 0f)
                            core = Mathf.Max(core, (dBand < bw * 0.42f && ax > 0.14f && ax < 0.52f) ? 0.30f : 0.92f);
                        glow = Mathf.Max(glow, sdf <= 0f ? 0.4f : Mathf.Exp(-(sdf * sdf) / (0.040f * 0.040f)) * 0.52f);
                    }

                    // Sweeping curved outer dragon horns
                    int segs = 20;
                    float dHorn = 999f;
                    for (int i = 0; i < segs; i++)
                    {
                        float t0 = (float)i / segs, t1 = (float)(i + 1) / segs;
                        Vector2 a = new Vector2(0.44f + 0.38f * Mathf.Sin(t0 * 2.02f) - 0.15f * t0 * t0,
                                                -0.28f + 1.08f * t0 + 0.08f * Mathf.Sin(t0 * Mathf.PI));
                        Vector2 b = new Vector2(0.44f + 0.38f * Mathf.Sin(t1 * 2.02f) - 0.15f * t1 * t1,
                                                -0.28f + 1.08f * t1 + 0.08f * Mathf.Sin(t1 * Mathf.PI));
                        float r0 = Mathf.Lerp(0.088f, 0.004f, Mathf.Pow(t0, 0.72f));
                        float r1 = Mathf.Lerp(0.088f, 0.004f, Mathf.Pow(t1, 0.72f));
                        dHorn = Mathf.Min(dHorn, DistToSegmentTaper(p, a, b, r0, r1));
                    }
                    if (dHorn <= 0f) core = Mathf.Max(core, dHorn > -0.025f ? 1.0f : 0.90f);
                    glow = Mathf.Max(glow, dHorn <= 0f ? 0.4f : Mathf.Exp(-(dHorn * dHorn) / (0.036f * 0.036f)) * 0.52f);

                    // Side royal crown spikes
                    float dMid = DistToSegmentTaper(p, new Vector2(0.30f, -0.26f), new Vector2(0.42f, 0.34f), 0.068f, 0.004f);
                    if (dMid <= 0f) core = Mathf.Max(core, 0.88f);
                    glow = Mathf.Max(glow, dMid <= 0f ? 0.4f : Mathf.Exp(-(dMid * dMid) / (0.032f * 0.032f)) * 0.48f);

                    // Tall pointed sovereign central spire with beveled recessed face
                    if (ny >= -0.32f && ny <= 0.76f)
                    {
                        float tc = (ny + 0.32f) / 1.08f;
                        float hw = tc < 0.36f
                            ? Mathf.Lerp(0.095f, 0.185f, tc / 0.36f)
                            : Mathf.Lerp(0.185f, 0.001f, Mathf.Pow((tc - 0.36f) / 0.64f, 0.92f));
                        float sdf = ax - hw;
                        if (sdf <= 0f) core = Mathf.Max(core, -sdf < 0.036f ? 1.0f : 0.38f);
                        glow = Mathf.Max(glow, sdf <= 0f ? 0.35f : Mathf.Exp(-(sdf * sdf) / (0.036f * 0.036f)) * 0.52f);
                    }

                    // Recessed diamond jewel with blazing inner glint
                    float jd = (ax / 0.092f) + Mathf.Abs(ny - 0.08f) / 0.165f;
                    if (jd < 1.0f)
                    {
                        core = jd < 0.48f ? 1.0f : Mathf.Lerp(0.65f, 0.18f, (jd - 0.48f) / 0.52f);
                    }
                    glow = Mathf.Max(glow, Mathf.Exp(-((ax * ax) + (ny - 0.08f) * (ny - 0.08f)) / (0.20f * 0.20f)) * 0.38f);

                    // Chin crest below central band
                    float dLow = DistToSegmentTaper(p, new Vector2(0f, -0.58f), new Vector2(0.15f, -0.34f), 0.012f, 0.042f);
                    if (dLow <= 0f) core = Mathf.Max(core, 0.90f);
                    glow = Mathf.Max(glow, dLow <= 0f ? 0.35f : Mathf.Exp(-(dLow * dLow) / (0.028f * 0.028f)) * 0.50f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(core, glow)));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 23. Bespoke Sweeping Flame-Crest Greatsword Slash (256x256, centered facing +Y)
        private static Texture2D BuildDragonFangSlash(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float cx = nx, cy = ny + 0.18f;
                    float r = Mathf.Sqrt(cx * cx + cy * cy);
                    float ang = Mathf.Atan2(cy, cx);
                    float v = 0f;

                    if (r > 0.15f && r < 1.05f)
                    {
                        float span = Mathf.Repeat(ang - 0.18f, Mathf.PI * 2f);
                        if (span <= 2.78f)
                        {
                            float t = span / 2.78f;
                            float taper = Mathf.Sin(t * Mathf.PI);
                            float midR = 0.66f + 0.06f * taper;
                            float innerR = midR - 0.075f * Mathf.Pow(taper, 0.72f);
                            float skew = (t - 0.5f) * 1.4f;
                            float f1 = Mathf.Abs(Mathf.Sin((t + (r - midR) * skew * 0.45f) * Mathf.PI * 7.0f));
                            float f2 = Mathf.Abs(Mathf.Sin((t - (r - midR) * 0.35f) * Mathf.PI * 13.0f));
                            float outerFlare = 0.25f * taper * (0.28f + 0.55f * Mathf.Pow(f1, 1.8f) + 0.25f * f2);
                            float outerR = midR + outerFlare;

                            if (r >= innerR && r <= outerR)
                            {
                                float rel = (r - innerR) / Mathf.Max(0.001f, outerR - innerR);
                                v = Mathf.Clamp01(Mathf.Lerp(1.0f, 0.22f, Mathf.Pow(rel, 0.85f)) * (0.45f + 0.55f * taper));
                            }
                            else
                            {
                                float d = r < innerR ? innerR - r : r - outerR;
                                v = Mathf.Exp(-(d * d) / (0.032f * 0.032f)) * 0.48f * taper;
                            }
                            float dEdge = Mathf.Abs(r - (innerR + 0.020f));
                            v = Mathf.Max(v, Mathf.Exp(-(dEdge * dEdge) / (0.017f * 0.017f)) * Mathf.Pow(taper, 0.6f));
                        }
                    }
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 24. Bespoke Coiled Sovereign Ember Dragon Silhouette (256x256, roaring right)
        private static Texture2D BuildEmberDragon(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            const int N = 40;
            Vector2[] pts = new Vector2[N + 1];
            float[] rads = new float[N + 1];
            for (int i = 0; i <= N; i++)
            {
                float t = (float)i / N;
                pts[i] = new Vector2(
                    Mathf.Lerp(-0.88f, 0.48f, t),
                    -0.32f + 0.52f * t * t + 0.24f * Mathf.Sin(t * Mathf.PI * 1.85f));
                float profile = Mathf.Pow(Mathf.Sin(t * Mathf.PI * 0.85f), 0.72f);
                rads[i] = Mathf.Lerp(0.008f, 0.135f, profile) * (t < 0.12f ? t / 0.12f : 1f);
                if (t > 0.78f) rads[i] = Mathf.Lerp(rads[i], 0.095f, (t - 0.78f) / 0.22f);
            }
            int[] finIdx = { 6, 11, 16, 22, 28, 34, 38 };
            Vector2 head = pts[N];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    Vector2 p = new Vector2(nx, ny);
                    float sdf = 999f;

                    for (int i = 0; i < N; i++)
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, pts[i], pts[i + 1], rads[i], rads[i + 1]));

                    // Swept dorsal flame fins along the S-curved spine
                    for (int k = 0; k < finIdx.Length; k++)
                    {
                        int idx = finIdx[k];
                        Vector2 bp = pts[idx] + new Vector2(0f, rads[idx] * 0.5f);
                        float len = 0.13f + 0.045f * (k % 2);
                        Vector2 mp = bp + new Vector2(-0.09f, len * 0.65f);
                        Vector2 tp = bp + new Vector2(-0.20f, len * 0.90f);
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, bp, mp, 0.040f, 0.020f));
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, mp, tp, 0.020f, 0.003f));
                    }

                    // Clean forked flame whip tail starting from tail tip
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, pts[0], pts[0] + new Vector2(-0.10f, 0.14f), 0.016f, 0.002f));

                    // Sculpted angular dragon head, hooked snout, roaring jaw & fangs
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, head + new Vector2(-0.04f, 0.06f), head + new Vector2(0.18f, 0.10f), 0.105f, 0.070f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, head + new Vector2(0.12f, 0.08f), head + new Vector2(0.42f, 0.02f), 0.075f, 0.028f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, head + new Vector2(0.36f, 0.04f), head + new Vector2(0.43f, -0.04f), 0.030f, 0.006f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, head + new Vector2(0.04f, -0.04f), head + new Vector2(0.34f, -0.18f), 0.056f, 0.018f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, head + new Vector2(0.30f, -0.16f), head + new Vector2(0.34f, -0.10f), 0.020f, 0.004f));

                    // Swept twin curved royal horns
                    for (int i = 0; i < 8; i++)
                    {
                        float t0 = (float)i / 8f, t1 = (float)(i + 1) / 8f;
                        Vector2 h0 = head + new Vector2(0.02f - 0.34f * t0, 0.11f + 0.34f * t0 - 0.08f * Mathf.Sin(t0 * Mathf.PI));
                        Vector2 h1 = head + new Vector2(0.02f - 0.34f * t1, 0.11f + 0.34f * t1 - 0.08f * Mathf.Sin(t1 * Mathf.PI));
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, h0, h1, Mathf.Lerp(0.052f, 0.004f, t0), Mathf.Lerp(0.052f, 0.004f, t1)));
                        Vector2 c0 = head + new Vector2(-0.01f - 0.28f * t0, 0.03f + 0.12f * t0);
                        Vector2 c1 = head + new Vector2(-0.01f - 0.28f * t1, 0.03f + 0.12f * t1);
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, c0, c1, Mathf.Lerp(0.036f, 0.003f, t0), Mathf.Lerp(0.036f, 0.003f, t1)));
                    }

                    float v = sdf <= 0f
                        ? Mathf.Lerp(0.98f, 0.62f, Mathf.Clamp01(-sdf / 0.11f) * 0.65f)
                        : Mathf.Exp(-(sdf * sdf) / (0.044f * 0.044f)) * 0.52f;

                    // Fierce glowing slit eye
                    float ex = nx - (head.x + 0.13f), ey = ny - (head.y + 0.07f);
                    float erx = (ex * 0.94f - ey * 0.34f) / 0.052f;
                    float ery = (ex * 0.34f + ey * 0.94f) / 0.022f;
                    if (erx * erx + ery * ery < 1.0f) v = 1.0f;

                    // Fiery breath burst between open jaws
                    float bx = nx - (head.x + 0.34f), by = ny - (head.y - 0.07f);
                    v = Mathf.Max(v, Mathf.Exp(-(bx * bx + by * by) / (0.12f * 0.12f)) * 0.78f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 25. Bespoke Solar-Tidal Trident Arrow with Double-Helix Water Ribbons (256x256, tip at -Y)
        private static Texture2D BuildTidalArrow(int size)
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
                    Vector2 p = new Vector2(ax, ny);
                    float sdf = 999f;

                    // Sleek arrow shaft
                    if (ny >= -0.78f && ny <= 0.84f)
                        sdf = Mathf.Min(sdf, ax - 0.026f);

                    // Razor-sharp tapered central spearhead pointing downward (-0.93)
                    if (ny >= -0.93f && ny <= -0.34f)
                    {
                        float t = (ny + 0.93f) / 0.59f;
                        float hw = t < 0.72f
                            ? Mathf.Lerp(0.002f, 0.095f, Mathf.Pow(t / 0.72f, 0.82f))
                            : Mathf.Lerp(0.095f, 0.020f, (t - 0.72f) / 0.28f);
                        sdf = Mathf.Min(sdf, ax - hw);
                    }

                    // Swept twin trident side barbs
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, new Vector2(0.04f, -0.44f), new Vector2(0.24f, -0.66f), 0.030f, 0.004f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(p, new Vector2(0.04f, -0.44f), new Vector2(0.24f, -0.26f), 0.024f, 0.004f));

                    // Swept arrow fletching near tail
                    for (int f = 0; f < 2; f++)
                    {
                        float fy = 0.52f + f * 0.17f;
                        sdf = Mathf.Min(sdf, DistToSegmentTaper(p, new Vector2(0.02f, fy), new Vector2(0.22f, fy + 0.16f), 0.024f, 0.003f));
                    }

                    // Spiraling twin water-ribbon helix wrapping around the shaft
                    float ribbon = 0f;
                    if (ny > -0.60f && ny < 0.76f)
                    {
                        float phase = (ny + 0.60f) * 8.5f;
                        float env = Mathf.Sin(((ny + 0.60f) / 1.36f) * Mathf.PI);
                        float rx1 = Mathf.Sin(phase) * 0.22f * env;
                        float rx2 = -Mathf.Sin(phase) * 0.22f * env;
                        float dr1 = Mathf.Abs(nx - rx1);
                        float dr2 = Mathf.Abs(nx - rx2);
                        float rw = Mathf.Max(0.010f, 0.036f * env);
                        ribbon = Mathf.Max(
                            Mathf.Exp(-(dr1 * dr1) / (rw * rw)) * 0.86f,
                            Mathf.Exp(-(dr2 * dr2) / (rw * rw)) * 0.66f) * env;
                    }

                    float body = sdf <= 0f ? 1.0f : Mathf.Exp(-(sdf * sdf) / (0.032f * 0.032f)) * 0.52f;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(body, ribbon)));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 26. Bespoke Solar Eclipse Sun-Ray Crown + 4 Swirling Tidal Wave Arcs (256x256)
        private static Texture2D BuildEclipseCrest(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    // Crisp radiant solar halo ring
                    float dRing = Mathf.Abs(r - 0.44f);
                    v = Mathf.Max(v, Mathf.Exp(-(dRing * dRing) / (0.040f * 0.040f)) * 0.96f);

                    // 12 needle-sharp alternating sun rays
                    float rayPhase = Mathf.Abs(Mathf.Cos(ang * 6f));
                    if (r > 0.42f && r < 0.90f)
                    {
                        float isMajor = Mathf.Abs(Mathf.Cos(ang * 3f)) > 0.5f ? 1f : 0f;
                        float maxRay = Mathf.Lerp(0.68f, 0.88f, isMajor);
                        if (r <= maxRay)
                        {
                            float rayT = Mathf.Clamp01((r - 0.42f) / (maxRay - 0.42f));
                            float sharpness = Mathf.Lerp(0.86f, 0.9992f, Mathf.Pow(rayT, 0.78f));
                            if (rayPhase > sharpness)
                            {
                                float edge = Mathf.Clamp01((rayPhase - sharpness) / Mathf.Max(0.0005f, 1f - sharpness) * 1.5f);
                                v = Mathf.Max(v, edge * (1f - rayT * 0.25f));
                            }
                        }
                    }

                    // 4 graceful spiraling ocean-wave arcs orbiting the sun crown
                    for (int i = 0; i < 4; i++)
                    {
                        float baseAng = i * (Mathf.PI * 0.5f);
                        float da = Mathf.Repeat(ang - baseAng, Mathf.PI * 2f);
                        if (da < 1.25f)
                        {
                            float t = da / 1.25f;
                            float waveR = Mathf.Lerp(0.56f, 0.92f, Mathf.Pow(t, 0.78f));
                            float thick = Mathf.Lerp(0.052f, 0.003f, t);
                            float dw = Mathf.Max(0f, Mathf.Abs(r - waveR) - thick * 0.45f);
                            float waveVal = Mathf.Exp(-(dw * dw) / (0.026f * 0.026f)) * Mathf.Sin(t * Mathf.PI) * 0.94f;
                            v = Mathf.Max(v, waveVal);
                        }
                    }

                    // Inner crescent/solar core ring
                    float dInner = Mathf.Abs(r - 0.25f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.026f * 0.026f)) * 0.65f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 27. Bespoke Sacred Flame Lord Spiked Diamond-Ruby Halo Ring (256x256)
        private static Texture2D BuildSacredHalo(int size)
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
                    float v = 0f;

                    float dMain = Mathf.Abs(r - 0.58f);
                    v = Mathf.Max(v, Mathf.Exp(-(dMain * dMain) / (0.044f * 0.044f)) * 0.96f);
                    float dInner = Mathf.Abs(r - 0.50f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.018f * 0.018f)) * 0.52f);

                    for (int i = 0; i < 6; i++)
                    {
                        float a = Mathf.PI * 0.5f + i * (Mathf.PI / 3f);
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        float dx = nx - ca * 0.62f, dy = ny - sa * 0.62f;
                        float radCoord = dx * ca + dy * sa;
                        float tanCoord = -dx * sa + dy * ca;
                        float dd = Mathf.Abs(radCoord) / 0.28f + Mathf.Abs(tanCoord) / 0.14f;
                        float star = dd < 1f
                            ? Mathf.Lerp(1.0f, 0.25f, dd * 0.7f)
                            : Mathf.Exp(-((dd - 1f) * (dd - 1f)) / (0.26f * 0.26f)) * 0.52f;
                        if (dd < 0.36f) star = dd < 0.14f ? 1.0f : 0.20f;
                        v = Mathf.Max(v, star);
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 28. Bespoke Rune-Inscribed Sacred Flame Greatsword (256x256, tip pointing -Y)
        private static Texture2D BuildSacredFlameBlade(int size)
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
                    Vector2 p = new Vector2(ax, ny);
                    float v = 0f;

                    float dGrip = DistToSegmentTaper(p, new Vector2(0f, 0.48f), new Vector2(0f, 0.84f), 0.036f, 0.032f);
                    v = Mathf.Max(v, dGrip <= 0f ? 0.92f : Mathf.Exp(-(dGrip * dGrip) / (0.025f * 0.025f)) * 0.45f);
                    if ((ax / 0.08f) + Mathf.Abs(ny - 0.86f) / 0.08f < 1.0f) v = Mathf.Max(v, 0.95f);

                    float dWing1 = DistToSegmentTaper(p, new Vector2(0.04f, 0.44f), new Vector2(0.44f, 0.56f), 0.068f, 0.008f);
                    float dWing2 = DistToSegmentTaper(p, new Vector2(0.08f, 0.42f), new Vector2(0.34f, 0.28f), 0.048f, 0.006f);
                    float dGuard = Mathf.Min(dWing1, dWing2);
                    v = Mathf.Max(v, dGuard <= 0f ? 0.96f : Mathf.Exp(-(dGuard * dGuard) / (0.034f * 0.034f)) * 0.54f);

                    if (ny >= -0.94f && ny <= 0.44f)
                    {
                        float t = (0.44f - ny) / 1.38f;
                        float hw = t < 0.72f
                            ? Mathf.Lerp(0.165f, 0.125f, t / 0.72f)
                            : Mathf.Lerp(0.125f, 0.002f, (t - 0.72f) / 0.28f);
                        float flameWave = Mathf.Abs(Mathf.Sin(t * 20.0f));
                        float flameW = hw + (0.045f + 0.075f * flameWave) * (1f - t * 0.4f);

                        if (ax <= hw)
                        {
                            float edgeDist = hw - ax;
                            float runePulse = Mathf.Abs(Mathf.Sin(t * 16.0f));
                            v = Mathf.Max(v, edgeDist < 0.035f ? 0.96f : (ax < 0.032f ? 0.85f + 0.15f * runePulse : 0.42f));
                        }
                        else if (ax <= flameW)
                        {
                            float rel = (ax - hw) / Mathf.Max(0.001f, flameW - hw);
                            v = Mathf.Max(v, (1f - rel) * 0.72f);
                        }
                        else
                        {
                            float d = ax - flameW;
                            v = Mathf.Max(v, Mathf.Exp(-(d * d) / (0.035f * 0.035f)) * 0.46f);
                        }
                    }

                    float jd = (ax / 0.08f) + Mathf.Abs(ny - 0.44f) / 0.10f;
                    if (jd < 1.0f) v = Mathf.Max(v, 0.85f + 0.15f * (1f - jd));

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 29. Bespoke 6-Pointed Royal Crystalline Snowflake Emblem (256x256)
        private static Texture2D BuildSnowflakeCrest(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float sector = Mathf.PI / 3f;
                    float a = Mathf.Repeat(ang, sector);
                    if (a > sector * 0.5f) a = sector - a;
                    Vector2 lp = new Vector2(r * Mathf.Cos(a), r * Mathf.Sin(a));

                    float sdf = 999f;
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(lp, Vector2.zero, new Vector2(0.90f, 0f), 0.036f, 0.004f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(lp, new Vector2(0.24f, 0f), new Vector2(0.12f, 0.208f), 0.024f, 0.024f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(lp, new Vector2(0.42f, 0f), new Vector2(0.62f, 0.19f), 0.026f, 0.004f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(lp, new Vector2(0.64f, 0f), new Vector2(0.80f, 0.13f), 0.022f, 0.004f));
                    sdf = Mathf.Min(sdf, DistToSegmentTaper(lp, new Vector2(0.80f, 0f), new Vector2(0.92f, 0f), 0.044f, 0.002f));

                    float dRing = Mathf.Max(0f, Mathf.Abs(r - 0.50f) - 0.014f);
                    float ringVal = Mathf.Exp(-(dRing * dRing) / (0.018f * 0.018f)) * 0.45f;
                    float body = sdf <= 0f ? 0.98f : Mathf.Exp(-(sdf * sdf) / (0.032f * 0.032f)) * 0.55f;
                    float core = Mathf.Exp(-(r * r) / (0.12f * 0.12f)) * 0.72f;

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(Mathf.Max(body, ringVal), core)));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 30. Bespoke Faceted Floating Ice Crystal Diamond Prism (256x256)
        private static Texture2D BuildFrostCrystal(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx), ay = Mathf.Abs(ny);
                    float dd = ax / 0.40f + ay / 0.88f;
                    float v;
                    if (dd <= 1.0f)
                    {
                        float rim = Mathf.Exp(-((1f - dd) * (1f - dd)) / (0.14f * 0.14f)) * 0.98f;
                        float ridge = Mathf.Exp(-(ax * ax) / (0.045f * 0.045f)) * 0.90f * (1f - dd * 0.25f);
                        float diag = Mathf.Exp(-((ay - ax * 0.95f) * (ay - ax * 0.95f)) / (0.06f * 0.06f)) * 0.50f;
                        float facet = (nx < 0f ? 0.56f : 0.30f) * (ny > 0f ? 1.15f : 0.82f);
                        v = Mathf.Max(facet, Mathf.Max(rim, Mathf.Max(ridge, diag)));
                    }
                    else
                    {
                        float o = dd - 1f;
                        v = Mathf.Exp(-(o * o) / (0.18f * 0.18f)) * 0.48f;
                    }
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 31. Bespoke Angelic Triple-Wing Crystal Greatsword (256x256, tip pointing -Y)
        private static Texture2D BuildFrostGreatsword(int size)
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
                    Vector2 p = new Vector2(ax, ny);
                    float v = 0f;

                    float dGrip = DistToSegmentTaper(p, new Vector2(0f, 0.44f), new Vector2(0f, 0.82f), 0.032f, 0.026f);
                    v = Mathf.Max(v, dGrip <= 0f ? 0.92f : Mathf.Exp(-(dGrip * dGrip) / (0.024f * 0.024f)) * 0.45f);
                    if (ax / 0.075f + Mathf.Abs(ny - 0.86f) / 0.095f < 1.0f) v = Mathf.Max(v, 0.95f);

                    // Triple-layered swept angelic crystal wing crossguard
                    float dW1 = DistToSegmentTaper(p, new Vector2(0.04f, 0.42f), new Vector2(0.52f, 0.62f), 0.056f, 0.005f);
                    float dW2 = DistToSegmentTaper(p, new Vector2(0.06f, 0.40f), new Vector2(0.46f, 0.45f), 0.044f, 0.004f);
                    float dW3 = DistToSegmentTaper(p, new Vector2(0.08f, 0.36f), new Vector2(0.34f, 0.28f), 0.036f, 0.004f);
                    float dGuard = Mathf.Min(dW1, Mathf.Min(dW2, dW3));
                    v = Mathf.Max(v, dGuard <= 0f ? 0.96f : Mathf.Exp(-(dGuard * dGuard) / (0.032f * 0.032f)) * 0.54f);

                    if (ny >= -0.94f && ny <= 0.42f)
                    {
                        float t = (0.42f - ny) / 1.36f;
                        float hw = t < 0.72f
                            ? Mathf.Lerp(0.140f, 0.098f, t / 0.72f)
                            : Mathf.Lerp(0.098f, 0.002f, (t - 0.72f) / 0.28f);
                        if (ax <= hw)
                        {
                            float edge = hw - ax;
                            float facet = nx < 0f ? 0.58f : 0.34f;
                            float rim = edge < 0.026f ? 0.98f : 0f;
                            float spine = ax < 0.022f ? 0.98f : 0f;
                            v = Mathf.Max(v, Mathf.Max(facet, Mathf.Max(rim, spine)));
                        }
                        else
                        {
                            float d = ax - hw;
                            v = Mathf.Max(v, Mathf.Exp(-(d * d) / (0.036f * 0.036f)) * 0.55f);
                        }
                    }

                    float jd = ax / 0.085f + Mathf.Abs(ny - 0.42f) / 0.115f;
                    if (jd < 1.0f) v = Mathf.Max(v, 0.85f + 0.15f * (1f - jd));

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 32. Bespoke Double-Layered Crystal Ice Lotus Blossom (256x256)
        private static Texture2D BuildIceLotus(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    float p8 = Mathf.Abs(Mathf.Cos(ang * 4.0f));
                    float maxR8 = 0.24f + 0.68f * Mathf.Pow(p8, 1.35f);
                    if (r <= maxR8)
                    {
                        float rel = r / Mathf.Max(0.001f, maxR8);
                        float rim = Mathf.Exp(-((1f - rel) * (1f - rel)) / (0.10f * 0.10f)) * 0.96f;
                        float body = Mathf.Lerp(0.22f, 0.58f, rel);
                        v = Mathf.Max(v, Mathf.Max(rim, body * 0.68f));
                    }

                    float p8b = Mathf.Abs(Mathf.Cos((ang + 0.392699f) * 4.0f));
                    float maxR8b = 0.16f + 0.50f * Mathf.Pow(p8b, 1.75f);
                    if (r <= maxR8b)
                    {
                        float rel = r / Mathf.Max(0.001f, maxR8b);
                        float rim = Mathf.Exp(-((1f - rel) * (1f - rel)) / (0.11f * 0.11f)) * 0.98f;
                        v = Mathf.Max(v, rim * 0.92f);
                    }

                    float star = Mathf.Exp(-(r * r) / (0.12f * 0.12f)) * 0.95f;
                    float minXY = Mathf.Min(Mathf.Abs(nx), Mathf.Abs(ny));
                    float ray4 = Mathf.Exp(-(minXY * minXY) / (0.025f * 0.025f)) * Mathf.Exp(-(r * r) / (0.24f * 0.24f)) * 0.85f;
                    v = Mathf.Clamp01(Mathf.Max(v, Mathf.Max(star, ray4)));

                    pixels[y * size + x] = new Color(1f, 1f, 1f, v);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 33. Bespoke 4-Star Musical Rune Halo cradling a Celestial Lyre Harp (256x256)
        private static Texture2D BuildStarHarpEmblem(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            float[] starX = { 0f, 0f, 0.70f, -0.70f };
            float[] starY = { 0.70f, -0.70f, 0f, 0f };

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    Vector2 p = new Vector2(ax, ny);
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float v = 0f;

                    float dOuter = Mathf.Abs(r - 0.70f);
                    v = Mathf.Max(v, Mathf.Exp(-(dOuter * dOuter) / (0.032f * 0.032f)) * 0.96f);
                    float dInner = Mathf.Abs(r - 0.58f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.018f * 0.018f)) * 0.72f);

                    if (r > 0.60f && r < 0.68f)
                    {
                        float ang = Mathf.Atan2(ny, nx);
                        float tick = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 12f)), 10f);
                        v = Mathf.Max(v, tick * 0.68f);
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        float dx = Mathf.Abs(nx - starX[i]);
                        float dy = Mathf.Abs(ny - starY[i]);
                        float star = Mathf.Exp(-(dx * dx) / (0.022f * 0.022f)) * Mathf.Exp(-(dy * dy) / (0.16f * 0.16f))
                                   + Mathf.Exp(-(dy * dy) / (0.022f * 0.022f)) * Mathf.Exp(-(dx * dx) / (0.16f * 0.16f));
                        if (dx / 0.11f + dy / 0.11f < 1f) star = Mathf.Max(star, 0.98f);
                        v = Mathf.Max(v, star);
                    }

                    float sdfH = 999f;
                    for (int i = 0; i < 12; i++)
                    {
                        float t0 = i / 12f, t1 = (i + 1) / 12f;
                        Vector2 a = new Vector2(0.04f + 0.25f * Mathf.Sin(t0 * 2.15f), -0.32f + 0.58f * t0);
                        Vector2 b = new Vector2(0.04f + 0.25f * Mathf.Sin(t1 * 2.15f), -0.32f + 0.58f * t1);
                        sdfH = Mathf.Min(sdfH, DistToSegmentTaper(p, a, b, Mathf.Lerp(0.048f, 0.026f, t0), Mathf.Lerp(0.048f, 0.026f, t1)));
                    }
                    sdfH = Mathf.Min(sdfH, DistToSegmentTaper(p, new Vector2(0f, 0.24f), new Vector2(0.26f, 0.26f), 0.024f, 0.020f));
                    sdfH = Mathf.Min(sdfH, DistToSegmentTaper(p, new Vector2(0f, -0.40f), new Vector2(0.12f, -0.30f), 0.024f, 0.036f));
                    v = Mathf.Max(v, sdfH <= 0f ? 0.98f : Mathf.Exp(-(sdfH * sdfH) / (0.026f * 0.026f)) * 0.52f);

                    if (ny > -0.28f && ny < 0.24f)
                    {
                        for (int s = -2; s <= 2; s++)
                        {
                            float dStr = Mathf.Abs(nx - s * 0.068f);
                            v = Mathf.Max(v, Mathf.Exp(-(dStr * dStr) / (0.011f * 0.011f)) * 0.85f);
                        }
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 34. Bespoke 8-Phase Celestial Lunar Halo Ring (256x256)
        private static Texture2D BuildMoonPhaseHalo(int size)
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
                    float v = 0f;

                    float dOuter = Mathf.Abs(r - 0.72f);
                    v = Mathf.Max(v, Mathf.Exp(-(dOuter * dOuter) / (0.028f * 0.028f)) * 0.92f);
                    float dInner = Mathf.Abs(r - 0.58f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.018f * 0.018f)) * 0.68f);

                    float ang = Mathf.Atan2(ny, nx);
                    if (r > 0.60f && r < 0.69f)
                    {
                        float tick = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 16f)), 14f);
                        v = Mathf.Max(v, tick * 0.58f);
                    }

                    for (int i = 0; i < 8; i++)
                    {
                        float a = Mathf.PI * 0.5f + i * (Mathf.PI * 0.25f);
                        float dx = nx - Mathf.Cos(a) * 0.72f;
                        float dy = ny - Mathf.Sin(a) * 0.72f;
                        float md = Mathf.Sqrt(dx * dx + dy * dy);
                        if (md < 0.16f)
                        {
                            float rim = Mathf.Exp(-((md - 0.125f) * (md - 0.125f)) / (0.016f * 0.016f)) * 0.95f;
                            if (md < 0.12f)
                            {
                                float moon;
                                if (i == 0) moon = 0.95f;
                                else if (i == 4) moon = 0.20f;
                                else
                                {
                                    float dir = i < 4 ? 1f : -1f;
                                    float off = (i == 2 || i == 6) ? 0.045f : 0.068f;
                                    float sd = Mathf.Sqrt((dx - dir * off) * (dx - dir * off) + dy * dy);
                                    moon = sd > 0.095f ? 0.96f : 0.14f;
                                }
                                v = Mathf.Max(rim, moon); // cleanly mask halo ring inside medallion!
                            }
                            else
                            {
                                v = Mathf.Max(v, rim);
                            }
                        }
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 35. Bespoke Iridescent 4-Wing Dream Butterfly (256x256)
        private static Texture2D BuildDreamButterfly(int size)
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

                    if (ax / 0.045f + Mathf.Abs(ny) / 0.44f < 1.0f) v = Mathf.Max(v, 0.98f);

                    float ux = ax - 0.42f, uy = ny - 0.24f;
                    float urx = ux * 0.86f + uy * 0.50f;
                    float ury = -ux * 0.50f + uy * 0.86f;
                    float ud = Mathf.Sqrt((urx * urx) / (0.46f * 0.46f) + (ury * ury) / (0.28f * 0.28f));
                    if (ud <= 1.0f)
                    {
                        float rim = Mathf.Exp(-((1f - ud) * (1f - ud)) / (0.14f * 0.14f)) * 0.98f;
                        float glow = Mathf.Lerp(0.92f, 0.36f, ud);
                        v = Mathf.Max(v, Mathf.Max(rim, glow * 0.72f));
                    }
                    else
                    {
                        v = Mathf.Max(v, Mathf.Exp(-((ud - 1f) * (ud - 1f)) / (0.16f * 0.16f)) * 0.45f);
                    }

                    float lx = ax - 0.28f, ly = ny + 0.30f;
                    float lrx = lx * 0.76f - ly * 0.64f;
                    float lry = lx * 0.64f + ly * 0.76f;
                    float ld = Mathf.Sqrt((lrx * lrx) / (0.30f * 0.30f) + (lry * lry) / (0.20f * 0.20f));
                    if (ld <= 1.0f)
                    {
                        float rim = Mathf.Exp(-((1f - ld) * (1f - ld)) / (0.16f * 0.16f)) * 0.96f;
                        float glow = Mathf.Lerp(0.85f, 0.32f, ld);
                        v = Mathf.Max(v, Mathf.Max(rim, glow * 0.68f));
                    }
                    else
                    {
                        v = Mathf.Max(v, Mathf.Exp(-((ld - 1f) * (ld - 1f)) / (0.18f * 0.18f)) * 0.42f);
                    }

                    if (ny > 0.38f && ny < 0.72f)
                    {
                        float t = (ny - 0.38f) / 0.34f;
                        float da = Mathf.Abs(ax - (0.04f + 0.16f * t * t));
                        v = Mathf.Max(v, Mathf.Exp(-(da * da) / (0.016f * 0.016f)) * (1f - t * 0.25f) * 0.85f);
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 36. Bespoke Gothic Crimson Spiked Rune Halo (256x256)
        private static Texture2D BuildDoomHalo(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    float dOuter = Mathf.Abs(r - 0.68f);
                    v = Mathf.Max(v, Mathf.Exp(-(dOuter * dOuter) / (0.024f * 0.024f)) * 0.94f);
                    float dInner = Mathf.Abs(r - 0.54f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.020f * 0.020f)) * 0.80f);

                    if (r > 0.56f && r < 0.66f)
                    {
                        float t1 = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 16f)), 10f);
                        float t2 = Mathf.Abs(Mathf.Sin(r * 42f + ang * 8f));
                        v = Mathf.Max(v, t1 * (0.45f + 0.45f * t2) * 0.82f);
                    }

                    for (int i = 0; i < 8; i++)
                    {
                        float a = Mathf.PI * 0.5f + i * (Mathf.PI * 0.25f);
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        float dx = nx - ca * 0.66f, dy = ny - sa * 0.66f;
                        float rad = dx * ca + dy * sa;
                        float tan = -dx * sa + dy * ca;
                        bool isMajor = (i % 2 == 0);
                        float dd = Mathf.Abs(rad) / (isMajor ? 0.30f : 0.22f) + Mathf.Abs(tan) / (isMajor ? 0.11f : 0.08f);
                        if (dd < 1.0f)
                        {
                            float sp = dd < 0.42f ? (dd < 0.16f ? 1.0f : 0.18f) : Mathf.Lerp(1.0f, 0.42f, (dd - 0.42f) / 0.58f);
                            v = Mathf.Max(sp, Mathf.Exp(-((dd - 1f) * (dd - 1f)) / (0.22f * 0.22f)) * 0.45f);
                        }
                        else if (dd < 1.4f)
                        {
                            v = Mathf.Max(v, Mathf.Exp(-((dd - 1f) * (dd - 1f)) / (0.20f * 0.20f)) * 0.48f);
                        }
                    }

                    float sector = Mathf.PI / 3f;
                    float fa = Mathf.Abs(Mathf.Repeat(ang, sector) - sector * 0.5f);
                    if (r <= 0.54f)
                    {
                        float dHex = Mathf.Abs(r * Mathf.Cos(fa) - 0.28f);
                        v = Mathf.Max(v, Mathf.Exp(-(dHex * dHex) / (0.015f * 0.015f)) * 0.42f);
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private static float AnnihilationDistToSeg(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay;
            float lenSq = dx * dx + dy * dy;
            float t = lenSq > 1e-6f ? Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / lenSq) : 0f;
            float qx = ax + dx * t, qy = ay + dy * t;
            return Mathf.Sqrt((px - qx) * (px - qx) + (py - qy) * (py - qy));
        }

        // 37. Bespoke Hexagram Eclipse Sigil with 6 Wing Blade-Rays (256x256)
        private static Texture2D BuildAnnihilationSigil(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    float dRing1 = Mathf.Abs(r - 0.66f);
                    float dRing2 = Mathf.Abs(r - 0.57f);
                    v = Mathf.Max(v, Mathf.Exp(-(dRing1 * dRing1) / (0.017f * 0.017f)) * 0.96f);
                    v = Mathf.Max(v, Mathf.Exp(-(dRing2 * dRing2) / (0.014f * 0.014f)) * 0.78f);

                    if (r > 0.575f && r < 0.655f)
                    {
                        float ticks = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 18f)), 10f);
                        float seg = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(ang * 6f));
                        v = Mathf.Max(v, ticks * seg * 0.85f);
                    }

                    // Interlaced hexagram (2 equilateral triangles)
                    for (int t = 0; t < 2; t++)
                    {
                        float rot = t == 0 ? Mathf.PI * 0.5f : -Mathf.PI * 0.5f;
                        const float rad = 0.56f;
                        for (int k = 0; k < 3; k++)
                        {
                            float a0 = rot + k * (Mathf.PI * 2f / 3f);
                            float a1 = rot + (k + 1) * (Mathf.PI * 2f / 3f);
                            float dEdge = AnnihilationDistToSeg(nx, ny,
                                Mathf.Cos(a0) * rad, Mathf.Sin(a0) * rad,
                                Mathf.Cos(a1) * rad, Mathf.Sin(a1) * rad);
                            v = Mathf.Max(v, Mathf.Exp(-(dEdge * dEdge) / (0.014f * 0.014f)) * 0.92f);
                            v = Mathf.Max(v, Mathf.Exp(-(dEdge * dEdge) / (0.042f * 0.042f)) * 0.24f);
                        }
                    }

                    // 6 outer diamond blade-rays + 6 floating side diamonds
                    for (int i = 0; i < 6; i++)
                    {
                        float a = Mathf.PI * 0.5f + i * (Mathf.PI / 3f);
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        float dx = nx - ca * 0.72f, dy = ny - sa * 0.72f;
                        float radC = dx * ca + dy * sa;
                        float tanC = -dx * sa + dy * ca;
                        float dd = Mathf.Abs(radC) / 0.24f + Mathf.Abs(tanC) / 0.072f;
                        if (dd < 1.0f)
                        {
                            float sp = dd < 0.36f ? (dd < 0.14f ? 1.0f : 0.22f) : Mathf.Lerp(1.0f, 0.38f, (dd - 0.36f) / 0.64f);
                            v = Mathf.Max(v, sp);
                        }
                        else if (dd < 1.45f)
                        {
                            v = Mathf.Max(v, Mathf.Exp(-((dd - 1f) * (dd - 1f)) / (0.20f * 0.20f)) * 0.44f);
                        }

                        float am = a + Mathf.PI / 6f;
                        float cm = Mathf.Cos(am), sm = Mathf.Sin(am);
                        float mdx = nx - cm * 0.78f, mdy = ny - sm * 0.78f;
                        float mRad = mdx * cm + mdy * sm;
                        float mTan = -mdx * sm + mdy * cm;
                        float md = Mathf.Abs(mRad) / 0.075f + Mathf.Abs(mTan) / 0.042f;
                        if (md < 1.0f) v = Mathf.Max(v, 0.92f - md * 0.35f);
                        else v = Mathf.Max(v, Mathf.Exp(-((md - 1f) * (md - 1f)) / (0.28f * 0.28f)) * 0.36f);
                    }

                    // Hollow eclipse core with sharp inner star-cross
                    float dCore = Mathf.Abs(r - 0.20f);
                    v = Mathf.Max(v, Mathf.Exp(-(dCore * dCore) / (0.018f * 0.018f)) * 0.95f);
                    if (r < 0.19f)
                    {
                        float dH = Mathf.Abs(ny) / 0.04f + Mathf.Abs(nx) / 0.14f;
                        float dV = Mathf.Abs(nx) / 0.03f + Mathf.Abs(ny) / 0.12f;
                        if (dH < 1.0f) v = Mathf.Max(v, Mathf.Lerp(1.0f, 0.2f, dH));
                        if (dV < 1.0f) v = Mathf.Max(v, Mathf.Lerp(0.9f, 0.2f, dV));
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 38. Bespoke Gothic Crescent Annihilation Great-Scythe (256x256)
        private static Texture2D BuildAnnihilationScythe(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            const int segs = 128;
            float[] ox = new float[segs], oy = new float[segs];
            float[] ix2 = new float[segs], iy2 = new float[segs];
            for (int k = 0; k < segs; k++)
            {
                float t = k / (float)(segs - 1);
                float u = 1f - t;
                ox[k] = u * u * u * 0.38f + 3f * u * u * t * -0.10f + 3f * u * t * t * -0.78f + t * t * t * -0.62f;
                oy[k] = u * u * u * 0.46f + 3f * u * u * t * 0.84f + 3f * u * t * t * 0.32f + t * t * t * -0.60f;
                float cusp = 0.08f * Mathf.Exp(-((t - 0.25f) * (t - 0.25f)) / (0.06f * 0.06f));
                ix2[k] = u * u * u * 0.32f + 3f * u * u * t * -0.06f + 3f * u * t * t * -0.52f + t * t * t * -0.62f + cusp * 0.65f;
                iy2[k] = u * u * u * 0.34f + 3f * u * u * t * 0.46f + 3f * u * t * t * 0.10f + t * t * t * -0.60f - cusp * 0.90f;
            }
            const int hSegs = 24;
            float[] hx = new float[hSegs + 1], hy = new float[hSegs + 1];
            for (int k = 0; k <= hSegs; k++)
            {
                float t = k / (float)hSegs;
                float u = 1f - t;
                hx[k] = u * u * 0.36f + 2f * u * t * 0.64f + t * t * 0.84f;
                hy[k] = u * u * 0.42f + 2f * u * t * 0.60f + t * t * 0.44f;
            }

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float v = 0f;

                    float dShaft = AnnihilationDistToSeg(nx, ny, -0.44f, -0.86f, 0.36f, 0.42f);
                    float st = Mathf.Clamp01(((nx + 0.44f) * 0.80f + (ny + 0.86f) * 1.28f) / (0.80f * 0.80f + 1.28f * 1.28f));
                    float shaftW = Mathf.Lerp(0.017f, 0.024f, st);
                    v = Mathf.Max(v, Mathf.Exp(-(dShaft * dShaft) / (shaftW * shaftW)) * 0.90f);

                    float px = nx + 0.46f, py = ny + 0.88f;
                    float pd = Mathf.Abs(px * 0.85f - py * 0.52f) / 0.06f + Mathf.Abs(px * 0.52f + py * 0.85f) / 0.12f;
                    if (pd < 1.0f) v = Mathf.Max(v, Mathf.Lerp(1.0f, 0.35f, pd));

                    float sx = nx - 0.36f, sy = ny - 0.42f;
                    float sd = Mathf.Abs(sx) / 0.105f + Mathf.Abs(sy) / 0.105f;
                    if (sd < 1.0f) v = Mathf.Max(v, sd < 0.38f ? 1.0f : Mathf.Lerp(0.95f, 0.42f, sd));
                    else v = Mathf.Max(v, Mathf.Exp(-((sd - 1f) * (sd - 1f)) / (0.28f * 0.28f)) * 0.38f);

                    if (nx > 0.22f && ny > 0.28f)
                    {
                        for (int k = 0; k < hSegs; k++)
                        {
                            float t = k / (float)hSegs;
                            float dh = AnnihilationDistToSeg(nx, ny, hx[k], hy[k], hx[k + 1], hy[k + 1]);
                            float hw = Mathf.Lerp(0.056f, 0.008f, t);
                            v = Mathf.Max(v, Mathf.Exp(-(dh * dh) / (hw * hw)) * 0.94f);
                        }
                    }

                    if (nx < 0.52f && ny > -0.72f)
                    {
                        float blade = 0f;
                        for (int k = 0; k < segs; k++)
                        {
                            float t = k / (float)(segs - 1);
                            float dx = ox[k] - ix2[k], dy = oy[k] - iy2[k];
                            float lenSq = dx * dx + dy * dy;
                            if (lenSq < 1e-6f) continue;
                            float w = Mathf.Clamp01(((nx - ix2[k]) * dx + (ny - iy2[k]) * dy) / lenSq);
                            float qx = ix2[k] + dx * w, qy = iy2[k] + dy * w;
                            float d = Mathf.Sqrt((nx - qx) * (nx - qx) + (ny - qy) * (ny - qy));
                            if (d > 0.06f) continue;
                            float thick = 0.022f + 0.012f * (1f - t);
                            float fade = Mathf.Exp(-(d * d) / (thick * thick));
                            float edge = Mathf.Exp(-(w * w) / (0.14f * 0.14f)) * 1.0f;
                            float spine = Mathf.Exp(-((1f - w) * (1f - w)) / (0.15f * 0.15f)) * 0.95f;
                            float body = 0.34f + 0.24f * (1f - w);
                            float fuller = Mathf.Exp(-((w - 0.54f) * (w - 0.54f)) / (0.075f * 0.075f))
                                * (0.28f + 0.42f * Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 16f)), 3f))
                                * (t > 0.08f && t < 0.78f ? 1f : 0f);
                            float s = Mathf.Max(Mathf.Max(edge, spine), body + fuller) * fade;
                            if (s > blade) blade = s;
                        }
                        v = Mathf.Max(v, blade);
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 39. Bespoke Twilight Lunar-Crown Halo with 8 Sculpted Crescent Moons (256x256)
        private static Texture2D BuildTwilightMoonHalo(int size)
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
                    float ang = Mathf.Atan2(ny, nx);
                    float v = 0f;

                    float dOuter = Mathf.Abs(r - 0.65f);
                    float dInner = Mathf.Abs(r - 0.53f);
                    v = Mathf.Max(v, Mathf.Exp(-(dOuter * dOuter) / (0.020f * 0.020f)) * 0.96f);
                    v = Mathf.Max(v, Mathf.Exp(-(dInner * dInner) / (0.017f * 0.017f)) * 0.86f);
                    if (r > 0.52f && r < 0.66f)
                    {
                        float rune = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 16f)), 8f) * (0.45f + 0.55f * Mathf.Abs(Mathf.Sin(r * 46f + ang * 4f)));
                        v = Mathf.Max(v, 0.14f + rune * 0.72f);
                    }

                    for (int i = 0; i < 8; i++)
                    {
                        float a = Mathf.PI * 0.5f + i * (Mathf.PI * 0.25f);
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        float dx = nx - ca * 0.76f, dy = ny - sa * 0.76f;
                        float u = dx * ca + dy * sa;
                        float w = -dx * sa + dy * ca;
                        bool major = (i % 2 == 0);
                        float radOut = major ? 0.165f : 0.125f;
                        float radIn  = major ? 0.135f : 0.105f;
                        float shift  = major ? 0.068f : 0.052f;

                        float dO = Mathf.Sqrt(u * u + w * w);
                        float dI = Mathf.Sqrt((u - shift) * (u - shift) + w * w);
                        if (dO <= radOut && dI >= radIn)
                        {
                            float rimO = Mathf.Exp(-((radOut - dO) * (radOut - dO)) / (0.018f * 0.018f));
                            float rimI = Mathf.Exp(-((dI - radIn) * (dI - radIn)) / (0.018f * 0.018f));
                            v = Mathf.Max(v, Mathf.Max(0.72f, Mathf.Max(rimO, rimI)));
                        }
                        else if (dO < radOut + 0.06f && dI > radIn - 0.04f)
                        {
                            float dEdge = Mathf.Max(dO - radOut, radIn - dI);
                            if (dEdge > 0f)
                                v = Mathf.Max(v, Mathf.Exp(-(dEdge * dEdge) / (0.025f * 0.025f)) * 0.42f);
                        }

                        float am = a + Mathf.PI * 0.125f;
                        float cm = Mathf.Cos(am), sm = Mathf.Sin(am);
                        float sx = nx - cm * 0.78f, sy = ny - sm * 0.78f;
                        float su = sx * cm + sy * sm, sw = -sx * sm + sy * cm;
                        float sd = Mathf.Abs(su) / 0.07f + Mathf.Abs(sw) / 0.038f;
                        if (sd < 1.0f) v = Mathf.Max(v, Mathf.Lerp(1.0f, 0.3f, sd));
                        else v = Mathf.Max(v, Mathf.Exp(-((sd - 1f) * (sd - 1f)) / (0.30f * 0.30f)) * 0.38f);
                    }

                    float dFil = Mathf.Abs(r - 0.36f);
                    v = Mathf.Max(v, Mathf.Exp(-(dFil * dFil) / (0.012f * 0.012f)) * 0.56f);
                    if (r > 0.36f && r < 0.53f)
                    {
                        float arch = Mathf.Abs(r - (0.445f + 0.065f * Mathf.Cos(ang * 8f)));
                        v = Mathf.Max(v, Mathf.Exp(-(arch * arch) / (0.012f * 0.012f)) * 0.62f);
                    }
                    float cx = Mathf.Abs(nx), cy = Mathf.Abs(ny);
                    float dStar1 = Mathf.Pow(cx, 0.55f) + Mathf.Pow(cy, 0.55f);
                    if (dStar1 < 0.48f) v = Mathf.Max(v, Mathf.Lerp(1.0f, 0.18f, dStar1 / 0.48f) * 0.85f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 40. Razor Space-Cutting Dimensional Rift Slash (256x256)
        private static Texture2D BuildDimensionalRift(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            float[,] segs = {
                { -0.45f,  0.02f, -0.18f,  0.14f,  0.02f,  0.19f },
                { -0.22f, -0.02f,  0.08f, -0.15f,  0.30f, -0.20f },
                {  0.04f,  0.02f,  0.32f,  0.13f,  0.54f,  0.18f },
                { -0.60f, -0.01f, -0.34f, -0.10f, -0.16f, -0.13f },
                {  0.24f, -0.01f,  0.50f, -0.10f,  0.70f, -0.12f },
            };

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    float jag = 0.016f * Mathf.Sin(nx * 14f) + 0.010f * Mathf.Sin(nx * 31f + 0.6f);
                    float dy = ny - jag;

                    float env = Mathf.Clamp01(1f - Mathf.Pow(ax / 0.98f, 2.2f));
                    float slitH = (0.008f + 0.068f * Mathf.Pow(env, 1.35f)) * (0.85f + 0.15f * Mathf.Cos(nx * 18f));
                    v = Mathf.Max(v, Mathf.Exp(-(dy * dy) / (slitH * slitH * 0.16f)) * Mathf.Pow(env, 0.4f) * 1.0f);
                    float ripple = 1f + 0.35f * Mathf.Sin(nx * 24f + (dy > 0f ? 0f : 1.7f));
                    v = Mathf.Max(v, Mathf.Exp(-(dy * dy) / (slitH * slitH * 1.1f * ripple * ripple)) * env * 0.68f);
                    v = Mathf.Max(v, Mathf.Exp(-(dy * dy) / (0.14f * 0.14f * Mathf.Max(0.08f, env))) * env * 0.28f);

                    for (int k = 0; k < 5; k++)
                    {
                        float d1 = AnnihilationDistToSeg(nx, ny, segs[k, 0], segs[k, 1], segs[k, 2], segs[k, 3]);
                        float d2 = AnnihilationDistToSeg(nx, ny, segs[k, 2], segs[k, 3], segs[k, 4], segs[k, 5]);
                        v = Mathf.Max(v, Mathf.Exp(-(d1 * d1) / (0.012f * 0.012f)) * 0.85f);
                        v = Mathf.Max(v, Mathf.Exp(-(d2 * d2) / (0.007f * 0.007f)) * 0.65f);
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 41. Heavy Gothic Spiked Soul Chain (256x256)
        private static Texture2D BuildSoulChain(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float v = 0f;

                    for (int i = -4; i <= 4; i++)
                    {
                        float cx = i * 0.21f;
                        bool flat = (i % 2 == 0);
                        float lx = nx - cx;
                        if (flat)
                        {
                            float dOval = Mathf.Sqrt((lx * lx) / (0.145f * 0.145f) + (ny * ny) / (0.085f * 0.085f));
                            float dRim = Mathf.Abs(dOval - 0.82f);
                            v = Mathf.Max(v, Mathf.Exp(-(dRim * dRim) / (0.20f * 0.20f)) * 0.96f);
                            float dTop = Mathf.Abs(lx) / 0.036f + Mathf.Abs(ny - 0.105f) / 0.068f;
                            float dBot = Mathf.Abs(lx) / 0.036f + Mathf.Abs(ny + 0.105f) / 0.068f;
                            if (dTop < 1f) v = Mathf.Max(v, Mathf.Lerp(0.95f, 0.3f, dTop));
                            if (dBot < 1f) v = Mathf.Max(v, Mathf.Lerp(0.95f, 0.3f, dBot));
                        }
                        else
                        {
                            float dBar = AnnihilationDistToSeg(nx, ny, cx - 0.095f, 0f, cx + 0.095f, 0f);
                            v = Mathf.Max(v, Mathf.Exp(-(dBar * dBar) / (0.025f * 0.025f)) * 0.95f);
                            v = Mathf.Max(v, Mathf.Exp(-(dBar * dBar) / (0.010f * 0.010f)) * 1.0f);
                        }
                    }
                    float env = Mathf.Clamp01(1f - Mathf.Pow(Mathf.Abs(nx) / 0.99f, 6f));
                    v = Mathf.Max(v, Mathf.Exp(-(ny * ny) / (0.11f * 0.11f)) * env * 0.20f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 42. Ornate Hanging Gothic Soul Lantern (256x256)
        private static Texture2D BuildSoulLantern(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            float[] bxTop = { -0.27f, -0.10f, 0.10f, 0.27f };
            float[] bxBot = { -0.20f, -0.07f, 0.07f, 0.20f };

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ax = Mathf.Abs(nx);
                    float v = 0f;

                    if (ny > 0.56f && ny < 0.96f)
                    {
                        v = Mathf.Max(v, Mathf.Exp(-(ax * ax) / (0.020f * 0.020f)) * 0.85f);
                        float dRing = Mathf.Abs(Mathf.Sqrt(nx * nx + (ny - 0.62f) * (ny - 0.62f)) - 0.08f);
                        v = Mathf.Max(v, Mathf.Exp(-(dRing * dRing) / (0.018f * 0.018f)) * 0.92f);
                    }

                    if (ny >= 0.24f && ny <= 0.58f)
                    {
                        float t = (ny - 0.24f) / 0.34f;
                        float rw = Mathf.Lerp(0.32f, 0.03f, Mathf.Pow(t, 0.85f));
                        float dRoof = Mathf.Abs(ax - rw);
                        v = Mathf.Max(v, Mathf.Exp(-(dRoof * dRoof) / (0.020f * 0.020f)) * 0.96f);
                        if (ax < rw) v = Mathf.Max(v, 0.28f + 0.22f * (1f - ax / Mathf.Max(0.01f, rw)));
                    }
                    float dTop = AnnihilationDistToSeg(nx, ny, -0.34f, 0.24f, 0.34f, 0.24f);
                    v = Mathf.Max(v, Mathf.Exp(-(dTop * dTop) / (0.022f * 0.022f)) * 0.96f);

                    float dBot = AnnihilationDistToSeg(nx, ny, -0.25f, -0.34f, 0.25f, -0.34f);
                    v = Mathf.Max(v, Mathf.Exp(-(dBot * dBot) / (0.022f * 0.022f)) * 0.96f);
                    if (ny < -0.34f && ny > -0.78f)
                    {
                        float t = (-0.34f - ny) / 0.44f;
                        float bw = Mathf.Lerp(0.24f, 0.01f, Mathf.Pow(t, 0.72f));
                        if (ax < bw) v = Mathf.Max(v, Mathf.Lerp(0.92f, 0.35f, ax / Mathf.Max(0.01f, bw)));
                    }

                    for (int k = 0; k < 4; k++)
                    {
                        float db = AnnihilationDistToSeg(nx, ny, bxTop[k], 0.24f, bxBot[k], -0.34f);
                        v = Mathf.Max(v, Mathf.Exp(-(db * db) / (0.016f * 0.016f)) * 0.92f);
                    }

                    float fx = nx, fy = ny + 0.04f;
                    float flameW = fy > 0f ? Mathf.Lerp(0.145f, 0.01f, Mathf.Clamp01(fy / 0.24f)) : Mathf.Lerp(0.145f, 0.04f, Mathf.Clamp01(-fy / 0.18f));
                    float fd = Mathf.Sqrt((fx * fx) / Mathf.Max(0.0004f, flameW * flameW) + (fy * fy) / (0.23f * 0.23f));
                    if (fd < 1.0f) v = Mathf.Max(v, Mathf.Lerp(1.0f, 0.55f, fd));
                    float dGlow = Mathf.Sqrt(fx * fx + fy * fy);
                    v = Mathf.Max(v, Mathf.Exp(-(dGlow * dGlow) / (0.36f * 0.36f)) * 0.46f);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // 43. Curved Fallen-Angel Obsidian Feather with Slanted Barbs (256x256)
        private static Texture2D BuildObsidianFeather(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y + 0.5f) / size * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float v = 0f;

                    if (ny >= -0.88f && ny <= 0.88f)
                    {
                        float t = (ny + 0.88f) / 1.76f;
                        float spineX = 0.15f * Mathf.Sin(t * 2.7f - 1.0f);
                        float dx = nx - spineX;
                        float quillW = Mathf.Lerp(0.020f, 0.006f, t);
                        v = Mathf.Max(v, Mathf.Exp(-(dx * dx) / (quillW * quillW)) * 0.98f);

                        if (t > 0.18f)
                        {
                            float vt = (t - 0.18f) / 0.82f;
                            float wL = 0.22f * Mathf.Sin(Mathf.Pow(vt, 0.72f) * Mathf.PI);
                            float wR = 0.34f * Mathf.Sin(Mathf.Pow(vt, 0.62f) * Mathf.PI);
                            float wSide = dx < 0f ? wL : wR;
                            float adx = Mathf.Abs(dx);
                            if (adx < wSide && wSide > 0.005f)
                            {
                                float u = adx / wSide;
                                float slantT = t - u * 0.14f;
                                float barb = 0.62f + 0.38f * Mathf.Pow(Mathf.Abs(Mathf.Sin(slantT * 34f * Mathf.PI)), 0.65f);
                                float splitMask = 1f;
                                if (u > 0.58f)
                                {
                                    float d1 = Mathf.Abs(slantT - 0.36f);
                                    float d2 = Mathf.Abs(slantT - 0.58f);
                                    if (d1 < 0.012f) splitMask = Mathf.Min(splitMask, d1 / 0.012f * 0.35f + (1f - Mathf.Clamp01((u - 0.58f) / 0.42f)) * 0.65f);
                                    if (d2 < 0.010f) splitMask = Mathf.Min(splitMask, d2 / 0.010f * 0.40f + (1f - Mathf.Clamp01((u - 0.58f) / 0.42f)) * 0.60f);
                                }
                                float edgeRim = Mathf.Exp(-((1f - u) * (1f - u)) / (0.14f * 0.14f)) * 0.52f;
                                float tipT = Mathf.Clamp01((1f - u) / 0.08f);
                                float tipGlow = tipT * tipT * (3f - 2f * tipT);
                                v = Mathf.Max(v, Mathf.Clamp01((0.34f + 0.56f * barb * (1f - u * 0.42f) + edgeRim) * splitMask * tipGlow));
                            }
                        }
                    }

                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(v));
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }
}
