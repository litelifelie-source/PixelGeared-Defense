using UnityEngine;

namespace PixelRandomDefense
{
    public class BossRoomManager : MonoBehaviour
    {
        public static BossRoomManager Instance { get; private set; }

        public static readonly Vector3 RoomCenter = new(-24f, -0.2f, 0f);
        private static readonly Vector3 MainCamPos = new(0f, 0f, -10f);
        private static readonly Vector3 BossCamPos = new(-24f, 0f, -10f);

        public struct BossStageDef
        {
            public string Name;
            public string SpriteId;
            public float MaxHp;
            public float TimeLimit;
            public int RewardGold;
            public int RewardGem;
            public Color Accent;
            public Color SpriteTint;
        }

        public static readonly BossStageDef[] Stages =
        {
            new() { Name = "킹 슬라임",        SpriteId = "slime",       MaxHp = 500f,       TimeLimit = 30f, RewardGold = 45,    RewardGem = 1,   Accent = GameData.Hex("#86efac"), SpriteTint = Color.white },
            new() { Name = "고블린 킹",        SpriteId = "goblin",      MaxHp = 1200f,      TimeLimit = 30f, RewardGold = 80,    RewardGem = 2,   Accent = GameData.Hex("#4ade80"), SpriteTint = Color.white },
            new() { Name = "해골 군주",        SpriteId = "boss3",       MaxHp = 2800f,      TimeLimit = 30f, RewardGold = 130,   RewardGem = 3,   Accent = GameData.Hex("#c084fc"), SpriteTint = Color.white },
            new() { Name = "오크 대족장",      SpriteId = "boss5",       MaxHp = 6500f,      TimeLimit = 35f, RewardGold = 210,   RewardGem = 4,   Accent = GameData.Hex("#fb923c"), SpriteTint = Color.white },
            new() { Name = "암흑 기사단장",    SpriteId = "dark_knight", MaxHp = 15000f,     TimeLimit = 35f, RewardGold = 330,   RewardGem = 6,   Accent = GameData.Hex("#a855f7"), SpriteTint = Color.white },
            new() { Name = "빙결의 사령왕",    SpriteId = "boss3",       MaxHp = 34000f,     TimeLimit = 40f, RewardGold = 490,   RewardGem = 8,   Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.68f, 0.90f, 1f) },
            new() { Name = "지옥의 전쟁군주",  SpriteId = "boss5",       MaxHp = 75000f,     TimeLimit = 40f, RewardGold = 720,   RewardGem = 10,  Accent = GameData.Hex("#f97316"), SpriteTint = new Color(1f, 0.62f, 0.45f) },
            new() { Name = "공허의 흑마기사",  SpriteId = "dark_knight", MaxHp = 160000f,    TimeLimit = 45f, RewardGold = 1050,  RewardGem = 14,  Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.92f, 0.60f, 1f) },
            new() { Name = "심연의 대마왕",    SpriteId = "boss4",       MaxHp = 340000f,    TimeLimit = 45f, RewardGold = 1500,  RewardGem = 18,  Accent = GameData.Hex("#ff5c8a"), SpriteTint = Color.white },
            new() { Name = "고대 룬 골렘왕",   SpriteId = "boss2",       MaxHp = 720000f,    TimeLimit = 50f, RewardGold = 2500,  RewardGem = 25,  Accent = GameData.Hex("#22d3ee"), SpriteTint = Color.white },
            new() { Name = "서리 거신왕",      SpriteId = "boss2",       MaxHp = 1500000f,   TimeLimit = 50f, RewardGold = 3200,  RewardGem = 28,  Accent = GameData.Hex("#7dd3fc"), SpriteTint = new Color(0.58f, 0.88f, 1f) },
            new() { Name = "화염의 심판자",    SpriteId = "boss4",       MaxHp = 3000000f,   TimeLimit = 50f, RewardGold = 4000,  RewardGem = 32,  Accent = GameData.Hex("#fb923c"), SpriteTint = new Color(1f, 0.72f, 0.40f) },
            new() { Name = "황혼의 사령대제",  SpriteId = "boss3",       MaxHp = 5600000f,   TimeLimit = 55f, RewardGold = 5000,  RewardGem = 36,  Accent = GameData.Hex("#c084fc"), SpriteTint = new Color(0.85f, 0.58f, 1f) },
            new() { Name = "심연의 군주",      SpriteId = "boss4",       MaxHp = 10000000f,  TimeLimit = 55f, RewardGold = 6500,  RewardGem = 42,  Accent = GameData.Hex("#ff4d4d"), SpriteTint = new Color(1f, 0.50f, 0.50f) },
            new() { Name = "공허의 파쇄자",    SpriteId = "boss",        MaxHp = 17000000f,  TimeLimit = 55f, RewardGold = 8200,  RewardGem = 48,  Accent = GameData.Hex("#a855f7"), SpriteTint = new Color(0.75f, 0.48f, 1f) },
            new() { Name = "불멸의 폭군",      SpriteId = "boss5",       MaxHp = 28000000f,  TimeLimit = 60f, RewardGold = 10500, RewardGem = 55,  Accent = GameData.Hex("#f43f5e"), SpriteTint = new Color(1f, 0.45f, 0.58f) },
            new() { Name = "영원의 룬황제",    SpriteId = "boss2",       MaxHp = 45000000f,  TimeLimit = 60f, RewardGold = 13500, RewardGem = 65,  Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.45f, 0.85f, 1f) },
            new() { Name = "신비의 세계포식자",SpriteId = "boss4",       MaxHp = 70000000f,  TimeLimit = 60f, RewardGold = 18000, RewardGem = 80,  Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.95f, 0.52f, 1f) },
            new() { Name = "초월의 파멸신",    SpriteId = "boss3",       MaxHp = 95000000f,  TimeLimit = 60f, RewardGold = 23000, RewardGem = 95,  Accent = GameData.Hex("#00f59b"), SpriteTint = new Color(0.62f, 1f, 0.84f) },
            new() { Name = "신성의 파괴신",    SpriteId = "boss",        MaxHp = 120000000f, TimeLimit = 60f, RewardGold = 30000, RewardGem = 120, Accent = GameData.Hex("#fff7b2"), SpriteTint = new Color(1f, 0.96f, 0.65f) },
        };

        public const int MaxRoomSlots = 8;
        public UnitActor[] RoomUnits { get; } = new UnitActor[MaxRoomSlots];

        public bool IsInBossRoom { get; private set; }
        public int SelectedRoomSlot { get; private set; } = -1;
        public int CurrentStage { get; private set; }
        public bool AllBossesCleared { get; private set; }
        public float BossHp { get; private set; }
        public float BossMaxHp { get; private set; }

        public event System.Action OnBossStateChanged;

        private SpriteRenderer _bossSr;
        private GameObject _hpBgObj;
        private Transform _hpFill;
        private SpriteRenderer _hpFillSr;
        private TextMesh _nameLabel;
        private SpriteRenderer _runeRing;
        private Vector3[] _slotPositions = new Vector3[MaxRoomSlots];
        private SpriteRenderer[] _slotBorders = new SpriteRenderer[MaxRoomSlots];
        private float _attackTick;
        private float _hitFlash;
        private Vector3 _bossBasePos;

        private void Awake()
        {
            Instance = this;
            BuildRoom();
            RefreshBossVisual();
        }

        private void BuildRoom()
        {
            var root = new GameObject("BossRoomArena");
            root.transform.SetParent(transform, false);

            // Obsidian floor tiles
            var tileSprite = BuildObsidianTileSprite();
            for (int gy = -6; gy <= 6; gy++)
            {
                for (int gx = -9; gx <= 9; gx++)
                {
                    var tObj = new GameObject("ObsidianTile");
                    tObj.transform.SetParent(root.transform, false);
                    tObj.transform.position = RoomCenter + new Vector3(gx * 1.0f, gy * 1.0f, 0f);
                    var sr = tObj.AddComponent<SpriteRenderer>();
                    sr.sprite = tileSprite;
                    sr.color = ((gx + gy) & 1) == 0 ? Color.white : new Color(0.88f, 0.85f, 0.92f);
                    sr.sortingOrder = -20;
                }
            }

            // Room center offset slightly left to account for right HUD panel
            Vector3 arenaCenter = RoomCenter + new Vector3(-2.1f, 0f, 0f);
            _bossBasePos = arenaCenter + new Vector3(0f, 0.35f, 0f);

            // Crimson outer stone frame
            var outer = new GameObject("BossRoomFrame");
            outer.transform.SetParent(root.transform, false);
            outer.transform.position = arenaCenter;
            outer.transform.localScale = new Vector3(11.4f, 7.6f, 1f);
            var outerSr = outer.AddComponent<SpriteRenderer>();
            outerSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            outerSr.color = GameData.Hex("#4c1d24");
            outerSr.sortingOrder = -12;

            var inner = new GameObject("BossRoomFloor");
            inner.transform.SetParent(root.transform, false);
            inner.transform.position = arenaCenter;
            inner.transform.localScale = new Vector3(10.6f, 6.8f, 1f);
            var innerSr = inner.AddComponent<SpriteRenderer>();
            innerSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            innerSr.color = GameData.Hex("#18121e");
            innerSr.sortingOrder = -10;

            // Summoning rune circle
            var ringObj = new GameObject("SummoningRune");
            ringObj.transform.SetParent(root.transform, false);
            ringObj.transform.position = _bossBasePos + new Vector3(0f, -0.35f, 0f);
            ringObj.transform.localScale = new Vector3(5.6f, 5.6f, 1f);
            _runeRing = ringObj.AddComponent<SpriteRenderer>();
            _runeRing.sprite = PixelSpriteGenerator.GetCircleSprite();
            _runeRing.color = new Color(1f, 0.36f, 0.54f, 0.35f);
            _runeRing.sortingOrder = -6;

            // 4 corner flame pillars
            Vector3[] corners =
            {
                arenaCenter + new Vector3(-4.9f, 3.0f, 0f),
                arenaCenter + new Vector3(4.9f, 3.0f, 0f),
                arenaCenter + new Vector3(-4.9f, -3.0f, 0f),
                arenaCenter + new Vector3(4.9f, -3.0f, 0f),
            };
            foreach (var c in corners)
            {
                var p = new GameObject("BossPillar");
                p.transform.SetParent(root.transform, false);
                p.transform.position = c;
                p.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                var pSr = p.AddComponent<SpriteRenderer>();
                pSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                pSr.color = GameData.Hex("#3a2835");
                pSr.sortingOrder = -4;

                var flame = new GameObject("Flame");
                flame.transform.SetParent(p.transform, false);
                flame.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                var fSr = flame.AddComponent<SpriteRenderer>();
                fSr.sprite = PixelSpriteGenerator.GetCircleSprite();
                fSr.color = GameData.Hex("#ff6b35");
                fSr.sortingOrder = -3;
            }

            // 4 left + 4 right unit placement slots around the Boss
            Vector3[] slotOffsets =
            {
                new(-3.8f,  1.25f, 0f),
                new(-3.8f,  0.15f, 0f),
                new(-3.8f, -0.95f, 0f),
                new(-3.8f, -2.05f, 0f),
                new( 3.8f,  1.25f, 0f),
                new( 3.8f,  0.15f, 0f),
                new( 3.8f, -0.95f, 0f),
                new( 3.8f, -2.05f, 0f),
            };
            for (int i = 0; i < MaxRoomSlots; i++)
            {
                Vector3 spos = arenaCenter + slotOffsets[i];
                _slotPositions[i] = spos;

                var bObj = new GameObject($"BossSlotBorder_{i}");
                bObj.transform.SetParent(root.transform, false);
                bObj.transform.position = spos;
                bObj.transform.localScale = new Vector3(1.02f, 1.02f, 1f);
                var bSr = bObj.AddComponent<SpriteRenderer>();
                bSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                bSr.color = GameData.Hex("#5a2a38");
                bSr.sortingOrder = -2;
                _slotBorders[i] = bSr;

                var fObj = new GameObject($"BossSlotFill_{i}");
                fObj.transform.SetParent(root.transform, false);
                fObj.transform.position = spos;
                fObj.transform.localScale = new Vector3(0.92f, 0.92f, 1f);
                var fSr = fObj.AddComponent<SpriteRenderer>();
                fSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                fSr.color = GameData.Hex("#211626");
                fSr.sortingOrder = -1;
            }

            // Boss sprite
            var bossObj = new GameObject("RoomBoss");
            bossObj.transform.SetParent(root.transform, false);
            bossObj.transform.position = _bossBasePos;
            _bossSr = bossObj.AddComponent<SpriteRenderer>();
            _bossSr.sortingOrder = 10;

            // Name label
            var labelObj = new GameObject("BossNameLabel");
            labelObj.transform.SetParent(root.transform, false);
            labelObj.transform.position = _bossBasePos + new Vector3(0f, 2.25f, 0f);
            _nameLabel = labelObj.AddComponent<TextMesh>();
            _nameLabel.fontSize = 36;
            _nameLabel.characterSize = 0.11f;
            _nameLabel.anchor = TextAnchor.MiddleCenter;
            _nameLabel.alignment = TextAlignment.Center;
            labelObj.GetComponent<MeshRenderer>().sortingOrder = 14;

            // Big Boss HP bar
            var hpBg = new GameObject("BossHpBg");
            _hpBgObj = hpBg;
            hpBg.transform.SetParent(root.transform, false);
            hpBg.transform.position = _bossBasePos + new Vector3(0f, 1.75f, 0f);
            hpBg.transform.localScale = new Vector3(6.2f, 0.34f, 1f);
            var hpBgSr = hpBg.AddComponent<SpriteRenderer>();
            hpBgSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            hpBgSr.color = Color.black;
            hpBgSr.sortingOrder = 15;

            var hpFillObj = new GameObject("BossHpFill");
            hpFillObj.transform.SetParent(root.transform, false);
            hpFillObj.transform.position = _bossBasePos + new Vector3(0f, 1.75f, 0f);
            hpFillObj.transform.localScale = new Vector3(6.0f, 0.24f, 1f);
            _hpFill = hpFillObj.transform;
            _hpFillSr = hpFillObj.AddComponent<SpriteRenderer>();
            _hpFillSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            _hpFillSr.color = GameData.Hex("#ff4d6d");
            _hpFillSr.sortingOrder = 16;
        }

        public int GetAssignedUnitCount()
        {
            int c = 0;
            for (int i = 0; i < RoomUnits.Length; i++)
                if (RoomUnits[i] != null) c++;
            return c;
        }

        public int GetSlotAtWorldPos(Vector3 worldPos)
        {
            for (int i = 0; i < _slotPositions.Length; i++)
            {
                Vector3 c = _slotPositions[i];
                if (Mathf.Abs(worldPos.x - c.x) <= 0.55f && Mathf.Abs(worldPos.y - c.y) <= 0.55f)
                    return i;
            }
            return -1;
        }

        public void SelectSlot(int idx)
        {
            SelectedRoomSlot = (idx >= 0 && idx < RoomUnits.Length && RoomUnits[idx] != null) ? idx : -1;
            RefreshSlotBorders();
            OnBossStateChanged?.Invoke();
        }

        public void ClearSelection()
        {
            if (SelectedRoomSlot == -1) return;
            SelectedRoomSlot = -1;
            RefreshSlotBorders();
            OnBossStateChanged?.Invoke();
        }

        public bool HasUnit(string unitId)
        {
            return System.Array.Exists(RoomUnits, u => u != null && u.UnitId == unitId);
        }

        public int CountUnit(string unitId)
        {
            int c = 0;
            for (int i = 0; i < RoomUnits.Length; i++)
                if (RoomUnits[i] != null && RoomUnits[i].UnitId == unitId) c++;
            return c;
        }

        public bool ConsumeUnit(string unitId)
        {
            int idx = System.Array.FindIndex(RoomUnits, u => u != null && u.UnitId == unitId);
            if (idx == -1) return false;
            GearSystem.ReturnUnitGear(RoomUnits[idx]);
            Destroy(RoomUnits[idx].gameObject);
            RoomUnits[idx] = null;
            if (SelectedRoomSlot == idx) SelectedRoomSlot = -1;
            RefreshSlotBorders();
            OnBossStateChanged?.Invoke();
            return true;
        }

        public UnitActor GetSelectedUnit()
        {
            if (SelectedRoomSlot < 0 || SelectedRoomSlot >= RoomUnits.Length) return null;
            return RoomUnits[SelectedRoomSlot];
        }

        public void RefreshSlotBorders()
        {
            for (int i = 0; i < _slotBorders.Length; i++)
            {
                if (_slotBorders[i] == null) continue;
                if (i == SelectedRoomSlot && RoomUnits[i] != null)
                    _slotBorders[i].color = Color.white;
                else if (RoomUnits[i] != null)
                    _slotBorders[i].color = GameData.TierColors[RoomUnits[i].Def.Tier];
                else
                    _slotBorders[i].color = GameData.Hex("#5a2a38");
            }
        }

        public bool RecallSelectedUnit()
        {
            var gm = GameManager.Instance;
            if (gm == null || SelectedRoomSlot < 0 || RoomUnits[SelectedRoomSlot] == null) return false;
            var u = RoomUnits[SelectedRoomSlot];
            if (!gm.ReturnUnitFromBossRoom(u)) return false;
            RoomUnits[SelectedRoomSlot] = null;
            SelectedRoomSlot = -1;
            RefreshSlotBorders();
            gm.GrantBonus(0, 0, $"[{u.Def.Name}] 을(를) 메인 보드로 복귀시켰습니다.");
            OnBossStateChanged?.Invoke();
            return true;
        }

        public bool AssignUnit(UnitActor unit)
        {
            if (unit == null) return false;
            int idx = System.Array.FindIndex(RoomUnits, u => u == null);
            if (idx == -1) return false;
            RoomUnits[idx] = unit;
            unit.SetBossRoomPosition(_slotPositions[idx]);
            RefreshSlotBorders();
            ParticleBurst.Spawn(_slotPositions[idx], GameData.TierColors[unit.Def.Tier], 10, 2.2f, 0.12f);
            OnBossStateChanged?.Invoke();
            return true;
        }

        public void RecallAllUnits()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            int returned = 0;
            for (int i = 0; i < RoomUnits.Length; i++)
            {
                var u = RoomUnits[i];
                if (u == null) continue;
                if (gm.ReturnUnitFromBossRoom(u))
                {
                    RoomUnits[i] = null;
                    returned++;
                }
            }
            SelectedRoomSlot = -1;
            RefreshSlotBorders();
            if (returned > 0)
                gm.GrantBonus(0, 0, $"보스룸 유닛 {returned}명을 메인 보드로 복귀시켰습니다.");
            OnBossStateChanged?.Invoke();
        }

        public void ClearRoom()
        {
            CurrentStage = 0;
            AllBossesCleared = false;
            SelectedRoomSlot = -1;
            for (int i = 0; i < RoomUnits.Length; i++)
            {
                if (RoomUnits[i] != null) Destroy(RoomUnits[i].gameObject);
                RoomUnits[i] = null;
            }
            RefreshSlotBorders();
            var st = GetCurrentStageDef();
            BossMaxHp = st.MaxHp;
            BossHp = st.MaxHp;
            RefreshBossVisual();
            OnBossStateChanged?.Invoke();
        }

        public void ToggleView()
        {
            IsInBossRoom = !IsInBossRoom;
            if (!IsInBossRoom) SelectedRoomSlot = -1;
            RefreshSlotBorders();
            GameManager.Instance?.SetCameraBasePos(IsInBossRoom ? BossCamPos : MainCamPos);
            OnBossStateChanged?.Invoke();
        }

        public BossStageDef GetCurrentStageDef() => Stages[Mathf.Clamp(CurrentStage, 0, Stages.Length - 1)];

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Mode != GameMode.Playing) return;

            float dt = Time.deltaTime * gm.GameSpeed;

            if (_runeRing != null)
            {
                float pulse = 5.4f + Mathf.Sin(Time.time * 3.2f) * 0.25f;
                _runeRing.transform.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (_bossSr != null)
            {
                float bob = Mathf.Sin(Time.time * 2.5f) * 0.14f;
                _bossSr.transform.position = _bossBasePos + new Vector3(0f, bob, 0f);
                if (_hitFlash > 0f)
                {
                    _hitFlash = Mathf.Max(0f, _hitFlash - dt);
                    _bossSr.color = _hitFlash > 0f ? new Color(1f, 0.65f, 0.65f) : GetCurrentStageDef().SpriteTint;
                    float sq = 1f + (_hitFlash / 0.12f) * 0.18f;
                    _bossSr.transform.localScale = new Vector3(2.8f * sq, 2.8f * (2f - sq), 1f);
                }
                else
                {
                    _bossSr.color = GetCurrentStageDef().SpriteTint;
                    _bossSr.transform.localScale = Vector3.one * 2.8f;
                }
            }

            // Stop attacking & spawning once all 20 bosses have been defeated
            if (AllBossesCleared) return;

            // Auto-attack as soon as at least 1 unit is stationed in the Boss Room
            if (GetAssignedUnitCount() <= 0) return;

            _attackTick -= dt;
            if (_attackTick <= 0f)
            {
                _attackTick = 0.35f;
                PerformSquadStrike(gm);
            }

            if (BossHp <= 0f)
            {
                OnBossDefeated();
            }
        }

        private void PerformSquadStrike(GameManager gm)
        {
            int activeUnits = 0;
            float totalDmg = 0f;
            for (int i = 0; i < RoomUnits.Length; i++)
            {
                var u = RoomUnits[i];
                if (u == null) continue;
                activeUnits++;
                float dmg = gm.GetUnitDamage(u.Def, u) * u.GetEffectiveFireRate() * Mathf.Max(1, u.Def.MultiCount) * 0.35f;
                totalDmg += dmg;
                u.TriggerVisualAttack(_bossBasePos);
                bool isTrans = u.Def.Tier >= UnitTier.Transcendent;
                if (u.Def.Tier >= UnitTier.Divine && Random.value < 0.022f)
                {
                    float s4Dmg = IsInBossRoom
                        ? u.CastSkill4OnBossRoom(_bossBasePos, gm.GetUnitDamage(u.Def, u))
                        : gm.GetUnitDamage(u.Def, u) * (u.UnitId == "twilight_azrael" ? 130.0f : (u.UnitId == "celestial_god_apollo" ? 129.0f : (u.UnitId == "winter_dream_aria" ? 128.0f : (u.UnitId == "archangel_seraphim" ? 125.0f : 120.0f))));
                    totalDmg += s4Dmg;
                    continue;
                }
                if (u.Def.Tier >= UnitTier.Mystic && Random.value < 0.035f)
                {
                    float s3Dmg = IsInBossRoom
                        ? u.CastSkill3OnBossRoom(_bossBasePos, gm.GetUnitDamage(u.Def, u))
                        : gm.GetUnitDamage(u.Def, u) * (u.UnitId == "twilight_azrael" ? 72.0f : (u.UnitId == "celestial_god_apollo" ? 71.0f : (u.UnitId == "winter_dream_aria" ? 70.0f : (u.UnitId == "archangel_seraphim" ? 68.0f : (u.UnitId == "god_elperto" ? 65.0f : (u.UnitId == "annihilation_azrael" ? 45.0f : (u.UnitId == "radiant_wave_apollo" ? 44.5f : (u.UnitId == "hymn_frost_aria" ? 44.0f : (u.UnitId == "benevolent_seraphim" ? 42.0f : 40.0f)))))))));
                    totalDmg += s3Dmg;
                    continue;
                }
                if (u.Def.Tier >= UnitTier.Eternal && Random.value < 0.05f)
                {
                    float s2Dmg = IsInBossRoom
                        ? u.CastSkill2OnBossRoom(_bossBasePos, gm.GetUnitDamage(u.Def, u))
                        : gm.GetUnitDamage(u.Def, u) * (u.UnitId == "twilight_azrael" ? 39.0f : (u.UnitId == "celestial_god_apollo" ? 38.5f : (u.UnitId == "winter_dream_aria" ? 38.0f : (u.UnitId == "archangel_seraphim" ? 37.0f : (u.UnitId == "god_elperto" ? 36.0f : (u.UnitId == "annihilation_azrael" ? 26.5f : (u.UnitId == "radiant_wave_apollo" ? 26.2f : (u.UnitId == "hymn_frost_aria" ? 26.0f : (u.UnitId == "benevolent_seraphim" ? 25.0f : (u.UnitId == "nirvana_elperto" ? 24.0f : (u.UnitId == "azrael_of_the_end" ? 16.5f : (u.UnitId == "sacred_flame_kairos" ? 16.0f : (u.UnitId == "absolute_zero_aria" ? 15.8f : (u.UnitId == "solar_tidal_archer" ? 15.5f : (u.UnitId == "celestial_sea_seraphim" ? 14.5f : 14.0f)))))))))))))));
                    totalDmg += s2Dmg;
                    continue;
                }
                if (isTrans && Random.value < 0.08f)
                {
                    float skillDmg = IsInBossRoom
                        ? u.CastSkillOnBossRoom(_bossBasePos, gm.GetUnitDamage(u.Def, u))
                        : gm.GetUnitDamage(u.Def, u) * 4.5f;
                    totalDmg += skillDmg;
                    continue;
                }
                Vector3 hitPos = _bossBasePos + new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.4f, 0.5f), 0f);
                BeamEffect.Spawn(u.transform.position + new Vector3(0f, 0.08f, 0f), hitPos, u.Def.Color, isTrans ? 0.22f : 0.14f, isTrans ? 1.9f : 1f);
                if (isTrans && IsInBossRoom)
                {
                    BeamEffect.Spawn(u.transform.position + new Vector3(0f, 0.08f, 0f), hitPos, Color.white, 0.15f, 0.7f);
                    ShockwaveRing.Spawn(hitPos, u.Def.Color, 0.2f, 1.4f, 0.3f);
                }
            }

            if (activeUnits == 0) return;

            float rounded = Mathf.Round(totalDmg);
            BossHp = Mathf.Max(0f, BossHp - rounded);
            _hitFlash = 0.12f;

            if (IsInBossRoom)
            {
                FloatingText.Spawn(_bossBasePos + new Vector3(Random.Range(-0.7f, 0.7f), 1.05f, 0f), $"-{rounded:0}", GameData.Hex("#ffd152"), 0.15f);
                ParticleBurst.Spawn(_bossBasePos, GameData.Hex("#ff5c8a"), 6, 3.0f, 0.12f);
            }

            UpdateHpBar();
            OnBossStateChanged?.Invoke();
        }

        private void OnBossDefeated()
        {
            var st = GetCurrentStageDef();
            ParticleBurst.Spawn(_bossBasePos, st.Accent, 32, 5.2f, 0.22f);
            if (IsInBossRoom) GameManager.Instance.AddShake(0.32f, 0.38f);
            RetroAudio.Instance?.PlayMythic();

            if (CurrentStage < Stages.Length - 1)
            {
                GameManager.Instance.GrantBonus(st.RewardGold, st.RewardGem, $"보스룸 처치! [{st.Name}] +{st.RewardGold}G +{st.RewardGem}💎");
                CurrentStage++;
                var nextSt = GetCurrentStageDef();
                BossMaxHp = nextSt.MaxHp;
                BossHp = nextSt.MaxHp;
            }
            else
            {
                AllBossesCleared = true;
                BossHp = 0f;
                GameManager.Instance.GrantBonus(st.RewardGold, st.RewardGem, $"✦ 보스룸 20단계 완전 정복! [{st.Name}] +{st.RewardGold}G +{st.RewardGem}💎 ✦");
            }
            RefreshBossVisual();
            OnBossStateChanged?.Invoke();
        }

        private void RefreshBossVisual()
        {
            if (AllBossesCleared)
            {
                if (_bossSr != null) _bossSr.enabled = false;
                if (_hpBgObj != null) _hpBgObj.SetActive(false);
                if (_hpFill != null) _hpFill.gameObject.SetActive(false);
                if (_nameLabel != null)
                {
                    _nameLabel.text = $"✦ 보스룸 완전 정복! ({Stages.Length}/{Stages.Length}) ✦";
                    _nameLabel.color = GameData.Hex("#fff7b2");
                }
                if (_runeRing != null)
                {
                    var rc = GameData.Hex("#fff7b2");
                    rc.a = 0.22f;
                    _runeRing.color = rc;
                }
                return;
            }

            if (_bossSr != null) _bossSr.enabled = true;
            if (_hpBgObj != null) _hpBgObj.SetActive(true);
            if (_hpFill != null) _hpFill.gameObject.SetActive(true);

            var st = GetCurrentStageDef();
            if (_bossSr != null)
            {
                _bossSr.sprite = PixelSpriteGenerator.GetEnemySprite(st.SpriteId);
                _bossSr.color = st.SpriteTint;
                _bossSr.transform.localScale = Vector3.one * 2.8f;
            }
            if (_nameLabel != null)
            {
                _nameLabel.text = $"[보스룸 {CurrentStage + 1}/{Stages.Length}단계] {st.Name}";
                _nameLabel.color = st.Accent;
            }
            if (_runeRing != null)
            {
                var c = st.Accent;
                c.a = 0.38f;
                _runeRing.color = c;
            }
            if (BossMaxHp <= 0f)
            {
                BossMaxHp = st.MaxHp;
                BossHp = st.MaxHp;
            }
            UpdateHpBar();
        }

        private void UpdateHpBar()
        {
            if (_hpFill == null) return;
            float ratio = BossMaxHp > 0f ? Mathf.Clamp01(BossHp / BossMaxHp) : 0f;
            float w = 6.0f * ratio;
            _hpFill.localScale = new Vector3(w, 0.24f, 1f);
            _hpFill.position = _bossBasePos + new Vector3(-3.0f + w * 0.5f, 1.75f, 0f);
        }

        private static Sprite BuildObsidianTileSprite()
        {
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Color b1 = GameData.Hex("#1b1322");
            Color b2 = GameData.Hex("#24192d");
            Color crack = GameData.Hex("#3a2232");
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = (x == 0 || y == 0 || (y == 8 && x % 2 == 0)) ? crack : (((x + y) % 4 == 0) ? b2 : b1);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
