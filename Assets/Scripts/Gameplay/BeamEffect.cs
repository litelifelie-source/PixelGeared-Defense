using UnityEngine;

namespace PixelRandomDefense
{
    public class BeamEffect : MonoBehaviour
    {
        private LineRenderer _lr;
        private float _life;
        private float _maxLife;
        private float _startW;
        private float _endW;
        private Color _baseColor;
        private bool _crackle;
        private Vector3 _a, _b;
        private float _jagged;
        private float _crackleTick;

        public static void Spawn(Vector3 a, Vector3 b, Color color, float duration = 0.14f, float widthMult = 1f)
        {
            SpawnInternal(a, b, color, duration, widthMult, 4, 0.22f, false, true);
        }

        public static void SpawnLightning(Vector3 a, Vector3 b, Color color, float duration = 0.28f, float widthMult = 1.6f, float jaggedness = 0.34f)
        {
            SpawnInternal(a, b, color, duration, widthMult, 9, jaggedness, true, true);
        }

        private static void SpawnInternal(Vector3 a, Vector3 b, Color color, float duration, float widthMult, int segments, float jaggedness, bool crackle, bool additive)
        {
            var go = new GameObject("Beam");
            var beam = go.AddComponent<BeamEffect>();
            beam._lr = go.AddComponent<LineRenderer>();
            beam._lr.positionCount = segments;
            beam._lr.useWorldSpace = true;
            beam._startW = 0.11f * widthMult;
            beam._endW = 0.065f * widthMult;
            beam._lr.startWidth = beam._startW;
            beam._lr.endWidth = beam._endW;
            beam._lr.numCapVertices = 4;
            beam._lr.numCornerVertices = 2;
            beam._lr.sortingOrder = 25;
            beam._lr.material = additive ? VfxTextureLibrary.AdditiveMaterial : VfxTextureLibrary.AlphaMaterial;
            beam._baseColor = color;
            beam._lr.startColor = color;
            beam._lr.endColor = color;
            beam._a = a;
            beam._b = b;
            beam._jagged = jaggedness;
            beam._crackle = crackle;
            beam._life = duration;
            beam._maxLife = duration;
            beam.RebuildPoints();
        }

        private void RebuildPoints()
        {
            int count = _lr.positionCount;
            Vector3 dir = _b - _a;
            Vector3 perp = dir.sqrMagnitude > 0.0001f ? new Vector3(-dir.y, dir.x, 0f).normalized : Vector3.right;
            _lr.SetPosition(0, _a);
            _lr.SetPosition(count - 1, _b);
            for (int i = 1; i < count - 1; i++)
            {
                float t = i / (float)(count - 1);
                float env = Mathf.Sin(t * Mathf.PI); // pin endpoints cleanly
                Vector3 p = Vector3.Lerp(_a, _b, t) + perp * (Random.Range(-_jagged, _jagged) * env);
                _lr.SetPosition(i, p);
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
            if (_crackle)
            {
                _crackleTick -= Time.deltaTime;
                if (_crackleTick <= 0f)
                {
                    _crackleTick = 0.045f;
                    RebuildPoints();
                }
            }
            float wScale = Mathf.Lerp(0.28f, 1.0f, norm);
            _lr.startWidth = _startW * wScale;
            _lr.endWidth = _endW * wScale;
            var c = _baseColor;
            c.a = norm * norm;
            _lr.startColor = c;
            _lr.endColor = c;
        }
    }
}
