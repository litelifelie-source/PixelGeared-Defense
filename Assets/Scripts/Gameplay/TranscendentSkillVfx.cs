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

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            float t = 1f - Mathf.Clamp01(_life / _maxLife);
            float ease = 1f - (1f - t) * (1f - t) * (1f - t);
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

        // 3. 포세이돈: 『메일스트롬』
        public static void CastMaelstrom(Vector3 targetPos)
        {
            Color aqua = GameData.Hex("#38bdf8");
            Color deep = GameData.Hex("#0284c7");
            Color foam = GameData.Hex("#e0f7ff");

            SpawnSpriteAnim(targetPos, VfxTextureLibrary.SoftGlow, deep, 0.8f, 4.8f, 0.78f, 0f, 21);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, aqua, 0.6f, 4.2f, 0.90f, -320f, 24);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.Vortex, foam, 0.4f, 2.8f, 0.76f, -400f, 25);
            SpawnSpriteAnim(targetPos, VfxTextureLibrary.MagicCircle, deep, 0.5f, 3.7f, 0.82f, 160f, 23);
            ShockwaveRing.Spawn(targetPos, foam, 0.3f, 3.8f, 0.54f);
            ShockwaveRing.Spawn(targetPos, aqua, 0.2f, 2.8f, 0.42f);

            // 3-prong giant sky trident lightning drop
            Vector3[] offsets = { new(-0.95f, 0f, 0f), Vector3.zero, new(0.95f, 0f, 0f) };
            foreach (var off in offsets)
            {
                Vector3 hit = targetPos + off;
                SpawnSkyLightning(hit, 5.0f, aqua, 0.36f, 3.0f, 0.22f);
                ParticleBurst.Spawn(hit, foam, 12, 3.8f, 0.15f);
            }
            FloatingText.Spawn(targetPos + Vector3.up * 1.0f, "✦ 심해 대격류!", aqua, 0.14f);
            GameManager.Instance?.AddShake(0.26f, 0.32f);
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
    }
}
