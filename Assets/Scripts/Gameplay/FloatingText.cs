using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class FloatingText : MonoBehaviour
    {
        private const int MaxActive = 56;
        private static readonly Queue<FloatingText> Pool = new();
        private static readonly List<FloatingText> Active = new(MaxActive);
        private static Transform _poolRoot;

        private TextMesh _tm;
        private float _life;
        private float _maxLife = 0.7f;
        private GameLang _appliedLang = (GameLang)(-1);
        private bool _inPool;

        private static FloatingText Acquire()
        {
            while (Pool.Count > 0)
            {
                var item = Pool.Dequeue();
                if (item != null)
                {
                    item._inPool = false;
                    item.gameObject.SetActive(true);
                    Active.Add(item);
                    return item;
                }
            }

            if (Active.Count >= MaxActive)
            {
                // Recycle oldest active floating text to prevent unbounded TextMesh churn
                for (int i = 0; i < Active.Count; i++)
                {
                    var old = Active[i];
                    if (old == null)
                    {
                        Active.RemoveAt(i);
                        i--;
                        continue;
                    }
                    Active.RemoveAt(i);
                    Active.Add(old);
                    return old;
                }
            }

            if (_poolRoot == null)
            {
                var rootGo = new GameObject("FloatingTextPool");
                _poolRoot = rootGo.transform;
            }
            var go = new GameObject("FloatingText");
            go.transform.SetParent(_poolRoot, false);
            var ft = go.AddComponent<FloatingText>();
            ft._tm = go.AddComponent<TextMesh>();
            ft._tm.fontSize = 30;
            ft._tm.anchor = TextAnchor.MiddleCenter;
            ft._tm.alignment = TextAlignment.Center;
            go.GetComponent<MeshRenderer>().sortingOrder = 50;
            Active.Add(ft);
            return ft;
        }

        private void Release()
        {
            if (_inPool) return;
            _inPool = true;
            Active.Remove(this);
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }

        public static void Spawn(Vector3 pos, string text, Color color, float charSize = 0.08f)
        {
            var ft = Acquire();
            ft.transform.position = pos;
            ft._tm.text = text;
            ft._tm.characterSize = charSize;
            ft._tm.color = color;
            ft._life = 0.7f;
            ft._maxLife = 0.7f;
            if (ft._appliedLang != Loc.Current)
            {
                ft._appliedLang = Loc.Current;
                Loc.ApplyFont(ft._tm);
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Release();
                return;
            }
            transform.position += Vector3.up * (0.9f * Time.deltaTime);
            var c = _tm.color;
            c.a = Mathf.Clamp01(_life / _maxLife);
            _tm.color = c;
        }
    }
}
