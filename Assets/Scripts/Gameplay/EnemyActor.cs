using UnityEngine;

namespace PixelRandomDefense
{
    public class EnemyActor : MonoBehaviour
    {
        public string EnemyType { get; private set; }
        public bool IsBoss { get; private set; }
        public float Hp { get; private set; }
        public float MaxHp { get; private set; }
        public float Speed { get; private set; }
        public float Distance { get; private set; }
        public int GoldReward { get; private set; }
        public int GemReward { get; private set; }
        public bool IsBounty { get; private set; }
        public string BountyName { get; private set; }
        public float BountyTimeLeft { get; private set; }

        private SpriteRenderer _sr;
        private TextMesh _bountyBadge;
        private Transform _hpFill;
        private SpriteRenderer _hpFillSr;
        private float _slowFactor = 1f;
        private float _slowTimer;
        private float _hitFlash;

        public void Init(string type, bool isBoss, float hp, float speed, int reward, int gemReward = 0, bool isBounty = false, string bountyName = null)
        {
            EnemyType = type;
            IsBoss = isBoss;
            Hp = hp;
            MaxHp = hp;
            Speed = speed;
            GoldReward = reward;
            GemReward = gemReward;
            IsBounty = isBounty;
            BountyName = bountyName;

            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = PixelSpriteGenerator.GetEnemySprite(type);
            _sr.sortingOrder = (isBoss || isBounty) ? 15 : 8;
            if (isBounty)
            {
                BountyTimeLeft = 60f;
                _sr.color = new Color(1f, 0.92f, 0.65f);
                var badge = new GameObject("BountyBadge");
                badge.transform.SetParent(transform, false);
                badge.transform.localPosition = new Vector3(0f, 0.85f, 0f);
                _bountyBadge = badge.AddComponent<TextMesh>();
                _bountyBadge.text = Loc.F("현상범! {0}s", "WANTED! {0}s", "賞金首! {0}s", "通缉! {0}s", 60);
                _bountyBadge.fontSize = 24;
                _bountyBadge.characterSize = 0.068f;
                _bountyBadge.anchor = TextAnchor.MiddleCenter;
                _bountyBadge.alignment = TextAlignment.Center;
                _bountyBadge.color = GameData.Hex("#ffd152");
                badge.GetComponent<MeshRenderer>().sortingOrder = 18;
                Loc.ApplyFont(_bountyBadge);
            }

            float barW = isBoss ? 1.1f : 0.7f;
            float barH = isBoss ? 0.14f : 0.09f;
            float yOff = isBoss ? 0.85f : 0.56f;

            var bgObj = new GameObject("HpBg");
            bgObj.transform.SetParent(transform, false);
            bgObj.transform.localPosition = new Vector3(0f, yOff, 0f);
            bgObj.transform.localScale = new Vector3(barW + 0.06f, barH + 0.04f, 1f);
            var bgSr = bgObj.AddComponent<SpriteRenderer>();
            bgSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            bgSr.color = Color.black;
            bgSr.sortingOrder = 16;

            var fillObj = new GameObject("HpFill");
            fillObj.transform.SetParent(transform, false);
            fillObj.transform.localPosition = new Vector3(0f, yOff, 0f);
            fillObj.transform.localScale = new Vector3(barW, barH, 1f);
            _hpFill = fillObj.transform;
            _hpFillSr = fillObj.AddComponent<SpriteRenderer>();
            _hpFillSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            _hpFillSr.color = isBoss ? GameData.Hex("#ff5c8a") : GameData.Hex("#4ade80");
            _hpFillSr.sortingOrder = 17;

            transform.position = BoardManager.Instance.PositionOnTrack(0f);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.Mode != GameMode.Playing) return;
            float dt = Time.deltaTime * GameManager.Instance.GameSpeed;

