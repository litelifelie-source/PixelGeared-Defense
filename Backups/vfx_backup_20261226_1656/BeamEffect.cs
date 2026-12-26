using UnityEngine;

namespace PixelRandomDefense
{
    public class BeamEffect : MonoBehaviour
    {
        private LineRenderer _lr;
        private float _life;
        private float _maxLife;

        public static void Spawn(Vector3 a, Vector3 b, Color color, float duration = 0.14f, float widthMult = 1f)
        {
            var go = new GameObject("Beam");
            var beam = go.AddComponent<BeamEffect>();
            beam._lr = go.AddComponent<LineRenderer>();
            beam._lr.positionCount = 3;
            beam._lr.useWorldSpace = true;
            beam._lr.startWidth = 0.1f * widthMult;
            beam._lr.endWidth = 0.06f * widthMult;
            beam._lr.sortingOrder = 25;
            beam._lr.material = new Material(Shader.Find("Sprites/Default"));
            beam._lr.startColor = color;
            beam._lr.endColor = color;
            Vector3 mid = (a + b) * 0.5f + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), 0f);
            beam._lr.SetPosition(0, a);
            beam._lr.SetPosition(1, mid);
            beam._lr.SetPosition(2, b);
            beam._life = duration;
            beam._maxLife = duration;
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            float a = Mathf.Clamp01(_life / _maxLife);
            var c = _lr.startColor;
            c.a = a;
            _lr.startColor = c;
            _lr.endColor = c;
        }
    }
}
