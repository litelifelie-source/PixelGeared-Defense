using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class TranscendentSkillVfx : MonoBehaviour
    {
        private const int MaxActiveOn = 110;
        private const int MaxActiveReduced = 55;
        private static readonly Queue<TranscendentSkillVfx> Pool = new();
        private static int _activeCount;
        private static Transform _poolRoot;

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
        private bool _inPool;

        private static int _reducedSkip;

        private static TranscendentSkillVfx Acquire(EffectMode mode)
        {
            int cap = mode == EffectMode.Reduced ? MaxActiveReduced : MaxActiveOn;
            if (_activeCount >= cap) return null;

            TranscendentSkillVfx vfx = null;
            while (Pool.Count > 0)
            {
                var item = Pool.Dequeue();
                if (item != null)
                {
                    vfx = item;
                    break;
                }
            }
            if (vfx == null)
            {
                if (_poolRoot == null)
                {
                    var rootGo = new GameObject("SkillVfxPool");
                    _poolRoot = rootGo.transform;
                }
                var go = new GameObject("SkillVfx");
                go.transform.SetParent(_poolRoot, false);
                vfx = go.AddComponent<TranscendentSkillVfx>();
                vfx._sr = go.AddComponent<SpriteRenderer>();
            }

            vfx._inPool = false;
            vfx._motionAnim = false;
            vfx._crossSlam = false;
            vfx._delay = 0f;
            vfx._spinSpeed = 0f;
            vfx._fadeInRatio = 0f;
            vfx._startScale = 1f;
            vfx._endScale = 1f;
            vfx._dropTime = 0.04f;
            vfx._holdTime = 0f;
            vfx._fadeTime = 0.05f;
            vfx._impactFired = true;
            vfx._impactShake = 0f;
            vfx._impactColor = default;
            vfx.gameObject.SetActive(true);
            _activeCount++;
            return vfx;
        }

        private void Release()
        {
            if (_inPool) return;
            _inPool = true;
            _activeCount = Mathf.Max(0, _activeCount - 1);
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }

        private void OnDestroy()
        {
            if (!_inPool)
            {
                _inPool = true;
                _activeCount = Mathf.Max(0, _activeCount - 1);
            }
        }

        private static void SpawnSkillText(Vector3 pos, string text, Color color, float charSize = 0.08f)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return;
            if (mode == EffectMode.Reduced)
            {
                color.a *= 0.62f;
                charSize *= 0.82f;
            }
            FloatingText.Spawn(pos, Loc.Skill(text), color, charSize);
        }

        private static TranscendentSkillVfx SpawnSpriteAnim(Vector3 pos, Sprite sprite, Color color,
            float startScale, float endScale, float duration, float spinSpeed, int sortOrder = 26,
            float startAngle = 0f, bool additive = true)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return null;
            if (mode == EffectMode.Reduced)
            {
                if (startScale >= 20f) return null; // skip blinding full-screen flashes
                if ((_reducedSkip++ & 1) == 1) return null;
                color.a *= 0.45f;
                duration *= 0.72f;
            }
            var vfx = Acquire(mode);
            if (vfx == null) return null;
            vfx.transform.position = pos;
            vfx.transform.rotation = Quaternion.Euler(0f, 0f, startAngle);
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
            vfx.transform.localScale = Vector3.one * startScale;
            return vfx;
        }

        private static TranscendentSkillVfx SpawnWaveAnim(Vector3 startPos, Vector3 endPos, Sprite sprite, Color color,
            Vector3 startScale, Vector3 endScale, float duration, float angleDeg, int sortOrder = 25,
            bool additive = false, float fadeInRatio = 0.16f, float delay = 0f)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return null;
            if (mode == EffectMode.Reduced)
            {
                if ((_reducedSkip++ & 1) == 1) return null;
                color.a *= 0.45f;
                duration *= 0.72f;
            }
            var vfx = Acquire(mode);
            if (vfx == null) return null;
            vfx.transform.position = startPos;
            vfx.transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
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
            vfx.transform.localScale = startScale;
            return vfx;
        }

        private static void SpawnPlantedCross(Vector3 hitPos, Color color, Vector3 scale, float tiltDeg,
            float dropHeight, float dropTime, float holdTime, float fadeTime, float delay, int sortOrder = 26,
            bool additive = true, bool spawnImpact = false, float impactShake = 0f, Color impactColor = default)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return;
            if (mode == EffectMode.Reduced)
            {
                if ((_reducedSkip++ & 1) == 1) return;
                color.a *= 0.48f;
                holdTime *= 0.5f;
                fadeTime *= 0.65f;
                spawnImpact = false;
                impactShake = 0f;
            }
            var vfx = Acquire(mode);
            if (vfx == null) return;
            var tiltRad = tiltDeg * Mathf.Deg2Rad;
            Vector3 dropDir = new Vector3(-Mathf.Sin(tiltRad), Mathf.Cos(tiltRad), 0f);
            Vector3 startPos = hitPos + dropDir * dropHeight;

            vfx.transform.position = startPos;
            vfx.transform.rotation = Quaternion.Euler(0f, 0f, tiltDeg);
            vfx.transform.localScale = scale;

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
                    Release();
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
                Release();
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

        private static void SpawnLightningBoltBetween(Vector3 a, Vector3 b, Color color, float duration = 0.28f, float widthScale = 1.0f, int sortOrder = 27, float delay = 0f)
        {
            Vector3 diff = b - a;
            float dist = diff.magnitude;
            if (dist < 0.05f) return;
            Vector3 mid = (a + b) * 0.5f;
            float angleDeg = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg + 90f;
            float sign = Random.value < 0.5f ? -1f : 1f;
            Vector3 sc = new Vector3(sign * dist * widthScale, dist, 1f);
            Color tint = Color.Lerp(color, Color.white, 0.22f);
            tint.a = 0.96f;
            // Painted Nano Banana lightning bolt (exact 0..100% height alignment)
            SpawnWaveAnim(mid, mid, VfxTextureLibrary.LightningBolt, tint, sc * 0.98f, sc * 1.04f, duration, angleDeg, sortOrder, false, 0.05f, delay);
            // Blazing additive flash pass on initial frame for crisp electric punch
            SpawnWaveAnim(mid, mid, VfxTextureLibrary.LightningBolt, new Color(color.r, color.g, color.b, 0.85f), sc * 1.06f, sc * 1.16f, duration * 0.45f, angleDeg, sortOrder + 1, true, 0.02f, delay);
        }

        private static void SpawnSkyLightning(Vector3 strikePos, float height, Color color, float duration = 0.30f, float width = 2.4f, float jitter = 0.34f)
        {
            Vector3 sky = strikePos + new Vector3(Random.Range(-0.85f, 0.85f), height, 0f);
            float wScale = Mathf.Clamp(0.75f + width * 0.08f, 0.80f, 1.25f);
            SpawnLightningBoltBetween(sky, strikePos, color, duration, wScale, 27);
            SpawnSpriteAnim(strikePos, VfxTextureLibrary.SoftGlow, color, 0.55f, 2.0f, duration * 0.82f, 0f, 26);
            SpawnSpriteAnim(strikePos, VfxTextureLibrary.StarFlare, Color.white, 0.35f, 1.35f, duration * 0.58f, 38f, 28);
            ShockwaveRing.Spawn(strikePos, color, 0.14f, 1.25f, duration * 0.78f);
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
            SpawnSkillText(targetPos + Vector3.up * 0.9f, "✦ 차원의 비전 폭풍!", violet, 0.14f);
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
            SpawnSkillText(targetPos + Vector3.up * 0.95f, "✦ 용멸참!", crimson, 0.15f);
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

            // 1) Deep undertow wave sweeping right through (full-color Nano Banana WaveCrest)
            SpawnWaveAnim(targetPos - flowDir * 2.5f, targetPos + flowDir * 1.5f, VfxTextureLibrary.WaveCrest,
                Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(4.6f, 4.6f, 1f), 0.72f, flowAngle, 24, false, 0.14f);

            // 2) Secondary follow-up current wave sweeping slightly behind for depth
            SpawnWaveAnim(targetPos - flowDir * 2.9f + Vector3.up * 0.35f, targetPos + flowDir * 1.2f + Vector3.down * 0.25f,
                VfxTextureLibrary.WaveCrest, new Color(1f, 1f, 1f, 0.80f),
                new Vector3(2.4f, 2.4f, 1f), new Vector3(3.8f, 3.8f, 1f), 0.64f, flowAngle + 8f, 23, false, 0.14f, 0.12f);

            // Crisp seafoam water droplets splashing along the current path
            ParticleBurst.Spawn(targetPos - flowDir * 0.9f, aqua, 14, 4.0f, 0.14f);
            ParticleBurst.Spawn(targetPos, foam, 18, 4.6f, 0.15f);
            ParticleBurst.Spawn(targetPos + flowDir * 0.9f, aqua, 12, 3.8f, 0.13f);

            SpawnSkillText(targetPos + Vector3.up * 1.0f, "✦ 심해 대격류!", aqua, 0.14f);
            GameManager.Instance?.AddShake(0.24f, 0.30f);
        }

        // 4-2. 천궁 아폴론 (불멸): 『천궁 태양시우』 (성광진 제거, 아폴론 전용 활·별자리·화살비 VFX)
        public static void CastApolloSolarJudgement(Vector3 fromPos, Vector3 targetPos)
        {
            Color gold = GameData.Hex("#ffd152");
            Color cyan = GameData.Hex("#38bdf8");
            Color white = Color.white;

            Vector3 dir = targetPos - fromPos;
            dir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.right;
            float bowDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float arrowDeg = bowDeg + 90f; // SolarArrow points downward (-Y)

            // 1. Giant Astral Recurve Bow manifesting right in front of Apollo (full-color Nano Banana CelestialBow)
            Vector3 bowPos = fromPos + dir * 0.65f;
            SpawnWaveAnim(bowPos, bowPos + dir * 0.25f, VfxTextureLibrary.CelestialBow,
                Color.white,
                new Vector3(1.85f, 1.85f, 1f), new Vector3(2.65f, 2.65f, 1f), 0.58f, bowDeg, 26, false, 0.12f);

            // 2. Blazing horizontal solar arrow shot piercing from Apollo straight through targetPos
            Vector3 pierceEnd = targetPos + dir * 3.8f;
            BeamEffect.Spawn(bowPos, pierceEnd, cyan, 0.28f, 3.0f);
            BeamEffect.Spawn(bowPos, pierceEnd, gold, 0.22f, 1.7f);
            BeamEffect.Spawn(bowPos, pierceEnd, white, 0.15f, 0.75f);
            SpawnWaveAnim(bowPos, targetPos + dir * 1.6f, VfxTextureLibrary.SolarArrow,
                Color.white,
                new Vector3(2.25f, 2.25f, 1f), new Vector3(2.65f, 2.65f, 1f), 0.36f, arrowDeg, 28, false, 0.05f);

            // 3. Constellation star-pattern sketched cleanly above the impact zone (Apollo's signature cape motif!)
            Vector3[] stars =
            {
                targetPos + new Vector3(-2.1f,  1.65f, 0f),
                targetPos + new Vector3(-0.8f,  2.35f, 0f),
                targetPos + new Vector3( 0.2f,  1.95f, 0f),
                targetPos + new Vector3( 1.25f, 2.45f, 0f),
                targetPos + new Vector3( 2.25f,  1.70f, 0f),
            };
            for (int i = 0; i < stars.Length; i++)
            {
                SpawnSpriteAnim(stars[i], VfxTextureLibrary.StarFlare, i % 2 == 0 ? cyan : gold, 0.25f, 1.15f, 0.68f, 20f, 27);
                if (i < stars.Length - 1)
                    BeamEffect.Spawn(stars[i], stars[i + 1], new Color(cyan.r, cyan.g, cyan.b, 0.78f), 0.62f, 0.75f);
            }

            // 4. Staggered diagonal volley of 10 glowing solar arrows slamming into the battlefield
            float volleyTilt = -18f;
            float rad = volleyTilt * Mathf.Deg2Rad;
            Vector3 upDir = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
            for (int i = 0; i < 10; i++)
            {
                float ang = i * (Mathf.PI * 2f / 10f);
                float ringR = (i % 2 == 0) ? 2.15f : 1.05f;
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * ringR, Mathf.Sin(ang) * (ringR * 0.68f), 0f);
                float s = (i % 3 == 0) ? 1.55f : 1.25f;
                float delay = 0.06f + i * 0.028f;
                Vector3 endPos = hit + upDir * (0.45f * s);
                Vector3 startPos = endPos + upDir * 5.2f;
                Color col = (i % 2 == 0) ? gold : cyan;

                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.SolarArrow,
                    Color.white,
                    new Vector3(s * 1.38f, s * 1.38f, 1f), new Vector3(s * 1.44f, s * 1.44f, 1f),
                    0.58f, volleyTilt, 27, false, 0.05f, delay);

                // Flat elliptical impact splash right where each solar arrow lands
                SpawnWaveAnim(hit + Vector3.down * 0.25f, hit + Vector3.down * 0.25f, VfxTextureLibrary.GlowRing,
                    new Color(col.r, col.g, col.b, 0.82f),
                    new Vector3(0.32f, 0.14f, 1f), new Vector3(1.85f, 0.78f, 1f), 0.34f, 0f, 22, true, 0.06f, delay + 0.09f);
                ParticleBurst.Spawn(hit, col, 6, 4.0f, 0.14f);
            }

            ParticleBurst.Spawn(targetPos, gold, 22, 5.6f, 0.20f);
            ParticleBurst.Spawn(targetPos, cyan, 16, 4.8f, 0.17f);
            SpawnSkillText(targetPos + Vector3.up * 1.15f, "✦ 천궁 태양시우!", gold, 0.16f);
            GameManager.Instance?.AddShake(0.34f, 0.36f);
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
            SpawnSkillText(targetPos + Vector3.up * 0.9f, "✦ 성좌 관통포!", emerald, 0.15f);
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
            SpawnSkillText(targetPos + Vector3.up * 1.15f, "✦ 성휘천명!", gold, 0.17f);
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
            SpawnSkillText(targetPos + Vector3.up * 1.05f, "✦ 천상의 성광진!", gold, 0.16f);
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

            SpawnSkillText(targetPos + Vector3.up * 1.45f, "✦ 천상 강림: 십자 성벌!", divineGold, 0.17f);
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
                Color.white,
                new Vector3(1.05f, 1.05f, 1f), new Vector3(1.22f, 1.22f, 1f), 0.24f, angleDeg, 26, false, 0.06f);

            // Delicate miniature celestial wing flare on impact (full-color pair of wings)
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.AngelWing,
                Color.white,
                new Vector3(0.55f, 0.55f, 1f), new Vector3(1.35f, 1.35f, 1f), 0.26f, 0f, 24, false, 0.08f, 0.06f);
            ParticleBurst.Spawn(targetPos, pearl, 5, 2.8f, 0.12f);
        }

        // 6-4b. 천해의 세라핌 (영원) 1스킬: 『천해 강림: 삼지창 심판』 (전용 VFX)
        public static void CastCelestialSeaTrident(Vector3 targetPos)
        {
            Color deepSea = GameData.Hex("#0369a1");
            Color seaAqua = GameData.Hex("#38bdf8");
            Color pearl = GameData.Hex("#e0f7ff");
            Color gold = GameData.Hex("#fde047");

            // Colossal feathered celestial angel wings unfurling majestically above the battlefield
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.55f, VfxTextureLibrary.AngelWing,
                Color.white,
                new Vector3(2.6f, 2.6f, 1f), new Vector3(7.4f, 7.4f, 1f), 0.96f, 0f, 24, false, 0.16f);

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
                    Color.white,
                    new Vector3(s * 1.24f, s * 1.24f, 1f), new Vector3(s * 1.30f, s * 1.30f, 1f),
                    isCenter ? 0.92f : 0.76f, tilts[i], isCenter ? 27 : 26, false, 0.06f, delays[i]);

                // Flat elliptical ocean-gold impact ripple right beneath each trident
                SpawnWaveAnim(hits[i] + Vector3.down * 0.35f, hits[i] + Vector3.down * 0.35f,
                    VfxTextureLibrary.GlowRing, new Color(isCenter ? gold.r : seaAqua.r, isCenter ? gold.g : seaAqua.g, isCenter ? gold.b : seaAqua.b, 0.86f),
                    new Vector3(0.45f, 0.22f, 1f), new Vector3(isCenter ? 4.8f : 3.0f, isCenter ? 2.1f : 1.3f, 1f),
                    0.50f, 0f, 22, true, 0.08f, delays[i] + 0.10f);

                ParticleBurst.Spawn(hits[i], isCenter ? gold : pearl, isCenter ? 26 : 14, isCenter ? 6.2f : 4.6f, isCenter ? 0.20f : 0.15f);
            }

            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 천해 강림: 삼지창 심판!", pearl, 0.19f);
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
                Color.white,
                new Vector3(1.8f, 1.8f, 1f), new Vector3(6.6f, 6.6f, 1f), 1.02f, 0f, 25, false, 0.10f);
            SpawnWaveAnim(targetPos + Vector3.down * 0.4f, targetPos + Vector3.up * 1.1f, VfxTextureLibrary.TidalDragon,
                new Color(1f, 1f, 1f, 0.85f),
                new Vector3(-1.4f, 1.4f, 1f), new Vector3(-5.2f, 5.2f, 1f), 0.90f, 12f, 26, false, 0.10f, 0.08f);

            // Sweeping upward wingburst at the dragon apex
            // Rising full-color celestial angel wings
            SpawnWaveAnim(targetPos + Vector3.down * 0.2f, targetPos + Vector3.up * 1.6f, VfxTextureLibrary.AngelWing,
                Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(7.6f, 7.6f, 1f), 0.82f, 0f, 28, false, 0.10f, 0.12f);

            // Piercing central SeaTrident launching STRAIGHT UP (angle 180 flips downward tip to upward!)
            SpawnWaveAnim(targetPos + Vector3.down * 1.8f, targetPos + Vector3.up * 3.4f, VfxTextureLibrary.SeaTrident,
                Color.white,
                new Vector3(3.1f, 3.1f, 1f), new Vector3(3.7f, 3.7f, 1f), 0.60f, 180f, 30, false, 0.06f, 0.08f);

            ParticleBurst.Spawn(targetPos, seaAqua, 24, 6.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, gold, 22, 5.8f, 0.20f);
            ParticleBurst.Spawn(targetPos, pearl, 18, 5.4f, 0.18f);

            SpawnSkillText(targetPos + Vector3.up * 1.75f, "✦ 천해룡왕: 쌍룡 승천!", gold, 0.20f);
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
                Color.white,
                new Vector3(0.85f, 0.85f, 1f), new Vector3(1.05f, 1.05f, 1f), 0.24f, angleDeg, 26, false, 0.08f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GracePetal,
                Color.white,
                new Vector3(0.45f, 0.45f, 1f), new Vector3(1.45f, 1.45f, 1f), 0.28f, Random.Range(0f, 45f), 25, false, 0.08f, 0.05f);
            ParticleBurst.Spawn(targetPos, gold, 4, 2.4f, 0.11f);
        }

        // 6-5b. 자애의 세라핌 (신비) 1스킬: 『자애의 후광』 (전용 VFX)
        public static void CastBenevolentHalo(Vector3 targetPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            // Pure seraphim identity: crimson-ivory SeraphHalo + spread angel wings + rose-ivory blossom
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.2f, 6.4f, 1.04f, 20f, 24, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, Color.white, 0.8f, 5.4f, 0.96f, 24f, 23, 0f, false);

            // 8 graceful glowing feathers drifting down around the halo
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.2f, Mathf.Sin(ang) * 1.6f, 0f);
                Color col = (i % 2 == 0) ? ivory : rose;
                SpawnWaveAnim(hit + new Vector3(Mathf.Cos(ang) * 0.6f, 2.8f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, Color.white,
                    new Vector3(1.15f, 1.15f, 1f), new Vector3(1.28f, 1.28f, 1f), 0.76f, Random.Range(-28f, 28f), 26, false, 0.12f, i * 0.04f);
            }

            ParticleBurst.Spawn(targetPos, gold, 22, 5.2f, 0.20f);
            ParticleBurst.Spawn(targetPos, rose, 18, 4.6f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.45f, "✦ 자애의 후광!", gold, 0.20f);
            GameManager.Instance?.AddShake(0.45f, 0.45f);
        }

        // 6-5c. 자애의 세라핌 (신비) 2스킬: 『성애 개화: 천사의 깃털비』 (전용 VFX)
        public static void CastSeraphicBlossom(Vector3 targetPos)
        {
            Color rose = GameData.Hex("#f9a8d4");
            Color pinkDeep = GameData.Hex("#f472b6");
            Color gold = GameData.Hex("#fde68a");
            Color ivory = GameData.Hex("#fff9eb");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.GracePetal, Color.white, 1.1f, 7.6f, 1.16f, 18f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.3f, 7.4f, 1.10f, -22f, 25, 0f, false);

            // 12 radiant feathers cascading across the blooming blossom
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                float rad = (i % 2 == 0) ? 2.8f : 1.7f;
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * (rad * 0.72f), 0f);
                Color col = (i % 3 == 0) ? ivory : (i % 3 == 1 ? gold : rose);
                SpawnWaveAnim(hit + new Vector3(Random.Range(-0.9f, 0.9f), 3.6f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, Color.white,
                    new Vector3(1.25f, 1.25f, 1f), new Vector3(1.42f, 1.42f, 1f), 0.84f, Random.Range(-34f, 34f), 27, false, 0.12f, i * 0.03f);
            }

            ParticleBurst.Spawn(targetPos, rose, 26, 6.4f, 0.22f);
            ParticleBurst.Spawn(targetPos, ivory, 24, 5.8f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.55f, "✦ 성애 개화: 천사의 깃털비!", rose, 0.22f);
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

            // Colossal seraph sanctuary halo + wings + Sacred Blossom (zero Apollo overlap!)
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.GracePetal, Color.white, 1.2f, 11.4f, 1.48f, 16f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.5f, 11.2f, 1.44f, 20f, 24, 0f, false);
            SpawnWaveAnim(centerPos + Vector3.up * 0.5f, centerPos + Vector3.up * 1.65f, VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(3.8f, 3.8f, 1f), new Vector3(11.4f, 11.4f, 1f), 1.38f, 0f, 23, false, 0.14f);

            // 18 glowing full-color seraph feathers raining softly across the ENTIRE battlefield!
            for (int i = 0; i < 18; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-5.8f, 5.8f), Random.Range(-3.4f, 3.4f), 0f);
                Color col = (i % 3 == 0) ? ivory : (i % 3 == 1 ? gold : rose);
                SpawnWaveAnim(hit + new Vector3(Random.Range(-1.4f, 1.4f), 4.6f, 0f), hit,
                    VfxTextureLibrary.SeraphFeather, Color.white,
                    new Vector3(1.42f, 1.42f, 1f), new Vector3(1.62f, 1.62f, 1f), 1.02f, Random.Range(-38f, 38f), 27, false, 0.12f, i * 0.028f);
                ParticleBurst.Spawn(hit, col, 6, 4.0f, 0.16f);
            }

            ParticleBurst.Spawn(centerPos, gold, 36, 8.2f, 0.26f);
            ParticleBurst.Spawn(centerPos, rose, 30, 7.2f, 0.22f);
            SpawnSkillText(centerPos + Vector3.up * 1.65f, "✦✦ 초필살기: 자애성역! ✦✦", gold, 0.25f);
            GameManager.Instance?.AddShake(0.72f, 0.70f);
        }

        // 6. 팬텀리퍼 (초월): 『그림자 사신참』 (전용 쌍낫 X참격 + 손톱 할퀴기 VFX)
        public static void CastPhantomReaperSlash(Vector3 targetPos)
        {
            Color cyan = GameData.Hex("#38bdf8");
            Color violet = GameData.Hex("#a855f7");
            Color shadow = new(0.05f, 0.02f, 0.12f, 0.72f);

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, shadow, 0.8f, 3.6f, 0.46f, 0f, 20, 0f, false);

            // Twin opposing ReaperScythe sickles snapping closed across the target (full-color)
            SpawnWaveAnim(targetPos + new Vector3(-1.35f, 0.35f, 0f), targetPos + new Vector3(0.15f, -0.15f, 0f),
                VfxTextureLibrary.ReaperScythe, Color.white,
                new Vector3(2.2f, 2.2f, 1f), new Vector3(3.2f, 3.2f, 1f), 0.36f, -35f, 26, false, 0.08f);
            SpawnWaveAnim(targetPos + new Vector3(1.35f, 0.35f, 0f), targetPos + new Vector3(-0.15f, -0.15f, 0f),
                VfxTextureLibrary.ReaperScythe, Color.white,
                new Vector3(-2.2f, 2.2f, 1f), new Vector3(-3.2f, 3.2f, 1f), 0.36f, 35f, 27, false, 0.08f, 0.04f);

            // Crisp tearing ShadowClaw slash mark
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.ShadowClaw,
                new Color(Color.white.r, Color.white.g, Color.white.b, 0.90f),
                new Vector3(1.1f, 1.1f, 1f), new Vector3(2.55f, 2.55f, 1f), 0.30f, 15f, 28, true, 0.08f, 0.06f);

            ParticleBurst.Spawn(targetPos, violet, 18, 4.8f, 0.18f);
            ParticleBurst.Spawn(targetPos, cyan, 14, 4.2f, 0.15f);
            SpawnSkillText(targetPos + Vector3.up * 0.95f, "✦ 그림자 사신참!", violet, 0.15f);
            GameManager.Instance?.AddShake(0.28f, 0.30f);
        }

        // 6-1a. 악몽의 사신 (불멸) 기본공격: 붉은 사신 낫 베기
        public static void CastNightmareStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ff3355");
            Color purple = GameData.Hex("#a855f7");
            float tilt = Random.Range(-35f, 35f);
            float flip = Random.value < 0.5f ? 1f : -1f;

            SpawnWaveAnim(targetPos + Vector3.up * 0.15f, targetPos, VfxTextureLibrary.ReaperScythe,
                Color.white,
                new Vector3(1.45f * flip, 1.45f, 1f), new Vector3(2.15f * flip, 2.15f, 1f), 0.24f, tilt, 26, false, 0.06f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.ShadowClaw,
                new Color(purple.r, purple.g, purple.b, 0.78f),
                new Vector3(0.55f, 0.55f, 1f), new Vector3(1.25f, 1.25f, 1f), 0.20f, tilt + 20f, 25, true, 0.08f, 0.03f);
            ParticleBurst.Spawn(targetPos, crimson, 4, 2.8f, 0.12f);
        }

        // 6-1b. 악몽의 사신 (불멸): 『악몽 강림: 영혼 수확』 (전용 VFX)
        public static void CastNightmareReaper(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ff2e55");
            Color purple = GameData.Hex("#a855f7");
            Color magenta = GameData.Hex("#f43f5e");
            Color abyss = new(0.05f, 0.01f, 0.10f, 0.85f);
            Color white = Color.white;

            // 1. Deep shadow veil shrouding the battlefield
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, abyss, 1.2f, 6.2f, 0.92f, 0f, 20, 0f, false);

            // 2. Twin piercing glowing magenta nightmare eyes looming above the prey
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.35f, VfxTextureLibrary.NightmareEye,
                new Color(magenta.r, magenta.g, magenta.b, 0.98f),
                new Vector3(1.4f, 1.4f, 1f), new Vector3(2.85f, 2.85f, 1f), 0.72f, 0f, 29, true, 0.14f);
            SpawnWaveAnim(targetPos + Vector3.up * 1.15f, targetPos + Vector3.up * 1.35f, VfxTextureLibrary.NightmareEye,
                new Color(white.r, white.g, white.b, 0.86f),
                new Vector3(0.95f, 0.95f, 1f), new Vector3(1.85f, 1.85f, 1f), 0.62f, 0f, 30, true, 0.10f);

            // 3. Triple staggered jagged nightmare claw rips tearing across targetPos
            float[] clawAngles = { -22f, 38f, -68f };
            for (int i = 0; i < 3; i++)
            {
                Color col = (i % 2 == 0) ? crimson : purple;
                SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.ShadowClaw,
                    new Color(col.r, col.g, col.b, 0.95f),
                    new Vector3(1.8f, 1.8f, 1f), new Vector3(4.3f, 4.3f, 1f), 0.44f, clawAngles[i], 25 + i, true, 0.08f, 0.04f + i * 0.055f);
            }

            // 4. Colossal full-color great scythe reaping horizontally right through the target
            SpawnWaveAnim(targetPos + new Vector3(-2.6f, 0.25f, 0f), targetPos + new Vector3(0.9f, -0.15f, 0f),
                VfxTextureLibrary.ReaperScythe, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(5.2f, 5.2f, 1f), 0.58f, -18f, 28, false, 0.06f, 0.14f);

            ParticleBurst.Spawn(targetPos, crimson, 26, 6.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, purple, 22, 5.4f, 0.19f);
            SpawnSkillText(targetPos + Vector3.up * 1.35f, "✦ 악몽 강림: 영혼 수확!", magenta, 0.18f);
            GameManager.Instance?.AddShake(0.42f, 0.42f);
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
            SpawnSkillText(targetPos + Vector3.up * 1.3f, "✦ 창세개벽!", gold, 0.19f);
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
                SpawnLightningBoltBetween(outer, targetPos, ec, 0.34f, 0.85f, 27);
            }

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarFlare, cyan, 0.5f, 5.0f, 0.56f, 45f, 29);
            ShockwaveRing.Spawn(targetPos, indigo, 0.2f, 5.4f, 0.58f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.15f, 4.0f, 0.45f);
            ShockwaveRing.Spawn(targetPos, Color.white, 0.1f, 2.7f, 0.32f);
            ParticleBurst.Spawn(targetPos, magenta, 26, 6.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, cyan, 20, 5.2f, 0.18f);

            SpawnSkillText(targetPos + Vector3.up * 1.35f, "✦ 성운 붕괴!", cyan, 0.20f);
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
            SpawnSkillText(targetPos + Vector3.up * 1.4f, "✦ 무아의 경지!", magenta, 0.21f);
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
            SpawnSkillText(targetPos + Vector3.up * 1.45f, "✦ 공(空)의 종언!", Color.white, 0.22f);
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
            SpawnSkillText(centerPos + Vector3.up * 1.6f, "✦✦ 초필살기: 윤회단절! ✦✦", gold, 0.25f);
            GameManager.Instance?.AddShake(0.75f, 0.72f);
        }

        // 9. 신 엘페르토 (신성) 3스킬: 『신(神)의 창세기: 천지개벽』 (원형: 은하 보라·아쿠아 청록·태양 주황·은백)
        public static void CastGodGenesis(Vector3 centerPos)
        {
            Color nebula = GameData.Hex("#6d28d9");
            Color indigo = GameData.Hex("#312e81");
            Color aqua = GameData.Hex("#22d3ee");
            Color solar = GameData.Hex("#f97316");
            Color silver = GameData.Hex("#e2e8f0");
            Color trimGold = GameData.Hex("#eab308");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.10f, 0.07f, 0.24f, 0.68f), 28f, 28f, 0.62f, 0f, 36, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CosmicVortex, Color.white, 1.4f, 11.4f, 1.60f, -110f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, silver, 0.6f, 9.0f, 1.38f, -240f, 24);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, aqua, 0.5f, 7.2f, 1.26f, 300f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, solar, 1.2f, 10.2f, 0.82f, 15f, 29);

            ShockwaveRing.Spawn(centerPos, aqua, 0.3f, 12.0f, 0.95f);
            ShockwaveRing.Spawn(centerPos, silver, 0.25f, 10.0f, 0.82f);
            ShockwaveRing.Spawn(centerPos, nebula, 0.2f, 8.2f, 0.70f);
            ShockwaveRing.Spawn(centerPos, solar, 0.18f, 6.4f, 0.58f);
            ShockwaveRing.Spawn(centerPos, trimGold, 0.15f, 4.8f, 0.48f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 0.25f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 8.6f, Mathf.Sin(ang) * 6.5f, 0f);
                BeamEffect.Spawn(centerPos, end, i % 2 == 0 ? aqua : solar, 0.58f, 5.2f);
            }

            Color[] cols = { aqua, nebula, solar, silver, indigo, trimGold };
            for (int i = 0; i < 28; i++)
            {
                Vector3 strike = centerPos + new Vector3(Random.Range(-6.2f, 6.2f), Random.Range(-4.0f, 4.0f), 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 6.6f, ec, 0.46f, 3.6f, 0.38f);
                ParticleBurst.Spawn(strike, ec, 8, 5.4f, 0.20f);
            }

            ParticleBurst.Spawn(centerPos, aqua, 40, 9.2f, 0.28f);
            ParticleBurst.Spawn(centerPos, nebula, 34, 8.0f, 0.24f);
            SpawnSkillText(centerPos + Vector3.up * 1.75f, "✦✦✦ 신의 창세기: 천지개벽! ✦✦✦", aqua, 0.26f);
            GameManager.Instance?.AddShake(0.85f, 0.80f);
        }

        // 10. 신 엘페르토 (신성) 4스킬 궁극기: 『절대신위: 만상귀일(萬象歸一)』 (원형: 성운 남보라·아쿠아 청록·태양 주황·은백)
        public static void CastDivineAbsolute(Vector3 centerPos)
        {
            Color deepSpace = new Color(0.08f, 0.05f, 0.20f, 0.78f);
            Color nebula = GameData.Hex("#7c3aed");
            Color indigo = GameData.Hex("#312e81");
            Color aqua = GameData.Hex("#22d3ee");
            Color solar = GameData.Hex("#f97316");
            Color silver = GameData.Hex("#f1f5f9");
            Color trimGold = GameData.Hex("#eab308");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), deepSpace, 30f, 30f, 0.74f, 0f, 38, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CosmicVortex, Color.white, 1.8f, 13.4f, 1.70f, 125f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CosmicVortex, new Color(1f, 1f, 1f, 0.68f), 1.2f, 10.2f, 1.50f, -190f, 23, 45f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, aqua, 0.6f, 8.8f, 1.36f, 240f, 25);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagicCircle, trimGold, 0.45f, 6.2f, 1.20f, -320f, 26);

            // Twin counter-rotating cosmic supernova flares (solar orange + aqua cyan)
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, solar, 1.2f, 12.2f, 0.92f, 25f, 29);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarFlare, aqua, 0.9f, 9.4f, 0.78f, -35f, 30, 45f);

            ShockwaveRing.Spawn(centerPos, silver, 0.35f, 14.0f, 1.05f);
            ShockwaveRing.Spawn(centerPos, aqua, 0.30f, 12.0f, 0.94f);
            ShockwaveRing.Spawn(centerPos, nebula, 0.25f, 10.0f, 0.82f);
            ShockwaveRing.Spawn(centerPos, solar, 0.22f, 8.0f, 0.70f);
            ShockwaveRing.Spawn(centerPos, trimGold, 0.18f, 6.0f, 0.58f);

            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 9.5f, Mathf.Sin(ang) * 7.2f, 0f);
                BeamEffect.Spawn(centerPos, end, i % 3 == 0 ? aqua : (i % 3 == 1 ? nebula : solar), 0.68f, 5.8f);
            }

            Color[] cols = { aqua, nebula, solar, silver, trimGold, indigo };
            for (int i = 0; i < 36; i++)
            {
                Vector3 strike = centerPos + new Vector3(Random.Range(-6.6f, 6.6f), Random.Range(-4.2f, 4.2f), 0f);
                Color ec = cols[i % cols.Length];
                SpawnSkyLightning(strike, 7.0f, ec, 0.50f, 3.8f, 0.40f);
                ParticleBurst.Spawn(strike, ec, 6, 5.8f, 0.22f);
            }

            ParticleBurst.Spawn(centerPos, aqua, 48, 10.5f, 0.30f);
            ParticleBurst.Spawn(centerPos, solar, 40, 9.0f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.9f, "✦✦✦✦ 절대신위: 만상귀일! ✦✦✦✦", aqua, 0.28f);
            GameManager.Instance?.AddShake(1.0f, 0.90f);
        }

        // 11-0. 대천사 세라핌 (신성) 기본공격: 진홍 망토·상아빛 판금·고금(古金) 신창 대비
        public static void CastArchangelStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color ivory = GameData.Hex("#f8fafc");
            Color crimson = GameData.Hex("#be123c");
            Color antiqueGold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            Vector3 startPos = targetPos - dir * Mathf.Min(1.9f, Mathf.Max(0.85f, dist * 0.55f));
            SpawnWaveAnim(startPos, targetPos + dir * 0.30f, VfxTextureLibrary.ArchangelSpear,
                Color.white,
                new Vector3(1.15f, 1.15f, 1f), new Vector3(1.32f, 1.32f, 1f), 0.22f, angleDeg, 26, false, 0.06f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SixWingEmblem,
                Color.white,
                new Vector3(0.45f, 0.45f, 1f), new Vector3(1.35f, 1.35f, 1f), 0.24f, 0f, 25, false, 0.06f, 0.04f);
            ParticleBurst.Spawn(targetPos, crimson, 5, 3.0f, 0.12f);
        }

        // 11-1. 대천사 세라핌 (신성) 1스킬: 『대천사의 신창』 (진홍×상아×고금)
        public static void CastArchangelJudgment(Vector3 targetPos)
        {
            Color ivory = GameData.Hex("#f8fafc");
            Color crimson = GameData.Hex("#9f1239");
            Color ruby = GameData.Hex("#e11d48");
            Color antiqueGold = GameData.Hex("#eab308");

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
                    Color.white,
                    new Vector3(s * 1.08f, s * 1.08f, 1f), new Vector3(s * 1.14f, s * 1.14f, 1f),
                    isCenter ? 0.92f : 0.74f, tilts[i], isCenter ? 27 : 25, false, 0.06f, delay);
                SpawnWaveAnim(hits[i] + Vector3.down * 0.35f, hits[i] + Vector3.down * 0.35f, VfxTextureLibrary.GlowRing,
                    new Color(isCenter ? ruby.r : antiqueGold.r, isCenter ? ruby.g : antiqueGold.g, isCenter ? ruby.b : antiqueGold.b, 0.85f),
                    new Vector3(0.4f, 0.2f, 1f), new Vector3(isCenter ? 4.8f : 2.8f, isCenter ? 2.1f : 1.2f, 1f),
                    0.46f, 0f, 22, true, 0.06f, delay + 0.09f);
                ParticleBurst.Spawn(hits[i], isCenter ? ivory : ruby, isCenter ? 24 : 10, isCenter ? 6.4f : 4.2f, 0.18f);
            }

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.2f, 6.8f, 0.96f, 22f, 23, 0f, false);
            SpawnSkillText(targetPos + Vector3.up * 1.55f, "✦ 대천사의 신창!", ivory, 0.21f);
            GameManager.Instance?.AddShake(0.55f, 0.52f);
        }

        // 11-2. 대천사 세라핌 (신성) 2스킬: 『육익의 성광 개벽』 (진홍×상아×고금)
        public static void CastSeraphicAscension(Vector3 targetPos)
        {
            Color ivory = GameData.Hex("#f8fafc");
            Color burgundy = GameData.Hex("#881337");
            Color ruby = GameData.Hex("#e11d48");
            Color antiqueGold = GameData.Hex("#d97706");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SixWingEmblem, Color.white, 1.4f, 9.2f, 1.18f, 0f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.3f, 8.2f, 1.14f, 24f, 25, 0f, false);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(targetPos + dir * 0.6f, targetPos + dir * 5.2f, VfxTextureLibrary.ArchangelSpear,
                    Color.white,
                    new Vector3(1.85f, 1.85f, 1f), new Vector3(2.25f, 2.25f, 1f), 0.58f, deg, 27, false, 0.06f, 0.06f);
            }

            ParticleBurst.Spawn(targetPos, ivory, 30, 7.2f, 0.24f);
            ParticleBurst.Spawn(targetPos, ruby, 22, 6.0f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 육익의 성광 개벽!", ivory, 0.23f);
            GameManager.Instance?.AddShake(0.65f, 0.62f);
        }

        // 11-3. 대천사 세라핌 (신성) 3스킬(초필살기): 『천군만마: 심판의 성창우』 (진홍×상아×고금)
        public static void CastHeavenlyLegion(Vector3 centerPos)
        {
            Color ivory = GameData.Hex("#f8fafc");
            Color burgundy = GameData.Hex("#881337");
            Color ruby = GameData.Hex("#e11d48");
            Color antiqueGold = GameData.Hex("#eab308");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.28f, 0.04f, 0.10f, 0.58f), 28f, 28f, 0.58f, 0f, 36, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, Color.white, 1.6f, 11.4f, 1.44f, 0f, 23, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.5f, 11.0f, 1.40f, 22f, 24, 0f, false);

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

                Color col = (i % 3 == 0) ? ivory : (i % 3 == 1 ? ruby : antiqueGold);
                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.ArchangelSpear, Color.white,
                    new Vector3(s * 1.15f, s * 1.15f, 1f), new Vector3(s * 1.22f, s * 1.22f, 1f), 0.76f, tilt, 26, false, 0.06f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.25f, hit + Vector3.down * 0.25f, VfxTextureLibrary.GlowRing,
                    new Color(ruby.r, ruby.g, ruby.b, 0.78f),
                    new Vector3(0.35f, 0.16f, 1f), new Vector3(2.8f, 1.1f, 1f), 0.36f, 0f, 22, true, 0.05f, delay + 0.09f);
                ParticleBurst.Spawn(hit, col, 6, 4.4f, 0.16f);
            }

            ParticleBurst.Spawn(centerPos, ivory, 38, 9.0f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.75f, "✦✦✦ 천군만마: 심판의 성창우! ✦✦✦", ruby, 0.26f);
            GameManager.Instance?.AddShake(0.84f, 0.78f);
        }

        // 11-4. 대천사 세라핌 (신성) 4스킬 궁극기: 『절대천위: 대천사의 영원』 (진홍 망토×상아빛 판금×고금)
        public static void CastSupremeSeraphim(Vector3 centerPos)
        {
            Color ivory = GameData.Hex("#f8fafc");
            Color burgundy = GameData.Hex("#7f1d1d");
            Color ruby = GameData.Hex("#e11d48");
            Color antiqueGold = GameData.Hex("#eab308");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.30f, 0.04f, 0.08f, 0.72f), 30f, 30f, 0.76f, 0f, 38, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SixWingEmblem, Color.white, 1.8f, 13.8f, 1.70f, 0f, 23, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.GracePetal, new Color(1f, 0.65f, 0.72f, 0.78f), 1.1f, 12.6f, 1.58f, 18f, 24, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SeraphHalo, Color.white, 1.7f, 13.0f, 1.62f, 24f, 25, 0f, false);

            SpawnWaveAnim(centerPos + Vector3.up * 7.8f, centerPos + Vector3.up * 1.4f, VfxTextureLibrary.ArchangelSpear,
                Color.white,
                new Vector3(5.8f, 5.8f, 1f), new Vector3(6.4f, 6.4f, 1f), 1.38f, 0f, 28, false, 0.06f, 0.10f);

            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 7.8f, Mathf.Sin(ang) * 5.2f, 0f);
                Color fc = (i % 3 == 0) ? ivory : (i % 3 == 1 ? ruby : antiqueGold);
                SpawnWaveAnim(centerPos, end, VfxTextureLibrary.SeraphFeather,
                    Color.white,
                    new Vector3(1.45f, 1.45f, 1f), new Vector3(1.85f, 1.85f, 1f), 1.16f, ang * Mathf.Rad2Deg - 90f, 30, false, 0.08f, 0.08f);
            }

            ShockwaveRing.Spawn(centerPos, ivory, 0.35f, 14.2f, 1.08f);
            ShockwaveRing.Spawn(centerPos, ruby, 0.30f, 12.2f, 0.96f);
            ShockwaveRing.Spawn(centerPos, antiqueGold, 0.25f, 10.0f, 0.84f);

            ParticleBurst.Spawn(centerPos, ivory, 48, 10.5f, 0.30f);
            ParticleBurst.Spawn(centerPos, ruby, 40, 9.2f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.95f, "✦✦✦✦ 절대천위: 대천사의 영원! ✦✦✦✦", ivory, 0.28f);
            GameManager.Instance?.AddShake(1.0f, 0.92f);
        }

        // 12-0. 드래곤 소버린 (불멸) 평타: 『제왕의 화염참』 (전용 VFX)
        public static void CastDragonSovereignStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color magma = GameData.Hex("#ff4d1a");
            Color gold = GameData.Hex("#fde047");
            Color white = Color.white;

            Vector3 dir = targetPos - fromPos;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

            // Flaming DragonFangSlash wave racing from the sovereign toward the enemy
            SpawnWaveAnim(fromPos + dir.normalized * 0.3f, targetPos + dir.normalized * 0.3f,
                VfxTextureLibrary.DragonFangSlash, Color.white,
                new Vector3(1.25f, 1.25f, 1f), new Vector3(2.15f, 2.15f, 1f), 0.28f, angleDeg, 26, false, 0.06f);

            // Subtle royal impact ring + ember burst
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(gold.r, gold.g, gold.b, 0.72f),
                new Vector3(0.35f, 0.35f, 1f), new Vector3(1.75f, 1.75f, 1f), 0.26f, 0f, 23, true, 0.06f, 0.08f);
            ParticleBurst.Spawn(targetPos, magma, 6, 3.8f, 0.14f);
            ParticleBurst.Spawn(targetPos, white, 3, 2.8f, 0.10f);
        }

        // 12-1. 드래곤 소버린 (불멸) 스킬: 『제왕룡의 화염군림』 (전용 VFX - 왕관 + 쌍룡 + 삼연 화염참)
        public static void CastDragonSovereign(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ef4444");
            Color magma = GameData.Hex("#ff6b1a");
            Color gold = GameData.Hex("#fde047");
            Color amber = GameData.Hex("#fbbf24");
            Color white = Color.white;

            // Warm molten crimson flare underneath the strike
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, new Color(magma.r, magma.g, magma.b, 0.85f), 1.0f, 6.2f, 0.88f, 0f, 20);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, new Color(gold.r, gold.g, gold.b, 0.65f), 0.6f, 4.0f, 0.62f, 0f, 21);

            // Bard-horn resonant golden double shockwave rings expanding cleanly
            ShockwaveRing.Spawn(targetPos, gold, 0.4f, 5.4f, 0.56f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.3f, 4.4f, 0.48f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(amber.r, amber.g, amber.b, 0.90f),
                new Vector3(0.7f, 0.35f, 1f), new Vector3(5.8f, 2.6f, 1f), 0.60f, 0f, 22, true, 0.08f, 0.10f);

            // Twin coiled Ember Dragons roaring in symmetrically from both sides!
            Vector3 leftStart = targetPos + new Vector3(-4.2f, -0.55f, 0f);
            Vector3 leftEnd   = targetPos + new Vector3(-0.35f, 0.45f, 0f);
            Vector3 rightStart = targetPos + new Vector3(4.2f, -0.55f, 0f);
            Vector3 rightEnd   = targetPos + new Vector3(0.35f, 0.45f, 0f);

            SpawnWaveAnim(leftStart, leftEnd, VfxTextureLibrary.EmberDragon,
                Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.82f, 10f, 26, false, 0.10f, 0.02f);

            // Mirror X scale for the opposing right-side dragon!
            SpawnWaveAnim(rightStart, rightEnd, VfxTextureLibrary.EmberDragon,
                Color.white,
                new Vector3(-2.4f, 2.4f, 1f), new Vector3(-3.4f, 3.4f, 1f), 0.82f, -10f, 26, false, 0.10f, 0.02f);

            // Triple blazing DragonFangSlash greatsword waves tearing across the arena
            float[] slashAngles = { -32f, 32f, 0f };
            float[] slashDelays = { 0.04f, 0.12f, 0.22f };
            float[] slashScales = { 3.5f, 3.8f, 4.5f };
            for (int i = 0; i < 3; i++)
            {
                bool isFinal = (i == 2);
                SpawnWaveAnim(targetPos + new Vector3(0f, -0.3f, 0f), targetPos + new Vector3(0f, 0.55f, 0f),
                    VfxTextureLibrary.DragonFangSlash,
                    Color.white,
                    new Vector3(slashScales[i] * 0.72f, slashScales[i] * 0.72f, 1f),
                    new Vector3(slashScales[i] * 1.12f, slashScales[i] * 1.12f, 1f),
                    isFinal ? 0.46f : 0.36f, slashAngles[i], 27 + i, false, 0.06f, slashDelays[i]);
            }

            // Sovereign Royal Dragon Crown slamming down & blazing overhead!
            SpawnWaveAnim(targetPos + Vector3.up * 2.4f, targetPos + Vector3.up * 0.95f,
                VfxTextureLibrary.DragonCrown, Color.white,
                new Vector3(1.95f, 1.95f, 1f), new Vector3(3.45f, 3.45f, 1f), 1.02f, 0f, 30, false, 0.10f, 0.06f);

            ParticleBurst.Spawn(targetPos, gold, 26, 6.8f, 0.22f);
            ParticleBurst.Spawn(targetPos, magma, 24, 6.2f, 0.20f);
            ParticleBurst.Spawn(targetPos, white, 14, 5.2f, 0.16f);
            SpawnSkillText(targetPos + Vector3.up * 1.6f, "✦ 제왕룡의 화염군림!", gold, 0.21f);
            GameManager.Instance?.AddShake(0.56f, 0.52f);
        }

        // 13-0. 솔라 타이달 아처 (영원) 평타: 『일식해일 시위』 (전용 VFX)
        public static void CastSolarTidalStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color solar = GameData.Hex("#fde047");
            Color tidal = GameData.Hex("#38bdf8");
            Color white = Color.white;

            Vector3 dir = targetPos - fromPos;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            SpawnWaveAnim(fromPos, targetPos, VfxTextureLibrary.TidalArrow,
                Color.white,
                new Vector3(1.30f, 1.30f, 1f), new Vector3(1.62f, 1.62f, 1f), 0.22f, angleDeg, 27, false, 0.05f);

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(tidal.r, tidal.g, tidal.b, 0.78f),
                new Vector3(0.32f, 0.32f, 1f), new Vector3(1.65f, 1.65f, 1f), 0.24f, 0f, 23, true, 0.05f, 0.08f);
            ParticleBurst.Spawn(targetPos, solar, 4, 3.4f, 0.13f);
            ParticleBurst.Spawn(targetPos, tidal, 4, 3.2f, 0.12f);
            ParticleBurst.Spawn(targetPos, white, 2, 2.5f, 0.10f);
        }

        // 13-1. 솔라 타이달 아처 (영원) 1스킬: 『일식해일: 쌍극의 화살비』 (전용 VFX)
        public static void CastSolarTidalVolley(Vector3 fromPos, Vector3 targetPos)
        {
            Color solar = GameData.Hex("#fde047");
            Color amber = GameData.Hex("#fb923c");
            Color tidal = GameData.Hex("#38bdf8");
            Color aqua = GameData.Hex("#67e8f9");
            Color white = Color.white;

            // Radiant full-color EclipseCrest blazing over the target zone
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.EclipseCrest, Color.white, 1.1f, 5.4f, 0.94f, 24f, 23, 0f, false);

            // Drawn full-color celestial bow at caster position aiming at the strike
            Vector3 shotDir = targetPos - fromPos;
            float bowDeg = Mathf.Atan2(shotDir.y, shotDir.x) * Mathf.Rad2Deg;
            SpawnWaveAnim(fromPos, fromPos + shotDir.normalized * 0.25f, VfxTextureLibrary.CelestialBow,
                Color.white,
                new Vector3(1.85f, 1.85f, 1f), new Vector3(2.35f, 2.35f, 1f), 0.54f, bowDeg, 28, false, 0.10f);

            // Flanking crashing ocean wave crests sweeping inward (full-color Nano Banana WaveCrest)
            SpawnWaveAnim(targetPos + new Vector3(-3.8f, -0.35f, 0f), targetPos + new Vector3(-0.3f, -0.15f, 0f),
                VfxTextureLibrary.WaveCrest, Color.white,
                new Vector3(2.0f, 2.0f, 1f), new Vector3(3.0f, 3.0f, 1f), 0.68f, 0f, 24, false, 0.12f, 0.04f);
            SpawnWaveAnim(targetPos + new Vector3(3.8f, -0.35f, 0f), targetPos + new Vector3(0.3f, -0.15f, 0f),
                VfxTextureLibrary.WaveCrest, Color.white,
                new Vector3(-2.0f, 2.0f, 1f), new Vector3(-3.0f, 3.0f, 1f), 0.68f, 0f, 24, false, 0.12f, 0.04f);

            // 7 slanted alternating Solar / Tidal arrows raining down into the cluster
            Vector3[] offsets =
            {
                Vector3.zero,
                new Vector3(-1.35f, 0.45f, 0f), new Vector3(1.35f, -0.35f, 0f),
                new Vector3(-2.15f, -0.45f, 0f), new Vector3(2.10f, 0.55f, 0f),
                new Vector3(-0.70f, -1.05f, 0f), new Vector3(0.80f, 1.10f, 0f),
            };
            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 hit = targetPos + offsets[i];
                bool isSun = (i % 2 == 0);
                float tilt = -18f + (i % 3 - 1) * 5f;
                float rad = tilt * Mathf.Deg2Rad;
                Vector3 up = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                float s = (i == 0) ? 2.65f : 1.75f;
                float delay = i * 0.038f;
                Color col = isSun ? solar : tidal;

                SpawnWaveAnim(hit + up * 5.2f, hit + up * 0.25f, VfxTextureLibrary.TidalArrow,
                    Color.white,
                    new Vector3(s * 1.25f, s * 1.25f, 1f), new Vector3(s * 1.32f, s * 1.32f, 1f),
                    0.56f, tilt, 26 + (i == 0 ? 2 : 0), false, 0.06f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.2f, hit + Vector3.down * 0.2f, VfxTextureLibrary.GlowRing,
                    new Color(isSun ? amber.r : aqua.r, isSun ? amber.g : aqua.g, isSun ? amber.b : aqua.b, 0.85f),
                    new Vector3(0.35f, 0.16f, 1f), new Vector3(i == 0 ? 3.8f : 2.2f, i == 0 ? 1.6f : 0.95f, 1f),
                    0.36f, 0f, 22, true, 0.05f, delay + 0.08f);
                ParticleBurst.Spawn(hit, isSun ? solar : aqua, i == 0 ? 18 : 8, 4.8f, 0.16f);
            }

            ParticleBurst.Spawn(targetPos, white, 14, 5.4f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.55f, "✦ 일식해일: 쌍극의 화살비!", aqua, 0.21f);
            GameManager.Instance?.AddShake(0.48f, 0.44f);
        }

        // 13-2. 솔라 타이달 아처 (영원) 2스킬: 『태양해신: 만조의 성궁』 (전용 VFX)
        public static void CastSolarTidalCataclysm(Vector3 targetPos)
        {
            Color solar = GameData.Hex("#fde047");
            Color amber = GameData.Hex("#fb923c");
            Color tidal = GameData.Hex("#38bdf8");
            Color aqua = GameData.Hex("#67e8f9");
            Color deepSea = GameData.Hex("#0284c7");
            Color white = Color.white;

            // Towering full-color EclipseCrest
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.EclipseCrest, Color.white, 1.4f, 8.6f, 1.18f, 28f, 23, 0f, false);

            // Converging twin full-color ocean wave walls
            SpawnWaveAnim(targetPos + new Vector3(-5.2f, -0.4f, 0f), targetPos + new Vector3(-0.2f, 0.1f, 0f),
                VfxTextureLibrary.WaveCrest, Color.white,
                new Vector3(2.8f, 2.8f, 1f), new Vector3(4.0f, 4.0f, 1f), 0.88f, 0f, 24, false, 0.12f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.2f, -0.4f, 0f), targetPos + new Vector3(0.2f, 0.1f, 0f),
                VfxTextureLibrary.WaveCrest, Color.white,
                new Vector3(-2.8f, 2.8f, 1f), new Vector3(-4.0f, 4.0f, 1f), 0.88f, 0f, 24, false, 0.12f, 0.02f);

            // Colossal central solar-tidal arrow plunging straight from heaven
            SpawnWaveAnim(targetPos + Vector3.up * 6.8f, targetPos + Vector3.up * 0.7f, VfxTextureLibrary.TidalArrow,
                Color.white,
                new Vector3(4.6f, 4.6f, 1f), new Vector3(5.2f, 5.2f, 1f), 1.02f, 0f, 28, false, 0.06f, 0.08f);

            // 8 radial TidalArrows bursting outward like solar-tidal rays
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                Color c = (i % 2 == 0) ? solar : aqua;
                SpawnWaveAnim(targetPos + dir * 0.5f, targetPos + dir * 4.8f, VfxTextureLibrary.TidalArrow,
                    Color.white,
                    new Vector3(1.90f, 1.90f, 1f), new Vector3(2.30f, 2.30f, 1f), 0.56f, deg, 26, false, 0.06f, 0.14f);
            }

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 7.6f, 0.68f);
            ShockwaveRing.Spawn(targetPos, solar, 0.30f, 6.6f, 0.60f);
            ShockwaveRing.Spawn(targetPos, tidal, 0.25f, 5.4f, 0.52f);
            ParticleBurst.Spawn(targetPos, solar, 28, 7.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, aqua, 28, 7.4f, 0.22f);
            ParticleBurst.Spawn(targetPos, white, 20, 6.4f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.75f, "✦✦ 태양해신: 만조의 성궁! ✦✦", solar, 0.24f);
            GameManager.Instance?.AddShake(0.68f, 0.62f);
        }

        // 14-0. 성염의 군주 카이로스 (영원) 평타: 『성염 룬대검』 (전용 VFX)
        public static void CastKairosStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color sacredGold = GameData.Hex("#fde047");
            Color flame = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");

            Vector3 dir = targetPos - fromPos;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;

            SpawnWaveAnim(fromPos, targetPos, VfxTextureLibrary.SacredFlameBlade,
                Color.white,
                new Vector3(1.35f, 1.35f, 1f), new Vector3(1.68f, 1.68f, 1f), 0.24f, angleDeg, 27, false, 0.05f);

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(flame.r, flame.g, flame.b, 0.82f),
                new Vector3(0.35f, 0.35f, 1f), new Vector3(1.85f, 1.85f, 1f), 0.26f, 0f, 23, true, 0.06f, 0.08f);
            ParticleBurst.Spawn(targetPos, sacredGold, 5, 3.8f, 0.14f);
            ParticleBurst.Spawn(targetPos, flame, 4, 3.4f, 0.13f);
        }

        // 14-1. 성염의 군주 카이로스 (영원) 1스킬: 『성염심판: 군주의 대검강림』 (전용 VFX)
        public static void CastKairosJudgment(Vector3 targetPos)
        {
            Color sacredGold = GameData.Hex("#fde047");
            Color paleGold = GameData.Hex("#fff7b2");
            Color flame = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Color white = Color.white;

            // Towering spiked golden SacredHalo spinning behind the impact zone
            SpawnSpriteAnim(targetPos + Vector3.up * 0.45f, VfxTextureLibrary.SacredHalo,
                Color.white, 1.1f, 6.4f, 0.98f, 24f, 23, 0f, false);

            // 5 massive SacredFlameBlades slamming straight down across the cluster
            Vector3[] offsets =
            {
                Vector3.zero,
                new Vector3(-1.65f, 0.25f, 0f), new Vector3(1.65f, 0.25f, 0f),
                new Vector3(-0.90f, -0.85f, 0f), new Vector3(0.90f, -0.85f, 0f),
            };
            float[] tilts = { 0f, -14f, 14f, -8f, 8f };
            for (int i = 0; i < offsets.Length; i++)
            {
                bool isCenter = (i == 0);
                Vector3 hit = targetPos + offsets[i];
                float delay = i * 0.045f;
                float s = isCenter ? 3.2f : 1.95f;
                float rad = tilts[i] * Mathf.Deg2Rad;
                Vector3 up = new Vector3(-Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                Vector3 endPos = hit + up * (0.45f * s);
                Vector3 startPos = endPos + up * 5.6f;

                SpawnWaveAnim(startPos, endPos, VfxTextureLibrary.SacredFlameBlade,
                    Color.white,
                    new Vector3(s * 1.18f, s * 1.18f, 1f), new Vector3(s * 1.26f, s * 1.26f, 1f),
                    isCenter ? 0.92f : 0.72f, tilts[i], isCenter ? 27 : 26, false, 0.06f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.28f, hit + Vector3.down * 0.28f, VfxTextureLibrary.GlowRing,
                    new Color(sacredGold.r, sacredGold.g, sacredGold.b, 0.88f),
                    new Vector3(0.4f, 0.18f, 1f), new Vector3(isCenter ? 4.4f : 2.5f, isCenter ? 1.8f : 1.1f, 1f),
                    0.42f, 0f, 22, true, 0.06f, delay + 0.09f);
                ParticleBurst.Spawn(hit, isCenter ? white : flame, isCenter ? 22 : 9, 5.8f, 0.18f);
            }

            // Flanking golden sacred EmberDragons sweeping through the judgment
            SpawnWaveAnim(targetPos + new Vector3(-4.4f, -0.5f, 0f), targetPos + new Vector3(-0.3f, 0.45f, 0f),
                VfxTextureLibrary.EmberDragon, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.82f, 10f, 25, false, 0.10f, 0.03f);
            SpawnWaveAnim(targetPos + new Vector3(4.4f, -0.5f, 0f), targetPos + new Vector3(0.3f, 0.45f, 0f),
                VfxTextureLibrary.EmberDragon, Color.white,
                new Vector3(-2.4f, 2.4f, 1f), new Vector3(-3.4f, 3.4f, 1f), 0.82f, -10f, 25, false, 0.10f, 0.03f);

            ParticleBurst.Spawn(targetPos, sacredGold, 22, 6.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 성염심판: 군주의 대검강림!", sacredGold, 0.22f);
            GameManager.Instance?.AddShake(0.56f, 0.50f);
        }

        // 14-2. 성염의 군주 카이로스 (영원) 2스킬: 『성염군주: 천룡황제의 신염』 (전용 VFX)
        public static void CastKairosImperialInferno(Vector3 targetPos)
        {
            Color sacredGold = GameData.Hex("#fde047");
            Color paleGold = GameData.Hex("#fff7b2");
            Color flame = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Color white = Color.white;

            // Monumental triple counter-rotating SacredHalos filling the battleground
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SacredHalo, Color.white, 1.4f, 9.2f, 1.26f, 26f, 23, 0f, false);

            // Huge twin Imperial Golden Dragons coiling inward!
            SpawnWaveAnim(targetPos + new Vector3(-5.6f, -0.7f, 0f), targetPos + new Vector3(-0.2f, 0.5f, 0f),
                VfxTextureLibrary.EmberDragon, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(4.5f, 4.5f, 1f), 0.98f, 12f, 26, false, 0.10f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.6f, -0.7f, 0f), targetPos + new Vector3(0.2f, 0.5f, 0f),
                VfxTextureLibrary.EmberDragon, Color.white,
                new Vector3(-3.2f, 3.2f, 1f), new Vector3(-4.5f, 4.5f, 1f), 0.98f, -12f, 26, false, 0.10f, 0.02f);

            // 8 SacredFlameBlades blasting radially outward from the imperial halo
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(targetPos + dir * 0.5f, targetPos + dir * 5.2f, VfxTextureLibrary.SacredFlameBlade,
                    Color.white,
                    new Vector3(1.90f, 1.90f, 1f), new Vector3(2.35f, 2.35f, 1f), 0.58f, deg, 26, false, 0.06f, 0.10f);
            }

            // Colossal central greatsword plunging down beneath the blazing Dragon Crown
            SpawnWaveAnim(targetPos + Vector3.up * 7.2f, targetPos + Vector3.up * 0.7f, VfxTextureLibrary.SacredFlameBlade,
                Color.white,
                new Vector3(5.0f, 5.0f, 1f), new Vector3(5.6f, 5.6f, 1f), 1.08f, 0f, 29, false, 0.06f, 0.08f);
            SpawnWaveAnim(targetPos + Vector3.up * 2.8f, targetPos + Vector3.up * 1.35f, VfxTextureLibrary.DragonCrown,
                Color.white,
                new Vector3(2.2f, 2.2f, 1f), new Vector3(3.8f, 3.8f, 1f), 1.08f, 0f, 30, false, 0.10f, 0.10f);

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 8.2f, 0.72f);
            ShockwaveRing.Spawn(targetPos, sacredGold, 0.30f, 7.0f, 0.64f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.25f, 5.8f, 0.56f);
            ParticleBurst.Spawn(targetPos, sacredGold, 32, 8.2f, 0.26f);
            ParticleBurst.Spawn(targetPos, flame, 28, 7.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, white, 22, 6.8f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦✦ 성염군주: 천룡황제의 신염! ✦✦", paleGold, 0.25f);
            GameManager.Instance?.AddShake(0.74f, 0.66f);
        }

        // 14-3. 업화의 카이로스 (신비) 평타: 『업화 흑적참』 (전용 VFX)
        public static void CastHellfireKairosStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color ember = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Vector3 dir = targetPos - fromPos;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 45f;

            SpawnWaveAnim(fromPos, targetPos, VfxTextureLibrary.HellfireSlash,
                Color.white,
                new Vector3(1.55f, 1.55f, 1f), new Vector3(1.95f, 1.95f, 1f), 0.25f, angleDeg, 27, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(crimson.r, crimson.g, crimson.b, 0.85f),
                new Vector3(0.4f, 0.4f, 1f), new Vector3(2.1f, 2.1f, 1f), 0.26f, 0f, 23, true, 0.06f, 0.06f);
            ParticleBurst.Spawn(targetPos, ember, 6, 4.2f, 0.14f);
            ParticleBurst.Spawn(targetPos, crimson, 5, 3.8f, 0.14f);
        }

        // 14-4. 업화의 카이로스 (신비) 1스킬: 『업화심판: 용왕의 대검강림』 (전용 VFX)
        public static void CastHellfireKairosJudgment(Vector3 targetPos)
        {
            Color ember = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(targetPos + Vector3.down * 0.2f, VfxTextureLibrary.MagmaCrater, Color.white, 1.2f, 6.2f, 1.05f, 0f, 20, 0f, false);
            SpawnSpriteAnim(targetPos + Vector3.up * 0.3f, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 1.2f, 6.8f, 1.02f, 28f, 23, 0f, false);

            float[] slashAngles = { -25f, 35f, -65f, 75f, 0f };
            for (int i = 0; i < slashAngles.Length; i++)
            {
                bool isMain = (i == 4);
                float d = i * 0.04f;
                Vector3 off = isMain ? Vector3.zero : new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-0.9f, 0.9f), 0f);
                float s = isMain ? 4.2f : 2.6f;
                SpawnWaveAnim(targetPos + off, targetPos + off, VfxTextureLibrary.HellfireSlash, Color.white,
                    new Vector3(s * 0.85f, s * 0.85f, 1f), new Vector3(s * 1.18f, s * 1.18f, 1f),
                    isMain ? 0.56f : 0.42f, slashAngles[i], 27, false, 0.04f, d);
            }

            SpawnWaveAnim(targetPos + new Vector3(-5.0f, -0.6f, 0f), targetPos + new Vector3(-0.4f, 0.4f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(2.8f, 2.8f, 1f), new Vector3(3.9f, 3.9f, 1f), 0.86f, 8f, 26, false, 0.10f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.0f, -0.6f, 0f), targetPos + new Vector3(0.4f, 0.4f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-2.8f, 2.8f, 1f), new Vector3(-3.9f, 3.9f, 1f), 0.86f, -8f, 26, false, 0.10f, 0.02f);

            ShockwaveRing.Spawn(targetPos, crimson, 0.3f, 6.4f, 0.58f);
            ParticleBurst.Spawn(targetPos, ember, 24, 6.8f, 0.22f);
            ParticleBurst.Spawn(targetPos, gold, 16, 5.8f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.7f, "✦ 업화심판: 용왕의 대검강림!", ember, 0.23f);
            GameManager.Instance?.AddShake(0.60f, 0.52f);
        }

        // 14-5. 업화의 카이로스 (신비) 2스킬: 『업화용왕: 흑적쌍룡의 포효』 (전용 VFX)
        public static void CastHellfireKairosInferno(Vector3 targetPos)
        {
            Color ember = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(targetPos + Vector3.down * 0.2f, VfxTextureLibrary.MagmaCrater, Color.white, 1.5f, 8.8f, 1.28f, 0f, 20, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 1.5f, 9.6f, 1.28f, 32f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.CrimsonEclipseHalo, new Color(1f, 0.65f, 0.45f, 0.65f), 1.1f, 7.2f, 1.20f, -44f, 24, 22f, false);

            SpawnWaveAnim(targetPos + new Vector3(-6.2f, -1.0f, 0f), targetPos + new Vector3(-0.3f, 0.5f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(3.6f, 3.6f, 1f), new Vector3(4.9f, 4.9f, 1f), 1.02f, 10f, 27, false, 0.10f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(6.2f, -1.0f, 0f), targetPos + new Vector3(0.3f, 0.5f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-3.6f, 3.6f, 1f), new Vector3(-4.9f, 4.9f, 1f), 1.02f, -10f, 27, false, 0.10f, 0.02f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg;
                SpawnWaveAnim(targetPos + dir * 0.6f, targetPos + dir * 5.4f, VfxTextureLibrary.HellfireSlash, Color.white,
                    new Vector3(2.1f, 2.1f, 1f), new Vector3(2.7f, 2.7f, 1f), 0.54f, deg, 28, false, 0.05f, 0.08f);
            }

            ShockwaveRing.Spawn(targetPos, gold, 0.35f, 8.6f, 0.72f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.28f, 7.2f, 0.62f);
            ParticleBurst.Spawn(targetPos, ember, 34, 8.6f, 0.26f);
            ParticleBurst.Spawn(targetPos, crimson, 30, 7.8f, 0.24f);
            SpawnSkillText(targetPos + Vector3.up * 1.9f, "✦✦ 업화용왕: 흑적쌍룡의 포효! ✦✦", gold, 0.25f);
            GameManager.Instance?.AddShake(0.76f, 0.66f);
        }

        // 14-6. 업화의 카이로스 (신비) 3스킬(초필살기): 『업화멸세: 용암균열진 개방』 (전용 VFX)
        public static void CastHellfireKairosCataclysm(Vector3 centerPos)
        {
            Color ember = GameData.Hex("#ff6b1a");
            Color crimson = GameData.Hex("#ef4444");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagmaCrater, Color.white, 2.0f, 11.8f, 1.48f, 0f, 20, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 1.8f, 11.4f, 1.48f, 26f, 23, 0f, false);

            for (int i = 0; i < 4; i++)
            {
                float d = i * 0.09f;
                Vector3 hit = centerPos + new Vector3(-3.3f + i * 2.2f, Random.Range(-1.4f, 1.4f), 0f);
                SpawnWaveAnim(hit + new Vector3(-1.4f, 7.6f, 0f), hit, VfxTextureLibrary.RuinMeteor, Color.white,
                    new Vector3(3.0f, 3.0f, 1f), new Vector3(3.8f, 3.8f, 1f), 0.72f, -10f, 28, false, 0.06f, d);
                ParticleBurst.Spawn(hit, ember, 18, 7.2f, 0.22f);
            }

            SpawnWaveAnim(centerPos + new Vector3(-7.0f, -0.8f, 0f), centerPos + new Vector3(0.4f, 0.6f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(5.6f, 5.6f, 1f), 1.15f, 10f, 26, false, 0.10f, 0.05f);
            SpawnWaveAnim(centerPos + new Vector3(7.0f, -0.8f, 0f), centerPos + new Vector3(-0.4f, 0.6f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-4.2f, 4.2f, 1f), new Vector3(-5.6f, 5.6f, 1f), 1.15f, -10f, 26, false, 0.10f, 0.05f);

            ShockwaveRing.Spawn(centerPos, crimson, 0.4f, 11.4f, 0.88f);
            ShockwaveRing.Spawn(centerPos, gold, 0.35f, 9.8f, 0.76f);
            ParticleBurst.Spawn(centerPos, ember, 42, 9.8f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.0f, "✦✦✦ 업화멸세: 용암균열진 개방! ✦✦✦", ember, 0.27f);
            GameManager.Instance?.AddShake(0.84f, 0.72f);
        }

        // 14-7. 홍련과 멸세의 카이로스 (신성) 1스킬: 『홍련멸세: 일식의 혈참』 (전용 VFX)
        public static void CastCrimsonKairosSlash(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ef4444");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 1.3f, 7.6f, 1.08f, 36f, 23, 0f, false);
            SpawnSpriteAnim(targetPos + Vector3.down * 0.2f, VfxTextureLibrary.MagmaCrater, Color.white, 1.2f, 7.2f, 1.06f, 0f, 20, 0f, false);

            float[] angs = { -22f, 158f, 68f, -112f, 22f, -45f };
            for (int i = 0; i < angs.Length; i++)
            {
                float d = i * 0.03f;
                SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.HellfireSlash, Color.white,
                    new Vector3(3.2f, 3.2f, 1f), new Vector3(4.8f, 4.8f, 1f), 0.46f, angs[i], 28, false, 0.04f, d);
            }

            ShockwaveRing.Spawn(targetPos, crimson, 0.3f, 7.4f, 0.62f);
            ParticleBurst.Spawn(targetPos, crimson, 28, 7.4f, 0.24f);
            ParticleBurst.Spawn(targetPos, gold, 18, 6.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦ 홍련멸세: 일식의 혈참! ✦", crimson, 0.24f);
            GameManager.Instance?.AddShake(0.66f, 0.56f);
        }

        // 14-8. 홍련과 멸세의 카이로스 (신성) 2스킬: 『홍련멸세: 쌍룡화염의 왕좌』 (전용 VFX)
        public static void CastCrimsonKairosInferno(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#ef4444");
            Color ember = GameData.Hex("#ff6b1a");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(targetPos + Vector3.down * 0.2f, VfxTextureLibrary.MagmaCrater, Color.white, 1.6f, 10.6f, 1.38f, 0f, 20, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 1.6f, 11.2f, 1.38f, 34f, 23, 0f, false);
            SpawnWaveAnim(targetPos + Vector3.up * 3.0f, targetPos + Vector3.up * 1.6f, VfxTextureLibrary.DragonCrown, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(4.2f, 4.2f, 1f), 1.15f, 0f, 30, false, 0.10f, 0.08f);

            SpawnWaveAnim(targetPos + new Vector3(-6.8f, -1.0f, 0f), targetPos + new Vector3(-0.2f, 0.6f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(5.6f, 5.6f, 1f), 1.12f, 12f, 27, false, 0.10f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(6.8f, -1.0f, 0f), targetPos + new Vector3(0.2f, 0.6f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-4.2f, 4.2f, 1f), new Vector3(-5.6f, 5.6f, 1f), 1.12f, -12f, 27, false, 0.10f, 0.02f);

            SpawnWaveAnim(targetPos + Vector3.up * 8.2f, targetPos + Vector3.up * 0.4f, VfxTextureLibrary.RuinMeteor, Color.white,
                new Vector3(4.4f, 4.4f, 1f), new Vector3(5.6f, 5.6f, 1f), 0.92f, 0f, 29, false, 0.06f, 0.08f);

            ShockwaveRing.Spawn(targetPos, gold, 0.35f, 10.2f, 0.80f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.30f, 8.8f, 0.70f);
            ParticleBurst.Spawn(targetPos, ember, 40, 9.2f, 0.28f);
            ParticleBurst.Spawn(targetPos, crimson, 36, 8.4f, 0.26f);
            SpawnSkillText(targetPos + Vector3.up * 2.0f, "✦✦ 홍련멸세: 쌍룡화염의 왕좌! ✦✦", crimson, 0.26f);
            GameManager.Instance?.AddShake(0.82f, 0.72f);
        }

        // 14-9. 홍련과 멸세의 카이로스 (신성) 3스킬: 『홍련일식: 타오르는 하늘과 대지』 (전용 VFX)
        public static void CastCrimsonKairosEclipse(Vector3 centerPos)
        {
            Color crimson = GameData.Hex("#ef4444");
            Color ember = GameData.Hex("#ff6b1a");
            Color gold = GameData.Hex("#fde047");

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagmaCrater, Color.white, 2.2f, 13.4f, 1.58f, 0f, 20, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 2.0f, 13.0f, 1.58f, 28f, 23, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CrimsonEclipseHalo, new Color(1f, 0.55f, 0.35f, 0.72f), 1.4f, 10.4f, 1.48f, -40f, 24, 22f, false);

            for (int i = 0; i < 6; i++)
            {
                float d = i * 0.07f;
                Vector3 hit = centerPos + new Vector3(-5.0f + i * 2.0f, Random.Range(-1.8f, 1.8f), 0f);
                SpawnWaveAnim(hit + new Vector3(-1.2f, 8.2f, 0f), hit, VfxTextureLibrary.RuinMeteor, Color.white,
                    new Vector3(3.2f, 3.2f, 1f), new Vector3(4.2f, 4.2f, 1f), 0.78f, -8f, 28, false, 0.05f, d);
                SpawnWaveAnim(hit + Vector3.down * 0.2f, hit + Vector3.down * 0.2f, VfxTextureLibrary.GlowRing,
                    new Color(ember.r, ember.g, ember.b, 0.90f),
                    new Vector3(0.4f, 0.2f, 1f), new Vector3(3.8f, 1.8f, 1f), 0.45f, 0f, 22, true, 0.06f, d + 0.10f);
            }

            SpawnWaveAnim(centerPos + new Vector3(-7.6f, -1.0f, 0f), centerPos + new Vector3(0.5f, 0.7f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(4.6f, 4.6f, 1f), new Vector3(6.2f, 6.2f, 1f), 1.24f, 10f, 27, false, 0.10f, 0.04f);
            SpawnWaveAnim(centerPos + new Vector3(7.6f, -1.0f, 0f), centerPos + new Vector3(-0.5f, 0.7f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-4.6f, 4.6f, 1f), new Vector3(-6.2f, 6.2f, 1f), 1.24f, -10f, 27, false, 0.10f, 0.04f);

            ShockwaveRing.Spawn(centerPos, gold, 0.4f, 12.6f, 0.92f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.35f, 11.2f, 0.84f);
            ParticleBurst.Spawn(centerPos, ember, 48, 10.6f, 0.30f);
            ParticleBurst.Spawn(centerPos, crimson, 42, 9.8f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.1f, "✦✦✦ 홍련일식: 타오르는 하늘과 대지! ✦✦✦", ember, 0.28f);
            GameManager.Instance?.AddShake(0.92f, 0.78f);
        }

        // 14-10. 홍련과 멸세의 카이로스 (신성) 4스킬(신성 궁극기): 『절대멸세: 홍련용왕의 종언운석』 (전용 VFX)
        public static void CastCrimsonKairosApocalypse(Vector3 centerPos)
        {
            Color crimson = GameData.Hex("#ef4444");
            Color ember = GameData.Hex("#ff6b1a");
            Color gold = GameData.Hex("#fde047");
            Color white = Color.white;

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MagmaCrater, Color.white, 2.4f, 14.8f, 1.76f, 0f, 20, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CrimsonEclipseHalo, Color.white, 2.2f, 14.4f, 1.76f, 24f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.CrimsonEclipseHalo, new Color(1f, 0.50f, 0.30f, 0.78f), 1.6f, 11.8f, 1.66f, -38f, 23, 22f, false);
            SpawnWaveAnim(centerPos + Vector3.up * 3.8f, centerPos + Vector3.up * 2.2f, VfxTextureLibrary.DragonCrown, Color.white,
                new Vector3(3.0f, 3.0f, 1f), new Vector3(5.2f, 5.2f, 1f), 1.45f, 0f, 31, false, 0.12f, 0.10f);

            // Meteor storm across the entire battlefield
            for (int i = 0; i < 8; i++)
            {
                float d = i * 0.06f;
                Vector3 hit = centerPos + new Vector3(-6.0f + i * 1.7f, Random.Range(-2.2f, 2.2f), 0f);
                SpawnWaveAnim(hit + new Vector3(-1.4f, 8.8f, 0f), hit, VfxTextureLibrary.RuinMeteor, Color.white,
                    new Vector3(3.4f, 3.4f, 1f), new Vector3(4.6f, 4.6f, 1f), 0.85f, -9f, 28, false, 0.05f, d);
                SpawnWaveAnim(hit, hit, VfxTextureLibrary.HellfireSlash, Color.white,
                    new Vector3(2.8f, 2.8f, 1f), new Vector3(4.0f, 4.0f, 1f), 0.42f, i * 45f, 27, false, 0.04f, d + 0.12f);
            }

            // Colossal central world-ending meteor
            SpawnWaveAnim(centerPos + Vector3.up * 10.2f, centerPos + Vector3.up * 0.4f, VfxTextureLibrary.RuinMeteor, Color.white,
                new Vector3(6.8f, 6.8f, 1f), new Vector3(8.6f, 8.6f, 1f), 1.32f, 0f, 30, false, 0.06f, 0.18f);

            // Twin apocalyptic hellfire dragons crossing center
            SpawnWaveAnim(centerPos + new Vector3(-8.4f, -1.2f, 0f), centerPos + new Vector3(1.2f, 0.8f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(5.2f, 5.2f, 1f), new Vector3(7.0f, 7.0f, 1f), 1.40f, 12f, 29, false, 0.10f, 0.08f);
            SpawnWaveAnim(centerPos + new Vector3(8.4f, -1.2f, 0f), centerPos + new Vector3(-1.2f, 0.8f, 0f),
                VfxTextureLibrary.HellfireDragon, Color.white,
                new Vector3(-5.2f, 5.2f, 1f), new Vector3(-7.0f, 7.0f, 1f), 1.40f, -12f, 29, false, 0.10f, 0.08f);

            ShockwaveRing.Spawn(centerPos, white, 0.45f, 14.2f, 1.04f);
            ShockwaveRing.Spawn(centerPos, gold, 0.40f, 12.8f, 0.94f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.35f, 11.4f, 0.86f);
            ParticleBurst.Spawn(centerPos, ember, 56, 12.2f, 0.34f);
            ParticleBurst.Spawn(centerPos, crimson, 52, 11.4f, 0.32f);
            ParticleBurst.Spawn(centerPos, gold, 36, 10.6f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.25f, "✦✦✦✦ 절대멸세: 홍련용왕의 종언운석! ✦✦✦✦", gold, 0.29f);
            GameManager.Instance?.AddShake(1.05f, 0.90f);
        }

        // 15. 데몬 블레이드 (신화) 평타: 『마염 광역 참격』
        public static void CastDemonBladeStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color demonRed = GameData.Hex("#f43f5e");
            Color demonViolet = GameData.Hex("#c026d3");

            Vector3 dir = targetPos - fromPos;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

            SpawnWaveAnim(fromPos + dir.normalized * 0.25f, targetPos + dir.normalized * 0.25f,
                VfxTextureLibrary.DragonFangSlash, new Color(0.86f, 0.36f, 1.0f, 0.95f),
                new Vector3(1.15f, 1.15f, 1f), new Vector3(1.95f, 1.95f, 1f), 0.26f, angleDeg, 26, false, 0.06f);

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.GlowRing,
                new Color(demonRed.r, demonRed.g, demonRed.b, 0.68f),
                new Vector3(0.30f, 0.30f, 1f), new Vector3(1.40f, 1.40f, 1f), 0.22f, 0f, 23, true, 0.06f, 0.07f);
            ParticleBurst.Spawn(targetPos, demonRed, 5, 3.6f, 0.13f);
            ParticleBurst.Spawn(targetPos, demonViolet, 4, 3.2f, 0.12f);
        }

        // 15-2. 패검황 (신화) 평타: 『흑적 검강: 패왕의 일섬』 (전용 무림 검기×수묵 혈참)
        public static void CastEmperorBladeStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f; // tip points -Y
            Vector3 start = targetPos - dir * Mathf.Min(2.0f, Mathf.Max(0.8f, dist * 0.6f));

            // Dedicated Murim spirit sword thrust + full-color ink-crimson slash (+X)
            SpawnWaveAnim(start, targetPos + dir * 0.30f, VfxTextureLibrary.MurimSpiritSword,
                Color.white,
                new Vector3(1.18f, 1.18f, 1f), new Vector3(1.52f, 1.52f, 1f), 0.24f, angleDeg, 26, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.35f, 1.35f, 1f), new Vector3(2.45f, 2.45f, 1f), 0.24f, angleDeg - 90f, 27, false, 0.04f, 0.03f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.14f, 1.15f, 0.24f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.12f, 0.95f, 0.20f);
            ParticleBurst.Spawn(targetPos, crimson, 6, 4.0f, 0.14f);
            ParticleBurst.Spawn(targetPos, gold, 3, 3.2f, 0.12f);
        }

        // 15-3a. 무극검제 (초월) 평타: 『어검술: 흑적 쌍검섬』 (전용 무림 쌍어검×수묵 혈참)
        public static void CastWujiSwordStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f; // tip points -Y
            Vector3 start = targetPos - dir * Mathf.Min(2.4f, Mathf.Max(1.0f, dist * 0.65f));

            SpawnWaveAnim(start + perp * 0.35f, targetPos + dir * 0.30f, VfxTextureLibrary.MurimSpiritSword,
                Color.white, new Vector3(1.24f, 1.24f, 1f), new Vector3(1.56f, 1.56f, 1f), 0.24f, ang - 8f, 26, false, 0.04f);
            SpawnWaveAnim(start - perp * 0.35f, targetPos + dir * 0.30f, VfxTextureLibrary.MurimSpiritSword,
                Color.white, new Vector3(1.20f, 1.20f, 1f), new Vector3(1.50f, 1.50f, 1f), 0.24f, ang + 8f, 26, false, 0.04f, 0.02f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.60f, 1.60f, 1f), new Vector3(2.85f, 2.85f, 1f), 0.24f, ang - 90f, 27, false, 0.04f, 0.03f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.16f, 1.35f, 0.26f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.12f, 1.10f, 0.22f);
            ParticleBurst.Spawn(targetPos, crimson, 7, 4.2f, 0.15f);
            ParticleBurst.Spawn(targetPos, gold, 4, 3.6f, 0.13f);
        }

        // 15-3b. 무극검제 (초월) 스킬: 『무극검진: 만검귀종』 (태극검진 + 6어검 수렴 + 수묵 혈참 + 무극용검 강림)
        public static void CastWujiSwordStorm(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");
            Color ember = GameData.Hex("#fb923c");

            // Ground Taiji sword formation
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.35f, 6.4f, 0.94f, 24f, 22, 0f, false);

            // 6 flying spirit swords converging inward from a hexagonal ring
            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 3.8f, Mathf.Sin(ang) * 2.8f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.2f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(1.85f, 1.85f, 1f), new Vector3(2.20f, 2.20f, 1f), 0.42f, deg, 26, false, 0.05f, i * 0.03f);
                ParticleBurst.Spawn(targetPos + dir * 0.4f, i % 2 == 0 ? crimson : gold, 5, 4.2f, 0.15f);
            }

            // Sweeping ink-crimson slash + colossal central descending WujiDragonBlade
            SpawnWaveAnim(targetPos + new Vector3(-1.4f, 0f, 0f), targetPos + new Vector3(1.4f, 0.2f, 0f),
                VfxTextureLibrary.InkCrimsonSlash, Color.white,
                new Vector3(2.6f, 2.6f, 1f), new Vector3(4.2f, 4.2f, 1f), 0.46f, 12f, 27, false, 0.06f, 0.08f);
            SpawnWaveAnim(targetPos + Vector3.up * 6.0f, targetPos + Vector3.up * 0.55f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(3.8f, 3.8f, 1f), new Vector3(4.3f, 4.3f, 1f), 0.86f, 0f, 29, false, 0.06f, 0.10f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.30f, 6.2f, 0.64f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.26f, 5.2f, 0.54f);
            ShockwaveRing.Spawn(targetPos, gold, 0.20f, 4.0f, 0.44f);
            ParticleBurst.Spawn(targetPos, crimson, 28, 7.0f, 0.22f);
            ParticleBurst.Spawn(targetPos, ember, 20, 6.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 무극검진: 만검귀종! ✦", crimson, 0.22f);
            GameManager.Instance?.AddShake(0.56f, 0.50f);
        }

        // 15-4a. 무쌍검존 (불멸) 평타: 『어검삼절: 흑적 검풍』 (전용 무림 삼어검×수묵 혈참)
        public static void CastPeerlessSwordStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Vector3 start = targetPos - dir * Mathf.Min(2.6f, Mathf.Max(1.1f, dist * 0.68f));

            // 3 converging spirit swords echoing his floating blade array
            for (int i = -1; i <= 1; i++)
            {
                SpawnWaveAnim(start + perp * (i * 0.42f), targetPos + dir * 0.30f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(1.25f, 1.25f, 1f), new Vector3(1.56f, 1.56f, 1f), 0.24f, ang - i * 10f, 26, false, 0.04f, Mathf.Abs(i) * 0.015f);
            }
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.75f, 1.75f, 1f), new Vector3(3.15f, 3.15f, 1f), 0.24f, ang - 90f, 27, false, 0.04f, 0.03f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.16f, 1.55f, 0.28f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.14f, 1.25f, 0.22f);
            ParticleBurst.Spawn(targetPos, crimson, 8, 4.6f, 0.15f);
            ParticleBurst.Spawn(targetPos, gold, 5, 4.0f, 0.13f);
        }

        // 15-4b. 무쌍검존 (불멸) 스킬: 『천하무쌍: 만검강림』 (태극검진 + 8어검 수렴 + 삼연 수묵혈참 + 무극용검 강림)
        public static void CastPeerlessSwordDominion(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");
            Color ember = GameData.Hex("#fb923c");

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.16f, 0.03f, 0.04f, 0.48f), 26f, 26f, 0.50f, 0f, 34, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.2f, 7.6f, 1.04f, 24f, 22, 0f, false);

            // 8 flying spirit blades converging sharply from a full octagon
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 4.5f, Mathf.Sin(ang) * 3.3f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.15f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.0f, 2.0f, 1f), new Vector3(2.4f, 2.4f, 1f), 0.46f, deg, 26, false, 0.05f, i * 0.026f);
                ParticleBurst.Spawn(targetPos + dir * 0.45f, i % 2 == 0 ? crimson : gold, 6, 4.8f, 0.16f);
            }

            // Triple ink-crimson slash frenzy + colossal descending WujiDragonBlade + dual lightning
            float[] sAngs = { -28f, 28f, 0f };
            for (int i = 0; i < 3; i++)
            {
                SpawnWaveAnim(targetPos + new Vector3(-0.8f, -0.2f, 0f), targetPos + new Vector3(0.8f, 0.4f, 0f),
                    VfxTextureLibrary.InkCrimsonSlash, Color.white,
                    new Vector3(2.8f + i * 0.4f, 2.8f + i * 0.4f, 1f), new Vector3(4.6f + i * 0.5f, 4.6f + i * 0.5f, 1f),
                    0.44f, sAngs[i], 27 + i, false, 0.06f, 0.04f + i * 0.06f);
            }
            SpawnWaveAnim(targetPos + Vector3.up * 6.8f, targetPos + Vector3.up * 0.65f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(4.6f, 4.6f, 1f), new Vector3(5.2f, 5.2f, 1f), 0.96f, 0f, 30, false, 0.06f, 0.12f);
            SpawnLightningBoltBetween(targetPos + new Vector3(-2.4f, 5.4f, 0f), targetPos + new Vector3(-1.2f, -0.4f, 0f), crimson, 0.34f, 0.68f, 26, 0.14f);
            SpawnLightningBoltBetween(targetPos + new Vector3(2.4f, 5.4f, 0f), targetPos + new Vector3(1.2f, -0.4f, 0f), gold, 0.34f, 0.68f, 26, 0.18f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.32f, 8.0f, 0.72f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.28f, 6.8f, 0.62f);
            ShockwaveRing.Spawn(targetPos, gold, 0.24f, 5.4f, 0.52f);
            ParticleBurst.Spawn(targetPos, crimson, 36, 8.2f, 0.24f);
            ParticleBurst.Spawn(targetPos, ember, 28, 7.4f, 0.22f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦✦ 천하무쌍: 만검강림! ✦✦", crimson, 0.24f);
            GameManager.Instance?.AddShake(0.72f, 0.62f);
        }

        // 15-5a. 만검지존 (영원) 평타: 『만검지존: 흑적사검진』 (전용 무림 사어검×수묵 혈참)
        public static void CastMyriadSwordStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Vector3 start = targetPos - dir * Mathf.Min(2.8f, Mathf.Max(1.2f, dist * 0.7f));

            float[] offs = { -0.58f, -0.20f, 0.20f, 0.58f };
            for (int i = 0; i < offs.Length; i++)
            {
                SpawnWaveAnim(start + perp * offs[i], targetPos + dir * 0.35f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(1.30f, 1.30f, 1f), new Vector3(1.62f, 1.62f, 1f), 0.24f, ang - offs[i] * 22f, 26, false, 0.04f, i * 0.012f);
            }
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.90f, 1.90f, 1f), new Vector3(3.40f, 3.40f, 1f), 0.24f, ang - 90f, 27, false, 0.04f, 0.03f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.16f, 1.75f, 0.28f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.14f, 1.40f, 0.22f);
            ParticleBurst.Spawn(targetPos, crimson, 9, 4.8f, 0.16f);
            ParticleBurst.Spawn(targetPos, gold, 6, 4.2f, 0.14f);
        }

        // 15-5b. 만검지존 (영원) 1스킬: 『만검지존: 적염만검우』 (회전 태극검진 + 10어검 낙하 + 수묵 혈참)
        public static void CastMyriadSwordRain(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");
            Color ember = GameData.Hex("#fb923c");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.4f, 8.6f, 1.12f, 26f, 22, 0f, false);

            for (int i = 0; i < 10; i++)
            {
                Vector3 hit = targetPos + new Vector3(-2.7f + i * 0.60f, Random.Range(-1.15f, 1.15f), 0f);
                Vector3 sky = hit + new Vector3(2.2f, 5.2f, 0f);
                Vector3 dir = (hit - sky).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.1f, 2.1f, 1f), new Vector3(2.5f, 2.5f, 1f), 0.42f, deg, 26, false, 0.05f, i * 0.028f);
                ParticleBurst.Spawn(hit, i % 2 == 0 ? crimson : ember, 6, 4.8f, 0.16f);
            }

            SpawnWaveAnim(targetPos + new Vector3(-1.2f, -0.1f, 0f), targetPos + new Vector3(1.2f, 0.25f, 0f),
                VfxTextureLibrary.InkCrimsonSlash, Color.white,
                new Vector3(3.4f, 3.4f, 1f), new Vector3(5.4f, 5.4f, 1f), 0.48f, -14f, 28, false, 0.06f, 0.10f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.34f, 9.0f, 0.76f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.30f, 7.6f, 0.66f);
            ShockwaveRing.Spawn(targetPos, gold, 0.24f, 6.2f, 0.54f);
            ParticleBurst.Spawn(targetPos, crimson, 36, 8.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, gold, 26, 7.6f, 0.22f);
            SpawnSkillText(targetPos + Vector3.up * 1.95f, "✦✦ 만검지존: 적염만검우! ✦✦", crimson, 0.24f);
            GameManager.Instance?.AddShake(0.76f, 0.66f);
        }

        // 15-5c. 만검지존 (영원) 2스킬: 『만검천벌: 흑적황제검』 (태극검진 + 쌍황금수묵룡 + 12어검 + 거대 무극용검 + 4낙뢰)
        public static void CastMyriadSwordJudgment(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#dc2626");
            Color obsidian = GameData.Hex("#181519");
            Color gold = GameData.Hex("#d97706");
            Color ember = GameData.Hex("#fb923c");

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.14f, 0.02f, 0.03f, 0.64f), 30f, 30f, 0.72f, 0f, 36, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.6f, 10.6f, 1.28f, 22f, 22, 0f, false);

            // Twin soaring golden-ink eastern dragons framing the sovereign blade judgment
            SpawnWaveAnim(targetPos + new Vector3(-5.8f, -0.7f, 0f), targetPos + new Vector3(-0.3f, 0.4f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(3.3f, 3.3f, 1f), new Vector3(4.9f, 4.9f, 1f), 1.00f, 10f, 24, false, 0.08f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.8f, -0.7f, 0f), targetPos + new Vector3(0.3f, 0.4f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(-3.3f, 3.3f, 1f), new Vector3(-4.9f, 4.9f, 1f), 1.00f, -10f, 24, false, 0.08f, 0.02f);

            // 12 radial converging spirit swords
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 5.2f, Mathf.Sin(ang) * 3.8f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.15f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.2f, 2.2f, 1f), new Vector3(2.6f, 2.6f, 1f), 0.50f, deg, 26, false, 0.04f, i * 0.022f);
            }

            // Colossal central plunging WujiDragonBlade + 4 crimson-gold LightningBolts
            SpawnWaveAnim(targetPos + Vector3.up * 7.6f, targetPos + Vector3.up * 0.85f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(5.4f, 5.4f, 1f), new Vector3(6.2f, 6.2f, 1f), 1.12f, 0f, 29, false, 0.06f, 0.14f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 lp = targetPos + new Vector3(-3.3f + i * 2.2f, Random.Range(-0.8f, 0.8f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 5.8f, lp + Vector3.down * 0.6f, i % 2 == 0 ? crimson : gold, 0.38f, 0.74f, 27, 0.16f + i * 0.03f);
            }

            ShockwaveRing.Spawn(targetPos, obsidian, 0.35f, 11.4f, 0.86f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.30f, 9.6f, 0.74f);
            ShockwaveRing.Spawn(targetPos, gold, 0.25f, 7.8f, 0.62f);
            ParticleBurst.Spawn(targetPos, crimson, 44, 9.8f, 0.28f);
            ParticleBurst.Spawn(targetPos, ember, 36, 9.0f, 0.26f);
            SpawnSkillText(targetPos + Vector3.up * 2.05f, "✦✦✦ 만검천벌: 흑적황제검! ✦✦✦", gold, 0.27f);
            GameManager.Instance?.AddShake(0.88f, 0.78f);
        }

        // 15-6a. 귀원검신 (신비) 평타: 『귀원검강: 흑백혈섬』 (전용 무극용검×교차 수묵혈참)
        public static void CastOriginSwordStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color inkBlack = GameData.Hex("#111115");
            Color inkWhite = GameData.Hex("#f1f5f9");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#d97706");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Vector3 start = targetPos - dir * Mathf.Min(2.8f, Mathf.Max(1.2f, dist * 0.7f));

            SpawnWaveAnim(start, targetPos + dir * 0.35f, VfxTextureLibrary.WujiDragonBlade,
                Color.white,
                new Vector3(1.55f, 1.55f, 1f), new Vector3(1.90f, 1.90f, 1f), 0.24f, ang, 26, false, 0.04f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.80f, 1.80f, 1f), new Vector3(3.10f, 3.10f, 1f), 0.24f, ang - 65f, 27, false, 0.04f, 0.02f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(-1.70f, 1.70f, 1f), new Vector3(-2.95f, 2.95f, 1f), 0.24f, ang - 115f, 28, false, 0.04f, 0.04f);

            ShockwaveRing.Spawn(targetPos, inkBlack, 0.16f, 1.85f, 0.28f);
            ShockwaveRing.Spawn(targetPos, inkWhite, 0.14f, 1.55f, 0.24f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.12f, 1.25f, 0.20f);
            ParticleBurst.Spawn(targetPos, inkWhite, 6, 4.6f, 0.15f);
            ParticleBurst.Spawn(targetPos, crimson, 6, 4.4f, 0.15f);
            ParticleBurst.Spawn(targetPos, gold, 3, 3.8f, 0.13f);
        }

        // 15-6b. 귀원검신 (신비) 1스킬: 『귀원검법: 흑백태극참』 (태극검진 + 8어검 + 교차 수묵혈참)
        public static void CastOriginSwordTaiji(Vector3 targetPos)
        {
            Color inkBlack = GameData.Hex("#111115");
            Color inkWhite = GameData.Hex("#f1f5f9");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#d97706");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.4f, 8.8f, 1.08f, 24f, 22, 0f, false);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 5.2f, Mathf.Sin(ang) * 3.8f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.15f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.2f, 2.2f, 1f), new Vector3(2.65f, 2.65f, 1f), 0.46f, deg, 26, false, 0.04f, i * 0.024f);
            }

            // Twin crossing InkCrimsonSlashes framing the Taiji array
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(3.4f, 3.4f, 1f), new Vector3(8.8f, 8.8f, 1f), 0.48f, 28f, 28, false, 0.04f, 0.14f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(-3.2f, 3.2f, 1f), new Vector3(-8.4f, 8.4f, 1f), 0.48f, -28f, 29, false, 0.04f, 0.18f);

            ShockwaveRing.Spawn(targetPos, inkBlack, 0.35f, 9.8f, 0.78f);
            ShockwaveRing.Spawn(targetPos, inkWhite, 0.30f, 8.4f, 0.68f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.26f, 6.8f, 0.56f);
            ParticleBurst.Spawn(targetPos, inkWhite, 30, 8.4f, 0.24f);
            ParticleBurst.Spawn(targetPos, crimson, 30, 8.4f, 0.24f);
            ParticleBurst.Spawn(targetPos, gold, 18, 7.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.95f, "✦✦ 귀원검법: 흑백태극참! ✦✦", inkWhite, 0.25f);
            GameManager.Instance?.AddShake(0.78f, 0.66f);
        }

        // 15-6c. 귀원검신 (신비) 2스킬: 『귀원검역: 쌍룡수묵강림』 (태극검진 + 쌍황금수묵룡 + 12어검 + 거대 무극용검 + 4낙뢰)
        public static void CastOriginSwordEmperor(Vector3 targetPos)
        {
            Color inkBlack = GameData.Hex("#0e0e12");
            Color inkWhite = GameData.Hex("#f1f5f9");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#d97706");

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(inkBlack.r, inkBlack.g, inkBlack.b, 0.72f), 32f, 32f, 0.76f, 0f, 36, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.8f, 11.4f, 1.24f, 22f, 22, 0f, false);

            SpawnWaveAnim(targetPos + new Vector3(-6.0f, -0.7f, 0f), targetPos + new Vector3(-0.3f, 0.4f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(3.5f, 3.5f, 1f), new Vector3(5.2f, 5.2f, 1f), 1.04f, 10f, 24, false, 0.08f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(6.0f, -0.7f, 0f), targetPos + new Vector3(0.3f, 0.4f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(-3.5f, 3.5f, 1f), new Vector3(-5.2f, 5.2f, 1f), 1.04f, -10f, 24, false, 0.08f, 0.02f);

            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 5.6f, Mathf.Sin(ang) * 4.0f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.15f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.4f, 2.4f, 1f), new Vector3(2.85f, 2.85f, 1f), 0.52f, deg, 26, false, 0.04f, i * 0.022f);
            }

            SpawnWaveAnim(targetPos + Vector3.up * 8.0f, targetPos + Vector3.up * 0.9f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(5.8f, 5.8f, 1f), new Vector3(6.6f, 6.6f, 1f), 1.18f, 0f, 29, false, 0.06f, 0.14f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 lp = targetPos + new Vector3(-3.6f + i * 2.4f, Random.Range(-0.8f, 0.8f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.2f, lp + Vector3.down * 0.7f, i % 2 == 0 ? inkWhite : crimson, 0.40f, 0.78f, 27, 0.16f + i * 0.03f);
            }

            ShockwaveRing.Spawn(targetPos, inkWhite, 0.35f, 12.2f, 0.90f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.30f, 10.4f, 0.78f);
            ShockwaveRing.Spawn(targetPos, gold, 0.25f, 8.4f, 0.64f);
            ParticleBurst.Spawn(targetPos, inkWhite, 40, 10.0f, 0.28f);
            ParticleBurst.Spawn(targetPos, crimson, 40, 10.0f, 0.28f);
            SpawnSkillText(targetPos + Vector3.up * 2.10f, "✦✦✦ 귀원검역: 쌍룡수묵강림! ✦✦✦", crimson, 0.27f);
            GameManager.Instance?.AddShake(0.92f, 0.82f);
        }

        // 15-6d. 귀원검신 (신비) 3스킬 (전 맵 초필살기): 『만법귀원: 천지개벽의 일검』 (3막: 태극검진 → 4황금수묵룡·16어검·8낙뢰 → 수묵혈참 십자개벽)
        public static void CastOriginSwordNirvana(Vector3 centerPos)
        {
            Color inkBlack = GameData.Hex("#0a0a0d");
            Color inkWhite = GameData.Hex("#f1f5f9");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#d97706");

            // Act 1: Ink-black cosmos + monumental TaijiSwordArray
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(inkBlack.r, inkBlack.g, inkBlack.b, 0.86f), 34f, 34f, 1.02f, 0f, 39, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 2.4f, 13.8f, 1.34f, 20f, 22, 0f, false);

            // Act 2: 4 corner GoldenInkDragons + 16 meteor spirit swords + 8 alternating ink-white/crimson LightningBolts
            Vector3[] corners = {
                new Vector3(-7.2f, -2.8f, 0f), new Vector3(7.2f, -2.8f, 0f),
                new Vector3(-6.8f,  3.0f, 0f), new Vector3(6.8f,  3.0f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 4.2f : -4.2f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.12f,
                    VfxTextureLibrary.GoldenInkDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.5f, 1f), new Vector3(sx * 1.25f, 5.2f, 1f), 1.14f, tilt, 24 + (i / 2), false, 0.08f, i * 0.035f);
            }
            for (int i = 0; i < 16; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.6f, 6.6f), Random.Range(-3.4f, 3.0f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(-2.6f, 2.6f), 6.2f, 0f);
                Vector3 dir = (hit - sky).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.MurimSpiritSword,
                    Color.white,
                    new Vector3(2.45f, 2.45f, 1f), new Vector3(2.90f, 2.90f, 1f), 0.44f, deg, 27, false, 0.04f, 0.10f + i * 0.024f);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector3 lp = centerPos + new Vector3(-5.6f + i * 1.6f, Random.Range(-2.0f, 2.0f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.4f, lp + Vector3.down * 1.0f, i % 2 == 0 ? inkWhite : crimson, 0.44f, 0.82f, 26, 0.16f + i * 0.03f);
            }

            // Act 3: Colossal full-map crossing InkCrimsonSlash bisection!
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(5.8f, 5.8f, 1f), new Vector3(14.5f, 14.5f, 1f), 0.70f, 26f, 31, false, 0.04f, 0.44f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(-5.5f, 5.5f, 1f), new Vector3(-14.0f, 14.0f, 1f), 0.68f, -26f, 32, false, 0.04f, 0.48f);

            ShockwaveRing.Spawn(centerPos, inkWhite, 0.35f, 15.8f, 1.10f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.30f, 13.6f, 0.98f);
            ShockwaveRing.Spawn(centerPos, gold, 0.25f, 11.2f, 0.84f);
            ParticleBurst.Spawn(centerPos, inkWhite, 56, 11.6f, 0.32f);
            ParticleBurst.Spawn(centerPos, crimson, 56, 11.6f, 0.32f);
            ParticleBurst.Spawn(centerPos, gold, 38, 10.2f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.20f, "✦✦✦✦ 만법귀원: 천지개벽의 일검! ✦✦✦✦", inkWhite, 0.29f);
            GameManager.Instance?.AddShake(1.0f, 0.96f);
        }

        // 15-7a. 무극신검천존 (신성) 평타: 『무극용검: 흑적뇌섬』 (쌍 무극용검×황금뇌전×수묵 혈참)
        public static void CastSupremeWujiStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color obsidian = GameData.Hex("#141216");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#f59e0b");
            Color ivory = GameData.Hex("#f1f5f9");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
            Vector3 start = targetPos - dir * Mathf.Min(3.0f, Mathf.Max(1.2f, dist * 0.72f));

            SpawnWaveAnim(start + perp * 0.30f, targetPos + dir * 0.35f, VfxTextureLibrary.WujiDragonBlade,
                Color.white, new Vector3(1.65f, 1.65f, 1f), new Vector3(2.02f, 2.02f, 1f), 0.24f, ang - 6f, 26, false, 0.04f);
            SpawnWaveAnim(start - perp * 0.30f, targetPos + dir * 0.35f, VfxTextureLibrary.WujiDragonBlade,
                Color.white, new Vector3(1.60f, 1.60f, 1f), new Vector3(1.96f, 1.96f, 1f), 0.24f, ang + 6f, 26, false, 0.04f, 0.02f);
            SpawnLightningBoltBetween(targetPos + Vector3.up * 3.8f, targetPos, gold, 0.28f, 0.42f, 28, 0.02f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(1.90f, 1.90f, 1f), new Vector3(3.45f, 3.45f, 1f), 0.24f, ang - 90f, 27, false, 0.04f, 0.03f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.16f, 1.95f, 0.28f);
            ShockwaveRing.Spawn(targetPos, gold, 0.14f, 1.55f, 0.24f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.12f, 1.25f, 0.20f);
            ParticleBurst.Spawn(targetPos, gold, 7, 4.8f, 0.15f);
            ParticleBurst.Spawn(targetPos, crimson, 7, 4.6f, 0.15f);
            ParticleBurst.Spawn(targetPos, ivory, 4, 4.0f, 0.13f);
        }

        // 15-7b. 무극신검천존 (신성) 1스킬: 『무극신검: 흑적쌍룡참』 (태극검진 + 쌍황금수묵룡 + 8어검 + 쌍낙뢰)
        public static void CastSupremeWujiDragons(Vector3 targetPos)
        {
            Color obsidian = GameData.Hex("#141216");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#f59e0b");
            Color ivory = GameData.Hex("#f1f5f9");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.5f, 8.8f, 1.08f, 24f, 22, 0f, false);
            SpawnWaveAnim(targetPos + new Vector3(-5.6f, -0.6f, 0f), targetPos + new Vector3(-0.3f, 0.5f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(4.8f, 4.8f, 1f), 0.96f, 10f, 24, false, 0.08f);
            SpawnWaveAnim(targetPos + new Vector3(5.6f, -0.6f, 0f), targetPos + new Vector3(0.3f, 0.5f, 0f),
                VfxTextureLibrary.GoldenInkDragon, Color.white,
                new Vector3(-3.2f, 3.2f, 1f), new Vector3(-4.8f, 4.8f, 1f), 0.96f, -10f, 24, false, 0.08f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 d = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                SpawnWaveAnim(targetPos + d * 0.5f, targetPos + d * 6.0f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white, new Vector3(2.25f, 2.25f, 1f), new Vector3(2.70f, 2.70f, 1f), 0.52f, ang * Mathf.Rad2Deg + 90f, 27, false, 0.04f, i * 0.02f);
            }
            SpawnLightningBoltBetween(targetPos + new Vector3(-2.6f, 5.8f, 0f), targetPos + new Vector3(-1.2f, -0.5f, 0f), gold, 0.40f, 0.72f, 28, 0.10f);
            SpawnLightningBoltBetween(targetPos + new Vector3(2.6f, 5.8f, 0f), targetPos + new Vector3(1.2f, -0.5f, 0f), crimson, 0.40f, 0.72f, 28, 0.14f);

            ShockwaveRing.Spawn(targetPos, obsidian, 0.35f, 10.6f, 0.80f);
            ShockwaveRing.Spawn(targetPos, gold, 0.30f, 9.0f, 0.70f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.25f, 7.2f, 0.58f);
            ParticleBurst.Spawn(targetPos, gold, 38, 9.2f, 0.26f);
            ParticleBurst.Spawn(targetPos, crimson, 34, 8.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, ivory, 20, 7.6f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 2.00f, "✦✦ 무극신검: 흑적쌍룡참! ✦✦", gold, 0.26f);
            GameManager.Instance?.AddShake(0.82f, 0.70f);
        }

        // 15-7c. 무극신검천존 (신성) 2스킬: 『천존강림: 용검만뢰진』 (태극검진 + 12어검 + 3연 수묵혈참 + 거대 무극용검 + 6낙뢰)
        public static void CastSupremeWujiEmperor(Vector3 targetPos)
        {
            Color obsidian = GameData.Hex("#0d0b0f");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#f59e0b");
            Color ivory = GameData.Hex("#f1f5f9");

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(obsidian.r, obsidian.g, obsidian.b, 0.74f), 32f, 32f, 0.78f, 0f, 36, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 1.8f, 11.4f, 1.24f, 22f, 22, 0f, false);

            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 outer = targetPos + new Vector3(Mathf.Cos(ang) * 5.8f, Mathf.Sin(ang) * 4.2f, 0f);
                Vector3 dir = (targetPos - outer).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(outer, targetPos + dir * 0.15f, VfxTextureLibrary.MurimSpiritSword,
                    Color.white, new Vector3(2.45f, 2.45f, 1f), new Vector3(2.90f, 2.90f, 1f), 0.50f, deg, 26, false, 0.04f, i * 0.02f);
            }
            float[] sAngs = { -30f, 30f, 0f };
            for (int i = 0; i < 3; i++)
            {
                SpawnWaveAnim(targetPos + new Vector3(-1.0f, -0.2f, 0f), targetPos + new Vector3(1.0f, 0.4f, 0f),
                    VfxTextureLibrary.InkCrimsonSlash, Color.white,
                    new Vector3(3.4f + i * 0.5f, 3.4f + i * 0.5f, 1f), new Vector3(5.6f + i * 0.6f, 5.6f + i * 0.6f, 1f),
                    0.46f, sAngs[i], 27 + i, false, 0.06f, 0.06f + i * 0.05f);
            }
            SpawnWaveAnim(targetPos + Vector3.up * 8.2f, targetPos + Vector3.up * 0.95f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(6.0f, 6.0f, 1f), new Vector3(6.8f, 6.8f, 1f), 1.18f, 0f, 29, false, 0.06f, 0.14f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 lp = targetPos + new Vector3(-4.5f + i * 1.8f, Random.Range(-1.0f, 1.0f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.4f, lp + Vector3.down * 0.8f, i % 2 == 0 ? gold : crimson, 0.42f, 0.80f, 28, 0.14f + i * 0.028f);
            }

            ShockwaveRing.Spawn(targetPos, ivory, 0.35f, 12.6f, 0.92f);
            ShockwaveRing.Spawn(targetPos, gold, 0.30f, 10.8f, 0.80f);
            ShockwaveRing.Spawn(targetPos, crimson, 0.25f, 8.8f, 0.66f);
            ParticleBurst.Spawn(targetPos, gold, 44, 10.2f, 0.28f);
            ParticleBurst.Spawn(targetPos, crimson, 42, 9.8f, 0.28f);
            SpawnSkillText(targetPos + Vector3.up * 2.10f, "✦✦✦ 천존강림: 용검만뢰진! ✦✦✦", crimson, 0.27f);
            GameManager.Instance?.AddShake(0.92f, 0.82f);
        }

        // 15-7d. 무극신검천존 (신성) 3스킬 (전 맵 필살기): 『천존신위: 무극만검천벌』
        public static void CastSupremeWujiHeaven(Vector3 centerPos)
        {
            Color obsidian = GameData.Hex("#09080b");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#f59e0b");
            Color ivory = GameData.Hex("#f1f5f9");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(obsidian.r, obsidian.g, obsidian.b, 0.86f), 34f, 34f, 1.02f, 0f, 39, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 2.4f, 14.0f, 1.34f, 20f, 22, 0f, false);

            Vector3[] corners = {
                new Vector3(-7.4f, -2.9f, 0f), new Vector3(7.4f, -2.9f, 0f),
                new Vector3(-7.0f,  3.1f, 0f), new Vector3(7.0f,  3.1f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 4.4f : -4.4f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.12f,
                    VfxTextureLibrary.GoldenInkDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.6f, 1f), new Vector3(sx * 1.25f, 5.4f, 1f), 1.16f, tilt, 24 + (i / 2), false, 0.08f, i * 0.032f);
            }
            for (int i = 0; i < 16; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.8f, 6.8f), Random.Range(-3.4f, 3.0f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(-2.6f, 2.6f), 6.2f, 0f);
                Vector3 dir = (hit - sky).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.MurimSpiritSword,
                    Color.white, new Vector3(2.55f, 2.55f, 1f), new Vector3(3.00f, 3.00f, 1f), 0.44f, deg, 27, false, 0.04f, 0.10f + i * 0.022f);
            }
            for (int i = 0; i < 10; i++)
            {
                Vector3 lp = centerPos + new Vector3(-6.3f + i * 1.4f, Random.Range(-2.0f, 2.0f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.4f, lp + Vector3.down * 1.0f, i % 2 == 0 ? gold : crimson, 0.44f, 0.84f, 28, 0.14f + i * 0.026f);
            }

            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(6.2f, 6.2f, 1f), new Vector3(15.0f, 15.0f, 1f), 0.72f, 0f, 30, false, 0.04f, 0.42f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(5.6f, 5.6f, 1f), new Vector3(14.2f, 14.2f, 1f), 0.68f, 24f, 31, false, 0.04f, 0.46f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(-5.2f, 5.2f, 1f), new Vector3(-13.8f, 13.8f, 1f), 0.64f, -24f, 32, false, 0.04f, 0.50f);

            ShockwaveRing.Spawn(centerPos, ivory, 0.35f, 16.0f, 1.12f);
            ShockwaveRing.Spawn(centerPos, gold, 0.30f, 13.8f, 1.00f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.25f, 11.4f, 0.86f);
            ParticleBurst.Spawn(centerPos, gold, 56, 11.8f, 0.32f);
            ParticleBurst.Spawn(centerPos, crimson, 56, 11.6f, 0.32f);
            ParticleBurst.Spawn(centerPos, ivory, 42, 10.4f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.20f, "✦✦✦✦ 천존신위: 무극만검천벌! ✦✦✦✦", gold, 0.29f);
            GameManager.Instance?.AddShake(1.0f, 0.96f);
        }

        // 15-7e. 무극신검천존 (신성) 4스킬 (규격 외 절대궁극기): 『절대무극: 천지창조·신검개벽』
        public static void CastSupremeWujiAbsolute(Vector3 centerPos)
        {
            Color obsidian = GameData.Hex("#070609");
            Color crimson = GameData.Hex("#dc2626");
            Color gold = GameData.Hex("#f59e0b");
            Color ivory = GameData.Hex("#f1f5f9");

            // Act 1: Obsidian blackout + monumental TaijiSwordArray
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(obsidian.r, obsidian.g, obsidian.b, 0.90f), 36f, 36f, 1.18f, 0f, 40, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.TaijiSwordArray, Color.white, 2.8f, 15.0f, 1.42f, 22f, 22, 0f, false);

            // Act 2: 4 roaring GoldenInkDragons + 20 meteor spirit swords + 12 crackling LightningBolts + 3 InkCrimsonSlashes
            Vector3[] corners = {
                new Vector3(-7.6f, -3.1f, 0f), new Vector3(7.6f, -3.1f, 0f),
                new Vector3(-7.2f,  3.3f, 0f), new Vector3(7.2f,  3.3f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 4.8f : -4.8f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.10f,
                    VfxTextureLibrary.GoldenInkDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.8f, 1f), new Vector3(sx * 1.25f, 5.8f, 1f), 1.22f, tilt, 24 + (i / 2), false, 0.08f, 0.10f + i * 0.03f);
            }
            for (int i = 0; i < 20; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-7.0f, 7.0f), Random.Range(-3.5f, 3.1f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(-2.8f, 2.8f), 6.4f, 0f);
                Vector3 dir = (hit - sky).normalized;
                float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.MurimSpiritSword,
                    Color.white, new Vector3(2.65f, 2.65f, 1f), new Vector3(3.15f, 3.15f, 1f), 0.44f, deg, 27, false, 0.04f, 0.12f + i * 0.02f);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector3 lp = centerPos + new Vector3(-6.6f + i * 1.2f, Random.Range(-2.2f, 2.2f), 0f);
                Color lc = (i % 3 == 0) ? gold : (i % 3 == 1 ? crimson : ivory);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.8f, lp + Vector3.down * 1.2f, lc, 0.46f, 0.88f, 28, 0.16f + i * 0.024f);
            }
            float[] sAngs = { -32f, 32f, 0f };
            for (int i = 0; i < 3; i++)
            {
                SpawnWaveAnim(centerPos + new Vector3(-1.4f, -0.3f, 0f), centerPos + new Vector3(1.4f, 0.4f, 0f),
                    VfxTextureLibrary.InkCrimsonSlash, Color.white,
                    new Vector3(4.2f + i * 0.6f, 4.2f + i * 0.6f, 1f), new Vector3(6.8f + i * 0.8f, 6.8f + i * 0.8f, 1f),
                    0.50f, sAngs[i], 29, false, 0.05f, 0.28f + i * 0.05f);
            }

            // Act 3: Colossal central plunging WujiDragonBlade + 3-axis full-map InkCrimsonSlash!
            SpawnWaveAnim(centerPos + Vector3.up * 8.8f, centerPos + Vector3.up * 1.0f,
                VfxTextureLibrary.WujiDragonBlade, Color.white,
                new Vector3(7.0f, 7.0f, 1f), new Vector3(7.8f, 7.8f, 1f), 1.38f, 0f, 31, false, 0.05f, 0.36f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(6.6f, 6.6f, 1f), new Vector3(16.0f, 16.0f, 1f), 0.74f, 0f, 32, false, 0.04f, 0.48f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(6.0f, 6.0f, 1f), new Vector3(15.2f, 15.2f, 1f), 0.70f, 24f, 33, false, 0.04f, 0.52f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.InkCrimsonSlash,
                Color.white,
                new Vector3(-5.6f, 5.6f, 1f), new Vector3(-14.8f, 14.8f, 1f), 0.66f, -24f, 34, false, 0.04f, 0.56f);

            ShockwaveRing.Spawn(centerPos, ivory, 0.35f, 16.8f, 1.16f);
            ShockwaveRing.Spawn(centerPos, gold, 0.30f, 14.4f, 1.02f);
            ShockwaveRing.Spawn(centerPos, crimson, 0.25f, 12.0f, 0.88f);
            ParticleBurst.Spawn(centerPos, gold, 62, 12.2f, 0.34f);
            ParticleBurst.Spawn(centerPos, crimson, 62, 12.0f, 0.34f);
            ParticleBurst.Spawn(centerPos, ivory, 48, 10.8f, 0.30f);
            SpawnSkillText(centerPos + Vector3.up * 2.25f, "✦✦✦✦ 절대무극: 천지창조·신검개벽! ✦✦✦✦", crimson, 0.30f);
            GameManager.Instance?.AddShake(1.0f, 1.0f);
        }

        // 16. 동결의 성녀 (초월) 스킬: 『빙결성가: 영원한 눈꽃』 (전용 VFX)
        public static void CastFrostSaint(Vector3 targetPos)
        {
            Color ice = GameData.Hex("#bae6fd");
            Color cyan = GameData.Hex("#38bdf8");
            Color pale = GameData.Hex("#e0f2fe");
            Color white = Color.white;

            // Towering full-color SnowflakeCrest mandala
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.1f, 5.8f, 1.05f, 24f, 23, 0f, false);

            // Radiant harmonic hymn ripples expanding outward
            ShockwaveRing.Spawn(targetPos, ice, 0.3f, 5.2f, 0.62f);
            ShockwaveRing.Spawn(targetPos, white, 0.2f, 3.8f, 0.48f);

            // 6 faceted FrostCrystal prisms slamming down in a hexagonal ring!
            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 1.85f, Mathf.Sin(ang) * 1.35f, 0f);
                float tilt = -Mathf.Cos(ang) * 12f;
                float delay = i * 0.04f;
                SpawnWaveAnim(hit + Vector3.up * 4.4f, hit + Vector3.up * 0.15f, VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(1.45f, 1.45f, 1f), new Vector3(1.62f, 1.62f, 1f), 0.70f, tilt, 26, false, 0.06f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.2f, hit + Vector3.down * 0.2f, VfxTextureLibrary.GlowRing,
                    new Color(cyan.r, cyan.g, cyan.b, 0.82f),
                    new Vector3(0.3f, 0.14f, 1f), new Vector3(1.9f, 0.8f, 1f), 0.34f, 0f, 22, true, 0.05f, delay + 0.09f);
                ParticleBurst.Spawn(hit, pale, 6, 3.8f, 0.15f);
            }

            // Central grand FrostCrystal descending softly
            SpawnWaveAnim(targetPos + Vector3.up * 5.2f, targetPos + Vector3.up * 0.35f, VfxTextureLibrary.FrostCrystal,
                Color.white,
                new Vector3(2.35f, 2.35f, 1f), new Vector3(2.65f, 2.65f, 1f), 0.94f, 0f, 27, false, 0.08f, 0.06f);

            ParticleBurst.Spawn(targetPos, ice, 22, 5.4f, 0.20f);
            ParticleBurst.Spawn(targetPos, white, 14, 4.6f, 0.16f);
            SpawnSkillText(targetPos + Vector3.up * 1.45f, "❄ 빙결성가: 영원한 눈꽃!", pale, 0.20f);
            GameManager.Instance?.AddShake(0.34f, 0.38f);
        }

        // 17. 영빙의 성녀 (불멸) 스킬: 『영빙성가: 절대영도의 성검』 (전용 VFX)
        public static void CastEternalFrostSaint(Vector3 targetPos)
        {
            Color glacier = GameData.Hex("#0284c7");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            // Majestic full-color spread angel wings unfolding behind the impact
            SpawnWaveAnim(targetPos + Vector3.up * 0.35f, targetPos + Vector3.up * 0.85f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(6.2f, 6.2f, 1f), 1.04f, 0f, 22, false, 0.14f);

            // Royal full-color SnowflakeCrest
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.3f, 7.0f, 1.16f, 24f, 24, 0f, false);

            // 8 faceted FrostCrystal prisms slamming down in an octagonal sanctuary
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.45f, Mathf.Sin(ang) * 1.75f, 0f);
                float tilt = -Mathf.Cos(ang) * 14f;
                float delay = i * 0.032f;
                SpawnWaveAnim(hit + Vector3.up * 5.0f, hit + Vector3.up * 0.2f, VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(1.55f, 1.55f, 1f), new Vector3(1.75f, 1.75f, 1f), 0.80f, tilt, 26, false, 0.06f, delay);
                SpawnWaveAnim(hit + Vector3.down * 0.22f, hit + Vector3.down * 0.22f, VfxTextureLibrary.GlowRing,
                    new Color(ice.r, ice.g, ice.b, 0.82f),
                    new Vector3(0.32f, 0.14f, 1f), new Vector3(2.2f, 0.95f, 1f), 0.36f, 0f, 22, true, 0.05f, delay + 0.08f);
                ParticleBurst.Spawn(hit, pale, 6, 4.2f, 0.15f);
            }

            // Colossal Angelic FrostGreatsword plunging down through the heart of the blizzard!
            SpawnWaveAnim(targetPos + Vector3.up * 6.8f, targetPos + Vector3.up * 0.85f, VfxTextureLibrary.FrostGreatsword,
                Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(4.6f, 4.6f, 1f), 1.08f, 0f, 28, false, 0.06f, 0.06f);

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 6.8f, 0.68f);
            ShockwaveRing.Spawn(targetPos, ice, 0.30f, 5.8f, 0.60f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.25f, 4.6f, 0.50f);
            ParticleBurst.Spawn(targetPos, pale, 28, 6.6f, 0.22f);
            ParticleBurst.Spawn(targetPos, cyan, 22, 6.0f, 0.20f);
            ParticleBurst.Spawn(targetPos, white, 18, 5.4f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✧ 영빙성가: 절대영도의 성검!", pale, 0.22f);
            GameManager.Instance?.AddShake(0.46f, 0.44f);
        }

        // 18-1. 절대영도의 아리아 (영원) 1스킬: 『절대영도: 얼음연꽃의 협주곡』 (전용 VFX)
        public static void CastAriaSymphony(Vector3 targetPos)
        {
            Color glacier = GameData.Hex("#0284c7");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            // Blooming crystalline IceLotus + full-color SnowflakeCrest
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.0f, 6.4f, 1.08f, 16f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 0.9f, 6.0f, 1.02f, -24f, 24, 0f, false);

            // Spread crystalline angel wings unfolding gracefully behind the symphony
            SpawnWaveAnim(targetPos + Vector3.up * 0.45f, targetPos + Vector3.up * 1.05f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(6.8f, 6.8f, 1f), 0.98f, 0f, 21, false, 0.14f);

            // 8 faceted FrostCrystals erupting in a symphonic ring
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.3f, Mathf.Sin(ang) * 1.65f, 0f);
                float tilt = -Mathf.Cos(ang) * 14f;
                float delay = i * 0.03f;
                SpawnWaveAnim(hit + Vector3.up * 4.8f, hit + Vector3.up * 0.2f, VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(1.50f, 1.50f, 1f), new Vector3(1.70f, 1.70f, 1f), 0.76f, tilt, 25, false, 0.06f, delay);
                ParticleBurst.Spawn(hit, pale, 6, 4.2f, 0.15f);
            }

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 6.2f, 0.62f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.25f, 4.8f, 0.50f);
            ParticleBurst.Spawn(targetPos, pale, 24, 6.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 절대영도: 얼음연꽃의 협주곡!", pale, 0.22f);
            GameManager.Instance?.AddShake(0.46f, 0.44f);
        }

        // 18-2. 절대영도의 아리아 (영원) 2스킬: 『절대영도: 종막의 아리아』 (전용 VFX)
        public static void CastAriaAbsoluteZero(Vector3 targetPos)
        {
            Color glacier = GameData.Hex("#0284c7");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            // Subtle frost-white screen illumination flash
            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.84f, 0.95f, 1f, 0.38f), 26f, 26f, 0.44f, 0f, 34, 0f, false);

            // Triple blooming monumental IceLotus + Triple SnowflakeCrest
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.4f, 9.2f, 1.28f, 14f, 22, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.3f, 8.2f, 1.22f, -26f, 24, 0f, false);

            // Colossal full-color celestial angel wings unfolding behind the final aria
            SpawnWaveAnim(targetPos + Vector3.up * 0.55f, targetPos + Vector3.up * 1.35f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(8.8f, 8.8f, 1f), 1.18f, 0f, 20, false, 0.14f);

            // 8 radial FrostGreatswords exploding outward like frozen rays!
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(targetPos + dir * 0.5f, targetPos + dir * 5.4f, VfxTextureLibrary.FrostGreatsword,
                    Color.white,
                    new Vector3(1.85f, 1.85f, 1f), new Vector3(2.25f, 2.25f, 1f), 0.60f, deg, 26, false, 0.06f, 0.10f);
            }

            // Colossal central FrostGreatsword plunging down!
            SpawnWaveAnim(targetPos + Vector3.up * 7.4f, targetPos + Vector3.up * 0.9f, VfxTextureLibrary.FrostGreatsword,
                Color.white,
                new Vector3(5.0f, 5.0f, 1f), new Vector3(5.5f, 5.5f, 1f), 1.14f, 0f, 29, false, 0.06f, 0.08f);

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 8.6f, 0.74f);
            ShockwaveRing.Spawn(targetPos, ice, 0.30f, 7.2f, 0.64f);
            ShockwaveRing.Spawn(targetPos, glacier, 0.25f, 5.8f, 0.54f);
            ParticleBurst.Spawn(targetPos, pale, 36, 8.4f, 0.26f);
            ParticleBurst.Spawn(targetPos, cyan, 30, 7.6f, 0.24f);
            ParticleBurst.Spawn(targetPos, white, 24, 6.8f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦✦ 절대영도: 종막의 아리아! ✦✦", pale, 0.25f);
            GameManager.Instance?.AddShake(0.68f, 0.62f);
        }

        // 19-1. 성가영빙의 아리아 (신비) 1스킬: 『성가영빙: 천상하프의 울림』 (전용 VFX)
        public static void CastHymnAriaCrest(Vector3 targetPos)
        {
            Color mystic = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarHarpEmblem, Color.white, 1.1f, 6.8f, 1.10f, 0f, 24, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.0f, 6.8f, 1.08f, 20f, 22, 0f, false);

            // Spread crystalline angel wings fanning softly
            SpawnWaveAnim(targetPos + Vector3.up * 0.5f, targetPos + Vector3.up * 1.15f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(2.6f, 2.6f, 1f), new Vector3(7.4f, 7.4f, 1f), 1.02f, 0f, 21, false, 0.14f);

            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.5f, Mathf.Sin(ang) * 1.8f, 0f);
                SpawnWaveAnim(hit + Vector3.up * 5.0f, hit + Vector3.up * 0.25f, VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(1.62f, 1.62f, 1f), new Vector3(1.82f, 1.82f, 1f), 0.80f, -Mathf.Cos(ang) * 14f, 25, false, 0.06f, i * 0.032f);
                ParticleBurst.Spawn(hit, pale, 6, 4.4f, 0.16f);
            }

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 7.2f, 0.66f);
            ShockwaveRing.Spawn(targetPos, mystic, 0.28f, 5.8f, 0.56f);
            ParticleBurst.Spawn(targetPos, pale, 26, 6.8f, 0.22f);
            SpawnSkillText(targetPos + Vector3.up * 1.75f, "✦ 성가영빙: 천상하프의 울림!", pale, 0.23f);
            GameManager.Instance?.AddShake(0.50f, 0.46f);
        }

        // 19-2. 성가영빙의 아리아 (신비) 2스킬: 『성가영빙: 영원빙결의 레퀴엠』 (전용 VFX)
        public static void CastHymnAriaRequiem(Vector3 targetPos)
        {
            Color mystic = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.StarHarpEmblem, Color.white, 1.4f, 9.2f, 1.24f, 8f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.2f, 8.6f, 1.20f, 22f, 24, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.0f, 7.2f, 1.10f, -26f, 25, 0f, false);

            // 10 radial FrostGreatswords bursting outward like a crystal choir!
            for (int i = 0; i < 10; i++)
            {
                float ang = i * (Mathf.PI * 2f / 10f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                float deg = ang * Mathf.Rad2Deg + 90f;
                Color c = (i % 2 == 0) ? white : (i % 3 == 0 ? mystic : cyan);
                SpawnWaveAnim(targetPos + dir * 0.6f, targetPos + dir * 6.0f, VfxTextureLibrary.FrostGreatsword,
                    Color.white,
                    new Vector3(1.90f, 1.90f, 1f), new Vector3(2.35f, 2.35f, 1f), 0.62f, deg, 26, false, 0.06f, 0.08f);
            }

            // Colossal central FrostGreatsword plunging down
            SpawnWaveAnim(targetPos + Vector3.up * 7.6f, targetPos + Vector3.up * 1.0f, VfxTextureLibrary.FrostGreatsword,
                Color.white,
                new Vector3(5.2f, 5.2f, 1f), new Vector3(5.8f, 5.8f, 1f), 1.16f, 0f, 29, false, 0.06f, 0.08f);

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 9.6f, 0.78f);
            ShockwaveRing.Spawn(targetPos, mystic, 0.30f, 8.2f, 0.68f);
            ShockwaveRing.Spawn(targetPos, ice, 0.25f, 6.6f, 0.56f);
            ParticleBurst.Spawn(targetPos, pale, 36, 8.8f, 0.26f);
            ParticleBurst.Spawn(targetPos, mystic, 24, 7.8f, 0.24f);
            SpawnSkillText(targetPos + Vector3.up * 1.9f, "✦✦ 성가영빙: 영원빙결의 레퀴엠! ✦✦", pale, 0.25f);
            GameManager.Instance?.AddShake(0.68f, 0.62f);
        }

        // 19-3. 성가영빙의 아리아 (신비) 3스킬(초필살기): 『성가영빙: 창세만빙의 대합창』 (전 맵, 전용 VFX)
        public static void CastHymnAriaFinale(Vector3 centerPos)
        {
            Color mystic = GameData.Hex("#e879f9");
            Color cyan = GameData.Hex("#38bdf8");
            Color ice = GameData.Hex("#bae6fd");
            Color pale = GameData.Hex("#f0f9ff");
            Color white = Color.white;

            // Radiant ice-pastel illumination across the entire battlefield
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.88f, 0.95f, 1f, 0.64f), 28f, 28f, 0.58f, 0f, 36, 0f, false);

            // Monumental full-color StarHarpEmblem + IceLotus + SnowflakeCrest layered cathedral
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarHarpEmblem, Color.white, 1.6f, 12.2f, 1.50f, 6f, 23, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.IceLotus, Color.white, 1.4f, 11.4f, 1.44f, 18f, 24, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.2f, 10.2f, 1.38f, -22f, 25, 0f, false);

            // Colossal crystal wings unfolding across the whole map
            SpawnWaveAnim(centerPos + Vector3.up * 0.7f, centerPos + Vector3.up * 1.6f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(4.0f, 4.0f, 1f), new Vector3(11.6f, 11.6f, 1f), 1.38f, 0f, 20, false, 0.14f);

            // 14 alternating FrostCrystals & FrostGreatswords raining down across every lane!
            for (int i = 0; i < 14; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-5.8f, 5.8f), Random.Range(-3.4f, 3.4f), 0f);
                float tilt = Random.Range(-16f, 16f);
                float delay = i * 0.026f;
                float s = Random.Range(1.75f, 2.55f);
                bool isSword = (i % 2 == 0);
                Color col = (i % 3 == 0) ? white : (i % 3 == 1 ? ice : mystic);
                SpawnWaveAnim(hit + Vector3.up * 6.0f, hit + Vector3.up * 0.45f,
                    isSword ? VfxTextureLibrary.FrostGreatsword : VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(s * 1.12f, s * 1.12f, 1f), new Vector3(s * 1.20f, s * 1.20f, 1f), 0.80f, tilt, 27, false, 0.06f, delay);
                ParticleBurst.Spawn(hit, col, 6, 4.4f, 0.16f);
            }

            ShockwaveRing.Spawn(centerPos, white, 0.35f, 13.0f, 0.96f);
            ShockwaveRing.Spawn(centerPos, ice, 0.30f, 11.2f, 0.86f);
            ShockwaveRing.Spawn(centerPos, mystic, 0.25f, 9.4f, 0.76f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.20f, 7.6f, 0.64f);
            ParticleBurst.Spawn(centerPos, pale, 44, 9.8f, 0.28f);
            ParticleBurst.Spawn(centerPos, mystic, 34, 8.8f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.9f, "✦✦✦ 성가영빙: 창세만빙의 대합창! ✦✦✦", pale, 0.27f);
            GameManager.Instance?.AddShake(0.86f, 0.78f);
        }

        // 20-1. 겨울과 꿈의 아리아 (신성) 1스킬: 『몽환빙결: 월광의 세레나데』 (전용 VFX)
        public static void CastWinterDreamMoon(Vector3 targetPos)
        {
            Color aurora = GameData.Hex("#c4b5fd");
            Color cyan = GameData.Hex("#67e8f9");
            Color mint = GameData.Hex("#99f6e4");
            Color pearl = GameData.Hex("#f5f3ff");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MoonPhaseHalo, Color.white, 1.2f, 7.6f, 1.14f, 16f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MoonPhaseHalo, new Color(1f, 1f, 1f, 0.65f), 0.9f, 5.8f, 1.02f, -24f, 24, 22f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.1f, 7.0f, 1.06f, 18f, 22, 0f, false);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 end = targetPos + new Vector3(Mathf.Cos(ang) * 4.4f, Mathf.Sin(ang) * 3.1f, 0f);
                SpawnWaveAnim(targetPos, end, VfxTextureLibrary.DreamButterfly, Color.white,
                    new Vector3(0.75f, 0.75f, 1f), new Vector3(1.38f, 1.38f, 1f), 0.88f, ang * Mathf.Rad2Deg - 90f, 26, false, 0.08f, i * 0.03f);
            }
            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 hit = targetPos + new Vector3(Mathf.Cos(ang) * 2.6f, Mathf.Sin(ang) * 1.9f, 0f);
                SpawnWaveAnim(hit + Vector3.up * 5.2f, hit + Vector3.up * 0.2f, VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(1.65f, 1.65f, 1f), new Vector3(1.85f, 1.85f, 1f), 0.82f, -Mathf.Cos(ang) * 14f, 25, false, 0.06f, i * 0.032f);
            }

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 8.2f, 0.72f);
            ShockwaveRing.Spawn(targetPos, aurora, 0.28f, 6.8f, 0.62f);
            ParticleBurst.Spawn(targetPos, cyan, 26, 7.2f, 0.22f);
            ParticleBurst.Spawn(targetPos, aurora, 22, 6.6f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.75f, "✦ 몽환빙결: 월광의 세레나데!", pearl, 0.23f);
            GameManager.Instance?.AddShake(0.54f, 0.50f);
        }

        // 20-2. 겨울과 꿈의 아리아 (신성) 2스킬: 『몽환빙결: 오로라의 날개』 (원형: 설백·빙하 청록·페리윙클·월광 남색, 금칠 제거)
        public static void CastWinterDreamBlossom(Vector3 targetPos)
        {
            Color aurora = GameData.Hex("#c4b5fd");
            Color periwinkle = GameData.Hex("#818cf8");
            Color cyan = GameData.Hex("#67e8f9");
            Color mint = GameData.Hex("#99f6e4");
            Color slate = GameData.Hex("#334155");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MoonPhaseHalo, Color.white, 1.4f, 9.8f, 1.28f, 16f, 23, 0f, false);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.IceLotus, Color.white, 1.3f, 9.2f, 1.22f, 20f, 24, 0f, false);

            SpawnWaveAnim(targetPos + Vector3.up * 0.55f, targetPos + Vector3.up * 1.4f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(9.0f, 9.0f, 1f), 1.16f, 0f, 21, false, 0.14f);

            for (int i = 0; i < 10; i++)
            {
                float ang = i * (Mathf.PI * 2f / 10f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                Color c = (i % 3 == 0) ? periwinkle : (i % 3 == 1 ? cyan : aurora);
                SpawnWaveAnim(targetPos + dir * 0.6f, targetPos + dir * 6.4f, VfxTextureLibrary.FrostGreatsword,
                    Color.white,
                    new Vector3(1.95f, 1.95f, 1f), new Vector3(2.40f, 2.40f, 1f), 0.62f, ang * Mathf.Rad2Deg + 90f, 26, false, 0.06f, 0.06f);
                SpawnWaveAnim(targetPos, targetPos + dir * 5.2f, VfxTextureLibrary.DreamButterfly,
                    Color.white,
                    new Vector3(0.80f, 0.80f, 1f), new Vector3(1.48f, 1.48f, 1f), 1.00f, ang * Mathf.Rad2Deg - 90f, 27, false, 0.08f, 0.08f);
            }

            ShockwaveRing.Spawn(targetPos, white, 0.35f, 10.6f, 0.82f);
            ShockwaveRing.Spawn(targetPos, aurora, 0.30f, 9.0f, 0.72f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.25f, 7.2f, 0.60f);
            ParticleBurst.Spawn(targetPos, cyan, 36, 9.2f, 0.26f);
            ParticleBurst.Spawn(targetPos, mint, 28, 8.4f, 0.24f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦✦ 몽환빙결: 오로라의 날개! ✦✦", cyan, 0.25f);
            GameManager.Instance?.AddShake(0.66f, 0.60f);
        }

        // 20-3. 겨울과 꿈의 아리아 (신성) 3스킬(초필살기): 『몽환빙결: 만월만빙의 성가대』 (원형: 설백·빙하 청록·페리윙클·월광 남색)
        public static void CastWinterDreamChoir(Vector3 centerPos)
        {
            Color aurora = GameData.Hex("#c4b5fd");
            Color periwinkle = GameData.Hex("#818cf8");
            Color cyan = GameData.Hex("#67e8f9");
            Color mint = GameData.Hex("#99f6e4");
            Color white = Color.white;

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.10f, 0.16f, 0.34f, 0.56f), 28f, 28f, 0.56f, 0f, 36, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MoonPhaseHalo, Color.white, 1.6f, 12.6f, 1.48f, 14f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarHarpEmblem, Color.white, 1.4f, 10.8f, 1.40f, -10f, 23, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.IceLotus, Color.white, 1.3f, 11.4f, 1.42f, 18f, 24, 0f, false);

            for (int i = 0; i < 16; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.0f, 6.0f), Random.Range(-3.5f, 3.5f), 0f);
                float delay = i * 0.024f;
                float s = Random.Range(1.8f, 2.65f);
                bool isSword = (i % 2 == 0);
                Color col = (i % 3 == 0) ? white : (i % 3 == 1 ? cyan : aurora);
                SpawnWaveAnim(hit + Vector3.up * 6.2f, hit + Vector3.up * 0.45f,
                    isSword ? VfxTextureLibrary.FrostGreatsword : VfxTextureLibrary.FrostCrystal,
                    Color.white,
                    new Vector3(s * 1.12f, s * 1.12f, 1f), new Vector3(s * 1.20f, s * 1.20f, 1f), 0.82f, Random.Range(-16f, 16f), 27, false, 0.06f, delay);
            }
            for (int i = 0; i < 12; i++)
            {
                float ang = i * (Mathf.PI * 2f / 12f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 7.6f, Mathf.Sin(ang) * 4.8f, 0f);
                SpawnWaveAnim(centerPos, end, VfxTextureLibrary.DreamButterfly,
                    Color.white,
                    new Vector3(0.92f, 0.92f, 1f), new Vector3(1.62f, 1.62f, 1f), 1.15f, ang * Mathf.Rad2Deg - 90f, 28, false, 0.08f, i * 0.03f);
            }

            ShockwaveRing.Spawn(centerPos, white, 0.35f, 13.6f, 0.98f);
            ShockwaveRing.Spawn(centerPos, aurora, 0.30f, 11.8f, 0.88f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.25f, 9.8f, 0.76f);
            ParticleBurst.Spawn(centerPos, cyan, 42, 9.8f, 0.28f);
            ParticleBurst.Spawn(centerPos, aurora, 36, 9.0f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.85f, "✦✦✦ 몽환빙결: 만월만빙의 성가대! ✦✦✦", aurora, 0.27f);
            GameManager.Instance?.AddShake(0.84f, 0.78f);
        }

        // 20-4. 겨울과 꿈의 아리아 (신성) 4스킬 궁극기: 『절대몽환: 겨울과 꿈의 영원』 (원형: 설백·빙하 청록·페리윙클·월광 남색)
        public static void CastWinterDreamEternal(Vector3 centerPos)
        {
            Color aurora = GameData.Hex("#c4b5fd");
            Color periwinkle = GameData.Hex("#818cf8");
            Color cyan = GameData.Hex("#67e8f9");
            Color mint = GameData.Hex("#99f6e4");
            Color midnight = GameData.Hex("#1e3a8a");
            Color white = Color.white;

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.08f, 0.14f, 0.30f, 0.72f), 30f, 30f, 0.78f, 0f, 38, 0f, false);

            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MoonPhaseHalo, Color.white, 1.8f, 14.0f, 1.72f, 12f, 22, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.MoonPhaseHalo, new Color(1f, 1f, 1f, 0.62f), 1.2f, 10.6f, 1.50f, -20f, 23, 22f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.StarHarpEmblem, Color.white, 1.6f, 12.2f, 1.62f, -12f, 24, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.IceLotus, Color.white, 1.3f, 12.8f, 1.58f, 16f, 25, 0f, false);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SnowflakeCrest, Color.white, 1.2f, 10.6f, 1.46f, -26f, 26, 0f, false);

            SpawnWaveAnim(centerPos + Vector3.up * 0.8f, centerPos + Vector3.up * 1.8f,
                VfxTextureLibrary.AngelWing, Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(12.6f, 12.6f, 1f), 1.48f, 0f, 20, false, 0.14f);

            SpawnWaveAnim(centerPos + Vector3.up * 8.2f, centerPos + Vector3.up * 1.3f, VfxTextureLibrary.FrostGreatsword,
                Color.white,
                new Vector3(5.8f, 5.8f, 1f), new Vector3(6.4f, 6.4f, 1f), 1.40f, 0f, 29, false, 0.06f, 0.10f);

            for (int i = 0; i < 16; i++)
            {
                float ang = i * (Mathf.PI * 2f / 16f);
                Vector3 end = centerPos + new Vector3(Mathf.Cos(ang) * 8.6f, Mathf.Sin(ang) * 5.6f, 0f);
                SpawnWaveAnim(centerPos, end, VfxTextureLibrary.DreamButterfly, Color.white,
                    new Vector3(1.05f, 1.05f, 1f), new Vector3(1.85f, 1.85f, 1f), 1.32f, ang * Mathf.Rad2Deg - 90f, 30, false, 0.08f, i * 0.025f);
            }

            ShockwaveRing.Spawn(centerPos, white, 0.35f, 14.8f, 1.10f);
            ShockwaveRing.Spawn(centerPos, periwinkle, 0.30f, 12.8f, 0.98f);
            ShockwaveRing.Spawn(centerPos, aurora, 0.25f, 10.6f, 0.86f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.20f, 8.4f, 0.72f);
            ParticleBurst.Spawn(centerPos, white, 50, 10.8f, 0.30f);
            ParticleBurst.Spawn(centerPos, aurora, 44, 9.8f, 0.28f);
            ParticleBurst.Spawn(centerPos, cyan, 38, 9.2f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 2.0f, "✦✦✦✦ 절대몽환: 겨울과 꿈의 영원! ✦✦✦✦", cyan, 0.28f);
            GameManager.Instance?.AddShake(1.0f, 0.92f);
        }

        // 21-0. 종언의 아즈라엘 (영원) 평타: 『종언의 공간균열』 (나노바나나 VFX 적용)
        public static void CastAzraelStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#f43f5e");
            Vector3 dir = targetPos - fromPos;
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(1.8f, 1.8f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.24f, baseAng + 28f, 27, false, 0.04f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.VoidScytheSlash,
                new Color(1f, 0.86f, 0.90f, 0.95f),
                new Vector3(-1.05f, 1.05f, 1f), new Vector3(-1.65f, 1.65f, 1f), 0.22f, baseAng - 20f, 26, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos + new Vector3(Random.Range(-0.75f, 0.75f), -0.6f, 0f),
                VfxTextureLibrary.ObsidianFeather, new Color(1f, 0.78f, 0.82f, 0.95f),
                new Vector3(0.45f, 0.45f, 1f), new Vector3(0.68f, 0.68f, 1f), 0.36f, Random.Range(-35f, 35f), 25, false, 0.06f);
            ParticleBurst.Spawn(targetPos, crimson, 5, 4.0f, 0.13f);
        }

        // 21-1. 종언의 아즈라엘 (영원) 1스킬: 『종언의 초침: X자 영혼절단』 (나노바나나 VFX)
        public static void CastAzraelReaping(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#f43f5e");
            Color violet = GameData.Hex("#a855f7");
            Color rose = GameData.Hex("#fda4af");

            // Beat 1: Heavy forged spiked SoulChains snapping taut horizontally & vertically (uniform scale!)
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                Color.white, new Vector3(2.8f, 2.8f, 1f), new Vector3(8.2f, 8.2f, 1f), 0.76f, 0f, 22, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                Color.white, new Vector3(2.4f, 2.4f, 1f), new Vector3(7.0f, 7.0f, 1f), 0.76f, 90f, 22, false, 0.05f, 0.04f);

            // Beat 2: Giant X-shaped DimensionalRift cuts ripping diagonally across!
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(3.2f, 3.2f, 1f), new Vector3(8.8f, 8.8f, 1f), 0.48f, 34f, 27, false, 0.03f, 0.08f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(3.2f, 3.2f, 1f), new Vector3(8.8f, 8.8f, 1f), 0.48f, -34f, 28, false, 0.03f, 0.16f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.VoidScytheSlash,
                Color.white, new Vector3(2.0f, 2.0f, 1f), new Vector3(3.6f, 3.6f, 1f), 0.36f, 16f, 26, false, 0.05f, 0.14f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f) + 0.25f;
                Vector3 end = targetPos + new Vector3(Mathf.Cos(ang) * 3.8f, Mathf.Sin(ang) * 2.8f, 0f);
                SpawnWaveAnim(targetPos, end, VfxTextureLibrary.ObsidianFeather,
                    new Color(1f, 0.85f, 0.88f, 0.96f),
                    new Vector3(0.68f, 0.68f, 1f), new Vector3(1.05f, 1.05f, 1f), 0.74f, ang * Mathf.Rad2Deg - 45f, 26, false, 0.06f, 0.12f + i * 0.02f);
            }

            ParticleBurst.Spawn(targetPos, crimson, 24, 7.2f, 0.20f);
            ParticleBurst.Spawn(targetPos, violet, 18, 6.4f, 0.18f);
            SpawnSkillText(targetPos + Vector3.up * 1.65f, "✦ 종언의 초침: X자 영혼절단!", rose, 0.22f);
            GameManager.Instance?.AddShake(0.56f, 0.48f);
        }

        // 21-2. 종언의 아즈라엘 (영원) 2스킬: 『종언의 단두대: 파열하는 쇠사슬』 (나노바나나 VFX)
        public static void CastAzraelJudgement(Vector3 targetPos)
        {
            Color crimson = GameData.Hex("#f43f5e");
            Color rose = GameData.Hex("#fda4af");
            Color white = Color.white;

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.16f, 0.02f, 0.08f, 0.46f), 26f, 26f, 0.50f, 0f, 34, 0f, false);

            // Phase 1: 4 spiked iron SoulChains pinning the target
            float[] chainAngs = { 28f, -28f, 62f, -62f };
            for (int i = 0; i < 4; i++)
            {
                SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                    Color.white, new Vector3(2.8f, 2.8f, 1f), new Vector3(10.2f, 10.2f, 1f), 0.94f, chainAngs[i], 22, false, 0.05f, i * 0.03f);
            }

            // Phase 2: 3 ornate gothic SoulLanterns descending
            Vector3[] lanterns = {
                targetPos + new Vector3(-2.6f, 0.6f, 0f),
                targetPos + new Vector3( 2.6f, 0.6f, 0f),
                targetPos + new Vector3( 0.0f, 1.9f, 0f),
            };
            for (int i = 0; i < lanterns.Length; i++)
            {
                Vector3 lp = lanterns[i];
                float lDelay = 0.08f + i * 0.05f;
                SpawnWaveAnim(lp + Vector3.up * 3.8f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.55f, 1.55f, 1f), new Vector3(1.95f, 1.95f, 1f), 0.90f, 0f, 25, false, 0.06f, lDelay);
                SpawnLightningBoltBetween(lp + Vector3.up * 5.2f, lp, crimson, 0.34f, 0.62f, 24, lDelay);
            }

            // Phase 3: Jagged crimson-white execution strike + colossal colliding scythe arcs + tearing rift!
            SpawnLightningBoltBetween(targetPos + Vector3.up * 6.8f, targetPos + Vector3.down * 1.2f, crimson, 0.40f, 0.82f, 28, 0.18f);

            SpawnWaveAnim(targetPos + new Vector3(-2.2f, 0.6f, 0f), targetPos + new Vector3(0.2f, 0f, 0f),
                VfxTextureLibrary.VoidScytheSlash, Color.white,
                new Vector3(3.4f, 3.4f, 1f), new Vector3(5.2f, 5.2f, 1f), 0.56f, 14f, 27, false, 0.05f, 0.20f);
            SpawnWaveAnim(targetPos + new Vector3(2.2f, 0.6f, 0f), targetPos + new Vector3(-0.2f, 0f, 0f),
                VfxTextureLibrary.VoidScytheSlash, Color.white,
                new Vector3(-3.4f, 3.4f, 1f), new Vector3(-5.2f, 5.2f, 1f), 0.56f, -14f, 27, false, 0.05f, 0.20f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(3.5f, 3.5f, 1f), new Vector3(11.2f, 11.2f, 1f), 0.48f, -14f, 29, false, 0.03f, 0.26f);

            for (int i = 0; i < 10; i++)
            {
                float ang = i * (Mathf.PI * 2f / 10f);
                Vector3 end = targetPos + new Vector3(Mathf.Cos(ang) * 4.8f, Mathf.Sin(ang) * 3.4f, 0f);
                SpawnWaveAnim(targetPos, end, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.75f, 0.75f, 1f), new Vector3(1.18f, 1.18f, 1f), 0.84f, ang * Mathf.Rad2Deg - 40f, 26, false, 0.06f, 0.22f + i * 0.02f);
            }

            ShockwaveRing.Spawn(targetPos, crimson, 0.35f, 6.8f, 0.54f);
            ParticleBurst.Spawn(targetPos, crimson, 36, 8.8f, 0.26f);
            ParticleBurst.Spawn(targetPos, rose, 22, 7.0f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦✦ 종언의 단두대: 파열하는 쇠사슬! ✦✦", rose, 0.25f);
            GameManager.Instance?.AddShake(0.76f, 0.66f);
        }

        // 22-0. 적멸의 아즈라엘 (신비) 평타: 『적멸의 공간참』 (나노바나나 VFX)
        public static void CastAnnihilationAzraelStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Vector3 dir = targetPos - fromPos;
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(2.1f, 2.1f, 1f), new Vector3(3.8f, 3.8f, 1f), 0.24f, baseAng - 24f, 27, false, 0.04f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.VoidScytheSlash,
                Color.white, new Vector3(1.15f, 1.15f, 1f), new Vector3(1.95f, 1.95f, 1f), 0.22f, baseAng + 24f, 26, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos + new Vector3(Random.Range(-0.8f, 0.8f), -0.65f, 0f),
                VfxTextureLibrary.ObsidianFeather, Color.white,
                new Vector3(0.48f, 0.48f, 1f), new Vector3(0.72f, 0.72f, 1f), 0.36f, Random.Range(-40f, 40f), 25, false, 0.06f);
            ParticleBurst.Spawn(targetPos, magenta, 5, 4.2f, 0.14f);
        }

        // 22-1. 적멸의 아즈라엘 (신비) 1스킬: 『적멸의 연쇄뇌격: 유혹의 등불』 (나노바나나 VFX)
        public static void CastAnnihilationHarvest(Vector3 targetPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color violet = GameData.Hex("#9333ea");
            Color rose = GameData.Hex("#fbcfe8");
            Color white = Color.white;

            Vector3[] pts = new Vector3[5];
            for (int i = 0; i < 5; i++)
            {
                float ang = Mathf.PI * 0.5f + i * (Mathf.PI * 2f / 5f);
                pts[i] = targetPos + new Vector3(Mathf.Cos(ang) * 2.8f, Mathf.Sin(ang) * 2.1f, 0f);
                SpawnWaveAnim(pts[i] + Vector3.up * 2.2f, pts[i], VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.45f, 1.45f, 1f), new Vector3(1.88f, 1.88f, 1f), 0.92f, 0f, 25, false, 0.06f, i * 0.03f);
            }

            // Star pentagram jagged lightning bolts connecting ALL 5 lanterns!
            for (int i = 0; i < 5; i++)
            {
                int starNext = (i + 2) % 5;
                int ringNext = (i + 1) % 5;
                SpawnLightningBoltBetween(pts[i], pts[starNext], magenta, 0.42f, 0.72f, 27);
                SpawnLightningBoltBetween(pts[i], pts[ringNext], violet, 0.34f, 0.55f, 26);
            }

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(3.4f, 3.4f, 1f), new Vector3(9.6f, 9.6f, 1f), 0.46f, 18f, 27, false, 0.03f, 0.16f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.VoidScytheSlash,
                Color.white, new Vector3(-2.6f, 2.6f, 1f), new Vector3(-4.6f, 4.6f, 1f), 0.40f, -24f, 28, false, 0.04f, 0.20f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 end = targetPos + new Vector3(Mathf.Cos(ang) * 4.4f, Mathf.Sin(ang) * 3.1f, 0f);
                SpawnWaveAnim(targetPos, end, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.72f, 0.72f, 1f), new Vector3(1.12f, 1.12f, 1f), 0.80f, ang * Mathf.Rad2Deg - 45f, 26, false, 0.06f, 0.14f + i * 0.02f);
            }

            ParticleBurst.Spawn(targetPos, magenta, 28, 7.8f, 0.22f);
            ParticleBurst.Spawn(targetPos, rose, 20, 6.8f, 0.19f);
            SpawnSkillText(targetPos + Vector3.up * 1.75f, "✦✦ 적멸의 연쇄뇌격: 유혹의 등불! ✦✦", magenta, 0.24f);
            GameManager.Instance?.AddShake(0.68f, 0.56f);
        }

        // 22-2. 적멸의 아즈라엘 (신비) 2스킬: 『차원의 적멸: 갈라지는 공허』 (나노바나나 VFX)
        public static void CastAnnihilationGuillotine(Vector3 targetPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color crimson = GameData.Hex("#f43f5e");
            Color rose = GameData.Hex("#fbcfe8");

            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.10f, 0.01f, 0.14f, 0.56f), 28f, 28f, 0.58f, 0f, 35, 0f, false);

            // 4 staggered anime reality-cuts with crisp painted shattering void shards!
            float[] riftAngs = { 12f, -38f, 64f, -12f };
            Vector3[] riftOffs = {
                new Vector3(0f, 0.4f, 0f),
                new Vector3(-0.6f, -0.2f, 0f),
                new Vector3(0.5f, 0.1f, 0f),
                Vector3.zero,
            };
            for (int i = 0; i < 4; i++)
            {
                float d = i * 0.075f;
                SpawnWaveAnim(targetPos + riftOffs[i], targetPos + riftOffs[i], VfxTextureLibrary.DimensionalRift,
                    Color.white, new Vector3(3.8f, 3.8f, 1f), new Vector3(11.8f, 11.8f, 1f), 0.56f, riftAngs[i], 26 + (i % 2), false, 0.03f, d);
            }

            // Twin spiked SoulChains snapping out of the rifts
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                Color.white, new Vector3(3.0f, 3.0f, 1f), new Vector3(11.4f, 11.4f, 1f), 0.88f, 26f, 23, false, 0.05f, 0.06f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                Color.white, new Vector3(3.0f, 3.0f, 1f), new Vector3(11.4f, 11.4f, 1f), 0.88f, -26f, 23, false, 0.05f, 0.10f);

            // Colossal colliding painted void-crimson scythe waves!
            SpawnWaveAnim(targetPos + new Vector3(-3.4f, 1.0f, 0f), targetPos + new Vector3(0.4f, -0.2f, 0f),
                VfxTextureLibrary.VoidScytheSlash, Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(6.2f, 6.2f, 1f), 0.66f, 18f, 29, false, 0.05f, 0.22f);
            SpawnWaveAnim(targetPos + new Vector3(3.4f, -0.6f, 0f), targetPos + new Vector3(-0.4f, 0.2f, 0f),
                VfxTextureLibrary.VoidScytheSlash, Color.white,
                new Vector3(-4.2f, 4.2f, 1f), new Vector3(-6.2f, 6.2f, 1f), 0.66f, -18f, 29, false, 0.05f, 0.22f);

            ParticleBurst.Spawn(targetPos, magenta, 40, 9.6f, 0.28f);
            ParticleBurst.Spawn(targetPos, crimson, 34, 8.8f, 0.26f);
            ParticleBurst.Spawn(targetPos, rose, 20, 7.6f, 0.22f);
            SpawnSkillText(targetPos + Vector3.up * 1.95f, "✦✦✦ 차원의 적멸: 갈라지는 공허! ✦✦✦", rose, 0.26f);
            GameManager.Instance?.AddShake(0.84f, 0.72f);
        }

        // 22-3. 적멸의 아즈라엘 (신비) 3스킬 (전 맵 초필살기): 『진·적멸강림: 흑뢰의 만화경』 (나노바나나 VFX)
        public static void CastAnnihilationFinalEnd(Vector3 centerPos)
        {
            Color magenta = GameData.Hex("#e879f9");
            Color crimson = GameData.Hex("#f43f5e");
            Color rose = GameData.Hex("#fbcfe8");
            Color white = Color.white;

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.08f, 0.01f, 0.12f, 0.78f), 30f, 30f, 0.88f, 0f, 38, 0f, false);

            // Phase 1: 6 edge-to-edge forged spiked SoulChains + 6-point jagged black-lightning web
            for (int i = 0; i < 6; i++)
            {
                SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.SoulChain,
                    Color.white, new Vector3(4.2f, 4.2f, 1f), new Vector3(15.2f, 15.2f, 1f), 1.08f, i * 30f, 21, false, 0.05f, i * 0.025f);
            }
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * (Mathf.PI * 2f / 6f);
                float a1 = a0 + Mathf.PI * 2f / 3f;
                Vector3 p0 = centerPos + new Vector3(Mathf.Cos(a0) * 6.8f, Mathf.Sin(a0) * 4.0f, 0f);
                Vector3 p1 = centerPos + new Vector3(Mathf.Cos(a1) * 6.8f, Mathf.Sin(a1) * 4.0f, 0f);
                SpawnLightningBoltBetween(p0, p1, (i % 2 == 0) ? magenta : crimson, 0.50f, 0.68f, 27);
            }

            // Phase 2: 7 massive full-map painted DimensionalRift slashes!
            for (int i = 0; i < 7; i++)
            {
                float ang = -58f + i * 19f + Random.Range(-4f, 4f);
                Vector3 off = new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(-1.8f, 1.8f), 0f);
                float delay = 0.08f + i * 0.052f;
                SpawnWaveAnim(centerPos + off, centerPos + off, VfxTextureLibrary.DimensionalRift,
                    Color.white, new Vector3(4.6f, 4.6f, 1f), new Vector3(15.6f, 15.6f, 1f), 0.64f, ang, 26 + (i % 2), false, 0.03f, delay);
            }

            // Phase 3: 8 falling gothic SoulLanterns + 16 storming ObsidianFeathers!
            for (int i = 0; i < 8; i++)
            {
                Vector3 lp = centerPos + new Vector3(-5.6f + i * 1.6f, Random.Range(-2.2f, 2.0f), 0f);
                SpawnWaveAnim(lp + Vector3.up * 5.2f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.55f, 1.55f, 1f), new Vector3(2.05f, 2.05f, 1f), 0.92f, 0f, 25, false, 0.06f, 0.16f + i * 0.042f);
                ParticleBurst.Spawn(lp, (i % 2 == 0) ? magenta : crimson, 10, 6.2f, 0.18f);
            }
            for (int i = 0; i < 16; i++)
            {
                Vector3 sp = centerPos + new Vector3(Random.Range(-7.2f, 4.2f), Random.Range(2.4f, 5.2f), 0f);
                Vector3 ep = sp + new Vector3(Random.Range(4.0f, 6.4f), Random.Range(-6.2f, -4.4f), 0f);
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.85f, 0.85f, 1f), new Vector3(1.25f, 1.25f, 1f), 0.94f, -42f, 27, false, 0.06f, 0.14f + i * 0.03f);
            }

            // Phase 4: Colossal full-screen painted void-crimson scythe cleave + final blinding dimensional tear!
            SpawnWaveAnim(centerPos + new Vector3(4.2f, 3.2f, 0f), centerPos + new Vector3(-2.4f, -1.8f, 0f),
                VfxTextureLibrary.VoidScytheSlash, Color.white,
                new Vector3(6.8f, 6.8f, 1f), new Vector3(9.4f, 9.4f, 1f), 0.78f, 22f, 30, false, 0.04f, 0.48f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                Color.white, new Vector3(6.0f, 6.0f, 1f), new Vector3(17.6f, 17.6f, 1f), 0.58f, 32f, 31, false, 0.02f, 0.52f);

            ParticleBurst.Spawn(centerPos, crimson, 48, 10.6f, 0.30f);
            ParticleBurst.Spawn(centerPos, magenta, 44, 10.0f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.1f, "✦✦✦✦ 진·적멸강림: 흑뢰의 만화경! ✦✦✦✦", rose, 0.28f);
            GameManager.Instance?.AddShake(0.98f, 0.88f);
        }

        // 23-0. 황혼과 종언의 아즈라엘 (신성) 평타: 『황혼의 낙조참』 (나노바나나 VFX: 흑요석×버건디×노을 주황×은백)
        public static void CastTwilightAzraelStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color ember = GameData.Hex("#f97316");
            Vector3 dir = targetPos - fromPos;
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.TwilightScytheSlash,
                Color.white, new Vector3(1.28f, 1.28f, 1f), new Vector3(2.25f, 2.25f, 1f), 0.24f, baseAng + 18f, 27, false, 0.04f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(1f, 0.82f, 0.62f, 0.92f),
                new Vector3(1.8f, 1.8f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.20f, baseAng - 16f, 26, false, 0.04f);
            SpawnWaveAnim(targetPos, targetPos + new Vector3(Random.Range(-0.75f, 0.75f), -0.60f, 0f),
                VfxTextureLibrary.ObsidianFeather, Color.white,
                new Vector3(0.50f, 0.50f, 1f), new Vector3(0.75f, 0.75f, 1f), 0.38f, Random.Range(-45f, 45f), 25, false, 0.06f);
            SpawnWaveAnim(targetPos, targetPos + new Vector3(Random.Range(-0.55f, 0.55f), 0.70f, 0f),
                VfxTextureLibrary.DreamButterfly, new Color(1f, 0.70f, 0.38f, 0.95f),
                new Vector3(0.42f, 0.42f, 1f), new Vector3(0.72f, 0.72f, 1f), 0.38f, baseAng - 90f, 28, false, 0.06f);
            ParticleBurst.Spawn(targetPos, ember, 5, 4.4f, 0.14f);
        }

        // 23-1. 황혼과 종언의 아즈라엘 (신성) 1스킬: 『황혼의 낙조: 흩어지는 깃털과 등불』 (나노바나나 VFX)
        public static void CastTwilightCrescent(Vector3 targetPos)
        {
            Color ember = GameData.Hex("#ea580c");
            Color silver = GameData.Hex("#e2e8f0");

            // Painted twilight obsidian-amber-silver slash + warm-tinted dimensional horizon cut
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(1f, 0.76f, 0.52f, 0.96f),
                new Vector3(3.8f, 3.8f, 1f), new Vector3(11.8f, 11.8f, 1f), 0.56f, -12f, 25, false, 0.03f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.TwilightScytheSlash,
                Color.white, new Vector3(3.2f, 3.2f, 1f), new Vector3(5.6f, 5.6f, 1f), 0.46f, -68f, 28, false, 0.04f, 0.04f);

            for (int i = 0; i < 4; i++)
            {
                float xo = -3.3f + i * 2.2f;
                Vector3 lp = targetPos + new Vector3(xo, -xo * 0.21f + 0.55f, 0f);
                SpawnWaveAnim(lp + Vector3.down * 1.4f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.40f, 1.40f, 1f), new Vector3(1.82f, 1.82f, 1f), 0.86f, 0f, 26, false, 0.06f, 0.06f + i * 0.04f);
            }

            // 12 genuine hand-painted obsidian feathers burning with amber embers!
            for (int i = 0; i < 12; i++)
            {
                Vector3 sp = targetPos + new Vector3(Random.Range(-5.0f, -1.2f), Random.Range(-0.8f, 2.8f), 0f);
                Vector3 ep = sp + new Vector3(Random.Range(4.8f, 7.6f), Random.Range(-2.6f, -1.0f), 0f);
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.75f, 0.75f, 1f), new Vector3(1.18f, 1.18f, 1f), 0.88f, -68f, 27, false, 0.06f, i * 0.025f);
            }

            ParticleBurst.Spawn(targetPos, ember, 32, 8.2f, 0.24f);
            ParticleBurst.Spawn(targetPos, silver, 18, 7.2f, 0.20f);
            SpawnSkillText(targetPos + Vector3.up * 1.85f, "✦ 황혼의 낙조: 흩어지는 깃털과 등불! ✦", ember, 0.24f);
            GameManager.Instance?.AddShake(0.62f, 0.52f);
        }

        // 23-2. 황혼과 종언의 아즈라엘 (신성) 2스킬: 『황혼의 쇠사슬: 등불의 나비춤』 (나노바나나 VFX)
        public static void CastTwilightGuillotine(Vector3 targetPos)
        {
            Color plum = GameData.Hex("#881337");
            Color ember = GameData.Hex("#ea580c");
            Color amber = GameData.Hex("#f59e0b");
            Color silver = GameData.Hex("#e2e8f0");

            // 6 heavy spiked iron rune chains weaving the twilight cage
            for (int i = 0; i < 6; i++)
            {
                SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.SoulChain,
                    Color.white, new Vector3(3.2f, 3.2f, 1f), new Vector3(11.6f, 11.6f, 1f), 1.06f, i * 30f, 22, false, 0.05f, i * 0.024f);
            }

            // 6 ornate hanging dark-iron SoulLanterns descending on silver/ember threads
            for (int i = 0; i < 6; i++)
            {
                float ang = i * (Mathf.PI * 2f / 6f);
                Vector3 lp = targetPos + new Vector3(Mathf.Cos(ang) * 3.1f, Mathf.Sin(ang) * 2.2f, 0f);
                float lDelay = 0.10f + i * 0.03f;
                SpawnWaveAnim(lp + Vector3.up * 3.4f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.50f, 1.50f, 1f), new Vector3(1.92f, 1.92f, 1f), 0.94f, 0f, 25, false, 0.06f, lDelay);
                SpawnLightningBoltBetween(lp + Vector3.up * 4.8f, lp, i % 2 == 0 ? silver : ember, 0.34f, 0.58f, 24, lDelay);
            }

            // 14 luminous twilight butterflies bursting out in a spiral
            for (int i = 0; i < 14; i++)
            {
                float ang = i * (Mathf.PI * 2f / 14f);
                Vector3 dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                Color bc = (i % 3 == 0) ? new Color(1f, 0.68f, 0.34f, 0.96f) : (i % 3 == 1 ? new Color(1f, 0.84f, 0.52f, 0.96f) : new Color(0.86f, 0.45f, 0.68f, 0.96f));
                SpawnWaveAnim(targetPos, targetPos + dir * 6.0f, VfxTextureLibrary.DreamButterfly,
                    bc, new Vector3(0.85f, 0.85f, 1f), new Vector3(1.55f, 1.55f, 1f), 1.06f, ang * Mathf.Rad2Deg - 90f, 28, false, 0.06f, 0.18f + i * 0.022f);
            }

            // Twin colliding painted obsidian-ember scythe waves!
            SpawnWaveAnim(targetPos + new Vector3(-3.4f, 0.9f, 0f), targetPos + new Vector3(0.3f, -0.1f, 0f),
                VfxTextureLibrary.TwilightScytheSlash, Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(6.4f, 6.4f, 1f), 0.70f, 16f, 29, false, 0.05f, 0.26f);
            SpawnWaveAnim(targetPos + new Vector3(3.4f, 0.9f, 0f), targetPos + new Vector3(-0.3f, -0.1f, 0f),
                VfxTextureLibrary.TwilightScytheSlash, Color.white,
                new Vector3(-4.2f, 4.2f, 1f), new Vector3(-6.4f, 6.4f, 1f), 0.70f, -16f, 29, false, 0.05f, 0.26f);

            ParticleBurst.Spawn(targetPos, ember, 40, 9.6f, 0.26f);
            ParticleBurst.Spawn(targetPos, plum, 28, 8.8f, 0.24f);
            SpawnSkillText(targetPos + Vector3.up * 1.95f, "✦✦ 황혼의 쇠사슬: 등불의 나비춤! ✦✦", amber, 0.25f);
            GameManager.Instance?.AddShake(0.74f, 0.64f);
        }

        // 23-3. 황혼과 종언의 아즈라엘 (신성) 3스킬(초필살기): 『만월종언: 일몰의 단층』 (나노바나나 VFX)
        public static void CastTwilightRequiem(Vector3 centerPos)
        {
            Color plum = GameData.Hex("#881337");
            Color ember = GameData.Hex("#ea580c");

            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.08f, 0.06f, 0.12f, 0.68f), 28f, 28f, 0.66f, 0f, 36, 0f, false);

            // Colossal sunset-dusk dimensional fault line tearing the arena in two!
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(1f, 0.78f, 0.56f, 0.98f),
                new Vector3(5.6f, 5.6f, 1f), new Vector3(17.4f, 17.4f, 1f), 0.88f, -18f, 25, false, 0.03f, 0.02f);

            for (int i = 0; i < 10; i++)
            {
                float t = (i / 9f) * 2f - 1f;
                Vector3 lp = centerPos + new Vector3(t * 6.4f, -t * 2.1f + 0.35f, 0f);
                float delay = 0.06f + i * 0.038f;
                SpawnWaveAnim(lp + Vector3.up * 4.2f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.50f, 1.50f, 1f), new Vector3(1.98f, 1.98f, 1f), 0.92f, 0f, 27, false, 0.06f, delay);
                SpawnLightningBoltBetween(lp + Vector3.up * 5.8f, lp + Vector3.down * 0.9f, (i % 2 == 0) ? ember : plum, 0.36f, 0.72f, 26, delay);
            }

            // 20 genuine painted obsidian-ember feathers blowing across the dusk battlefield!
            for (int i = 0; i < 20; i++)
            {
                Vector3 sp = centerPos + new Vector3(Random.Range(-7.6f, 3.6f), Random.Range(1.8f, 5.4f), 0f);
                Vector3 ep = sp + new Vector3(Random.Range(4.8f, 7.6f), Random.Range(-6.6f, -4.4f), 0f);
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.82f, 0.82f, 1f), new Vector3(1.28f, 1.28f, 1f), 0.98f, -46f, 28, false, 0.06f, 0.10f + i * 0.026f);
            }

            ParticleBurst.Spawn(centerPos, ember, 44, 10.2f, 0.28f);
            ParticleBurst.Spawn(centerPos, plum, 32, 9.2f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 1.95f, "✦✦✦ 만월종언: 일몰의 단층! ✦✦✦", ember, 0.27f);
            GameManager.Instance?.AddShake(0.86f, 0.80f);
        }

        // 23-4. 황혼과 종언의 아즈라엘 (신성) 4스킬 궁극기: 『절대황혼: 부서지는 하늘과 종언의 일격』 (나노바나나 3막 연출)
        public static void CastTwilightAbsoluteEnd(Vector3 centerPos)
        {
            Color plum = GameData.Hex("#881337");
            Color ember = GameData.Hex("#ea580c");
            Color silver = GameData.Hex("#f1f5f9");

            // Act 1: Dusk darkness falls + 6 spiked forged rune chains + 5 reality tears!
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(0.06f, 0.04f, 0.11f, 0.80f), 30f, 30f, 0.88f, 0f, 38, 0f, false);
            for (int i = 0; i < 6; i++)
            {
                SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.SoulChain,
                    Color.white, new Vector3(4.5f, 4.5f, 1f), new Vector3(15.8f, 15.8f, 1f), 1.00f, i * 30f, 21, false, 0.05f, i * 0.025f);
            }
            for (int i = 0; i < 5; i++)
            {
                float ang = -52f + i * 26f;
                Vector3 off = new Vector3(Random.Range(-2.2f, 2.2f), Random.Range(-1.4f, 1.4f), 0f);
                SpawnWaveAnim(centerPos + off, centerPos + off, VfxTextureLibrary.DimensionalRift,
                    new Color(1f, 0.80f, 0.60f, 0.96f),
                    new Vector3(4.6f, 4.6f, 1f), new Vector3(15.8f, 15.8f, 1f), 0.58f, ang, 25, false, 0.03f, 0.06f + i * 0.048f);
            }

            // Act 2: Rain of ornate gothic SoulLanterns, obsidian-ember feathers & twilight butterflies!
            for (int i = 0; i < 8; i++)
            {
                Vector3 lp = centerPos + new Vector3(-5.6f + i * 1.6f, Random.Range(-2.0f, 2.0f), 0f);
                float lDelay = 0.18f + i * 0.036f;
                SpawnWaveAnim(lp + Vector3.up * 5.6f, lp, VfxTextureLibrary.SoulLantern,
                    Color.white, new Vector3(1.65f, 1.65f, 1f), new Vector3(2.15f, 2.15f, 1f), 0.94f, 0f, 26, false, 0.06f, lDelay);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.4f, lp + Vector3.down * 1.0f, (i % 2 == 0) ? ember : plum, 0.38f, 0.78f, 25, lDelay);
            }
            for (int i = 0; i < 18; i++)
            {
                Vector3 sp = centerPos + new Vector3(Random.Range(-7.6f, 3.8f), Random.Range(2.2f, 5.6f), 0f);
                Vector3 ep = sp + new Vector3(Random.Range(4.4f, 7.2f), Random.Range(-6.6f, -4.4f), 0f);
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.ObsidianFeather,
                    Color.white, new Vector3(0.92f, 0.92f, 1f), new Vector3(1.38f, 1.38f, 1f), 1.02f, -44f, 27, false, 0.06f, 0.18f + i * 0.024f);
            }
            for (int i = 0; i < 16; i++)
            {
                float bx = -6.8f + i * 0.90f;
                Vector3 sp = centerPos + new Vector3(bx, -3.8f + Random.Range(-0.6f, 0.8f), 0f);
                Vector3 ep = sp + new Vector3(Random.Range(-1.4f, 1.8f), 7.6f, 0f);
                Color bc = (i % 3 == 0) ? new Color(1f, 0.65f, 0.30f, 0.96f) : (i % 3 == 1 ? new Color(1f, 0.85f, 0.55f, 0.96f) : new Color(0.88f, 0.52f, 0.72f, 0.96f));
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.DreamButterfly,
                    bc, new Vector3(0.95f, 0.95f, 1f), new Vector3(1.70f, 1.70f, 1f), 1.20f, Random.Range(-24f, 24f), 28, false, 0.06f, 0.22f + i * 0.022f);
            }

            // Act 3: ONE rising hand-painted obsidian-bronze TwilightMoonHalo framed behind the colossal painted scythe eclipse bisection!
            SpawnWaveAnim(centerPos + Vector3.down * 1.2f, centerPos + Vector3.up * 0.6f, VfxTextureLibrary.TwilightMoonHalo,
                Color.white, new Vector3(3.4f, 3.4f, 1f), new Vector3(11.8f, 11.8f, 1f), 1.18f, 12f, 23, false, 0.14f, 0.44f);
            SpawnWaveAnim(centerPos + new Vector3(4.6f, 3.2f, 0f), centerPos + new Vector3(-2.6f, -1.8f, 0f),
                VfxTextureLibrary.TwilightScytheSlash, Color.white,
                new Vector3(7.4f, 7.4f, 1f), new Vector3(10.2f, 10.2f, 1f), 0.86f, 22f, 30, false, 0.04f, 0.48f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(1f, 0.85f, 0.65f, 1f),
                new Vector3(6.2f, 6.2f, 1f), new Vector3(18.0f, 18.0f, 1f), 0.64f, 30f, 31, false, 0.02f, 0.54f);

            ShockwaveRing.Spawn(centerPos, silver, 0.35f, 15.0f, 1.08f);
            ShockwaveRing.Spawn(centerPos, ember, 0.30f, 12.8f, 0.96f);
            ShockwaveRing.Spawn(centerPos, plum, 0.25f, 10.6f, 0.82f);
            ParticleBurst.Spawn(centerPos, ember, 54, 11.2f, 0.30f);
            ParticleBurst.Spawn(centerPos, silver, 44, 10.4f, 0.28f);
            ParticleBurst.Spawn(centerPos, plum, 38, 9.6f, 0.26f);
            SpawnSkillText(centerPos + Vector3.up * 2.15f, "✦✦✦✦ 절대황혼: 부서지는 하늘과 종언의 일격! ✦✦✦✦", ember, 0.29f);
            GameManager.Instance?.AddShake(1.0f, 0.96f);
        }

        // 24-0. 광랑의 아폴론 (신비) 평타: 『광랑의 성좌시위』 (깊은 해청색×아쿠아×태양 금빛)
        public static void CastRadiantApolloStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color ocean = GameData.Hex("#0e7490");
            Color aqua = GameData.Hex("#22d3ee");
            Color sun = GameData.Hex("#fbbf24");
            Color white = Color.white;

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f; // tip points -Y
            Vector3 start = targetPos - dir * Mathf.Min(2.4f, Mathf.Max(1.0f, dist * 0.65f));

            SpawnWaveAnim(start, targetPos + dir * 0.35f, VfxTextureLibrary.TidalArrow,
                Color.white,
                new Vector3(1.55f, 1.55f, 1f), new Vector3(1.85f, 1.85f, 1f), 0.22f, ang, 27, false, 0.05f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(aqua.r, aqua.g, aqua.b, 0.78f),
                new Vector3(0.9f, 0.9f, 1f), new Vector3(2.2f, 2.2f, 1f), 0.18f, ang - 90f, 25, true, 0.04f);

            ShockwaveRing.Spawn(targetPos, ocean, 0.15f, 1.15f, 0.24f);
            ParticleBurst.Spawn(targetPos, aqua, 5, 3.8f, 0.13f);
            ParticleBurst.Spawn(targetPos, white, 3, 3.2f, 0.11f);
        }

        // 24-1. 광랑의 아폴론 (신비) 1스킬: 『광랑의 하프시위: 칠성의 유성우』 (해청×아쿠아×태양 금빛)
        public static void CastRadiantApolloVolley(Vector3 fromPos, Vector3 targetPos)
        {
            Color teal = GameData.Hex("#155e75");
            Color aqua = GameData.Hex("#22d3ee");
            Color sun = GameData.Hex("#f59e0b");
            Color gold = GameData.Hex("#fde047");
            Color foam = GameData.Hex("#f0f9ff");

            // 7 staggered diagonal harp-string arrows raining from the upper-right sky
            for (int i = 0; i < 7; i++)
            {
                Vector3 hit = targetPos + new Vector3(-2.7f + i * 0.90f, Random.Range(-0.9f, 0.9f), 0f);
                Vector3 sky = hit + new Vector3(2.8f, 5.4f, 0f);
                float delay = i * 0.036f;
                Vector3 dir = (hit - sky).normalized;
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                bool isAqua = (i % 2 == 0);
                SpawnWaveAnim(sky, hit, isAqua ? VfxTextureLibrary.TidalArrow : VfxTextureLibrary.SolarArrow,
                    Color.white,
                    new Vector3(2.25f, 2.25f, 1f), new Vector3(2.60f, 2.60f, 1f), 0.36f, ang, 27, false, 0.05f, delay);
                SpawnLightningBoltBetween(hit + Vector3.up * 3.8f, hit, isAqua ? aqua : gold, 0.24f, 0.56f, 26, delay + 0.08f);
                ParticleBurst.Spawn(hit, isAqua ? foam : gold, 8, 5.0f, 0.16f);
            }

            // Sweeping crashing aqua-foam WaveCrest beneath the arrow storm (full-color)
            SpawnWaveAnim(targetPos + new Vector3(-3.2f, -0.5f, 0f), targetPos + new Vector3(3.2f, -0.1f, 0f),
                VfxTextureLibrary.WaveCrest, Color.white,
                new Vector3(3.2f, 3.2f, 1f), new Vector3(5.8f, 5.8f, 1f), 0.66f, 0f, 24, false, 0.10f, 0.08f);

            ShockwaveRing.Spawn(targetPos, aqua, 0.35f, 7.6f, 0.62f);
            ShockwaveRing.Spawn(targetPos, gold, 0.25f, 5.8f, 0.50f);
            SpawnSkillText(targetPos + Vector3.up * 1.80f, "✦✦ 광랑의 하프시위: 칠성의 유성우! ✦✦", aqua, 0.24f);
            GameManager.Instance?.AddShake(0.66f, 0.54f);
        }

        // 24-2. 광랑의 아폴론 (신비) 2스킬: 『광랑의 해일포: 쌍룡일식관통』 (나노바나나 해룡 쌍극 + 수평 광랑 일섬)
        public static void CastRadiantApolloTidalBreak(Vector3 fromPos, Vector3 targetPos)
        {
            Color ocean = GameData.Hex("#0f3d4c");
            Color aqua = GameData.Hex("#22d3ee");
            Color sun = GameData.Hex("#f59e0b");
            Color foam = GameData.Hex("#f0f9ff");

            // Deep ocean-teal tension wash
            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(ocean.r, ocean.g, ocean.b, 0.52f), 28f, 28f, 0.56f, 0f, 35, 0f, false);

            // Twin opposing full-color Nano Banana TidalDragons surging inward around the target!
            SpawnWaveAnim(targetPos + new Vector3(-5.2f, -0.6f, 0f), targetPos + new Vector3(-0.3f, 0.5f, 0f),
                VfxTextureLibrary.TidalDragon, Color.white,
                new Vector3(3.0f, 3.0f, 1f), new Vector3(4.6f, 4.6f, 1f), 0.96f, 10f, 25, false, 0.08f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.2f, -0.6f, 0f), targetPos + new Vector3(0.3f, 0.5f, 0f),
                VfxTextureLibrary.TidalDragon, Color.white,
                new Vector3(-3.0f, 3.0f, 1f), new Vector3(-4.6f, 4.6f, 1f), 0.96f, -10f, 25, false, 0.08f, 0.02f);

            // Blinding horizontal piercing bow-shot (aqua + sun DimensionalRift) blasting straight between the dragons!
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(aqua.r, aqua.g, aqua.b, 0.98f),
                new Vector3(3.6f, 3.6f, 1f), new Vector3(12.2f, 12.2f, 1f), 0.52f, 0f, 27, true, 0.03f, 0.14f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(sun.r, sun.g, sun.b, 0.95f),
                new Vector3(3.0f, 3.0f, 1f), new Vector3(10.8f, 10.8f, 1f), 0.44f, 0f, 28, true, 0.03f, 0.16f);

            // 7 radial bursting arrows + twin aqua/gold lightning strikes
            for (int i = 0; i < 7; i++)
            {
                float ang = i * (Mathf.PI * 2f / 7f);
                Vector3 d = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                SpawnWaveAnim(targetPos + d * 0.4f, targetPos + d * 5.6f,
                    (i % 2 == 0) ? VfxTextureLibrary.TidalArrow : VfxTextureLibrary.SolarArrow,
                    Color.white,
                    new Vector3(2.05f, 2.05f, 1f), new Vector3(2.45f, 2.45f, 1f), 0.54f, ang * Mathf.Rad2Deg + 90f, 29, false, 0.05f, 0.18f);
            }
            SpawnLightningBoltBetween(targetPos + new Vector3(-2.6f, 5.4f, 0f), targetPos + new Vector3(-1.4f, -0.5f, 0f), aqua, 0.36f, 0.72f, 26, 0.16f);
            SpawnLightningBoltBetween(targetPos + new Vector3(2.6f, 5.4f, 0f), targetPos + new Vector3(1.4f, -0.5f, 0f), sun, 0.36f, 0.72f, 26, 0.20f);

            ShockwaveRing.Spawn(targetPos, foam, 0.35f, 9.6f, 0.76f);
            ShockwaveRing.Spawn(targetPos, aqua, 0.30f, 8.2f, 0.66f);
            ShockwaveRing.Spawn(targetPos, sun, 0.25f, 6.4f, 0.54f);
            ParticleBurst.Spawn(targetPos, aqua, 38, 9.2f, 0.26f);
            ParticleBurst.Spawn(targetPos, sun, 28, 8.4f, 0.24f);
            SpawnSkillText(targetPos + Vector3.up * 1.95f, "✦✦✦ 광랑의 해일포: 쌍룡일식관통! ✦✦✦", sun, 0.26f);
            GameManager.Instance?.AddShake(0.82f, 0.70f);
        }

        // 24-3. 광랑의 아폴론 (신비) 3스킬 (전 맵 초필살기): 『진·광랑강림: 천해일식의 성좌』 (3막: 4해룡 → 14화살·6낙뢰 → 전맵 성좌일섬)
        public static void CastRadiantApolloEclipse(Vector3 centerPos)
        {
            Color ocean = GameData.Hex("#0c3340");
            Color aqua = GameData.Hex("#22d3ee");
            Color sun = GameData.Hex("#f59e0b");
            Color gold = GameData.Hex("#fde047");
            Color foam = GameData.Hex("#f0f9ff");

            // Act 1: Deep ocean-slate wash + 4 roaring full-color Nano Banana TidalDragons from all 4 corners!
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(ocean.r, ocean.g, ocean.b, 0.74f), 30f, 30f, 0.86f, 0f, 38, 0f, false);
            Vector3[] corners = {
                new Vector3(-6.8f, -2.6f, 0f), new Vector3(6.8f, -2.6f, 0f),
                new Vector3(-6.4f,  2.8f, 0f), new Vector3(6.4f,  2.8f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 3.8f : -3.8f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.16f,
                    VfxTextureLibrary.TidalDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.2f, 1f), new Vector3(sx * 1.25f, 4.8f, 1f), 1.08f, tilt, 24 + (i / 2), false, 0.08f, i * 0.04f);
            }

            // Act 2: 14 meteor arrows (aqua/gold alternation) + 6 crackling Nano Banana LightningBolts across entire map!
            for (int i = 0; i < 14; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.2f, 6.2f), Random.Range(-3.2f, 2.8f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(2.2f, 3.8f), 5.6f, 0f);
                float delay = 0.12f + i * 0.028f;
                Vector3 dir = (hit - sky).normalized;
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                bool isAqua = (i % 2 == 0);
                SpawnWaveAnim(sky, hit, isAqua ? VfxTextureLibrary.TidalArrow : VfxTextureLibrary.SolarArrow,
                    Color.white,
                    new Vector3(2.40f, 2.40f, 1f), new Vector3(2.75f, 2.75f, 1f), 0.38f, ang, 27, false, 0.05f, delay);
            }
            for (int i = 0; i < 6; i++)
            {
                Vector3 lp = centerPos + new Vector3(-5.0f + i * 2.0f, Random.Range(-1.8f, 1.8f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.0f, lp + Vector3.down * 0.8f, (i % 2 == 0) ? aqua : gold, 0.40f, 0.78f, 26, 0.18f + i * 0.04f);
            }

            // Act 3: ONE sharp constellation MagicCircle + colossal full-map horizontal sun-tidal bow-shot DimensionalRift!
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.MagicCircle,
                new Color(aqua.r, aqua.g, aqua.b, 0.82f),
                new Vector3(2.0f, 2.0f, 1f), new Vector3(12.2f, 12.2f, 1f), 1.04f, 18f, 22, true, 0.12f, 0.36f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(aqua.r, aqua.g, aqua.b, 0.98f),
                new Vector3(5.6f, 5.6f, 1f), new Vector3(17.6f, 17.6f, 1f), 0.64f, 0f, 30, true, 0.02f, 0.44f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(sun.r, sun.g, sun.b, 0.98f),
                new Vector3(4.8f, 4.8f, 1f), new Vector3(16.6f, 16.6f, 1f), 0.56f, 0f, 31, true, 0.02f, 0.46f);

            ShockwaveRing.Spawn(centerPos, foam, 0.35f, 14.6f, 1.04f);
            ShockwaveRing.Spawn(centerPos, aqua, 0.30f, 12.4f, 0.92f);
            ShockwaveRing.Spawn(centerPos, sun, 0.25f, 10.2f, 0.80f);
            ParticleBurst.Spawn(centerPos, aqua, 48, 10.8f, 0.30f);
            ParticleBurst.Spawn(centerPos, gold, 42, 10.0f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.10f, "✦✦✦✦ 진·광랑강림: 천해일식의 성좌! ✦✦✦✦", aqua, 0.28f);
            GameManager.Instance?.AddShake(0.96f, 0.86f);
        }

        // 25-0. 천궁신 아폴론 (신성) 평타: 『천궁의 쌍성시위』 (심야 남색×천공 청옥×태양 호박금×상아빛)
        public static void CastCelestialGodApolloStrike(Vector3 fromPos, Vector3 targetPos)
        {
            Color navy = GameData.Hex("#0f1f3a");
            Color cyan = GameData.Hex("#38bdf8");
            Color amber = GameData.Hex("#fbbf24");
            Color ivory = GameData.Hex("#f8fafc");

            Vector3 dir = targetPos - fromPos;
            float dist = dir.magnitude;
            dir = dist > 0.001f ? dir / dist : Vector3.right;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
            float bowDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            float ang = bowDeg + 90f; // tip points -Y
            Vector3 start = targetPos - dir * Mathf.Min(2.8f, Mathf.Max(1.2f, dist * 0.72f));

            // Mini celestial bow flare at caster
            SpawnWaveAnim(fromPos + dir * 0.35f, fromPos + dir * 0.50f, VfxTextureLibrary.CelestialBow,
                Color.white,
                new Vector3(1.15f, 1.15f, 1f), new Vector3(1.50f, 1.50f, 1f), 0.28f, bowDeg, 26, false, 0.06f);

            SpawnWaveAnim(start + perp * 0.22f, targetPos + dir * 0.35f, VfxTextureLibrary.CelestialStarArrow,
                Color.white,
                new Vector3(1.70f, 1.70f, 1f), new Vector3(2.04f, 2.04f, 1f), 0.22f, ang - 4f, 27, false, 0.04f);
            SpawnWaveAnim(start - perp * 0.22f, targetPos + dir * 0.35f, VfxTextureLibrary.CelestialStarArrow,
                Color.white,
                new Vector3(1.65f, 1.65f, 1f), new Vector3(1.98f, 1.98f, 1f), 0.22f, ang + 4f, 27, false, 0.04f, 0.02f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(cyan.r, cyan.g, cyan.b, 0.85f),
                new Vector3(1.1f, 1.1f, 1f), new Vector3(2.8f, 2.8f, 1f), 0.20f, ang - 90f, 26, true, 0.04f);

            ShockwaveRing.Spawn(targetPos, navy, 0.16f, 1.35f, 0.26f);
            ShockwaveRing.Spawn(targetPos, amber, 0.12f, 1.05f, 0.20f);
            ParticleBurst.Spawn(targetPos, cyan, 6, 4.2f, 0.14f);
            ParticleBurst.Spawn(targetPos, ivory, 4, 3.6f, 0.12f);
        }

        // 25-1. 천궁신 아폴론 (신성) 1스킬: 『천궁신: 칠성시위 유성군』 (스프라이트 등 뒤 7개의 황금-청옥 화살!)
        public static void CastCelestialGodApolloVolley(Vector3 fromPos, Vector3 targetPos)
        {
            Color navy = GameData.Hex("#0f1f3a");
            Color cyan = GameData.Hex("#38bdf8");
            Color amber = GameData.Hex("#fbbf24");
            Color ivory = GameData.Hex("#f8fafc");

            // Drawn giant celestial bow at caster + astrolabe SunHalo behind target
            Vector3 shotDir = (targetPos - fromPos).sqrMagnitude > 0.001f ? (targetPos - fromPos).normalized : Vector3.right;
            float bowDeg = Mathf.Atan2(shotDir.y, shotDir.x) * Mathf.Rad2Deg;
            SpawnWaveAnim(fromPos + shotDir * 0.45f, fromPos + shotDir * 0.75f, VfxTextureLibrary.CelestialBow,
                Color.white,
                new Vector3(2.0f, 2.0f, 1f), new Vector3(2.8f, 2.8f, 1f), 0.62f, bowDeg, 28, false, 0.10f);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SunHalo, Color.white, 1.6f, 7.6f, 0.88f, 22f, 22, 0f, false);

            // 7 staggered royal celestial arrows matching the 7 floating arrows behind his sprite
            for (int i = 0; i < 7; i++)
            {
                Vector3 hit = targetPos + new Vector3(-3.0f + i * 1.0f, Random.Range(-0.95f, 0.95f), 0f);
                Vector3 sky = hit + new Vector3(3.0f, 5.8f, 0f);
                float delay = i * 0.032f;
                Vector3 dir = (hit - sky).normalized;
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                bool isSolar = (i % 2 == 0);
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.CelestialStarArrow,
                    Color.white,
                    new Vector3(2.55f, 2.55f, 1f), new Vector3(2.95f, 2.95f, 1f), 0.36f, ang, 28, false, 0.04f, delay);
                SpawnLightningBoltBetween(hit + Vector3.up * 4.4f, hit, isSolar ? amber : cyan, 0.28f, 0.58f, 26, delay + 0.07f);
                ParticleBurst.Spawn(hit, isSolar ? amber : ivory, 9, 5.6f, 0.18f);
            }

            ShockwaveRing.Spawn(targetPos, navy, 0.35f, 8.8f, 0.70f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.30f, 7.4f, 0.58f);
            ShockwaveRing.Spawn(targetPos, amber, 0.22f, 6.0f, 0.48f);
            SpawnSkillText(targetPos + Vector3.up * 1.90f, "✦✦ 천궁신: 칠성시위 유성군! ✦✦", cyan, 0.25f);
            GameManager.Instance?.AddShake(0.74f, 0.58f);
        }

        // 25-2. 천궁신 아폴론 (신성) 2스킬: 『천궁신: 성운일식·쌍룡천궁포』 (별밤 망토 소용돌이 + 쌍해룡 + 수평 천궁 일섬)
        public static void CastCelestialGodApolloEclipseBow(Vector3 fromPos, Vector3 targetPos)
        {
            Color navy = GameData.Hex("#0f1f3a");
            Color cyan = GameData.Hex("#38bdf8");
            Color amber = GameData.Hex("#fbbf24");
            Color ivory = GameData.Hex("#f8fafc");

            // Starry midnight-navy tension wash + swirling CosmicVortex echoing his starry cape
            SpawnSpriteAnim(targetPos, PixelSpriteGenerator.GetSquareSprite(), new Color(navy.r, navy.g, navy.b, 0.62f), 30f, 30f, 0.64f, 0f, 36, 0f, false);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.CosmicVortex,
                Color.white,
                new Vector3(2.8f, 2.8f, 1f), new Vector3(8.6f, 8.6f, 1f), 0.92f, 34f, 22, false, 0.10f);

            // Twin full-color Nano Banana TidalDragons framing the bow-shot
            SpawnWaveAnim(targetPos + new Vector3(-5.6f, -0.7f, 0f), targetPos + new Vector3(-0.3f, 0.5f, 0f),
                VfxTextureLibrary.TidalDragon, Color.white,
                new Vector3(3.3f, 3.3f, 1f), new Vector3(4.9f, 4.9f, 1f), 1.00f, 10f, 25, false, 0.08f, 0.02f);
            SpawnWaveAnim(targetPos + new Vector3(5.6f, -0.7f, 0f), targetPos + new Vector3(0.3f, 0.5f, 0f),
                VfxTextureLibrary.TidalDragon, Color.white,
                new Vector3(-3.3f, 3.3f, 1f), new Vector3(-4.9f, 4.9f, 1f), 1.00f, -10f, 25, false, 0.08f, 0.02f);

            // Blinding horizontal piercing bow-shot (cyan + amber DimensionalRift)
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(cyan.r, cyan.g, cyan.b, 1f),
                new Vector3(4.2f, 4.2f, 1f), new Vector3(13.8f, 13.8f, 1f), 0.56f, 0f, 28, true, 0.03f, 0.14f);
            SpawnWaveAnim(targetPos, targetPos, VfxTextureLibrary.DimensionalRift,
                new Color(amber.r, amber.g, amber.b, 0.98f),
                new Vector3(3.4f, 3.4f, 1f), new Vector3(12.2f, 12.2f, 1f), 0.48f, 0f, 29, true, 0.03f, 0.16f);

            // 8 radial arrows blasting outward like a star-compass
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI * 2f / 8f);
                Vector3 d = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                SpawnWaveAnim(targetPos + d * 0.45f, targetPos + d * 6.2f,
                    VfxTextureLibrary.CelestialStarArrow,
                    Color.white,
                    new Vector3(2.30f, 2.30f, 1f), new Vector3(2.75f, 2.75f, 1f), 0.56f, ang * Mathf.Rad2Deg + 90f, 30, false, 0.04f, 0.18f);
            }
            SpawnLightningBoltBetween(targetPos + new Vector3(-2.8f, 5.8f, 0f), targetPos + new Vector3(-1.4f, -0.5f, 0f), cyan, 0.40f, 0.76f, 26, 0.16f);
            SpawnLightningBoltBetween(targetPos + new Vector3(2.8f, 5.8f, 0f), targetPos + new Vector3(1.4f, -0.5f, 0f), amber, 0.40f, 0.76f, 26, 0.20f);

            ShockwaveRing.Spawn(targetPos, ivory, 0.35f, 10.6f, 0.80f);
            ShockwaveRing.Spawn(targetPos, cyan, 0.30f, 9.0f, 0.70f);
            ShockwaveRing.Spawn(targetPos, amber, 0.25f, 7.2f, 0.58f);
            ParticleBurst.Spawn(targetPos, cyan, 42, 9.8f, 0.28f);
            ParticleBurst.Spawn(targetPos, amber, 36, 9.0f, 0.26f);
            SpawnSkillText(targetPos + Vector3.up * 2.00f, "✦✦✦ 천궁신: 성운일식·쌍룡천궁포! ✦✦✦", amber, 0.27f);
            GameManager.Instance?.AddShake(0.88f, 0.74f);
        }

        // 25-3. 천궁신 아폴론 (신성) 3스킬 (전 맵 필살기): 『성좌개벽: 천궁신의 칠성심판』
        public static void CastCelestialGodApolloConstellation(Vector3 centerPos)
        {
            Color navy = GameData.Hex("#0c1a30");
            Color cyan = GameData.Hex("#38bdf8");
            Color amber = GameData.Hex("#fbbf24");
            Color ivory = GameData.Hex("#f8fafc");

            // Act 1: Starry cosmos blackout + CosmicVortex + 4 corner TidalDragons
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(navy.r, navy.g, navy.b, 0.78f), 32f, 32f, 0.92f, 0f, 38, 0f, false);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.CosmicVortex,
                Color.white,
                new Vector3(3.4f, 3.4f, 1f), new Vector3(11.6f, 11.6f, 1f), 1.12f, 28f, 21, false, 0.14f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.MagicCircle,
                new Color(cyan.r, cyan.g, cyan.b, 0.85f),
                new Vector3(2.2f, 2.2f, 1f), new Vector3(12.6f, 12.6f, 1f), 1.08f, -20f, 22, true, 0.12f, 0.06f);
            Vector3[] corners = {
                new Vector3(-7.0f, -2.7f, 0f), new Vector3(7.0f, -2.7f, 0f),
                new Vector3(-6.6f,  2.9f, 0f), new Vector3(6.6f,  2.9f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 4.0f : -4.0f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.14f,
                    VfxTextureLibrary.TidalDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.4f, 1f), new Vector3(sx * 1.25f, 5.0f, 1f), 1.10f, tilt, 24 + (i / 2), false, 0.08f, i * 0.04f);
            }

            // Act 2: 14 alternating diagonal celestial arrows + 8 crackling LightningBolts across the whole map
            for (int i = 0; i < 14; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.4f, 6.4f), Random.Range(-3.2f, 2.8f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(2.4f, 4.0f), 5.8f, 0f);
                float delay = 0.10f + i * 0.026f;
                Vector3 dir = (hit - sky).normalized;
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                bool isSolar = (i % 2 == 0);
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.CelestialStarArrow,
                    Color.white,
                    new Vector3(2.60f, 2.60f, 1f), new Vector3(3.00f, 3.00f, 1f), 0.38f, ang, 28, false, 0.04f, delay);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector3 lp = centerPos + new Vector3(-5.6f + i * 1.6f, Random.Range(-1.9f, 1.9f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.2f, lp + Vector3.down * 0.8f, (i % 2 == 0) ? cyan : amber, 0.42f, 0.80f, 26, 0.14f + i * 0.032f);
            }

            // Act 3: Full-map double cyan & amber DimensionalRift bow-shot
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(cyan.r, cyan.g, cyan.b, 1f),
                new Vector3(5.8f, 5.8f, 1f), new Vector3(18.0f, 18.0f, 1f), 0.66f, 0f, 30, true, 0.02f, 0.42f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(amber.r, amber.g, amber.b, 1f),
                new Vector3(5.0f, 5.0f, 1f), new Vector3(17.0f, 17.0f, 1f), 0.58f, 0f, 31, true, 0.02f, 0.45f);

            ShockwaveRing.Spawn(centerPos, ivory, 0.35f, 15.2f, 1.06f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.30f, 13.0f, 0.94f);
            ShockwaveRing.Spawn(centerPos, amber, 0.25f, 10.8f, 0.82f);
            ParticleBurst.Spawn(centerPos, cyan, 52, 11.2f, 0.30f);
            ParticleBurst.Spawn(centerPos, amber, 46, 10.4f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.15f, "✦✦✦✦ 성좌개벽: 천궁신의 칠성심판! ✦✦✦✦", cyan, 0.28f);
            GameManager.Instance?.AddShake(0.98f, 0.90f);
        }

        // 25-4. 천궁신 아폴론 (신성) 4스킬 (규격 외 절대궁극기): 『절대성좌: 창공과 태양을 가르는 신궁의 일격』
        public static void CastCelestialGodApolloGenesis(Vector3 centerPos)
        {
            Color navy = GameData.Hex("#091529");
            Color cyan = GameData.Hex("#38bdf8");
            Color amber = GameData.Hex("#fbbf24");
            Color ivory = GameData.Hex("#f8fafc");

            // Act 1: Midnight-navy eclipse + CosmicVortex + royal SunHalo & cyan MagicCircle (matching his astrolabe crown!)
            SpawnSpriteAnim(centerPos, PixelSpriteGenerator.GetSquareSprite(), new Color(navy.r, navy.g, navy.b, 0.86f), 34f, 34f, 1.12f, 0f, 40, 0f, false);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.CosmicVortex,
                Color.white,
                new Vector3(4.2f, 4.2f, 1f), new Vector3(13.6f, 13.6f, 1f), 1.32f, 36f, 21, false, 0.16f);
            SpawnSpriteAnim(centerPos, VfxTextureLibrary.SunHalo, Color.white, 2.4f, 12.2f, 1.30f, 18f, 22, 0f, false);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.MagicCircle,
                new Color(cyan.r, cyan.g, cyan.b, 0.85f),
                new Vector3(3.0f, 3.0f, 1f), new Vector3(14.2f, 14.2f, 1f), 1.24f, -22f, 23, true, 0.12f, 0.08f);

            // Twin flanking CelestialBows + 6 ascending celestial light arrows (pure Apollo motif, no Aria DreamButterfly!)
            SpawnWaveAnim(centerPos + new Vector3(-4.2f, 0.2f, 0f), centerPos + new Vector3(-3.6f, 0.2f, 0f),
                VfxTextureLibrary.CelestialBow, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.92f, 0f, 25, false, 0.10f, 0.08f);
            SpawnWaveAnim(centerPos + new Vector3(4.2f, 0.2f, 0f), centerPos + new Vector3(3.6f, 0.2f, 0f),
                VfxTextureLibrary.CelestialBow, Color.white,
                new Vector3(2.4f, 2.4f, 1f), new Vector3(3.4f, 3.4f, 1f), 0.92f, 180f, 25, false, 0.10f, 0.08f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 sp = centerPos + new Vector3(-5.0f + i * 2.0f, -2.8f + Random.Range(-0.4f, 0.4f), 0f);
                Vector3 ep = sp + Vector3.up * 7.8f;
                SpawnWaveAnim(sp, ep, VfxTextureLibrary.CelestialStarArrow,
                    Color.white, new Vector3(2.0f, 2.0f, 1f), new Vector3(2.5f, 2.5f, 1f), 0.96f, 180f, 27, false, 0.06f, 0.14f + i * 0.025f);
            }

            // Act 2: 4 TidalDragons + 16 meteor arrows + 10 crackling LightningBolts across the whole battlefield
            Vector3[] corners = {
                new Vector3(-7.4f, -3.0f, 0f), new Vector3(7.4f, -3.0f, 0f),
                new Vector3(-7.0f,  3.2f, 0f), new Vector3(7.0f,  3.2f, 0f),
            };
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0) ? 4.4f : -4.4f;
                float tilt = (i < 2) ? (i == 0 ? 18f : -18f) : (i == 2 ? -12f : 12f);
                SpawnWaveAnim(centerPos + corners[i], centerPos + corners[i] * 0.12f,
                    VfxTextureLibrary.TidalDragon, Color.white,
                    new Vector3(sx * 0.85f, 3.6f, 1f), new Vector3(sx * 1.25f, 5.4f, 1f), 1.16f, tilt, 24 + (i / 2), false, 0.08f, 0.12f + i * 0.03f);
            }
            for (int i = 0; i < 16; i++)
            {
                Vector3 hit = centerPos + new Vector3(Random.Range(-6.8f, 6.8f), Random.Range(-3.4f, 3.0f), 0f);
                Vector3 sky = hit + new Vector3(Random.Range(2.4f, 4.2f), 6.0f, 0f);
                float delay = 0.14f + i * 0.024f;
                Vector3 dir = (hit - sky).normalized;
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
                SpawnWaveAnim(sky, hit, VfxTextureLibrary.CelestialStarArrow,
                    Color.white,
                    new Vector3(2.75f, 2.75f, 1f), new Vector3(3.15f, 3.15f, 1f), 0.40f, ang, 28, false, 0.04f, delay);
            }
            for (int i = 0; i < 10; i++)
            {
                Vector3 lp = centerPos + new Vector3(-6.3f + i * 1.4f, Random.Range(-2.0f, 2.0f), 0f);
                SpawnLightningBoltBetween(lp + Vector3.up * 6.4f, lp + Vector3.down * 1.0f, (i % 2 == 0) ? amber : cyan, 0.44f, 0.84f, 26, 0.18f + i * 0.028f);
            }

            // Act 3: Cross-axis full-map celestial bow-shot DimensionalRift tearing both horizontally and diagonally!
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(cyan.r, cyan.g, cyan.b, 1f),
                new Vector3(6.6f, 6.6f, 1f), new Vector3(19.2f, 19.2f, 1f), 0.72f, 0f, 30, true, 0.02f, 0.48f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(amber.r, amber.g, amber.b, 1f),
                new Vector3(6.0f, 6.0f, 1f), new Vector3(18.4f, 18.4f, 1f), 0.68f, 22f, 31, true, 0.02f, 0.52f);
            SpawnWaveAnim(centerPos, centerPos, VfxTextureLibrary.DimensionalRift,
                new Color(ivory.r, ivory.g, ivory.b, 0.96f),
                new Vector3(5.2f, 5.2f, 1f), new Vector3(17.4f, 17.4f, 1f), 0.60f, -22f, 32, true, 0.02f, 0.56f);

            ShockwaveRing.Spawn(centerPos, ivory, 0.35f, 16.0f, 1.12f);
            ShockwaveRing.Spawn(centerPos, cyan, 0.30f, 13.8f, 1.00f);
            ShockwaveRing.Spawn(centerPos, amber, 0.25f, 11.4f, 0.86f);
            ParticleBurst.Spawn(centerPos, cyan, 58, 11.8f, 0.32f);
            ParticleBurst.Spawn(centerPos, amber, 52, 11.0f, 0.30f);
            ParticleBurst.Spawn(centerPos, ivory, 44, 10.2f, 0.28f);
            SpawnSkillText(centerPos + Vector3.up * 2.20f, "✦✦✦✦ 절대성좌: 창공과 태양을 가르는 신궁의 일격! ✦✦✦✦", amber, 0.29f);
            GameManager.Instance?.AddShake(1.0f, 0.98f);
        }
    }
}
