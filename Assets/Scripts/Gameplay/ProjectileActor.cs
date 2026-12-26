using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class ProjectileActor : MonoBehaviour
    {
        private EnemyActor _target;
        private Vector3 _lastTargetPos;
        private UnitActor _attacker;
        private float _dmg;
        private float _speed;
        private Color _color;
        private float _splash;
        private float _slow;
        private float _slowDur;
        private float _crit;
        private int _chain;

        public void Init(EnemyActor target, UnitActor attacker, float dmg, float speed, Color color,
            float splash, float slow, float slowDur, float crit, int chain)
        {
            _target = target;
            _lastTargetPos = target.transform.position;
            _attacker = attacker;
            _dmg = dmg;
            _speed = speed;
            _color = color;
            _splash = splash;
            _slow = slow;
            _slowDur = slowDur;
            _crit = crit;
            _chain = chain;

            var sr = gameObject.AddComponent<SpriteRenderer>();
            bool isTrans = _attacker != null && _attacker.Def.Tier >= UnitTier.Transcendent;
            sr.sprite = isTrans ? PixelSpriteGenerator.GetDiamondSprite() : PixelSpriteGenerator.GetSquareSprite();
            sr.color = color;
            sr.sortingOrder = 22;
            float size = isTrans ? 0.42f : (splash > 0f ? 0.22f : 0.14f);
            transform.localScale = new Vector3(size, size, 1f);
            if (isTrans)
            {
                var core = new GameObject("Core");
                core.transform.SetParent(transform, false);
                var cSr = core.AddComponent<SpriteRenderer>();
                cSr.sprite = PixelSpriteGenerator.GetDiamondSprite();
                cSr.color = Color.white;
                cSr.sortingOrder = 23;
                core.transform.localScale = Vector3.one * 0.55f;
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.Mode != GameMode.Playing) return;
            float dt = Time.deltaTime * GameManager.Instance.GameSpeed;

            if (_target != null && _target.Hp > 0f)
            {
                _lastTargetPos = _target.transform.position;
            }

            Vector3 dir = _lastTargetPos - transform.position;
            float dist = dir.magnitude;
            float step = _speed * dt;
            if (dist <= step + 0.12f)
            {
                Impact();
                Destroy(gameObject);
            }
            else
            {
                transform.position += dir.normalized * step;
            }
        }

        private void Impact()
        {
            if (_attacker != null && _attacker.Def.Tier >= UnitTier.Transcendent)
            {
                ShockwaveRing.Spawn(_lastTargetPos, _color, 0.25f, Mathf.Max(1.35f, _splash * 1.1f), 0.34f);
                ParticleBurst.Spawn(_lastTargetPos, _color, 10, 3.2f, 0.14f);
            }
            bool crit = _crit > 0f && Random.value < _crit;
            if (_splash > 0f)
            {
                if (_target != null && _target.Hp > 0f)
                    _target.TakeDamage(_dmg, _attacker, crit, _slow, _slowDur);
                GameManager.Instance.ApplySplashDamage(_lastTargetPos, _splash, _dmg * 0.7f, _target, _attacker, _slow, _slowDur);
            }
            else if (_target != null && _target.Hp > 0f)
            {
                _target.TakeDamage(_dmg, _attacker, crit, _slow, _slowDur);
            }

            if (_chain > 0 && _target != null)
            {
                var hit = new HashSet<int> { _target.GetInstanceID() };
                var prev = _target;
                for (int i = 0; i < _chain; i++)
                {
                    var next = GameManager.Instance.FindClosestEnemy(prev.transform.position, 2.2f, hit);
                    if (next == null) break;
                    hit.Add(next.GetInstanceID());
                    next.TakeDamage(_dmg * 0.65f, _attacker);
                    BeamEffect.Spawn(prev.transform.position, next.transform.position, _color, 0.12f);
                    prev = next;
                }
            }
        }
    }
}
