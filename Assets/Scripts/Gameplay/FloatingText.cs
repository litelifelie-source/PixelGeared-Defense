using UnityEngine;

namespace PixelRandomDefense
{
    public class FloatingText : MonoBehaviour
    {
        private TextMesh _tm;
        private float _life = 0.7f;
        private float _maxLife = 0.7f;

        public static void Spawn(Vector3 pos, string text, Color color, float charSize = 0.08f)
        {
            var go = new GameObject("FloatingText");
            go.transform.position = pos;
            var ft = go.AddComponent<FloatingText>();
            ft._tm = go.AddComponent<TextMesh>();
            ft._tm.text = text;
            ft._tm.fontSize = 30;
            ft._tm.characterSize = charSize;
            ft._tm.anchor = TextAnchor.MiddleCenter;
            ft._tm.alignment = TextAlignment.Center;
            ft._tm.color = color;
            Loc.ApplyFont(ft._tm);
            go.GetComponent<MeshRenderer>().sortingOrder = 50;
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            transform.position += Vector3.up * (0.9f * Time.deltaTime);
            var c = _tm.color;
            c.a = Mathf.Clamp01(_life / _maxLife);
            _tm.color = c;
        }
    }
}
