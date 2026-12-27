using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class BeamEffect : MonoBehaviour
    {
        private LineRenderer _auraLr;
        private LineRenderer _coreLr;
        private readonly List<LineRenderer> _branchLrs = new();
        private float _life;
        private float _maxLife;
        private float _auraStartW;
        private float _auraEndW;
        private float _coreStartW;
        private float _coreEndW;
        private Color _baseColor;
        private bool _isLightning;
        private bool _crackle;
        private Vector3 _a, _b;
        private float _jagged;
        private float _crackleTick;
        private int _branchCount;
        private float _seedPhase;

        private static Material _softBeamMat;

        private static Material SoftBeamMaterial
        {
            get
            {
                if (_softBeamMat != null) return _softBeamMat;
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
                _softBeamMat = new Material(sh);
                var tex = BuildSoftBeamTexture(16, 64);
                _softBeamMat.mainTexture = tex;
                if (_softBeamMat.HasProperty("_TintColor"))
                    _softBeamMat.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f, 0.5f));
                return _softBeamMat;
            }
        }

        // Sharp white center filament (v=0.5) falling off exponentially into soft glow edges (v=0, 1)
        private static Texture2D BuildSoftBeamTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float d = Mathf.Abs((y + 0.5f) / h * 2f - 1f);
                float core = Mathf.Exp(-(d * d) / (0.14f * 0.14f));
                float halo = Mathf.Exp(-(d * d) / (0.48f * 0.48f)) * 0.62f;
                float a = Mathf.Clamp01(Mathf.Max(core, halo));
                // Keep outer edges cleanly 0
                if (d > 0.92f) a *= Mathf.Clamp01((1f - d) / 0.08f);
                var col = new Color(1f, 1f, 1f, a);
                for (int x = 0; x < w; x++) pixels[y * w + x] = col;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        public static void Spawn(Vector3 a, Vector3 b, Color color, float duration = 0.14f, float widthMult = 1f)
        {
            SpawnInternal(a, b, color, duration, widthMult, 2, 0f, false, false, 0);
        }

        /// <summary>
        /// Renders a crisp, fractal midpoint-displaced lightning bolt with:
        ///  - synced colored aura jacket + razor-white inner core (exact same polyline!)
        ///  - diagonal branching forks
        ///  - high-voltage strobe crackle (sharp corners, zero rounded water-hose curves)
        /// </summary>
        public static void SpawnLightning(Vector3 a, Vector3 b, Color color, float duration = 0.28f, float widthMult = 1.6f, float jaggedness = 0.34f)
        {
            // Razor-thin core regardless of legacy huge caller widths (e.g. width=4.0), wide soft glow jacket
            int branches = widthMult >= 2.2f ? 3 : 2;
            SpawnInternal(a, b, color, duration, widthMult, 17, Mathf.Max(0.28f, jaggedness * 1.35f), true, true, branches);
        }

        private static LineRenderer MakeLine(Transform parent, string name, Material mat, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.textureMode = LineTextureMode.Stretch;
            lr.numCapVertices = 0;
            lr.numCornerVertices = 0;
            lr.sortingOrder = sortingOrder;
            lr.material = mat;
            return lr;
        }

        private static void SpawnInternal(Vector3 a, Vector3 b, Color color, float duration, float widthMult,
            int segments, float jaggedness, bool isLightning, bool crackle, int branchCount)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return;
            if (mode == EffectMode.Reduced)
            {
                color.a *= 0.50f;
                widthMult *= 0.72f;
                duration *= 0.75f;
                crackle = false;
                branchCount = 0;
            }

            var root = new GameObject(isLightning ? "LightningBolt" : "Beam");
            var beam = root.AddComponent<BeamEffect>();
            beam._a = a;
            beam._b = b;
            beam._baseColor = color;
            beam._jagged = jaggedness;
            beam._isLightning = isLightning;
            beam._crackle = crackle;
            beam._life = duration;
            beam._maxLife = duration;
            beam._branchCount = branchCount;
            beam._seedPhase = Random.Range(0f, 100f);

            if (isLightning)
            {
                // Clamp razor-sharp electric widths so bolts never look like thick water hoses!
                float normW = Mathf.Clamp(widthMult * 0.42f, 0.55f, 1.55f);
                beam._coreStartW = 0.042f * normW;
                beam._coreEndW = 0.022f * normW;
                beam._auraStartW = 0.24f * normW;
                beam._auraEndW = 0.14f * normW;

                beam._auraLr = MakeLine(root.transform, "Aura", SoftBeamMaterial, 25);
                beam._auraLr.positionCount = segments;

                beam._coreLr = MakeLine(root.transform, "Core", SoftBeamMaterial, 27);
                beam._coreLr.positionCount = segments;

                for (int i = 0; i < branchCount; i++)
                {
                    var br = MakeLine(root.transform, $"Branch_{i}", SoftBeamMaterial, 26);
                    br.positionCount = 6;
                    beam._branchLrs.Add(br);
                }
                beam.RebuildLightning();
            }
            else
            {
                beam._auraStartW = 0.13f * widthMult;
                beam._auraEndW = 0.095f * widthMult;
                beam._coreStartW = 0.048f * widthMult;
                beam._coreEndW = 0.032f * widthMult;

                beam._auraLr = MakeLine(root.transform, "Aura", SoftBeamMaterial, 25);
                beam._auraLr.positionCount = 2;
                beam._auraLr.SetPosition(0, a);
                beam._auraLr.SetPosition(1, b);

                beam._coreLr = MakeLine(root.transform, "Core", SoftBeamMaterial, 26);
                beam._coreLr.positionCount = 2;
                beam._coreLr.SetPosition(0, a);
                beam._coreLr.SetPosition(1, b);
            }

            beam.ApplyVisuals(1f);
        }

        // True recursive midpoint-displacement fractal zigzag (sharp electric kinks!)
        private void RebuildLightning()
        {
            int count = _auraLr.positionCount; // 17 = 2^4 + 1
            var pts = new Vector3[count];
            pts[0] = _a;
            pts[count - 1] = _b;

            Vector3 dir = _b - _a;
            float dist = dir.magnitude;
            Vector3 perp = dist > 0.001f ? new Vector3(-dir.y, dir.x, 0f) / dist : Vector3.right;
            float amp = Mathf.Min(dist * 0.19f, Mathf.Max(0.32f, _jagged * 1.45f));

            // Iterative midpoint subdivision (powers of 2: step 16 -> 8 -> 4 -> 2 -> 1)
            int step = count - 1;
            float curAmp = amp;
            while (step > 1)
            {
                int half = step / 2;
                for (int i = 0; i < count - 1; i += step)
                {
                    Vector3 mid = (pts[i] + pts[i + step]) * 0.5f;
                    // Bias sharp alternating zigzags so consecutive kinks snap crisply
                    float kick = Random.Range(-curAmp, curAmp);
                    if (Mathf.Abs(kick) < curAmp * 0.25f)
                        kick = (Random.value < 0.5f ? -1f : 1f) * curAmp * 0.45f;
                    pts[i + half] = mid + perp * kick;
                }
                step = half;
                curAmp *= 0.54f;
            }

            // Copy EXACT SAME polyline to both Aura and Core (zero water-hose splitting!)
            _auraLr.SetPositions(pts);
            _coreLr.SetPositions(pts);

            // Spawn jagged thinner diagonal branches off random interior vertices
            Vector3 fwd = dist > 0.001f ? dir / dist : Vector3.down;
            for (int b = 0; b < _branchLrs.Count; b++)
            {
                var br = _branchLrs[b];
                int anchorIdx = Random.Range(2, count - 4);
                Vector3 start = pts[anchorIdx];
                float side = (b % 2 == 0) ? 1f : -1f;
                if (Random.value < 0.25f) side = -side;
                Vector3 bDir = (fwd * Random.Range(0.75f, 1.1f) + perp * (side * Random.Range(0.45f, 0.95f))).normalized;
                float bLen = dist * Random.Range(0.18f, 0.34f);
                Vector3 bPerp = new Vector3(-bDir.y, bDir.x, 0f);

                int bc = br.positionCount;
                br.SetPosition(0, start);
                for (int k = 1; k < bc; k++)
                {
                    float t = k / (float)(bc - 1);
                    float jitter = Random.Range(-0.18f, 0.18f) * bLen * (0.4f + 0.6f * (1f - t));
                    br.SetPosition(k, start + bDir * (bLen * t) + bPerp * jitter);
                }
            }
        }

        private void ApplyVisuals(float norm)
        {
            if (_isLightning)
            {
                // Sharp high-voltage strobe flicker during first half, rapid razor fade-out
                float strobe = norm > 0.35f
                    ? (Mathf.Sin((Time.time + _seedPhase) * 95f) > -0.35f ? 1f : 0.32f)
                    : 1f;
                float a = Mathf.Clamp01(Mathf.Pow(norm, 1.35f)) * strobe * _baseColor.a;

                float wFade = Mathf.Lerp(0.45f, 1.0f, norm);
                _auraLr.startWidth = _auraStartW * wFade;
                _auraLr.endWidth = _auraEndW * wFade;
                var ac = _baseColor;
                ac.a = a * 0.92f;
                _auraLr.startColor = ac;
                _auraLr.endColor = new Color(ac.r, ac.g, ac.b, ac.a * 0.85f);

                _coreLr.startWidth = _coreStartW * wFade;
                _coreLr.endWidth = _coreEndW * wFade;
                var cc = new Color(1f, 1f, 1f, Mathf.Clamp01(a * 1.15f));
                _coreLr.startColor = cc;
                _coreLr.endColor = new Color(1f, 1f, 1f, cc.a * 0.90f);

                for (int b = 0; b < _branchLrs.Count; b++)
                {
                    var br = _branchLrs[b];
                    br.startWidth = _coreStartW * 0.95f * wFade;
                    br.endWidth = 0.008f;
                    var bc = Color.Lerp(_baseColor, Color.white, 0.55f);
                    bc.a = a * 0.82f;
                    br.startColor = bc;
                    br.endColor = new Color(bc.r, bc.g, bc.b, 0f);
                }
            }
            else
            {
                float a = norm * norm * _baseColor.a;
                float wScale = Mathf.Lerp(0.28f, 1.0f, norm);
                _auraLr.startWidth = _auraStartW * wScale;
                _auraLr.endWidth = _auraEndW * wScale;
                var ac = _baseColor;
                ac.a = a;
                _auraLr.startColor = ac;
                _auraLr.endColor = ac;

                _coreLr.startWidth = _coreStartW * wScale;
                _coreLr.endWidth = _coreEndW * wScale;
                var cc = new Color(1f, 1f, 1f, a * 0.9f);
                _coreLr.startColor = cc;
                _coreLr.endColor = cc;
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            float norm = Mathf.Clamp01(_life / _maxLife);
            if (_crackle && _isLightning)
            {
                _crackleTick -= Time.deltaTime;
                if (_crackleTick <= 0f)
                {
                    _crackleTick = 0.036f;
                    RebuildLightning();
                }
            }
            ApplyVisuals(norm);
        }
    }
}
