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
            new() { Name = "킹 슬라임",        SpriteId = "slime",       MaxHp = 500f,       TimeLimit = 30f, RewardGold = 25,    RewardGem = 1,   Accent = GameData.Hex("#86efac"), SpriteTint = Color.white },
            new() { Name = "고블린 킹",        SpriteId = "goblin",      MaxHp = 1200f,      TimeLimit = 30f, RewardGold = 45,    RewardGem = 2,   Accent = GameData.Hex("#4ade80"), SpriteTint = Color.white },
            new() { Name = "해골 군주",        SpriteId = "boss3",       MaxHp = 2800f,      TimeLimit = 30f, RewardGold = 70,    RewardGem = 3,   Accent = GameData.Hex("#c084fc"), SpriteTint = Color.white },
            new() { Name = "오크 대족장",      SpriteId = "boss5",       MaxHp = 6500f,      TimeLimit = 35f, RewardGold = 110,   RewardGem = 4,   Accent = GameData.Hex("#fb923c"), SpriteTint = Color.white },
            new() { Name = "암흑 기사단장",    SpriteId = "dark_knight", MaxHp = 15000f,     TimeLimit = 35f, RewardGold = 170,   RewardGem = 6,   Accent = GameData.Hex("#a855f7"), SpriteTint = Color.white },
            new() { Name = "빙결의 사령왕",    SpriteId = "boss3",       MaxHp = 34000f,     TimeLimit = 40f, RewardGold = 250,   RewardGem = 8,   Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.68f, 0.90f, 1f) },
            new() { Name = "지옥의 전쟁군주",  SpriteId = "boss5",       MaxHp = 75000f,     TimeLimit = 40f, RewardGold = 360,   RewardGem = 10,  Accent = GameData.Hex("#f97316"), SpriteTint = new Color(1f, 0.62f, 0.45f) },
            new() { Name = "공허의 흑마기사",  SpriteId = "dark_knight", MaxHp = 160000f,    TimeLimit = 45f, RewardGold = 520,   RewardGem = 14,  Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.92f, 0.60f, 1f) },
            new() { Name = "심연의 대마왕",    SpriteId = "boss4",       MaxHp = 340000f,    TimeLimit = 45f, RewardGold = 750,   RewardGem = 18,  Accent = GameData.Hex("#ff5c8a"), SpriteTint = Color.white },
            new() { Name = "고대 룬 골렘왕",   SpriteId = "boss2",       MaxHp = 720000f,    TimeLimit = 50f, RewardGold = 1150,  RewardGem = 25,  Accent = GameData.Hex("#22d3ee"), SpriteTint = Color.white },
            new() { Name = "서리 거신왕",      SpriteId = "boss2",       MaxHp = 1500000f,   TimeLimit = 50f, RewardGold = 1300,  RewardGem = 28,  Accent = GameData.Hex("#7dd3fc"), SpriteTint = new Color(0.58f, 0.88f, 1f) },
            new() { Name = "화염의 심판자",    SpriteId = "boss4",       MaxHp = 3000000f,   TimeLimit = 50f, RewardGold = 1500,  RewardGem = 32,  Accent = GameData.Hex("#fb923c"), SpriteTint = new Color(1f, 0.72f, 0.40f) },
            new() { Name = "황혼의 사령대제",  SpriteId = "boss3",       MaxHp = 5600000f,   TimeLimit = 55f, RewardGold = 1750,  RewardGem = 36,  Accent = GameData.Hex("#c084fc"), SpriteTint = new Color(0.85f, 0.58f, 1f) },
            new() { Name = "심연의 군주",      SpriteId = "boss4",       MaxHp = 10000000f,  TimeLimit = 55f, RewardGold = 2000,  RewardGem = 42,  Accent = GameData.Hex("#ff4d4d"), SpriteTint = new Color(1f, 0.50f, 0.50f) },
            new() { Name = "공허의 파쇄자",    SpriteId = "boss",        MaxHp = 17000000f,  TimeLimit = 55f, RewardGold = 2300,  RewardGem = 48,  Accent = GameData.Hex("#a855f7"), SpriteTint = new Color(0.75f, 0.48f, 1f) },
            new() { Name = "불멸의 폭군",      SpriteId = "boss5",       MaxHp = 21000000f,    TimeLimit = 60f, RewardGold = 2650,  RewardGem = 55,  Accent = GameData.Hex("#f43f5e"), SpriteTint = new Color(1f, 0.45f, 0.58f) },
            new() { Name = "영원의 룬황제",    SpriteId = "boss2",       MaxHp = 26000000f,    TimeLimit = 60f, RewardGold = 3000,  RewardGem = 65,  Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.45f, 0.85f, 1f) },
            new() { Name = "신비의 세계포식자",SpriteId = "boss4",       MaxHp = 31000000f,    TimeLimit = 60f, RewardGold = 3400,  RewardGem = 80,  Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.95f, 0.52f, 1f) },
            new() { Name = "초월의 파멸신",    SpriteId = "boss3",       MaxHp = 38000000f,    TimeLimit = 60f, RewardGold = 3850,  RewardGem = 95,  Accent = GameData.Hex("#00f59b"), SpriteTint = new Color(0.62f, 1f, 0.84f) },
            new() { Name = "신성의 파괴신",    SpriteId = "boss",        MaxHp = 45000000f,    TimeLimit = 60f, RewardGold = 4300,  RewardGem = 120,  Accent = GameData.Hex("#fff7b2"), SpriteTint = new Color(1f, 0.96f, 0.65f) },
            // Stages 21-25 (헬 25)
            new() { Name = "지옥불 파수꾼",    SpriteId = "boss5",       MaxHp = 57000000f,    TimeLimit = 60f, RewardGold = 4800,  RewardGem = 130,  Accent = GameData.Hex("#fb923c"), SpriteTint = new Color(1f, 0.56f, 0.30f) },
            new() { Name = "혈월의 검제",      SpriteId = "dark_knight", MaxHp = 72000000f,    TimeLimit = 60f, RewardGold = 5300,  RewardGem = 140,  Accent = GameData.Hex("#ef4444"), SpriteTint = new Color(1f, 0.42f, 0.42f) },
            new() { Name = "황천의 골렘제",    SpriteId = "boss2",       MaxHp = 90000000f,    TimeLimit = 60f, RewardGold = 5850,  RewardGem = 150,  Accent = GameData.Hex("#a78bfa"), SpriteTint = new Color(0.68f, 0.60f, 0.95f) },
            new() { Name = "흑염의 사령군",    SpriteId = "boss3",       MaxHp = 113000000f,   TimeLimit = 60f, RewardGold = 6450,  RewardGem = 165,  Accent = GameData.Hex("#f43f5e"), SpriteTint = new Color(0.95f, 0.38f, 0.48f) },
            new() { Name = "연옥의 대군주",    SpriteId = "boss4",       MaxHp = 140000000f,   TimeLimit = 60f, RewardGold = 7100,  RewardGem = 180,  Accent = GameData.Hex("#f97316"), SpriteTint = new Color(1f, 0.52f, 0.28f) },
            // Stages 26-30 (토먼트 30)
            new() { Name = "심해의 레비아탄",  SpriteId = "boss2",       MaxHp = 175000000f,   TimeLimit = 65f, RewardGold = 7800,  RewardGem = 195,  Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.38f, 0.78f, 1f) },
            new() { Name = "적멸의 기사왕",    SpriteId = "dark_knight", MaxHp = 220000000f,   TimeLimit = 65f, RewardGold = 8500,  RewardGem = 210,  Accent = GameData.Hex("#ff5c8a"), SpriteTint = new Color(1f, 0.48f, 0.68f) },
            new() { Name = "뇌전의 집행자",    SpriteId = "boss3",       MaxHp = 275000000f,   TimeLimit = 65f, RewardGold = 9250,  RewardGem = 225,  Accent = GameData.Hex("#fde047"), SpriteTint = new Color(1f, 0.92f, 0.48f) },
            new() { Name = "혼돈의 전쟁신",    SpriteId = "boss5",       MaxHp = 340000000f,   TimeLimit = 65f, RewardGold = 10000, RewardGem = 245,  Accent = GameData.Hex("#c084fc"), SpriteTint = new Color(0.84f, 0.48f, 1f) },
            new() { Name = "고통의 대마신",    SpriteId = "boss",        MaxHp = 420000000f,   TimeLimit = 65f, RewardGold = 10800, RewardGem = 265,  Accent = GameData.Hex("#f43f5e"), SpriteTint = new Color(1f, 0.36f, 0.56f) },
            // Stages 31-35 (신화 35)
            new() { Name = "성운의 거신병",    SpriteId = "boss2",       MaxHp = 510000000f,   TimeLimit = 65f, RewardGold = 11600, RewardGem = 285,  Accent = GameData.Hex("#818cf8"), SpriteTint = new Color(0.62f, 0.68f, 1f) },
            new() { Name = "빙하의 성좌왕",    SpriteId = "boss3",       MaxHp = 620000000f,   TimeLimit = 65f, RewardGold = 12500, RewardGem = 305,  Accent = GameData.Hex("#7dd3fc"), SpriteTint = new Color(0.62f, 0.92f, 1f) },
            new() { Name = "홍련의 패왕수",    SpriteId = "boss5",       MaxHp = 750000000f,   TimeLimit = 65f, RewardGold = 13400, RewardGem = 330,  Accent = GameData.Hex("#ff4d4d"), SpriteTint = new Color(1f, 0.42f, 0.36f) },
            new() { Name = "칠흑의 심판신",    SpriteId = "dark_knight", MaxHp = 910000000f,   TimeLimit = 65f, RewardGold = 14300, RewardGem = 355,  Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.76f, 0.46f, 0.92f) },
            new() { Name = "신화의 창세수",    SpriteId = "boss4",       MaxHp = 1100000000f,  TimeLimit = 65f, RewardGold = 15200, RewardGem = 385,  Accent = GameData.Hex("#ff5c8a"), SpriteTint = new Color(1f, 0.56f, 0.72f) },
            // Stages 36-40 (초월 40)
            new() { Name = "차원의 균열왕",    SpriteId = "boss3",       MaxHp = 1320000000f,  TimeLimit = 70f, RewardGold = 16200, RewardGem = 415,  Accent = GameData.Hex("#2dd4bf"), SpriteTint = new Color(0.42f, 0.94f, 0.86f) },
            new() { Name = "태초의 거암신",    SpriteId = "boss2",       MaxHp = 1580000000f,  TimeLimit = 70f, RewardGold = 17200, RewardGem = 445,  Accent = GameData.Hex("#a3e635"), SpriteTint = new Color(0.72f, 0.94f, 0.48f) },
            new() { Name = "허공의 사신왕",    SpriteId = "dark_knight", MaxHp = 1880000000f,  TimeLimit = 70f, RewardGold = 18200, RewardGem = 480,  Accent = GameData.Hex("#c084fc"), SpriteTint = new Color(0.74f, 0.58f, 1f) },
            new() { Name = "광휘의 성염신",    SpriteId = "boss4",       MaxHp = 2220000000f,  TimeLimit = 70f, RewardGold = 19300, RewardGem = 515,  Accent = GameData.Hex("#fbbf24"), SpriteTint = new Color(1f, 0.84f, 0.36f) },
            new() { Name = "초월의 종말룡",    SpriteId = "boss",        MaxHp = 2600000000f,  TimeLimit = 70f, RewardGold = 20400, RewardGem = 555,  Accent = GameData.Hex("#00f59b"), SpriteTint = new Color(0.45f, 1f, 0.76f) },
            // Stages 41-45 (불멸 45)
            new() { Name = "윤회의 사령황",    SpriteId = "boss3",       MaxHp = 3050000000f,  TimeLimit = 70f, RewardGold = 21500, RewardGem = 600,  Accent = GameData.Hex("#22d3ee"), SpriteTint = new Color(0.42f, 0.90f, 0.98f) },
            new() { Name = "적혈의 불사왕",    SpriteId = "boss5",       MaxHp = 3550000000f,  TimeLimit = 70f, RewardGold = 22600, RewardGem = 645,  Accent = GameData.Hex("#f43f5e"), SpriteTint = new Color(1f, 0.35f, 0.45f) },
            new() { Name = "불멸의 성검황",    SpriteId = "dark_knight", MaxHp = 4120000000f,  TimeLimit = 70f, RewardGold = 23800, RewardGem = 695,  Accent = GameData.Hex("#dc2626"), SpriteTint = new Color(1f, 0.48f, 0.42f) },
            new() { Name = "진홍의 파멸제",    SpriteId = "boss4",       MaxHp = 4770000000f,  TimeLimit = 70f, RewardGold = 25000, RewardGem = 750,  Accent = GameData.Hex("#fb7185"), SpriteTint = new Color(1f, 0.45f, 0.54f) },
            new() { Name = "불멸의 태고신",    SpriteId = "boss",        MaxHp = 5500000000f,  TimeLimit = 70f, RewardGold = 26200, RewardGem = 810,  Accent = GameData.Hex("#22d3ee"), SpriteTint = new Color(0.50f, 0.95f, 1f) },
            // Stages 46-50 (영원 50)
            new() { Name = "시간의 수호신",    SpriteId = "boss2",       MaxHp = 6300000000f,  TimeLimit = 75f, RewardGold = 27500, RewardGem = 875,  Accent = GameData.Hex("#818cf8"), SpriteTint = new Color(0.58f, 0.64f, 1f) },
            new() { Name = "은하의 포식자",    SpriteId = "boss3",       MaxHp = 7200000000f,  TimeLimit = 75f, RewardGold = 28800, RewardGem = 945,  Accent = GameData.Hex("#a78bfa"), SpriteTint = new Color(0.72f, 0.56f, 1f) },
            new() { Name = "창공의 심연황",    SpriteId = "dark_knight", MaxHp = 8200000000f,  TimeLimit = 75f, RewardGold = 30200, RewardGem = 1020, Accent = GameData.Hex("#38bdf8"), SpriteTint = new Color(0.42f, 0.78f, 1f) },
            new() { Name = "성좌의 절대자",    SpriteId = "boss4",       MaxHp = 9300000000f,  TimeLimit = 75f, RewardGold = 31600, RewardGem = 1100, Accent = GameData.Hex("#e879f9"), SpriteTint = new Color(0.92f, 0.54f, 1f) },
            new() { Name = "영원의 창조신",    SpriteId = "boss",        MaxHp = 10500000000f, TimeLimit = 75f, RewardGold = 33000, RewardGem = 1200, Accent = GameData.Hex("#818cf8"), SpriteTint = new Color(0.68f, 0.74f, 1f) },
            // Stages 51-55 (신성 55)
            new() { Name = "황혼의 종언신",    SpriteId = "boss3",       MaxHp = 11800000000f, TimeLimit = 80f, RewardGold = 34500, RewardGem = 1300, Accent = GameData.Hex("#f97316"), SpriteTint = new Color(1f, 0.60f, 0.30f) },
            new() { Name = "영빙의 여제신",    SpriteId = "boss2",       MaxHp = 13200000000f, TimeLimit = 80f, RewardGold = 36000, RewardGem = 1420, Accent = GameData.Hex("#67e8f9"), SpriteTint = new Color(0.55f, 0.96f, 1f) },
            new() { Name = "만검의 신성황",    SpriteId = "dark_knight", MaxHp = 14700000000f, TimeLimit = 80f, RewardGold = 37600, RewardGem = 1550, Accent = GameData.Hex("#ef4444"), SpriteTint = new Color(1f, 0.38f, 0.38f) },
            new() { Name = "천궁의 성광제",    SpriteId = "boss4",       MaxHp = 16300000000f, TimeLimit = 80f, RewardGold = 39300, RewardGem = 1700, Accent = GameData.Hex("#fbbf24"), SpriteTint = new Color(1f, 0.88f, 0.42f) },
            new() { Name = "절대무극의 신",    SpriteId = "boss",        MaxHp = 18000000000f, TimeLimit = 80f, RewardGold = 41000, RewardGem = 2000, Accent = GameData.Hex("#facc15"), SpriteTint = new Color(1f, 0.96f, 0.58f) },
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
        private float _hitFlash;
        private Vector3 _bossBasePos;
        private bool _bossUiDirty;
        private float _nextBossUiFlush;

        private void Awake()
        {
            Instance = this;
            Loc.OnLanguageChanged += OnLanguageChanged;
            BuildRoom();
            RefreshBossVisual();
        }

        private void OnDestroy()
        {
            Loc.OnLanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            RefreshBossVisual();
            OnBossStateChanged?.Invoke();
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
            GameManager.Instance?.RecalcSovereignBuffs();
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
            gm.RecalcSovereignBuffs();
            RefreshSlotBorders();
            gm.GrantBonus(0, 0, Loc.F("[{0}] 을(를) 메인 보드로 복귀시켰습니다.", "[{0}] returned to the main board.", "[{0}] をメインボードに戻しました。", "已将 [{0}] 撤回主战场。", Loc.UnitName(u.UnitId)));
            OnBossStateChanged?.Invoke();
            return true;
        }

        public bool AssignUnit(UnitActor unit)
        {
            if (unit == null) return false;
            int idx = (unit.LastBossSlot >= 0 && unit.LastBossSlot < RoomUnits.Length && RoomUnits[unit.LastBossSlot] == null)
                ? unit.LastBossSlot
                : System.Array.FindIndex(RoomUnits, u => u == null);
            if (idx == -1) return false;
            RoomUnits[idx] = unit;
            unit.SetBossRoomPosition(_slotPositions[idx], idx);
            GameManager.Instance?.RecalcSovereignBuffs();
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
            // First pass: units whose remembered main-board slot is currently free reclaim their own seat
            for (int i = 0; i < RoomUnits.Length; i++)
            {
                var u = RoomUnits[i];
                if (u == null || u.LastMainSlot < 0 || u.LastMainSlot >= gm.Units.Length || gm.Units[u.LastMainSlot] != null) continue;
                if (gm.ReturnUnitFromBossRoom(u))
                {
                    RoomUnits[i] = null;
                    returned++;
                }
            }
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
            gm.RecalcSovereignBuffs();
            RefreshSlotBorders();
            if (returned > 0)
                gm.GrantBonus(0, 0, Loc.F("보스룸 유닛 {0}명을 메인 보드로 복귀시켰습니다.", "Returned {0} Boss Room unit(s) to the main board.", "ボス部屋のユニット {0}体をメインボードに戻しました。", "已将 {0} 名首领房单位撤回主战场。", returned));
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

        public void ExitBossRoomSilent()
        {
            if (!IsInBossRoom) return;
            IsInBossRoom = false;
            SelectedRoomSlot = -1;
            RefreshSlotBorders();
            OnBossStateChanged?.Invoke();
        }

        public void ToggleView()
        {
            IsInBossRoom = !IsInBossRoom;
            if (IsInBossRoom && MineManager.Instance != null && MineManager.Instance.IsInMine)
                MineManager.Instance.ExitMineSilent();
            if (!IsInBossRoom) SelectedRoomSlot = -1;
            RefreshSlotBorders();
            GameManager.Instance?.SetCameraBasePos(IsInBossRoom ? BossCamPos : MainCamPos);
            OnBossStateChanged?.Invoke();
        }

        public int MaxStages => Mathf.Clamp(
            GameManager.Instance != null ? GameManager.Instance.CurrentDifficulty.MaxBossStages : 10,
            1, Stages.Length);

        public BossStageDef GetCurrentStageDef() => Stages[Mathf.Clamp(CurrentStage, 0, MaxStages - 1)];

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

            // Stop attacking & spawning once all bosses have been defeated
            if (AllBossesCleared) return;

            if (BossHp <= 0f)
            {
                OnBossDefeated();
            }
        }

        public void TickUnitCombat(UnitActor unit, float dt)
        {
            if (AllBossesCleared || unit == null || BossHp <= 0f) return;
            unit.PerformArenaCombatTick(dt, _bossBasePos, IsInBossRoom, (rawDmg, isCrit) => ApplyBossDamage(rawDmg, isCrit));
        }

        private void ApplyBossDamage(float rawDmg, bool isCrit)
        {
            if (AllBossesCleared || BossHp <= 0f) return;
            var gm = GameManager.Instance;
            float critMult = gm != null ? gm.GetCritMultiplier() : 1.8f;
            float bossMult = gm != null ? gm.GetBossDamageMult() : 1f;
            float execMult = gm != null ? gm.GetExecuteMult(BossHp, BossMaxHp) : 1f;
            float firstMult = gm != null ? gm.GetFirstStrikeMult(BossHp, BossMaxHp) : 1f;
            float dmg = Mathf.Round(rawDmg * (isCrit ? critMult : 1f) * bossMult * execMult * firstMult);
            BossHp = Mathf.Max(0f, BossHp - dmg);
            _hitFlash = 0.12f;

            if (IsInBossRoom)
            {
                if (isCrit)
                    FloatingText.Spawn(_bossBasePos + new Vector3(Random.Range(-0.7f, 0.7f), 1.05f, 0f), $"CRIT {HudSkin.FormatCompact(dmg)}!", GameData.Hex("#fde047"), 0.11f);
                else
                    FloatingText.Spawn(_bossBasePos + new Vector3(Random.Range(-0.6f, 0.6f), 0.9f, 0f), HudSkin.FormatCompact(dmg), Color.white, 0.08f);
                ParticleBurst.Spawn(_bossBasePos, GameData.Hex("#ff5c8a"), isCrit ? 8 : 4, 2.8f, 0.11f);
            }

            if (BossHp <= 0f)
                OnBossDefeated();
            else
            {
                UpdateHpBar();
                _bossUiDirty = true;
            }
        }

        private void LateUpdate()
        {
            if (!_bossUiDirty || Time.unscaledTime < _nextBossUiFlush) return;
            _bossUiDirty = false;
            _nextBossUiFlush = Time.unscaledTime + 0.06f;
            OnBossStateChanged?.Invoke();
        }

        public static (UnitTier tier, int count) GetScrollRewardForStage(int stageIndex)
        {
            int n = stageIndex + 1;
            if (n <= 10)
            {
                return n switch
                {
                    1 or 2 => (UnitTier.Common, 1),
                    3 or 4 => (UnitTier.Uncommon, 1),
                    5      => (UnitTier.Rare, 1),
                    6      => (UnitTier.Common, 2),
                    7      => (UnitTier.Uncommon, 1),
                    8      => (UnitTier.Rare, 1),
                    9      => (UnitTier.Epic, 1),
                    _      => (UnitTier.Legend, 1), // B10
                };
            }
            if (n <= 20)
            {
                return n switch
                {
                    11 => (UnitTier.Uncommon, 2),
                    12 or 13 => (UnitTier.Rare, 1),
                    14 => (UnitTier.Epic, 1),
                    15 => (UnitTier.Legend, 1),
                    16 => (UnitTier.Rare, 2),
                    17 or 18 => (UnitTier.Epic, 1),
                    19 => (UnitTier.Legend, 1),
                    _  => (UnitTier.Legend, 2), // B20
                };
            }
            int mod = n % 5;
            if (n <= 30)
            {
                return mod switch
                {
                    1 => (UnitTier.Rare, 2),
                    2 => (UnitTier.Epic, 1),
                    3 => (UnitTier.Epic, 2),
                    4 => (UnitTier.Legend, 1),
                    _ => (UnitTier.Legend, 2), // B25, B30
                };
            }
            if (n <= 40)
            {
                return mod switch
                {
                    1 or 3 => (UnitTier.Epic, 2),
                    2 => (UnitTier.Legend, 1),
                    4 => (UnitTier.Legend, 2),
                    _ => (UnitTier.Legend, 3), // B35, B40
                };
            }
            if (n <= 50)
            {
                return mod switch
                {
                    1 or 3 => (UnitTier.Epic, 3),
                    2 => (UnitTier.Legend, 2),
                    4 => (UnitTier.Legend, 3),
                    _ => (UnitTier.Legend, 4), // B45, B50
                };
            }
            // Stages 51-55 (Divine endgame)
            return n switch
            {
                51 => (UnitTier.Legend, 3),
                52 => (UnitTier.Epic, 4),
                53 or 54 => (UnitTier.Legend, 4),
                _ => (UnitTier.Legend, 5), // B55
            };
        }

        private void OnBossDefeated()
        {
            var st = GetCurrentStageDef();
            string bossName = Loc.Boss(CurrentStage, st.Name);
            ParticleBurst.Spawn(_bossBasePos, st.Accent, 32, 5.2f, 0.22f);
            if (IsInBossRoom) GameManager.Instance.AddShake(0.32f, 0.38f);
            RetroAudio.Instance?.PlayMythic();

            int rewardG = GameManager.Instance.ApplyGoldRewardMult(st.RewardGold);
            var (scrTier, scrCnt) = GetScrollRewardForStage(CurrentStage);
            if (scrCnt > 0)
                GameManager.Instance.AddOwnedScroll(scrTier, scrCnt);
            string scrollNote = scrCnt > 0
                ? Loc.F(" · {0} 두루마리×{1}", " · {0} Scroll×{1}", " · {0}巻物×{1}", " · {0}卷轴×{1}", Loc.Tier(scrTier), scrCnt)
                : "";
            bool slotUnlocked = GameManager.Instance.UnlockNextGearSlot();
            string slotNote = slotUnlocked
                ? Loc.F(" · +1 기어칸 ({0}/{1})", " · +1 Gear Slot ({0}/{1})", " · +1 ギア枠 ({0}/{1})", " · +1 齿轮格 ({0}/{1})", GameManager.Instance.UnlockedGearSlots, BlessingSystem.TotalGearBoardSlots)
                : "";
            if (CurrentStage < MaxStages - 1)
            {
                GameManager.Instance.GrantBonus(rewardG, st.RewardGem,
                    Loc.F("보스룸 처치! [{0}] +{1}G +{2}💎{3}{4}", "Boss Defeated! [{0}] +{1}G +{2}💎{3}{4}", "ボス討伐! [{0}] +{1}G +{2}💎{3}{4}", "首领击杀! [{0}] +{1}G +{2}💎{3}{4}", bossName, rewardG, st.RewardGem, scrollNote, slotNote));
                CurrentStage++;
                var nextSt = GetCurrentStageDef();
                BossMaxHp = nextSt.MaxHp;
                BossHp = nextSt.MaxHp;
            }
            else
            {
                AllBossesCleared = true;
                BossHp = 0f;
                GameManager.Instance.GrantBonus(rewardG, st.RewardGem,
                    Loc.F("✦ 보스룸 {0}단계 완전 정복! [{1}] +{2}G +{3}💎{4}{5} ✦", "✦ Boss Room {0} Stages Cleared! [{1}] +{2}G +{3}💎{4}{5} ✦", "✦ ボス部屋 全{0}段階制覇! [{1}] +{2}G +{3}💎{4}{5} ✦", "✦ 首领房 {0} 层全部通关! [{1}] +{2}G +{3}💎{4}{5} ✦", MaxStages, bossName, rewardG, st.RewardGem, scrollNote, slotNote));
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
                    _nameLabel.text = Loc.F("✦ 보스룸 완전 정복! ({0}/{0}) ✦", "✦ Boss Room Cleared! ({0}/{0}) ✦", "✦ ボス部屋 完全制覇! ({0}/{0}) ✦", "✦ 首领房全部通关! ({0}/{0}) ✦", MaxStages);
                    _nameLabel.color = GameData.Hex("#fff7b2");
                    Loc.ApplyFont(_nameLabel);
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
                string bossName = Loc.Boss(CurrentStage, st.Name);
                _nameLabel.text = Loc.F("[보스룸 {0}/{1}단계] {2}", "[Boss {0}/{1}] {2}", "[ボス {0}/{1}] {2}", "[首领 {0}/{1}] {2}", CurrentStage + 1, MaxStages, bossName);
                _nameLabel.color = st.Accent;
                Loc.ApplyFont(_nameLabel);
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
