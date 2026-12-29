using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class ParticleBurst : MonoBehaviour
    {
        private const int MaxActive = 160;
        private static readonly Queue<ParticleBurst> Pool = new();
        private static readonly List<ParticleBurst> Active = new(MaxActive);
        private static Transform _poolRoot;

        private Vector3 _velocity;
        private float _life;
        private float _maxLife;
        private SpriteRenderer _sr;
        private float _startScale;
        private bool _inPool;

        private static ParticleBurst Acquire(Sprite sq)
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
                var rootGo = new GameObject("ParticlePool");
                _poolRoot = rootGo.transform;
            }
            var go = new GameObject("Px");
            go.transform.SetParent(_poolRoot, false);
            var p = go.AddComponent<ParticleBurst>();
            p._sr = go.AddComponent<SpriteRenderer>();
            p._sr.sprite = sq;
            p._sr.sortingOrder = 35;
            Active.Add(p);
            return p;
        }

        private void Release()
        {
            if (_inPool) return;
            _inPool = true;
            Active.Remove(this);
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }

        public static void Spawn(Vector3 pos, Color color, int count = 10, float speed = 2.6f, float size = 0.14f, float life = 0.42f)
        {
            var mode = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            if (mode == EffectMode.Off || count <= 0) return;
            if (mode == EffectMode.Reduced)
            {
                count = Mathf.Max(1, Mathf.CeilToInt(count * 0.35f));
                color.a *= 0.6f;
                life *= 0.72f;
            }
            var sq = PixelSpriteGenerator.GetSquareSprite();
            for (int i = 0; i < count; i++)
            {
                var p = Acquire(sq);
                p.transform.position = pos;
                p._sr.color = color;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float spd = speed * Random.Range(0.45f, 1.25f);
                p._velocity = new Vector3(Mathf.Cos(ang) * spd, Mathf.Sin(ang) * spd, 0f);
                p._life = life * Random.Range(0.6f, 1.15f);
                p._maxLife = p._life;
                p._startScale = size * Random.Range(0.75f, 1.35f);
                p.transform.localScale = new Vector3(p._startScale, p._startScale, 1f);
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
            transform.position += _velocity * Time.deltaTime;
            _velocity *= 0.92f;
            float t = Mathf.Clamp01(_life / _maxLife);
            var c = _sr.color;
            c.a = t;
            _sr.color = c;
            float s = _startScale * (0.4f + 0.6f * t);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
