using UnityEngine;

namespace PixelRandomDefense
{
    public class TranscendentSkillVfx : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _life;
        private float _maxLife;
        private float _startScale;
        private float _endScale;
        private float _spinSpeed;
        private Color _color;
        private bool _motionAnim;
        private Vector3 _startPos;
        private Vector3 _endPos;
        private Vector3 _startScaleVec;
        private Vector3 _endScaleVec;
        private float _fadeInRatio;
        private float _delay;
        private bool _crossSlam;
        private float _dropTime;
        private float _holdTime;
        private float _fadeTime;
        private bool _impactFired;
        private float _impactShake;
        private Color _impactColor;

        private static TranscendentSkillVfx SpawnSpriteAnim(Vector3 pos, Sprite sprite, Color color,
            float startScale, float endScale, float duration, float spinSpeed, int sortOrder = 26,
            float startAngle = 0f, bool additive = true)
        {
            var go = new GameObject("SkillVfx");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, startAngle);
            var vfx = go.AddComponent<TranscendentSkillVfx>();
            vfx._sr = go.AddComponent<SpriteRenderer>();
            vfx._sr.sprite = sprite;
            vfx._sr.sharedMaterial = additive ? VfxTextureLibrary.AdditiveMaterial : VfxTextureLibrary.AlphaMaterial;
            vfx._sr.color = color;
            vfx._sr.sortingOrder = sortOrder;
            vfx._startScale = startScale;
            vfx._endScale = endScale;
            vfx._spinSpeed = spinSpeed;
            vfx._color = color;
            vfx._life = duration;
            vfx._maxLife = duration;
            go.transform.localScale = Vector3.one * startScale;
            return vfx;
        }

        private static TranscendentSkillVfx SpawnWaveAnim(Vector3 startPos, Vector3 endPos, Sprite sprite, Color color,
            Vector3 startScale, Vector3 endScale, float duration, float angleDeg, int sortOrder = 25,
            bool additive = false, float fadeInRatio = 0.16f, float delay = 0f)
        {
            var go = new GameObject("WaveVfx");
            go.transform.position = startPos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
            var vfx = go.AddComponent<TranscendentSkillVfx>();
            vfx._sr = go.AddComponent<SpriteRenderer>();
            vfx._sr.sprite = sprite;
            vfx._sr.sharedMaterial = additive ? VfxTextureLibrary.AdditiveMaterial : VfxTextureLibrary.AlphaMaterial;
            var initCol = color;
            initCol.a = delay > 0f ? 0f : color.a * (fadeInRatio > 0f ? 0f : 1f);
            vfx._sr.color = initCol;
            vfx._sr.sortingOrder = sortOrder;
            vfx._motionAnim = true;
            vfx._startPos = startPos;
            vfx._endPos = endPos;
            vfx._startScaleVec = startScale;
            vfx._endScaleVec = endScale;
            vfx._fadeInRatio = fadeInRatio;
            vfx._delay = delay;
            vfx._color = color;
            vfx._life = duration;
            vfx._maxLife = duration;
            go.transform.localScale = startScale;
            return vfx;
        }

        private static void SpawnPlantedCross(Vector3 hitPos, Color color, Vector3 scale, float tiltDeg,
            float dropHeight, float dropTime, float holdTime, float fadeTime, float delay, int sortOrder = 26,
            bool additive = true, bool spawnImpact = false, float impactShake = 0f, Color impactColor = default)
        {
            var go = new GameObject("PlantedCrossVfx");
            var tiltRad = tiltDeg * Mathf.Deg2Rad;
            Vector3 dropDir = new Vector3(-Mathf.Sin(tiltRad), Mathf.Cos(tiltRad), 0f);
            Vector3 startPos = hitPos + dropDir * dropHeight;

            go.transform.position = startPos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, tiltDeg);
            go.transform.localScale = scale;

            var vfx = go.AddComponent<TranscendentSkillVfx>();
            vfx._sr = go.AddComponent<SpriteRenderer>();
            vfx._sr.sprite = VfxTextureLibrary.HolyCross;
            vfx._sr.sharedMaterial = additive ? VfxTextureLibrary.AdditiveMaterial : VfxTextureLibrary.AlphaMaterial;
            var initCol = color;
            initCol.a = delay > 0f ? 0f : color.a * 0.6f;
            vfx._sr.color = initCol;
            vfx._sr.sortingOrder = sortOrder;
            vfx._crossSlam = true;
            vfx._startPos = startPos;
            vfx._endPos = hitPos;
            vfx._startScaleVec = scale;
            vfx._dropTime = Mathf.Max(0.04f, dropTime);
            vfx._holdTime = holdTime;
            vfx._fadeTime = Mathf.Max(0.05f, fadeTime);
            vfx._delay = delay;
            vfx._life = 0f;
            vfx._color = color;
            vfx._impactFired = !spawnImpact;
            vfx._impactShake = impactShake;
            vfx._impactColor = impactColor;
        }

        private void Update()
        {
            if (_delay > 0f)
            {
                _delay -= Time.deltaTime;
                return;
            }
            if (_crossSlam)
            {
                _life += Time.deltaTime;
                float tDrop = Mathf.Clamp01(_life / _dropTime);
                if (tDrop < 1f)
                {
                    // Accelerating slam-in toward the ground
                    float easeIn = tDrop * tDrop * tDrop;
                    transform.position = Vector3.Lerp(_startPos, _endPos, easeIn);
                    var dc = _color;
                    dc.a = _color.a * Mathf.Lerp(0.45f, 1f, tDrop);
                    _sr.color = dc;
                    return;
                }

                // Just impaled the ground: trigger punchy impact flash/ripple once
                transform.position = _endPos;
                if (!_impactFired)
                {
                    _impactFired = true;
                    float scaleMag = _startScaleVec.x;
                    SpawnWaveAnim(_endPos + Vector3.down * (0.45f * scaleMag), _endPos + Vector3.down * (0.45f * scaleMag),
                        VfxTextureLibrary.GlowRing, new Color(_impactColor.r, _impactColor.g, _impactColor.b, 0.85f),
                        new Vector3(0.35f * scaleMag, 0.16f * scaleMag, 1f),
                        new Vector3(1.55f * scaleMag, 0.62f * scaleMag, 1f), 0.28f, 0f, 22, true, 0.05f);
                    ParticleBurst.Spawn(_endPos + Vector3.down * (0.35f * scaleMag), _impactColor,
                        scaleMag > 2.0f ? 24 : 7, scaleMag > 2.0f ? 6.0f : 3.6f, scaleMag > 2.0f ? 0.20f : 0.13f);
                    if (_impactShake > 0f) GameManager.Instance?.AddShake(_impactShake, 0.22f);
                }

                float afterDrop = _life - _dropTime;
                if (afterDrop <= _holdTime)
                {
                    // Subtle impact recoil squash settling into planted cross
                    float settle = Mathf.Clamp01(afterDrop / 0.09f);
                    float yBump = Mathf.Lerp(0.84f, 1f, settle);
                    float xBump = Mathf.Lerp(1.12f, 1f, settle);
                    transform.localScale = new Vector3(_startScaleVec.x * xBump, _startScaleVec.y * yBump, 1f);
                    _sr.color = _color;
                    return;
                }

                float tFade = Mathf.Clamp01((afterDrop - _holdTime) / _fadeTime);
                if (tFade >= 1f)
                {
                    Destroy(gameObject);
                    return;
                }
                transform.localScale = _startScaleVec;
                var fc = _color;
                fc.a = _color.a * (1f - tFade) * (1f - tFade * 0.3f);
                _sr.color = fc;
                return;
            }
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            float t = 1f - Mathf.Clamp01(_life / _maxLife);
            float ease = 1f - (1f - t) * (1f - t) * (1f - t);
            if (_motionAnim)
            {
                transform.position = Vector3.Lerp(_startPos, _endPos, ease);
                transform.localScale = Vector3.Lerp(_startScaleVec, _endScaleVec, ease);
                var mc = _color;
                float fadeIn = _fadeInRatio > 0f ? Mathf.Clamp01(t / _fadeInRatio) : 1f;
                float fadeOut = t <= _fadeInRatio ? 1f : 1f - Mathf.Clamp01((t - _fadeInRatio) / (1f - _fadeInRatio));
                mc.a = _color.a * fadeIn * fadeOut * (0.35f + 0.65f * fadeOut);
                _sr.color = mc;
                return;
            }
            float s = Mathf.Lerp(_startScale, _endScale, ease);
            transform.localScale = new Vector3(s, s, 1f);
            if (_spinSpeed != 0f) transform.Rotate(0f, 0f, _spinSpeed * Time.deltaTime);
            var c = _color;
            c.a = (1f - t) * (1f - t * 0.25f) * _color.a;
            _sr.color = c;
        }

        private static void SpawnSkyLightning(Vector3 strikePos, float height, Color color, float duration = 0.34f, float width = 2.8f, float jitter = 0.34f)
        {
            Vector3 sky = strikePos + new Vector3(Random.Range(-0.55f, 0.55f), height, 0f);
            BeamEffect.SpawnLightning(sky, strikePos, color, duration, width, jitter);
            BeamEffect.SpawnLightning(sky, strikePos, Color.white, duration * 0.72f, width * 0.38f, jitter * 0.75f);
            SpawnSpriteAnim(strikePos, VfxTextureLibrary.SoftGlow, color, 0.45f, 1.8f, duration * 0.85f, 0f, 26);
            SpawnSpriteAnim(strikePos, VfxTextureLibrary.StarFlare, Color.white, 0.25f, 1.1f, duration * 0.65f, 35f, 28);
        }

        // 1. 엘페르토: 『차원의 비전 폭풍』
        public static void CastArcaneStorm(Vector3 targetPos)
        {
            Color violet = GameData.Hex("#e879f9");
            Color emerald = GameData.Hex("#00f59b");
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, violet, 0.8f, 4.4f, 0.68f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, violet, 0.55f, 3.8f, 0.78f, 180f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, emerald, 0.40f, 2.8f, 0.66f, -220f, 25);
            ShockwaveRing.Spawn(targetPos, violet, 0.3f, 3.6f, 0.50f);
            ShockwaveRing.Spawn(targetPos, emerald, 0.2f, 2.5f, 0.38f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 offset = i == 0 ? Vector3.zero : (Vector3)(Random.insideUnitCircle * 1.45f);
                Vector3 strikePos = targetPos + offset;
                Color c = i % 2 == 0 ? violet : emerald;
                SpawnSkyLightning(strikePos, 4.8f, c, 0.34f, 2.9f, 0.36f);
                ParticleBurst.Spawn(strikePos, c, 10, 3.6f, 0.16f);
            }
            FloatingText.Spawn(targetPos + Vector3.up * 0.9f, "✦ 차원의 비전 폭풍!", violet, 0.14f);
            GameManager.Instance?.AddShake(0.24f, 0.3f);
        }

        // 2. 용멸기사: 『용멸참』
        public static void CastDragonbaneSlash(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#f97316");
            Color gold = GameData.Hex("#fde047");
            Color purple = GameData.Hex("#a855f7");

            // Twin crossing crescent slash arcs!
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, crimson, 1.2f, 3.8f, 0.42f, 90f, 26, 25f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, gold, 0.9f, 3.0f, 0.34f, 90f, 27, 25f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, purple, 1.2f, 3.6f, 0.42f, -90f, 26, 155f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, Color.white, 0.8f, 2.4f, 0.26f, -90f, 28, 155f);

            // Core impact star flare + molten glow
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, crimson, 0.6f, 4.2f, 0.52f, 0f, 22);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, gold, 0.5f, 3.4f, 0.38f, 40f, 29);

            // Triple layered flame shockwaves
            ShockwaveRing.Spawn(targetPos, crimson, 0.3f, 3.5f, 0.46f);
            ShockwaveRing.Spawn(targetPos, gold, 0.2f, 2.5f, 0.36f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.15f, 1.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, crimson, 22, 5.2f, 0.20f);
            ParticleBurst.Spawn(targetPos, gold, 14, 4.2f, 0.15f);
            FloatingText.Spawn(targetPos + Vector3.up * 0.95f, "✦ 용멸참!", crimson, 0.15f);
            GameManager.Instance?.AddShake(0.30f, 0.32f);
        }

        // 3. 포세이돈: 『심해 대격류』 (해류가 덮치는 파도 이펙트)
        public static void CastMaelstrom(Vector3 targetPos)
        {
            Color deep = GameData.Hex("#0369a1");
            Color ocean = GameData.Hex("#0284c7");
            Color aqua = GameData.Hex("#38bdf8");
            Color foam = GameData.Hex("#e0f7ff");

            // Grounded deep-ocean water wash (alpha-blended so it reads cleanly, no magic circle)
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoftGlow, new Color(deep.r, deep.g, deep.b, 0.58f),
                new Vector3(1.6f, 0.9f, 1f), new Vector3(5.6f, 3.1f, 1f), 0.85f, 0f, 20, false, 0.14f);

            // Flat elliptical surface water ripples expanding across the ground
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing, new Color(ocean.r, ocean.g, ocean.b, 0.72f),
                new Vector3(0.6f, 0.34f, 1f), new Vector3(4.6f, 2.5f, 1f), 0.62f, 0f, 21, false, 0.08f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing, new Color(foam.r, foam.g, foam.b, 0.68f),
                new Vector3(0.4f, 0.22f, 1f), new Vector3(3.4f, 1.85f, 1f), 0.50f, 0f, 22, true, 0.06f, 0.10f);

            // Primary sweeping tidal surge crashing diagonally across targetPos
            Vector3 flowDir = new Vector3(1f, -0.22f, 0f).normalized;
            float flowAngle = Mathf.Atan2(flowDir.y, flowDir.x) * Mathf.Rad2Deg;

            // 1) Deep undertow wall
            SpawnWaveAnim(targetPos - flowDir * 2.5f, targetPos + flowDir * 1.4f, VfxTextureLibrary.WaveCrest,
                new Color(deep.r, deep.g, deep.b, 0.82f),
                new Vector3(2.1f, 2.8f, 1f), new Vector3(3.6f, 3.8f, 1f), 0.68f, flowAngle, 23, false, 0.16f);

            // 2) Main bright aqua ocean current sweeping right through
            SpawnWaveAnim(targetPos - flowDir * 2.2f, targetPos + flowDir * 1.8f, VfxTextureLibrary.WaveCrest,
                new Color(aqua.r, aqua.g, aqua.b, 0.90f),
                new Vector3(2.0f, 2.4f, 1f), new Vector3(3.3f, 3.4f, 1f), 0.60f, flowAngle, 24, false, 0.14f, 0.04f);

            // 3) Crisp seafoam crest highlight on top
            SpawnWaveAnim(targetPos - flowDir * 1.9f, targetPos + flowDir * 2.0f, VfxTextureLibrary.WaveCrest,
                new Color(foam.r, foam.g, foam.b, 0.88f),
                new Vector3(1.6f, 2.1f, 1f), new Vector3(2.6f, 2.9f, 1f), 0.52f, flowAngle, 25, true, 0.12f, 0.06f);

            // 4) Secondary follow-up current wave sweeping slightly behind for depth
            SpawnWaveAnim(targetPos - flowDir * 2.9f + Vector3.up * 0.35f, targetPos + flowDir * 1.1f + Vector3.down * 0.25f,
                VfxTextureLibrary.WaveCrest, new Color(ocean.r, ocean.g, ocean.b, 0.72f),
                new Vector3(1.7f, 2.2f, 1f), new Vector3(3.0f, 3.2f, 1f), 0.62f, flowAngle + 8f, 23, false, 0.15f, 0.14f);
            SpawnWaveAnim(targetPos - flowDir * 2.6f + Vector3.up * 0.35f, targetPos + flowDir * 1.3f + Vector3.down * 0.25f,
                VfxTextureLibrary.WaveCrest, new Color(foam.r, foam.g, foam.b, 0.70f),
                new Vector3(1.3f, 1.8f, 1f), new Vector3(2.2f, 2.5f, 1f), 0.52f, flowAngle + 8f, 26, true, 0.12f, 0.16f);

            // Crisp seafoam water droplets splashing along the current path
            ParticleBurst.Spawn(targetPos - flowDir * 0.9f, aqua, 14, 4.0f, 0.14f);
            ParticleBurst.Spawn(targetPos, foam, 18, 4.6f, 0.15f);
            ParticleBurst.Spawn(targetPos + flowDir * 0.9f, aqua, 12, 3.8f, 0.13f);

            FloatingText.Spawn(targetPos + Vector3.up * 1.0f, "✦ 심해 대격류!", aqua, 0.14f);
            GameManager.Instance?.AddShake(0.24f, 0.30f);
        }

        // 4-2. 천궁 아폴론 (불멸): 『천궁 성광심판』
        public static void CastApolloSolarJudgement(Vector3 fromPos, Vector3 targetPos)
        {
            Color gold = GameData.Hex("#ffd152");
            Color cyan = GameData.Hex("#38bdf8");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, gold, 0.9f, 5.6f, 0.82f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, gold, 0.6f, 4.8f, 0.88f, 170f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, cyan, 0.45f, 3.6f, 0.76f, -230f, 25);

            // Piercing celestial arrow beam + radiant flares at muzzle and impact
            Vector3 dir = (targetPos - fromPos);
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.right;
            Vector3 endPos = fromPos + dir * 13.5f;
            BeamEffect.Spawn(fromPos, endPos, cyan, 0.34f, 3.8f);
            BeamEffect.Spawn(fromPos, endPos, gold, 0.28f, 2.3f);
            BeamEffect.Spawn(fromPos, endPos, white, 0.20f, 1.0f);
            SpawnSpriteAnim(fromPos, VfxTextureLibrary.StarFlare, cyan, 0.4f, 2.4f, 0.34f, 60f, 28);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, gold, 0.6f, 4.2f, 0.52f, 35f, 29);

            // 7 converging heavenly solar arrows raining onto the target zone
            for (int i = 0; i < 7; i++)
            {
                float ang = i * (Mathf.PI * 2f / 7f);
                Vector3 hit = targetPos + (i == 0 ? Vector3.zero : new Vector3(Mathf.Cos(ang) * 1.45f, Mathf.Sin(ang) * 1.05f, 0f));
                Vector3 sky = hit + new Vector3(Random.Range(-0.9f, 0.9f), 5.2f, 0f);
                Color col = (i % 2 == 0) ? gold : cyan;
                BeamEffect.Spawn(sky, hit, col, 0.30f, 2.9f);
                BeamEffect.Spawn(sky, hit, white, 0.20f, 1.1f);
                SpawnSpriteAnim(hit, VfxTextureLibrary.StarFlare, col, 0.25f, 1.4f, 0.28f, 45f, 28);
                ParticleBurst.Spawn(hit, col, 10, 4.2f, 0.16f);
            }

            ShockwaveRing.Spawn(targetPos, gold, 0.4f, 5.0f, 0.58f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.3f, 3.8f, 0.46f);
            ShockwaveRing.Spawn(targetPos, white, 0.2f, 2.2f, 0.28f);
            ParticleBurst.Spawn(targetPos, gold, 26, 6.0f, 0.22f);
            ParticleBurst.Spawn(targetPos, cyan, 18, 5.2f, 0.18f);

            FloatingText.Spawn(targetPos + Vector3.up * 1.1f, "✦ 천궁 성광심판!", gold, 0.16f);
            GameManager.Instance?.AddShake(0.32f, 0.36f);
        }

        // 4. 천궁저격수: 『성좌 관통포』
        public static void CastCelestialRailgun(Vector3 fromPos, Vector3 targetPos)
        {
            Color emerald = GameData.Hex("#00f59b");
            Color cyan = GameData.Hex("#38bdf8");
            Vector3 dir = (targetPos - fromPos);
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.right;
            Vector3 endPos = fromPos + dir * 13.5f;

            BeamEffect.Spawn(fromPos, endPos, emerald, 0.38f, 4.8f);
            BeamEffect.Spawn(fromPos, endPos, cyan, 0.30f, 2.6f);
            BeamEffect.Spawn(fromPos, endPos, Color.white, 0.22f, 1.15f);

            SpawnSpriteAnim(fromPos, VfxTextureLibrary.StarFlare, emerald, 0.4f, 2.4f, 0.34f, 80f, 28);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, Color.white, 0.5f, 3.6f, 0.42f, 45f, 29);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, emerald, 0.5f, 3.4f, 0.46f, 0f, 22);
            ShockwaveRing.Spawn(targetPos, emerald, 0.25f, 2.9f, 0.40f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.20f, 1.9f, 0.30f);
            ParticleBurst.Spawn(targetPos, emerald, 20, 5.0f, 0.18f);
            ParticleBurst.Spawn(fromPos, cyan, 12, 3.5f, 0.14f);
            FloatingText.Spawn(targetPos + Vector3.up * 0.9f, "✦ 성좌 관통포!", emerald, 0.15f);
            GameManager.Instance?.AddShake(0.32f, 0.34f);
        }

        // 5. 성휘현자 엘페르토 (불멸): 『성휘천명: 원소 대붕괴』
        public static void CastStarlightCataclysm(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ff4d4d");
            Color gold = GameData.Hex("#fde047");
            Color ice = GameData.Hex("#38bdf8");
            Color violet = GameData.Hex("#e879f9");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, gold, 0.9f, 5.6f, 0.85f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, crimson, 0.6f, 5.0f, 0.98f, 210f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, gold, 0.45f, 3.9f, 0.86f, -260f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, violet, 0.4f, 4.4f, 0.80f, 240f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, gold, 0.5f, 3.6f, 0.50f, 45f, 29);

            ShockwaveRing.Spawn(targetPos, crimson, 0.3f, 4.8f, 0.58f);
            ShockwaveRing.Spawn(targetPos, gold, 0.2f, 3.6f, 0.45f);
            ShockwaveRing.Spawn(targetPos, ice, 0.15f, 2.6f, 0.34f);

            Color[] elemCols = { crimson, ice, violet, gold };
            for (int i = 0; i < 9; i++)
            {
                Vector3 offset = i == 0 ? Vector3.zero : (Vector3)(Random.insideUnitCircle * 2.1f);
                Vector3 strike = targetPos + offset;
                Color ec = elemCols[i % elemCols.Length];
                SpawnSkyLightning(strike, 5.4f, ec, 0.38f, 3.6f, 0.38f);
                ParticleBurst.Spawn(strike, ec, 12, 4.5f, 0.18f);
            }
            FloatingText.Spawn(targetPos + Vector3.up * 1.15f, "✦ 성휘천명!", gold, 0.17f);
            GameManager.Instance?.AddShake(0.42f, 0.45f);
        }

        // 6-2. 세라핌 (초월): 『천상의 성광진』
        public static void CastSeraphimLight(Vector3 targetPos)
        {
            Color gold = GameData.Hex("#fde047");
            Color royal = GameData.Hex("#38bdf8");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, gold, 0.8f, 5.2f, 0.86f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, gold, 0.6f, 4.4f, 0.92f, 150f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, royal, 0.45f, 3.3f, 0.80f, -210f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, gold, 0.4f, 3.6f, 0.76f, 220f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, white, 0.5f, 3.6f, 0.48f, 30f, 29);

            ShockwaveRing.Spawn(targetPos, gold, 0.3f, 4.2f, 0.56f);
            ShockwaveRing.Spawn(targetPos, royal, 0.2f, 3.1f, 0.44f);
            ShockwaveRing.Spawn(targetPos, white, 0.15f, 2.0f, 0.30f);

            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 1.4f, Mathf.Sin(ang) * 1.0f, 0f);
                SpawnSkyLightning(hit, 5.4f, i % 2 == 0 ? gold : royal, 0.38f, 3.0f, 0.18f);
                ParticleBurst.Spawn(hit, i % 2 == 0 ? gold : white, 10, 4.0f, 0.16f);
            }

            ParticleBurst.Spawn(targetPos, gold, 22, 5.4f, 0.20f);
            FloatingText.Spawn(targetPos + Vector3.up * 1.05f, "✦ 천상의 성광진!", gold, 0.16f);
            GameManager.Instance?.AddShake(0.28f, 0.32f);
        }

        // 6-3a. 일어선 자 세라핌 기본공격: 성광 십자가 타격
        public static void CastCrossStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color crimson = GameData.Hex("#ff4d4d");

            // Thin golden light link from staff to target
            BeamEffect.Spawn(fromPos, targetPos, gold, 0.15f, 0.85f);
            BeamEffect.Spawn(fromPos, targetPos, Color.white, 0.10f, 0.35f);

            // Crisp radiant holy cross stamp dropping onto the target
            SpawnWaveAnim(targetPos + Vector3.up * 0.28f, targetPos, VfxTextureLibrary.HolyCross,
                new Color(crimson.r, crimson.g, crimson.b, 0.72f),
                new Vector3(0.55f, 0.65f, 1f), new Vector3(1.48f, 1.58f, 1f), 0.30f, 0f, 25, true, 0.10f);
            SpawnWaveAnim(targetPos + Vector3.up * 0.28f, targetPos, VfxTextureLibrary.HolyCross,
                new Color(divineGold.r, divineGold.g, divineGold.b, 0.98f),
                new Vector3(0.45f, 0.55f, 1f), new Vector3(1.22f, 1.32f, 1f), 0.26f, 0f, 26, true, 0.08f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, Color.white, 0.18f, 0.78f, 0.20f, 20f, 27);
            ParticleBurst.Spawn(targetPos, gold, 5, 2.8f, 0.12f);
        }

        // 6-3. 일어선 자 세라핌 (불멸): 『천상 강림: 십자 성벌』 (성광진 없이 다수의 십자가가 꽂히는 연출)
        public static void CastAscendedSeraphim(Vector3 targetPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color crimson = GameData.Hex("#ff4d4d");
            Color white = Color.white;

            // 10 surrounding crosses slamming down in staggered rhythm and sticking into the ground
            Vector2[] offsets =
            {
                new(-2.25f,  0.55f), new( 2.20f,  0.60f),
                new(-1.35f, -0.75f), new( 1.45f, -0.70f),
                new(-0.85f,  1.05f), new( 0.90f,  1.00f),
                new(-2.55f, -0.35f), new( 2.55f, -0.30f),
                new(-0.45f, -1.10f), new( 0.55f, -1.05f),
            };
            float[] tilts = { -16f, 15f, -11f, 12f, -8f, 9f, -21f, 20f, -6f, 7f };

            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 hit = targetPos + new Vector3(offsets[i].x, offsets[i].y, 0f);
                float tilt = tilts[i];
                float delay = i * 0.032f;
                float s = (i < 4) ? 1.38f : 1.08f;
                Color rim = (i % 2 == 0) ? crimson : gold;

                // Subtle outer rim + bright divine core planted into the ground
                SpawnPlantedCross(hit + Vector3.up * (0.42f * s), new Color(rim.r, rim.g, rim.b, 0.85f),
                    new Vector3(s * 1.18f, s * 1.24f, 1f), tilt, 4.4f, 0.11f, 0.42f, 0.30f, delay, 24, true, false);
                SpawnPlantedCross(hit + Vector3.up * (0.42f * s), new Color(divineGold.r, divineGold.g, divineGold.b, 0.98f),
                    new Vector3(s, s * 1.06f, 1f), tilt, 4.4f, 0.11f, 0.42f, 0.30f, delay, 25, true, true, 0.08f, rim);
            }

            // Giant finisher holy cross slamming down dead-center
            Vector3 centerHit = targetPos + Vector3.up * 1.05f;
            float finisherDelay = 0.24f;
            SpawnPlantedCross(centerHit, new Color(crimson.r, crimson.g, crimson.b, 0.88f),
                new Vector3(3.15f, 3.35f, 1f), 0f, 5.2f, 0.13f, 0.56f, 0.38f, finisherDelay, 26, true, false);
            SpawnPlantedCross(centerHit, new Color(divineGold.r, divineGold.g, divineGold.b, 1.0f),
                new Vector3(2.65f, 2.85f, 1f), 0f, 5.2f, 0.13f, 0.56f, 0.38f, finisherDelay, 27, true, true, 0.34f, divineGold);
            SpawnPlantedCross(centerHit, new Color(white.r, white.g, white.b, 0.95f),
                new Vector3(2.05f, 2.25f, 1f), 0f, 5.2f, 0.13f, 0.50f, 0.32f, finisherDelay, 28, true, false);

            FloatingText.Spawn(targetPos + Vector3.up * 1.45f, "✦ 천상 강림: 십자 성벌!", divineGold, 0.17f);
        }

        // 6-4a. 천해의 세라핌 (영원) 기본공격: 삼지창 관통 + 깃털 파동 (전용 VFX)
        public static void CastCelestialSeaStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color seaAqua = GameData.Hex("#38bdf8");
            Color pearl = GameData.Hex("#e0f7ff");
            Color gold = GameData.Hex("#fde047");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            // SeaTrident points downward (-Y), so rotate so -Y aligns with dir
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            Vector3 startPos = targetPos - dir * Mathf.Min(1.65f, Mathf.Max(0.75f, dist * 0.55f));
            SpawnWaveAnim(startPos, targetPos + dir * 0.25f, VfxTextureLibrary.SeaTrident,
                new Color(seaAqua.r, seaAqua.g, seaAqua.b, 0.88f),
                new Vector3(0.72f, 0.92f, 1f), new Vector3(0.82f, 1.05f, 1f), 0.22f, angleDeg, 25, true, 0.10f);
            SpawnWaveAnim(startPos, targetPos + dir * 0.25f, VfxTextureLibrary.SeaTrident,
                new Color(pearl.r, pearl.g, pearl.b, 0.95f),
                new Vector3(0.46f, 0.64f, 1f), new Vector3(0.56f, 0.74f, 1f), 0.19f, angleDeg, 26, true, 0.08f);

            // Delicate miniature celestial wing flare on impact
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.AngelWing,
                new Color(gold.r, gold.g, gold.b, 0.80f),
                new Vector3(0.35f, 0.30f, 1f), new Vector3(1.18f, 0.88f, 1f), 0.24f, 0f, 24, true, 0.08f, 0.06f);
            ParticleBurst.Spawn(targetPos, pearl, 5, 2.8f, 0.12f);
        }

        // 6-4b. 천해의 세라핌 (영원) 1스킬: 『천해 강림: 삼지창 심판』 (전용 VFX)
        public static void CastCelestialSeaTrident(Vector3 targetPos)
        {
            Color deepSea = GameData.Hex("#0369a1");
            Color seaAqua = GameData.Hex("#38bdf8");
            Color pearl = GameData.Hex("#e0f7ff");
            Color gold = GameData.Hex("#fde047");

            // Colossal feathered ocean-angel wings unfurling majestically above the battlefield
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.55f, VfxTextureLibrary.AngelWing,
                new Color(deepSea.r, deepSea.g, deepSea.b, 0.78f),
                new Vector3(2.2f, 1.8f, 1f), new Vector3(7.6f, 5.2f, 1f), 0.95f, 0f, 23, false, 0.16f);
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.55f, VfxTextureLibrary.AngelWing,
                new Color(seaAqua.r, seaAqua.g, seaAqua.b, 0.88f),
                new Vector3(1.9f, 1.5f, 1f), new Vector3(6.8f, 4.6f, 1f), 0.88f, 0f, 24, true, 0.14f);
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.55f, VfxTextureLibrary.AngelWing,
                new Color(gold.r, gold.g, gold.b, 0.75f),
                new Vector3(1.4f, 1.1f, 1f), new Vector3(5.2f, 3.6f, 1f), 0.72f, 0f, 25, true, 0.12f, 0.04f);

            // 3 colossal celestial-sea tridents slamming down in staggered trio formation
            Vector3[] hits =
            {
                targetPos + new Vector3(-1.85f, -0.25f, 0f),
                targetPos + new Vector3( 1.85f, -0.25f, 0f),
                targetPos + new Vector3( 0.00f,  0.30f, 0f),
            };
            float[] tilts = { -16f, 16f, 0f };
            float[] delays = { 0.00f, 0.08f, 0.18f };
            float[] scales = { 2.35f, 2.35f, 3.15f };

            for (int i = 0; i < 3; i++)
            {
                float rad = tilts[i] * Mathf.Deg2Rad;
                Vector3 upDir = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                Vector3 endPos = hits[i] + upDir * (0.48f * scales[i]);
                Vector3 startPos = endPos + upDir * 5.2f;
                float s = scales[i];
                bool isCenter = i == 2;

                // Sea-aqua outer trident body + radiant gold-pearl inner trident
                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.SeaTrident,
                    new Color(seaAqua.r, seaAqua.g, seaAqua.b, 0.94f),
                    new Vector3(s * 1.14f, s * 1.24f, 1f), new Vector3(s * 1.18f, s * 1.28f, 1f),
                    isCenter ? 0.88f : 0.72f, tilts[i], 26, true, 0.10f, delays[i]);
                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.SeaTrident,
                    new Color(pearl.r, pearl.g, pearl.b, 0.98f),
                    new Vector3(s * 0.82f, s * 0.95f, 1f), new Vector3(s * 0.86f, s * 0.98f, 1f),
                    isCenter ? 0.80f : 0.66f, tilts[i], 27, true, 0.08f, delays[i]);

                // Flat elliptical ocean-gold impact ripple right beneath each trident
                SpawnWaveAnim(hits[i] + Vector3.down * 0.35f, hits[i] + Vector3.down * 0.35f,
                    VfxTextureLibrary.GlowRing, new Color(isCenter ? gold.r : seaAqua.r, isCenter ? gold.g : seaAqua.g, isCenter ? gold.b : seaAqua.b, 0.86f),
                    new Vector3(0.45f, 0.22f, 1f), new Vector3(isCenter ? 4.8f : 3.0f, isCenter ? 2.1f : 1.3f, 1f),
                    0.50f, 0f, 22, true, 0.08f, delays[i] + 0.10f);

                ParticleBurst.Spawn(hits[i], isCenter ? gold : pearl, isCenter ? 26 : 14, isCenter ? 6.2f : 4.6f, isCenter ? 0.20f : 0.15f);
            }

            FloatingText.Spawn(targetPos + Vector3.up * 1.65f, "✦ 천해 강림: 삼지창 심판!", pearl, 0.19f);
            GameManager.Instance?.AddShake(0.48f, 0.48f);
        }

        // 6-4c. 천해의 세라핌 (영원) 2스킬: 『천해룡왕: 쌍룡 승천』 (전용 VFX)
        public static void CastAbyssalDragonAscension(Vector3 targetPos)
        {
            Color deepSea = GameData.Hex("#0284c7");
            Color seaAqua = GameData.Hex("#38bdf8");
            Color gold = GameData.Hex("#fde047");
            Color pearl = GameData.Hex("#e0f7ff");

            // Twin coiling serpentine tidal dragons spiraling upward around targetPos!
            SpawnWaveAnim(targetPos + Vector3.down * 0.6f, targetPos + Vector3.up * 0.9f, VfxTextureLibrary.TidalDragon,
                new Color(deepSea.r, deepSea.g, deepSea.b, 0.92f),
                new Vector3(1.5f, 1.5f, 1f), new Vector3(6.4f, 6.4f, 1f), 0.98f, 0f, 24, false, 0.14f);
            SpawnWaveAnim(targetPos + Vector3.down * 0.6f, targetPos + Vector3.up * 0.9f, VfxTextureLibrary.TidalDragon,
                new Color(seaAqua.r, seaAqua.g, seaAqua.b, 0.94f),
                new Vector3(1.3f, 1.3f, 1f), new Vector3(5.8f, 5.8f, 1f), 0.90f, 35f, 25, true, 0.12f, 0.03f);
            SpawnWaveAnim(targetPos + Vector3.down * 0.5f, targetPos + Vector3.up * 1.1f, VfxTextureLibrary.TidalDragon,
                new Color(gold.r, gold.g, gold.b, 0.90f),
                new Vector3(1.2f, 1.2f, 1f), new Vector3(5.4f, 5.4f, 1f), 0.88f, 180f, 26, true, 0.12f, 0.08f);
            SpawnWaveAnim(targetPos + Vector3.down * 0.4f, targetPos + Vector3.up * 1.2f, VfxTextureLibrary.TidalDragon,
                new Color(pearl.r, pearl.g, pearl.b, 0.88f),
                new Vector3(1.0f, 1.0f, 1f), new Vector3(4.5f, 4.5f, 1f), 0.78f, 215f, 27, true, 0.10f, 0.12f);

            // Sweeping upward wingburst at the dragon apex
            SpawnWaveAnim(targetPos + Vector3.down * 0.2f, targetPos + Vector3.up * 1.6f, VfxTextureLibrary.AngelWing,
                new Color(pearl.r, pearl.g, pearl.b, 0.92f),
                new Vector3(1.6f, 1.2f, 1f), new Vector3(6.8f, 4.6f, 1f), 0.76f, 0f, 28, true, 0.10f, 0.12f);

            // Piercing central SeaTrident launching STRAIGHT UP (angle 180 flips downward tip to upward!)
            SpawnWaveAnim(targetPos + Vector3.down * 1.8f, targetPos + Vector3.up * 3.4f, VfxTextureLibrary.SeaTrident,
                new Color(gold.r, gold.g, gold.b, 0.95f),
                new Vector3(2.4f, 3.0f, 1f), new Vector3(2.8f, 3.6f, 1f), 0.56f, 180f, 29, true, 0.10f, 0.08f);
            SpawnWaveAnim(targetPos + Vector3.down * 1.8f, targetPos + Vector3.up * 3.4f, VfxTextureLibrary.SeaTrident,
                new Color(pearl.r, pearl.g, pearl.b, 0.98f),
                new Vector3(1.8f, 2.3f, 1f), new Vector3(2.1f, 2.8f, 1f), 0.48f, 180f, 30, true, 0.08f, 0.08f);

            ParticleBurst.Spawn(targetPos, seaAqua, 24, 6.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, gold, 22, 5.8f, 0.20f);
            ParticleBurst.Spawn(targetPos, pearl, 18, 5.4f, 0.18f);

            FloatingText.Spawn(targetPos + Vector3.up * 1.75f, "✦ 천해룡왕: 쌍룡 승천!", gold, 0.20f);
            GameManager.Instance?.AddShake(0.56f, 0.55f);
        }

        // 6-5a. 자애의 세라핌 (신비) 기본공격: 성광 깃털 + 꽃잎 개화 (전용 VFX)
        public static void CastBenevolentStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            Vector3 dir = targetPos - fromPos;
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.right;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

            Vector3 startPos = targetPos - dir * 1.25f;
            SpawnWaveAnim(startPos, targetPos, VfxTextureLibrary.SeraphFeather,
                new Color(ivory.r, ivory.g, ivory.b, 0.96f),
                new Vector3(0.55f, 0.72f, 1f), new Vector3(0.68f, 0.84f, 1f), 0.22f, angleDeg, 26, true, 0.10f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GracePetal,
                new Color(rose.r, rose.g, rose.b, 0.82f),
                new Vector3(0.32f, 0.32f, 1f), new Vector3(1.22f, 1.22f, 1f), 0.26f, Random.Range(0f, 45f), 25, true, 0.08f, 0.05f);
            ParticleBurst.Spawn(targetPos, gold, 4, 2.4f, 0.11f);
        }

        // 6-5b. 자애의 세라핌 (신비) 1스킬: 『자애의 후광』 (전용 VFX)
        public static void CastBenevolentHalo(Vector3 targetPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(gold.r, gold.g, gold.b, 0.95f), 0.9f, 5.8f, 1.05f, 55f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(rose.r, rose.g, rose.b, 0.82f), 0.7f, 4.4f, 0.92f, -75f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, new Color(ivory.r, ivory.g, ivory.b, 0.80f), 0.6f, 5.2f, 0.96f, 35f, 23);

            // 8 graceful glowing feathers drifting down around the halo
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.2f, Mathf.Sin(ang) * 1.6f, 0f);
                Color col = (i % 2 == 0) ? ivory : rose;
                SpawnWaveAnim(hit + new Vector3(Mathf.Cos(ang) * 0.6f, 2.8f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, new Color(col.r, col.g, col.b, 0.92f),
                    new Vector3(0.85f, 1.05f, 1f), new Vector3(0.95f, 1.15f, 1f), 0.72f, Random.Range(-28f, 28f), 26, true, 0.14f, i * 0.04f);
            }

            ParticleBurst.Spawn(targetPos, gold, 22, 5.2f, 0.20f);
            ParticleBurst.Spawn(targetPos, rose, 18, 4.6f, 0.18f);
            FloatingText.Spawn(targetPos + Vector3.up * 1.45f, "✦ 자애의 후광!", gold, 0.20f);
            GameManager.Instance?.AddShake(0.45f, 0.45f);
        }

        // 6-5c. 자애의 세라핌 (신비) 2스킬: 『성애 개화: 천사의 깃털비』 (전용 VFX)
        public static void CastSeraphicBlossom(Vector3 targetPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color pinkDeep = GameData.Hex("#f472b6");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, new Color(pinkDeep.r, pinkDeep.g, pinkDeep.b, 0.85f), 0.8f, 7.6f, 1.16f, 28f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, new Color(gold.r, gold.g, gold.b, 0.90f), 0.6f, 6.2f, 1.04f, -42f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, new Color(ivory.r, ivory.g, ivory.b, 0.92f), 0.5f, 4.8f, 0.92f, 56f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(gold.r, gold.g, gold.b, 0.88f), 0.8f, 6.8f, 1.08f, -65f, 26);

            // 12 radiant feathers cascading across the blooming blossom
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                float rad = (i % 2 == 0) ? 2.8f : 1.7f;
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * (rad * 0.72f), 0f);
                Color col = (i % 3 == 0) ? ivory : (i % 3 == 1 ? gold : rose);
                SpawnWaveAnim(hit + new Vector3(Random.Range(-0.9f, 0.9f), 3.6f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, new Color(col.r, col.g, col.b, 0.94f),
                    new Vector3(0.95f, 1.15f, 1f), new Vector3(1.12f, 1.32f, 1f), 0.82f, Random.Range(-34f, 34f), 27, true, 0.14f, i * 0.03f);
            }

            ParticleBurst.Spawn(targetPos, rose, 26, 6.4f, 0.22f);
            ParticleBurst.Spawn(targetPos, ivory, 24, 5.8f, 0.20f);
            FloatingText.Spawn(targetPos + Vector3.up * 1.55f, "✦ 성애 개화: 천사의 깃털비!", rose, 0.22f);
            GameManager.Instance?.AddShake(0.58f, 0.54f);
        }

        // 6-5d. 자애의 세라핌 (신비) 초필살기(3스킬): 『자애성역: 육익의 축복』 (전 맵, 전용 VFX)
        public static void CastMercySanctuary(Vector3 centerPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color pinkDeep = GameData.Hex("#f472b6");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            // Soft luminous ivory-rose divine screen blessing
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.94f, 0.96f, 0.52f), 28f, 28f, 0.58f, 0f, 35, 0f, false);

            // Colossal counter-rotating Sun Halo crowns + Sacred Blossom sanctuary
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.GracePetal, new Color(pinkDeep.r, pinkDeep.g, pinkDeep.b, 0.84f), 0.9f, 11.4f, 1.48f, 22f, 22);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.GracePetal, new Color(ivory.r, ivory.g, ivory.b, 0.88f), 0.7f, 9.4f, 1.36f, -32f, 23);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(gold.r, gold.g, gold.b, 0.96f), 0.8f, 10.6f, 1.42f, 48f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(rose.r, rose.g, rose.b, 0.86f), 0.6f, 8.2f, 1.28f, -64f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(ivory.r, ivory.g, ivory.b, 0.92f), 0.4f, 5.8f, 1.12f, 80f, 26);

            // 18 glowing golden-rose feathers raining softly across the ENTIRE battlefield!
            for (int i = 0; i < 18; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-5.8f, 5.8f), Random.Range(-3.4f, 3.4f), 0f);
                Color col = (i % 3 == 0) ? ivory : (i % 3 == 1 ? gold : rose);
                SpawnWaveAnim(hit + new Vector3(Random.Range(-1.4f, 1.4f), 4.6f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, new Color(col.r, col.g, col.b, 0.95f),
                    new Vector3(1.15f, 1.42f, 1f), new Vector3(1.32f, 1.58f, 1f), 1.02f, Random.Range(-38f, 38f), 27, true, 0.14f, i * 0.028f);
                ParticleBurst.Spawn(hit, col, 6, 4.0f, 0.16f);
            }

            ParticleBurst.Spawn(centerPos, gold, 36, 8.2f, 0.26f);
            ParticleBurst.Spawn(centerPos, rose, 30, 7.2f, 0.22f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.65f, "✦✦ 초필살기: 자애성역! ✦✦", gold, 0.25f);
            GameManager.Instance?.AddShake(0.72f, 0.70f);
        }

        // 6. 팬텀리퍼 (초월): 『그림자 사신참』
        public static void CastPhantomReaperSlash(Vector3 targetPos)
        {
            Color cyan = GameData.Hex("#38bdf8");
            Color violet = GameData.Hex("#a855f7");
            Color emerald = GameData.Hex("#00f59b");
            Color shadow = new(0.06f, 0.02f, 0.12f, 0.7f);

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, shadow, 0.6f, 3.4f, 0.44f, 0f, 20, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, violet, 1.0f, 3.4f, 0.38f, 160f, 26, -30f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, cyan, 0.9f, 3.1f, 0.36f, -180f, 27, 140f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SlashArc, emerald, 0.8f, 2.7f, 0.30f, 220f, 28, 70f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, cyan, 0.4f, 2.6f, 0.30f, 45f, 29);

            ShockwaveRing.Spawn(targetPos, violet, 0.25f, 3.1f, 0.42f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.2f, 2.3f, 0.32f);
            ParticleBurst.Spawn(targetPos, violet, 18, 4.8f, 0.18f);
            ParticleBurst.Spawn(targetPos, cyan, 14, 4.0f, 0.15f);
            FloatingText.Spawn(targetPos + Vector3.up * 0.95f, "✦ 그림자 사신참!", cyan, 0.15f);
            GameManager.Instance?.AddShake(0.28f, 0.30f);
        }

        // 7. 창세현자 엘페르토 (영원): 『창세개벽』
        public static void CastGenesisCreation(Vector3 targetPos)
        {
            Color sky = GameData.Hex("#38bdf8");
            Color gold = GameData.Hex("#fef08a");
            Color magenta = GameData.Hex("#e879f9");
            Color emerald = GameData.Hex("#00f59b");
            Color crimson = GameData.Hex("#ff5c8a");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, sky, 0.9f, 6.6f, 1.05f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, sky, 0.6f, 6.4f, 1.18f, 190f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, gold, 0.5f, 5.2f, 1.02f, -240f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, magenta, 0.4f, 4.0f, 0.92f, 300f, 26);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, emerald, 0.4f, 5.2f, 0.88f, -220f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, gold, 0.6f, 5.8f, 0.64f, 15f, 29);

            ShockwaveRing.Spawn(targetPos, sky, 0.3f, 6.2f, 0.68f);
            ShockwaveRing.Spawn(targetPos, gold, 0.25f, 4.8f, 0.54f);
            ShockwaveRing.Spawn(targetPos, magenta, 0.2f, 3.6f, 0.42f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.15f, 2.5f, 0.30f);

            Color[] cosmicCols = { sky, gold, magenta, emerald, crimson };
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 strike = i == 0 ? targetPos : targetPos + new Vector3(Mathf.Cos(ang) * 2.5f, Mathf.Sin(ang) * 1.9f, 0f);
                Color ec = cosmicCols[i % cosmicCols.Length];
                SpawnSkyLightning(strike, 6.0f, ec, 0.44f, 4.0f, 0.40f);
                ParticleBurst.Spawn(strike, ec, 12, 5.2f, 0.20f);
            }
            FloatingText.Spawn(targetPos + Vector3.up * 1.3f, "✦ 창세개벽!", gold, 0.19f);
            GameManager.Instance?.AddShake(0.50f, 0.52f);
        }

        // 7-2. 창세현자 엘페르토 (영원) 2스킬: 『성운 붕괴』
        public static void CastNebulaCollapse(Vector3 targetPos)
        {
            Color deepVoid = GameData.Hex("#0d0929");
            Color indigo = GameData.Hex("#6366f1");
            Color cyan = GameData.Hex("#38bdf8");
            Color magenta = GameData.Hex("#e879f9");

            // Imploding black hole singularity (alpha material so dark core genuinely darkens!)
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, deepVoid, 4.8f, 0.4f, 0.72f, 0f, 22, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, indigo, 5.2f, 0.45f, 0.78f, 340f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, magenta, 3.8f, 0.35f, 0.65f, -420f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, cyan, 4.6f, 0.5f, 0.74f, 280f, 26);

            // Converging jagged spacetime rifts pulling inward
            for (int i = 0; i < 10; i++)
            {
                float ang = i * (Mathf.PI * 2f / 10f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 3.8f, Mathf.Sin(ang) * 2.8f, 0f);
                Color ec = i % 2 == 0 ? cyan : magenta;
                BeamEffect.SpawnLightning(outer, targetPos, ec, 0.38f, 3.0f, 0.35f);
                BeamEffect.SpawnLightning(outer, targetPos, Color.white, 0.24f, 1.0f, 0.25f);
            }

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, cyan, 0.5f, 5.0f, 0.56f, 45f, 29);
            ShockwaveRing.Spawn(targetPos, indigo, 0.2f, 5.4f, 0.58f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.15f, 4.0f, 0.45f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.1f, 2.7f, 0.32f);
            ParticleBurst.Spawn(targetPos, magenta, 26, 6.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, cyan, 20, 5.2f, 0.18f);

            FloatingText.Spawn(targetPos + Vector3.up * 1.35f, "✦ 성운 붕괴!", cyan, 0.20f);
            GameManager.Instance?.AddShake(0.55f, 0.55f);
        }

        // 8-1. 무아의 엘페르토 (신비) 1스킬: 『무아의 경지』
        public static void CastNirvanaRealm(Vector3 targetPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color gold = GameData.Hex("#fef08a");
            Color voidBlack = GameData.Hex("#070414");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, voidBlack, 0.6f, 7.2f, 1.15f, 0f, 21, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, magenta, 0.6f, 6.2f, 1.10f, -240f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, magenta, 0.6f, 6.8f, 1.14f, 200f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, Color.white, 0.5f, 5.4f, 0.98f, -280f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, cyan, 0.4f, 4.2f, 0.88f, 340f, 26);

            ShockwaveRing.Spawn(targetPos, magenta, 0.25f, 6.6f, 0.68f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.2f, 5.2f, 0.54f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.15f, 3.8f, 0.42f);

            Color[] cols = { magenta, Color.white, cyan, gold };
            for (int i = 0; i < 14; i++)
            {
                float ang = i * (Mathf.PI * 2f / 14f);
                Vector3 strike = targetPos + new Vector3(Mathf.Cos(ang) * 2.8f, Mathf.Sin(ang) * 2.1f, 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 6.0f, ec, 0.42f, 4.0f, 0.36f);
                ParticleBurst.Spawn(strike, ec, 10, 5.2f, 0.20f);
            }
            FloatingText.Spawn(targetPos + Vector3.up * 1.4f, "✦ 무아의 경지!", magenta, 0.21f);
            GameManager.Instance?.AddShake(0.55f, 0.52f);
        }

        // 8-2. 무아의 엘페르토 (신비) 2스킬: 『공(空)의 종언』
        public static void CastVoidFinale(Vector3 targetPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color voidBlack = GameData.Hex("#070414");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, voidBlack, 6.8f, 0.2f, 0.68f, 0f, 22, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, magenta, 6.4f, 0.3f, 0.72f, -380f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, Color.white, 5.8f, 0.3f, 0.74f, 400f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, Color.white, 0.8f, 6.8f, 0.62f, 30f, 29);

            ShockwaveRing.Spawn(targetPos, Color.white, 0.2f, 8.2f, 0.72f);
            ShockwaveRing.Spawn(targetPos, magenta, 0.2f, 6.8f, 0.62f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.18f, 5.4f, 0.52f);
            ShockwaveRing.Spawn(targetPos, magenta, 0.15f, 4.0f, 0.40f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.12f, 2.6f, 0.30f);

            for (int i = 0; i < 16; i++)
            {
                float ang = i * (Mathf.PI * 2f / 16f);
                Vector3 end = targetPos + new Vector3(Mathf.Cos(ang) * 7.6f, Mathf.Sin(ang) * 5.8f, 0f);
                Color ec = (i % 3 == 0) ? Color.white : (i % 2 == 0 ? magenta : cyan);
                BeamEffect.Spawn(targetPos, end, ec, 0.48f, 4.4f);
            }
            ParticleBurst.Spawn(targetPos, Color.white, 30, 7.5f, 0.24f);
            ParticleBurst.Spawn(targetPos, magenta, 26, 6.5f, 0.20f);
            FloatingText.Spawn(targetPos + Vector3.up * 1.45f, "✦ 공(空)의 종언!", Color.white, 0.22f);
            GameManager.Instance?.AddShake(0.65f, 0.62f);
        }

        // 8-3. 무아의 엘페르토 (신비) 초필살기(3스킬): 『윤회단절: 무(無)의 세계』
        public static void CastSamsaraSeverance(Vector3 centerPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color emerald = GameData.Hex("#00f59b");
            Color gold = GameData.Hex("#fef08a");
            Color voidBlack = GameData.Hex("#070414");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.94f, 1f, 0.55f), 26f, 26f, 0.50f, 0f, 35, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SoftGlow, voidBlack, 0.8f, 10.2f, 1.35f, 0f, 21, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.Vortex, magenta, 0.9f, 9.2f, 1.30f, -260f, 23);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, magenta, 0.8f, 9.2f, 1.32f, 210f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, Color.white, 0.6f, 7.4f, 1.18f, -300f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, cyan, 0.5f, 5.8f, 1.06f, 370f, 26);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, gold, 0.4f, 4.2f, 0.95f, -430f, 27);

            // Sweeping dimension-severing slashes across the whole battlefield
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SlashArc, cyan, 2.2f, 8.8f, 0.64f, 140f, 28, 0f);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SlashArc, magenta, 2.2f, 8.8f, 0.64f, -140f, 28, 180f);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, gold, 1.0f, 8.5f, 0.72f, 20f, 29);

            ShockwaveRing.Spawn(centerPos, Color.white, 0.3f, 10.6f, 0.85f);
            ShockwaveRing.Spawn(centerPos, magenta, 0.25f, 8.8f, 0.75f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.2f, 7.0f, 0.65f);
            ShockwaveRing.Spawn(centerPos, emerald, 0.18f, 5.4f, 0.52f);
            ShockwaveRing.Spawn(centerPos, gold, 0.15f, 3.8f, 0.42f);

            BeamEffect.Spawn(centerPos + new Vector3(-7.5f, 0f, 0f), centerPos + new Vector3(7.5f, 0f, 0f), Color.white, 0.52f, 4.8f);
            BeamEffect.Spawn(centerPos + new Vector3(0f, -5.5f, 0f), centerPos + new Vector3(0f, 5.5f, 0f), magenta, 0.52f, 4.8f);
            BeamEffect.Spawn(centerPos + new Vector3(-6.2f, -4.8f, 0f), centerPos + new Vector3(6.2f, 4.8f, 0f), cyan, 0.48f, 4.5f);
            BeamEffect.Spawn(centerPos + new Vector3(-6.2f, 4.8f, 0f), centerPos + new Vector3(6.2f, -4.8f, 0f), gold, 0.48f, 4.5f);

            Color[] cols = { magenta, cyan, Color.white, gold, emerald };
            for (int i = 0; i < 20; i++)
            {
                Vector3 strike = centerPos + new Vector3(Random.Range(-5.6f, 5.6f), Random.Range(-3.6f, 3.6f), 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 6.2f, ec, 0.42f, 3.4f, 0.36f);
                ParticleBurst.Spawn(strike, ec, 8, 4.8f, 0.18f);
            }

            ParticleBurst.Spawn(centerPos, Color.white, 36, 8.5f, 0.26f);
            ParticleBurst.Spawn(centerPos, magenta, 30, 7.2f, 0.22f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.6f, "✦✦ 초필살기: 윤회단절! ✦✦", gold, 0.25f);
            GameManager.Instance?.AddShake(0.75f, 0.72f);
        }

        // 9. 신 엘페르토 (신성) 3스킬: 『신(神)의 창세기: 천지개벽』
        public static void CastGodGenesis(Vector3 centerPos)
        {
            Color gold = GameData.Hex("#fde047");
            Color white = Color.white;
            Color cyan = GameData.Hex("#38bdf8");
            Color magenta = GameData.Hex("#e879f9");
            Color emerald = GameData.Hex("#00f59b");
            Color crimson = GameData.Hex("#ff4d4d");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.96f, 0.72f, 0.68f), 28f, 28f, 0.62f, 0f, 36, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.Vortex, gold, 0.8f, 10.6f, 1.48f, -200f, 22);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, gold, 0.8f, 10.8f, 1.52f, 180f, 23);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, white, 0.6f, 9.0f, 1.38f, -240f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, cyan, 0.5f, 7.2f, 1.26f, 300f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, magenta, 0.4f, 5.5f, 1.16f, -360f, 26);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, emerald, 0.3f, 3.9f, 1.05f, 420f, 27);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, gold, 1.2f, 10.2f, 0.82f, 15f, 29);

            ShockwaveRing.Spawn(centerPos, gold, 0.3f, 12.0f, 0.95f);
            ShockwaveRing.Spawn(centerPos, white, 0.25f, 10.0f, 0.82f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.2f, 8.2f, 0.70f);
            ShockwaveRing.Spawn(centerPos, magenta, 0.18f, 6.4f, 0.58f);
            ShockwaveRing.Spawn(centerPos, emerald, 0.15f, 4.8f, 0.48f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.12f, 3.2f, 0.36f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 0.25f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 8.6f, Mathf.Sin(ang) * 6.5f, 0f);
                BeamEffect.Spawn(centerPos, end, i % 2 == 0 ? gold : white, 0.58f, 5.2f);
            }

            Color[] cols = { gold, white, cyan, magenta, emerald, crimson };
            for (int i = 0; i < 28; i++)
            {
                Vector3 strike = centerPos + new Vector3(Random.Range(-6.2f, 6.2f), Random.Range(-4.0f, 4.0f), 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 6.6f, ec, 0.46f, 3.6f, 0.38f);
                ParticleBurst.Spawn(strike, ec, 8, 5.4f, 0.20f);
            }

            ParticleBurst.Spawn(centerPos, gold, 40, 9.2f, 0.28f);
            ParticleBurst.Spawn(centerPos, white, 34, 8.0f, 0.24f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.75f, "✦✦✦ 신의 창세기: 천지개벽! ✦✦✦", gold, 0.26f);
            GameManager.Instance?.AddShake(0.85f, 0.80f);
        }

        // 10. 신 엘페르토 (신성) 4스킬 궁극기: 『절대신위: 만상귀일(萬象歸一)』
        public static void CastDivineAbsolute(Vector3 centerPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color white = Color.white;
            Color cyan = GameData.Hex("#38bdf8");
            Color magenta = GameData.Hex("#e879f9");
            Color emerald = GameData.Hex("#00f59b");
            Color crimson = GameData.Hex("#ff4d4d");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.99f, 0.86f, 0.82f), 30f, 30f, 0.74f, 0f, 38, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SoftGlow, white, 0.8f, 12.6f, 1.60f, 0f, 21);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.Vortex, divineGold, 0.9f, 12.4f, 1.56f, 210f, 22);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.Vortex, cyan, 0.7f, 9.8f, 1.44f, -290f, 22);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, divineGold, 0.9f, 12.2f, 1.62f, 160f, 23);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, gold, 0.75f, 10.4f, 1.50f, -220f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, white, 0.6f, 8.6f, 1.38f, 280f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, cyan, 0.5f, 6.8f, 1.28f, -340f, 26);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, magenta, 0.4f, 5.0f, 1.18f, 400f, 27);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, emerald, 0.3f, 3.4f, 1.05f, -460f, 28);

            // Twin counter-rotating blazing supernova flares
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, divineGold, 1.2f, 12.2f, 0.92f, 25f, 29);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, white, 0.9f, 9.4f, 0.78f, -35f, 30, 45f);

            ShockwaveRing.Spawn(centerPos, white, 0.35f, 14.0f, 1.05f);
            ShockwaveRing.Spawn(centerPos, divineGold, 0.30f, 12.0f, 0.94f);
            ShockwaveRing.Spawn(centerPos, gold, 0.25f, 10.0f, 0.82f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.22f, 8.0f, 0.70f);
            ShockwaveRing.Spawn(centerPos, magenta, 0.18f, 6.0f, 0.58f);
            ShockwaveRing.Spawn(centerPos, emerald, 0.15f, 4.4f, 0.46f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.12f, 3.0f, 0.36f);

            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 9.5f, Mathf.Sin(ang) * 7.2f, 0f);
                BeamEffect.Spawn(centerPos, end, i % 2 == 0 ? divineGold : white, 0.68f, 5.8f);
            }

            Color[] cols = { divineGold, white, gold, cyan, magenta, emerald, crimson };
            for (int i = 0; i < 36; i++)
            {
                Vector3 strike = centerPos + new Vector3(Random.Range(-6.6f, 6.6f), Random.Range(-4.2f, 4.2f), 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 7.0f, ec, 0.50f, 3.8f, 0.40f);
                ParticleBurst.Spawn(strike, ec, 6, 5.8f, 0.22f);
            }

            ParticleBurst.Spawn(centerPos, divineGold, 48, 10.5f, 0.30f);
            ParticleBurst.Spawn(centerPos, white, 40, 9.0f, 0.26f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.9f, "✦✦✦✦ 절대신위: 만상귀일! ✦✦✦✦", divineGold, 0.28f);
            GameManager.Instance?.AddShake(1.0f, 0.90f);
        }

        // 11-0. 대천사 세라핌 (신성) 기본공격: 날개 신창 관통 + 육익 섬광 (전용 VFX)
        public static void CastArchangelStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color white = Color.white;

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            // ArchangelSpear points downward (-Y), so rotate so -Y aligns with dir
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            Vector3 startPos = targetPos - dir * Mathf.Min(1.9f, Mathf.Max(0.85f, dist * 0.55f));
            SpawnWaveAnim(startPos, targetPos + dir * 0.30f, VfxTextureLibrary.ArchangelSpear,
                new Color(gold.r, gold.g, gold.b, 0.90f),
                new Vector3(0.80f, 1.05f, 1f), new Vector3(0.95f, 1.22f, 1f), 0.20f, angleDeg, 25, true, 0.08f);
            SpawnWaveAnim(startPos, targetPos + dir * 0.30f, VfxTextureLibrary.ArchangelSpear,
                new Color(white.r, white.g, white.b, 0.95f),
                new Vector3(0.48f, 0.70f, 1f), new Vector3(0.58f, 0.80f, 1f), 0.17f, angleDeg, 26, true, 0.08f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SixWingEmblem,
                new Color(divineGold.r, divineGold.g, divineGold.b, 0.82f),
                new Vector3(0.32f, 0.32f, 1f), new Vector3(1.18f, 1.18f, 1f), 0.22f, 0f, 24, true, 0.08f, 0.05f);
            ParticleBurst.Spawn(targetPos, divineGold, 5, 3.0f, 0.12f);
        }

        // 11-1. 대천사 세라핌 (신성) 1스킬: 『대천사의 신창』 (전용 VFX)
        public static void CastArchangelJudgment(Vector3 targetPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color crimson = GameData.Hex("#ff5c8a");
            Color white = Color.white;

            Vector3[] hits =
            {
                targetPos + new Vector3(-2.6f,  0.3f, 0f),
                targetPos + new Vector3(-1.3f, -0.3f, 0f),
                targetPos + new Vector3( 0.0f,  0.4f, 0f),
                targetPos + new Vector3( 1.3f, -0.3f, 0f),
                targetPos + new Vector3( 2.6f,  0.3f, 0f),
            };
            float[] tilts = { -20f, -10f, 0f, 10f, 20f };

            for (int i = 0; i < 5; i++)
            {
                bool isCenter = i == 2;
                float s = isCenter ? 3.2f : 2.1f;
                float delay = Mathf.Abs(i - 2) * 0.05f;
                float rad = tilts[i] * Mathf.Deg2Rad;
                Vector3 up = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                Vector3 endPos = hits[i] + up * (0.45f * s);
                Vector3 startPos = endPos + up * 5.6f;

                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.ArchangelSpear,
                    new Color(isCenter ? crimson.r : gold.r, isCenter ? crimson.g : gold.g, isCenter ? crimson.b : gold.b, 0.88f),
                    new Vector3(s * 1.15f, s * 1.24f, 1f), new Vector3(s * 1.18f, s * 1.28f, 1f),
                    isCenter ? 0.90f : 0.72f, tilts[i], 25, true, 0.08f, delay);
                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.ArchangelSpear,
                    new Color(divineGold.r, divineGold.g, divineGold.b, 0.98f),
                    new Vector3(s * 0.85f, s * 0.95f, 1f), new Vector3(s * 0.88f, s * 0.98f, 1f),
                    isCenter ? 0.82f : 0.65f, tilts[i], 26, true, 0.08f, delay);
                SpawnWaveAnim(hits[i] + Vector3.down * 0.35f, hits[i] + Vector3.down * 0.35f, VfxTextureLibrary.GlowRing,
                    new Color(divineGold.r, divineGold.g, divineGold.b, 0.85f),
                    new Vector3(0.4f, 0.2f, 1f), new Vector3(isCenter ? 4.8f : 2.8f, isCenter ? 2.1f : 1.2f, 1f),
                    0.46f, 0f, 22, true, 0.06f, delay + 0.09f);
                ParticleBurst.Spawn(hits[i], isCenter ? white : gold, isCenter ? 24 : 10, isCenter ? 6.4f : 4.2f, 0.18f);
            }

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(gold.r, gold.g, gold.b, 0.88f), 0.9f, 6.2f, 0.92f, 45f, 23);
            FloatingText.Spawn(targetPos + Vector3.up * 1.55f, "✦ 대천사의 신창!", divineGold, 0.21f);
            GameManager.Instance?.AddShake(0.55f, 0.52f);
        }

        // 11-2. 대천사 세라핌 (신성) 2스킬: 『육익의 성광 개벽』 (전용 VFX)
        public static void CastSeraphicAscension(Vector3 targetPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color crimson = GameData.Hex("#ff5c8a");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SixWingEmblem, new Color(crimson.r, crimson.g, crimson.b, 0.80f), 1.2f, 9.2f, 1.18f, 0f, 22);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SixWingEmblem, new Color(gold.r, gold.g, gold.b, 0.94f), 1.0f, 8.2f, 1.08f, 0f, 23);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SixWingEmblem, new Color(white.r, white.g, white.b, 0.90f), 0.8f, 6.4f, 0.92f, 0f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(divineGold.r, divineGold.g, divineGold.b, 0.92f), 0.8f, 7.6f, 1.12f, 52f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, new Color(crimson.r, crimson.g, crimson.b, 0.78f), 0.6f, 5.8f, 0.98f, -68f, 26);

            // 8 winged lances radiating outward from the six-winged emblem
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(targetPos + dir * 0.6f, targetPos + dir * 5.2f, VfxTextureLibrary.ArchangelSpear,
                    new Color(i % 2 == 0 ? divineGold.r : gold.r, i % 2 == 0 ? divineGold.g : gold.g, i % 2 == 0 ? divineGold.b : gold.b, 0.95f),
                    new Vector3(1.5f, 1.8f, 1f), new Vector3(1.8f, 2.2f, 1f), 0.56f, deg, 27, true, 0.08f, 0.06f);
            }

            ParticleBurst.Spawn(targetPos, divineGold, 30, 7.2f, 0.24f);
            ParticleBurst.Spawn(targetPos, white, 22, 6.0f, 0.20f);
            FloatingText.Spawn(targetPos + Vector3.up * 1.65f, "✦ 육익의 성광 개벽!", divineGold, 0.23f);
            GameManager.Instance?.AddShake(0.65f, 0.62f);
        }

        // 11-3. 대천사 세라핌 (신성) 3스킬(초필살기): 『천군만마: 심판의 성창우』 (전 맵, 전용 VFX)
        public static void CastHeavenlyLegion(Vector3 centerPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color crimson = GameData.Hex("#ff5c8a");
            Color white = Color.white;

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.96f, 0.78f, 0.62f), 28f, 28f, 0.58f, 0f, 36, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, new Color(gold.r, gold.g, gold.b, 0.92f), 1.4f, 11.2f, 1.42f, 0f, 23);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(divineGold.r, divineGold.g, divineGold.b, 0.90f), 1.0f, 10.0f, 1.38f, 40f, 24);

            // 16 colossal winged spears raining down across the ENTIRE battlefield
            for (int i = 0; i < 16; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-5.8f, 5.8f), Random.Range(-3.4f, 3.4f), 0f);
                float tilt = Random.Range(-18f, 18f);
                float delay = i * 0.024f;
                float s = Random.Range(1.75f, 2.55f);
                float rad = tilt * Mathf.Deg2Rad;
                Vector3 up = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                Vector3 endPos = hit + up * (0.42f * s);
                Vector3 startPos = endPos + up * 6.0f;

                Color col = (i % 3 == 0) ? white : (i % 3 == 1 ? divineGold : crimson);
                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.ArchangelSpear, new Color(col.r, col.g, col.b, 0.94f),
                    new Vector3(s, s * 1.1f, 1f), new Vector3(s * 1.04f, s * 1.14f, 1f), 0.72f, tilt, 26, true, 0.08f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.25f, hit + Vector3.down * 0.25f, VfxTextureLibrary.GlowRing,
                    new Color(divineGold.r, divineGold.g, divineGold.b, 0.78f),
                    new Vector3(0.35f, 0.16f, 1f), new Vector3(2.8f, 1.1f, 1f), 0.36f, 0f, 22, true, 0.05f, delay + 0.09f);
                ParticleBurst.Spawn(hit, col, 6, 4.4f, 0.16f);
            }

            ParticleBurst.Spawn(centerPos, divineGold, 38, 9.0f, 0.26f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.75f, "✦✦✦ 천군만마: 심판의 성창우! ✦✦✦", divineGold, 0.26f);
            GameManager.Instance?.AddShake(0.84f, 0.78f);
        }

        // 11-4. 대천사 세라핌 (신성) 4스킬 궁극기: 『절대천위: 대천사의 영원』 (전 맵, 전용 VFX)
        public static void CastSupremeSeraphim(Vector3 centerPos)
        {
            Color divineGold = GameData.Hex("#fff7b2");
            Color gold = GameData.Hex("#fde047");
            Color rose = GameData.Hex("#f9a8d4");
            Color white = Color.white;

            // Blinding warm ivory-gold divine illumination
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(1f, 0.99f, 0.88f, 0.82f), 30f, 30f, 0.76f, 0f, 38, 0f, false);

            // Monumental 3-layer Six-Winged Seraphim Emblem + Triple Sun Halos + Sacred Lotus
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, new Color(gold.r, gold.g, gold.b, 0.96f), 1.6f, 13.8f, 1.68f, 0f, 22);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, new Color(white.r, white.g, white.b, 0.95f), 1.2f, 11.4f, 1.54f, 0f, 23, 0f);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, new Color(rose.r, rose.g, rose.b, 0.78f), 1.0f, 9.2f, 1.40f, 0f, 24, 0f);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.GracePetal, new Color(rose.r, rose.g, rose.b, 0.82f), 0.9f, 12.6f, 1.58f, 24f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(divineGold.r, divineGold.g, divineGold.b, 0.98f), 1.0f, 12.2f, 1.62f, 44f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(gold.r, gold.g, gold.b, 0.90f), 0.8f, 9.6f, 1.48f, -58f, 26);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, new Color(white.r, white.g, white.b, 0.92f), 0.6f, 7.0f, 1.32f, 74f, 27);

            // Single colossus divine lance descending straight into the heart of the battlefield
            SpawnWaveAnim(centerPos + Vector3.up * 7.8f, centerPos + Vector3.up * 1.4f, VfxTextureLibrary.ArchangelSpear,
                new Color(gold.r, gold.g, gold.b, 0.96f),
                new Vector3(5.2f, 5.8f, 1f), new Vector3(5.6f, 6.2f, 1f), 1.32f, 0f, 28, true, 0.08f, 0.10f);
            SpawnWaveAnim(centerPos + Vector3.up * 7.8f, centerPos + Vector3.up * 1.4f, VfxTextureLibrary.ArchangelSpear,
                new Color(white.r, white.g, white.b, 0.98f),
                new Vector3(3.9f, 4.4f, 1f), new Vector3(4.2f, 4.8f, 1f), 1.18f, 0f, 29, true, 0.07f, 0.10f);

            // 12 radiant golden feathers swirling softly outward across the battlefield
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 7.8f, Mathf.Sin(ang) * 5.2f, 0f);
                SpawnWaveAnim(centerPos, end, VfxTextureLibrary.SeraphFeather,
                    new Color(i % 2 == 0 ? divineGold.r : white.r, i % 2 == 0 ? divineGold.g : white.g, i % 2 == 0 ? divineGold.b : white.b, 0.95f),
                    new Vector3(1.1f, 1.35f, 1f), new Vector3(1.5f, 1.85f, 1f), 1.15f, ang * Mathf.Rad2Deg - 90f, 30, true, 0.10f, 0.08f);
            }

            // Massive radiating golden shockwaves
            ShockwaveRing.Spawn(centerPos, white, 0.35f, 14.2f, 1.08f);
            ShockwaveRing.Spawn(centerPos, divineGold, 0.30f, 12.2f, 0.96f);
            ShockwaveRing.Spawn(centerPos, gold, 0.25f, 10.0f, 0.84f);
            ShockwaveRing.Spawn(centerPos, rose, 0.20f, 7.8f, 0.70f);

            ParticleBurst.Spawn(centerPos, divineGold, 48, 10.5f, 0.30f);
            ParticleBurst.Spawn(centerPos, white, 40, 9.2f, 0.26f);
            FloatingText.Spawn(centerPos + Vector3.up * 1.95f, "✦✦✦✦ 절대천위: 대천사의 영원! ✦✦✦✦", divineGold, 0.28f);
            GameManager.Instance?.AddShake(1.0f, 0.92f);
        }
    }
}
