using UnityEngine;

namespace PixelRandomDefense
{
    public class ShockwaveRing : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _life;
        private float _maxLife;
        private float _startScale;
        private float _endScale;
        private Color _baseColor;

        public static void Spawn(Vector3 pos, Color color, float startScale = 0.25f, float endScale = 1.6f, float duration = 0.35f)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off) return;
            if (mode == EffectMode.Reduced)
            {
                color.a *= 0.42f;
                duration *= 0.75f;
            }
            var go = new GameObject("ShockwaveRing");
            go.transform.position = pos;
            var sw = go.AddComponent<ShockwaveRing>();
            sw._sr = go.AddComponent<SpriteRenderer>();
            sw._sr.sprite = VfxTextureLibrary.GlowRing;
            sw._sr.sharedMaterial = VfxTextureLibrary.AdditiveMaterial;
            sw._sr.sortingOrder = 22;
            sw._baseColor = color;
            sw._sr.color = color;
            sw._startScale = startScale;
            sw._endScale = endScale;
            sw._life = duration;
            sw._maxLife = duration;
            go.transform.localScale = Vector3.one * startScale;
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
            float easeOut = 1f - (1f - t) * (1f - t) * (1f - t);
            float s = Mathf.Lerp(_startScale, _endScale, easeOut);
            transform.localScale = new Vector3(s, s, 1f);
            var c = _baseColor;
            c.a = (1f - t) * (1f - t * 0.4f) * 0.95f * _baseColor.a;
            _sr.color = c;
        }
    }
}