            if (IsBounty && Hp > 0f)
            {
                BountyTimeLeft -= dt;
                if (_bountyBadge != null)
                {
                    int sec = Mathf.Max(0, Mathf.CeilToInt(BountyTimeLeft));
                    _bountyBadge.text = Loc.F("현상범! {0}s", "WANTED! {0}s", "賞金首! {0}s", "通缉! {0}s", sec);
                    Loc.ApplyFont(_bountyBadge);
                    _bountyBadge.color = sec <= 15 ? GameData.Hex("#ff4d6d") : GameData.Hex("#ffd152");
                }
                if (BountyTimeLeft <= 0f)
                {
                    GameManager.Instance.OnBountyExpired(this);
                    Destroy(gameObject);
                    return;
                }
            }

            if (_slowTimer > 0f)
            {
                _slowTimer -= dt;
                if (_slowTimer <= 0f) _slowFactor = 1f;
            }
            if (_hitFlash > 0f) _hitFlash -= dt;

            if (_hitFlash > 0f)
            {
                _sr.color = new Color(1f, 0.85f, 0.85f);
                float sq = 1f + (_hitFlash / 0.1f) * 0.22f;
                transform.localScale = new Vector3(sq, 2f - sq, 1f);
            }
            else
            {
                transform.localScale = Vector3.one;
                if (_slowTimer > 0f) _sr.color = GameData.Hex("#93c5fd");
                else _sr.color = Color.white;
            }

            Vector3 prev = transform.position;
            float globalSlow = GameManager.Instance != null ? Mathf.Clamp(GameManager.Instance.BlessingEnemySlowPct, 0f, 0.60f) : 0f;
            Distance += Speed * _slowFactor * (1f - globalSlow) * dt;
            Vector3 pos = BoardManager.Instance.PositionOnTrack(Distance);
            if (Mathf.Abs(pos.x - prev.x) > 0.002f) _sr.flipX = pos.x < prev.x;
            float bob = Mathf.Abs(Mathf.Sin(Time.time * 7.5f + GetInstanceID())) * 0.09f;
            transform.position = pos + new Vector3(0f, bob, 0f);
        }

        public void TakeDamage(float rawDmg, UnitActor attacker, bool isCrit = false, float slowAmt = 0f, float slowDur = 0f)
        {
            if (Hp <= 0f) return;
            var gm = GameManager.Instance;
            float critMult = gm != null ? gm.GetCritMultiplier() : 1.8f;
            float bossMult = (gm != null && (IsBoss || IsBounty)) ? gm.GetBossDamageMult() : 1f;
            float execMult = gm != null ? gm.GetExecuteMult(Hp, MaxHp) : 1f;
            float firstMult = gm != null ? gm.GetFirstStrikeMult(Hp, MaxHp) : 1f;
            float dmg = Mathf.Round(rawDmg * (isCrit ? critMult : 1f) * bossMult * execMult * firstMult);
            Hp -= dmg;
            _hitFlash = 0.1f;

            if (slowAmt > 0f)
            {
                _slowFactor = Mathf.Min(_slowFactor, 1f - slowAmt);
                _slowTimer = Mathf.Max(_slowTimer, slowDur);
            }

            float ratio = Mathf.Clamp01(Hp / MaxHp);
            float barW = IsBoss ? 1.1f : 0.7f;
            _hpFill.localScale = new Vector3(barW * ratio, _hpFill.localScale.y, 1f);
            _hpFill.localPosition = new Vector3(-barW * (1f - ratio) * 0.5f, _hpFill.localPosition.y, 0f);
            if (!IsBoss)
            {
                _hpFillSr.color = ratio > 0.5f ? GameData.Hex("#4ade80") : ratio > 0.25f ? GameData.Hex("#facc15") : GameData.Hex("#ef4444");
            }

            if (isCrit)
                FloatingText.Spawn(transform.position + Vector3.up * 0.35f, $"CRIT {dmg}!", GameData.Hex("#fde047"), 0.1f);
            else if (gm == null || gm.EffectMode != EffectMode.Off)
                FloatingText.Spawn(transform.position + new Vector3(Random.Range(-0.2f, 0.2f), 0.25f, 0f), $"{dmg}", Color.white, 0.075f);

            if (Hp <= 0f)
            {
                if (attacker != null) attacker.Kills++;
                GameManager.Instance.OnEnemyKilled(this);
                Destroy(gameObject);
            }
        }
    }
}
