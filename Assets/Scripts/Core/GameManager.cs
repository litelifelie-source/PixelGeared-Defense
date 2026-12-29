using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelRandomDefense
{
    public enum GameMode
    {
        Title,
        Playing,
        Paused,
        Win,
        Lose
    }

    public enum ScreenShakeMode
    {
        On = 0,
        Reduced = 1,
        Off = 2
    }

    public enum EffectMode
    {
        On = 0,
        Reduced = 1,
        Off = 2
    }

    public class DifficultyDef
    {
        public string Name;
        public string ShortTag;
        public int MaxWaves;
        public int MaxBossStages;
        public int StartGold;
        public int StartGem;
        public float HpMult;
        public float SpeedMult;
        public float RewardMult;
        public Color Color;
        public Color ButtonBg;
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        private const string ShakeModePrefKey = "PixelRandomDefense.ShakeMode";
        private const string EffectModePrefKey = "PixelRandomDefense.EffectMode";
        public ScreenShakeMode ShakeMode { get; private set; } = ScreenShakeMode.On;
        public EffectMode EffectMode { get; private set; } = EffectMode.On;

        public static readonly DifficultyDef[] Difficulties =
        {
            new() { Name = "노멀",      ShortTag = "N",  MaxWaves = 20,  MaxBossStages = 10, StartGold = 65,  StartGem = 2,  HpMult = 1.00f,  SpeedMult = 1.00f, RewardMult = 1.00f, Color = GameData.Hex("#8ef58a"), ButtonBg = GameData.Hex("#2a6f59") },
            new() { Name = "하드",      ShortTag = "H",  MaxWaves = 30,  MaxBossStages = 15, StartGold = 75,  StartGem = 3,  HpMult = 1.35f,  SpeedMult = 1.04f, RewardMult = 1.10f, Color = GameData.Hex("#38bdf8"), ButtonBg = GameData.Hex("#0369a1") },
            new() { Name = "나이트메어", ShortTag = "NM", MaxWaves = 40,  MaxBossStages = 20, StartGold = 90,  StartGem = 4,  HpMult = 1.80f,  SpeedMult = 1.08f, RewardMult = 1.25f, Color = GameData.Hex("#c084fc"), ButtonBg = GameData.Hex("#6b21a8") },
            new() { Name = "헬",        ShortTag = "HL", MaxWaves = 50,  MaxBossStages = 25, StartGold = 105, StartGem = 5,  HpMult = 2.40f,  SpeedMult = 1.12f, RewardMult = 1.40f, Color = GameData.Hex("#fb923c"), ButtonBg = GameData.Hex("#c2410c") },
            new() { Name = "토먼트",    ShortTag = "TM", MaxWaves = 60,  MaxBossStages = 30, StartGold = 120, StartGem = 6,  HpMult = 3.20f,  SpeedMult = 1.16f, RewardMult = 1.55f, Color = GameData.Hex("#ff5c8a"), ButtonBg = GameData.Hex("#9f1239") },
            new() { Name = "신화",      ShortTag = "MY", MaxWaves = 70,  MaxBossStages = 35, StartGold = 135, StartGem = 8,  HpMult = 4.20f,  SpeedMult = 1.20f, RewardMult = 1.75f, Color = GameData.Hex("#ff4d4d"), ButtonBg = GameData.Hex("#7f1d1d") },
            new() { Name = "초월",      ShortTag = "TR", MaxWaves = 80,  MaxBossStages = 40, StartGold = 150, StartGem = 10, HpMult = 5.50f,  SpeedMult = 1.24f, RewardMult = 2.00f, Color = GameData.Hex("#00f59b"), ButtonBg = GameData.Hex("#065f46") },
            new() { Name = "불멸",      ShortTag = "IM", MaxWaves = 90,  MaxBossStages = 45, StartGold = 165, StartGem = 12, HpMult = 7.20f,  SpeedMult = 1.28f, RewardMult = 2.20f, Color = GameData.Hex("#22d3ee"), ButtonBg = GameData.Hex("#155e75") },
            new() { Name = "영원",      ShortTag = "ET", MaxWaves = 100, MaxBossStages = 50, StartGold = 180, StartGem = 14, HpMult = 9.50f,  SpeedMult = 1.32f, RewardMult = 2.40f, Color = GameData.Hex("#818cf8"), ButtonBg = GameData.Hex("#312e81") },
            new() { Name = "신성",      ShortTag = "DV", MaxWaves = 110, MaxBossStages = 55, StartGold = 200, StartGem = 16, HpMult = 12.50f, SpeedMult = 1.36f, RewardMult = 2.60f, Color = GameData.Hex("#facc15"), ButtonBg = GameData.Hex("#713f12") },
        };

        public GameMode Mode { get; private set; } = GameMode.Title;
        public int DifficultyIndex { get; private set; }
        public DifficultyDef CurrentDifficulty => Difficulties[Mathf.Clamp(DifficultyIndex, 0, Difficulties.Length - 1)];
        public int CurrentMaxWaves => CurrentDifficulty.MaxWaves;
        public string DifficultyName => Loc.Diff(DifficultyIndex, CurrentDifficulty.Name);
        public int Gold { get; private set; } = 80;
        public int Gem { get; private set; } = 2;
        public int Wave { get; private set; } = 1;
        public float WaveTimer { get; private set; } = GameData.WaveDuration;
        public int GameSpeed { get; private set; } = 1;
        public int SelectedIndex { get; private set; } = -1;
        public UnitActor DraggedUnit { get; private set; }
        public string StatusLog { get; private set; } = "";

        public int UpgradeCommonLv { get; private set; } = 1;
        public int UpgradeEpicLv { get; private set; } = 1;
        public int UpgradeMythicLv { get; private set; } = 1;

        public UnitActor[] Units { get; private set; }
        public List<EnemyActor> Enemies { get; } = new();

        public const UnitTier MaxStorageTier = UnitTier.Legend;
        public bool StorageAutoMode { get; private set; }
        public readonly Dictionary<string, int> UnitStorage = new();
        public string SelectedStorageUnitId { get; private set; }
        public readonly Dictionary<string, (int markKind, string reason, int needCount)> TargetStoredMarks = new();

        public const string DevTestCode = "1210D";
        public bool TestMode { get; private set; }
        public bool IsDevModalOpen { get; private set; }

        public const float BlessingLockDuration = 1.6f;
        public bool IsBlessingOpen { get; private set; }
        public float BlessingLockTimer { get; private set; }
        public BlessingDef[] BlessingChoices { get; private set; }
        public int BlessingWaveCleared { get; private set; }
        public int BlessingCount { get; private set; }
        public readonly List<GearInstance> OwnedGears = new();
        public int UnlockedGearSlots { get; private set; } = BlessingSystem.InitialUnlockedGearSlots;
        private int _nextGearUid = 1;
        public float BlessingAtkPct { get; private set; }
        public float BlessingSpdPct { get; private set; }
        public float BlessingCritBonus { get; private set; }
        public float BlessingSummonDiscountPct { get; private set; }
        public float BlessingGoldRewardPct { get; private set; }
        public float BlessingEnemySlowPct { get; private set; }
        public float BlessingCritDmgBonus { get; private set; }
        public float BlessingDoubleStrikeChance { get; private set; }
        public int BlessingSummonLuckLv { get; private set; }
        public float BlessingExecutePct { get; private set; }
        public float BlessingBossDmgPct { get; private set; }
        public float BlessingUpgradeDiscountPct { get; private set; }
        public int BlessingInterestCount { get; private set; }
        public float BlessingFirstStrikePct { get; private set; }
        public float BlessingSellGoldPct { get; private set; }
        public int BlessingGemPrismCount { get; private set; }
        public float BlessingMythicAtkPct { get; private set; }
        public float BlessingBountyCdPct { get; private set; }
        public float BlessingMineDrillPct { get; private set; }

        public event System.Action OnStateChanged;
        public event System.Action<string, float> OnBanner;
        public event System.Action<bool> OnDevModalToggle;
        public event System.Action OnStorageToggleRequested;
        public event System.Action OnBlessingOpened;
        public event System.Action OnBlessingClosed;
        public event System.Action<BlessingDef, Vector2Int[], string> OnOneShotGearConsumed;

        // Owned Select Scrolls per tier (no longer purchasable with Gold; usable when count > 0)
        public readonly Dictionary<UnitTier, int> OwnedScrolls = new();

        public int GetOwnedScrollCount(UnitTier tier) => OwnedScrolls.TryGetValue(tier, out int c) ? c : 0;

        public void AddOwnedScroll(UnitTier tier, int count = 1)
        {
            if (count <= 0 || !IsScrollUnlocked(tier)) return;
            OwnedScrolls.TryGetValue(tier, out int cur);
            OwnedScrolls[tier] = cur + count;
            OnStateChanged?.Invoke();
        }

        private int _lastBoardClickSlot = -1;
        private float _lastBoardClickTime = -10f;
        private float _spaceHoldTime;
        private float _spaceRepeatTimer;
        private bool _spaceRepeatBlocked;

        public void OpenDevModal()
        {
            IsDevModalOpen = true;
            OnDevModalToggle?.Invoke(true);
        }

        public void CloseDevModal()
        {
            IsDevModalOpen = false;
            OnDevModalToggle?.Invoke(false);
        }

        public bool TryActivateTestMode(string input)
        {
            if (input != null && input.Trim() == DevTestCode)
            {
                TestMode = true;
                IsDevModalOpen = false;
                OnDevModalToggle?.Invoke(false);
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke(Loc.Text("⚙ 테스트 모드 활성화! (조합식 클릭 즉시 소환)", "⚙ Test Mode ON! (Click recipe to spawn)", "⚙ テストモードON! (レシピで即召喚)", "⚙ 测试模式开启! (点击配方立即召唤)"), 2.6f);
                SetLog(Loc.Text("⚙ 테스트 모드 ON — 조합식 버튼 클릭 시 재료 없이 유닛이 즉시 소환됩니다. (Shift+C: 해제)", "⚙ Test Mode ON — Click any recipe to spawn without materials. (Shift+C: OFF)", "⚙ テストモードON — 材料なしで即召喚できます。(Shift+C: 解除)", "⚙ 测试模式ON — 点击配方无需材料立即召唤。(Shift+C: 关闭)"));
                OnStateChanged?.Invoke();
                return true;
            }
            SetLog(Loc.Text("개발자 코드가 일치하지 않습니다.", "Invalid developer code.", "開発者コードが一致しません。", "开发者代码不正确。"));
            return false;
        }

        public void DisableTestMode()
        {
            TestMode = false;
            OnBanner?.Invoke(Loc.Text("테스트 모드 해제", "Test Mode OFF", "テストモード解除", "测试模式已关闭"), 1.8f);
            SetLog(Loc.Text("테스트 모드 OFF — 정상 조합 규칙으로 복귀했습니다.", "Test Mode OFF — Normal crafting rules restored.", "テストモードOFF — 通常ルールに戻りました。", "测试模式OFF — 已恢复正常合成规则。"));
            OnStateChanged?.Invoke();
        }

        public const int RevealHiddenCostGold = 500;
        private readonly HashSet<string> _revealedRecipeSlots = new();
        private int _summonCount;
        private int _spawnedInWave;
        private int _bossSpawnedWave;
        private float _spawnTimer;
        private bool _uiDirty;
        private float _nextDirtyFlushTime;
        private float _shakeTimer;
        private float _shakeIntensity;
        private Vector3 _camBasePos = new(0f, 0f, -10f);
        private int _dragFromIndex = -1;
        private int _hoverIndex = -1;
        private Camera _cam;

        public void SetCameraBasePos(Vector3 pos)
        {
            _camBasePos = pos;
            if (_cam != null && _shakeTimer <= 0f)
                _cam.transform.position = _camBasePos;
        }

        public void GrantBonus(int gold, int gem, string message)
        {
            Gold += gold;
            Gem += gem;
            SetLog(message);
            OnBanner?.Invoke(message, 2.5f);
            OnStateChanged?.Invoke();
        }

        public void SetShakeMode(ScreenShakeMode mode)
        {
            ShakeMode = mode;
            PlayerPrefs.SetInt(ShakeModePrefKey, (int)mode);
            PlayerPrefs.Save();
            if (mode == ScreenShakeMode.Off)
            {
                _shakeTimer = 0f;
                _shakeIntensity = 0f;
                if (_cam != null) _cam.transform.position = _camBasePos;
            }
            OnStateChanged?.Invoke();
        }

        public void SetEffectMode(EffectMode mode)
        {
            EffectMode = mode;
            PlayerPrefs.SetInt(EffectModePrefKey, (int)mode);
            PlayerPrefs.Save();
            if (mode == EffectMode.Off)
            {
                ClearActiveEffects();
            }
            OnStateChanged?.Invoke();
        }

        public static void ClearActiveEffects()
        {
            foreach (var v in FindObjectsByType<TranscendentSkillVfx>(FindObjectsSortMode.None))
                if (v != null) Destroy(v.gameObject);
            foreach (var b in FindObjectsByType<BeamEffect>(FindObjectsSortMode.None))
                if (b != null) Destroy(b.gameObject);
            foreach (var p in FindObjectsByType<ParticleBurst>(FindObjectsSortMode.None))
                if (p != null) Destroy(p.gameObject);
            foreach (var s in FindObjectsByType<ShockwaveRing>(FindObjectsSortMode.None))
                if (s != null) Destroy(s.gameObject);
        }

        public void AddShake(float intensity, float duration = 0.22f)
        {
            if (ShakeMode == ScreenShakeMode.Off) return;
            if (ShakeMode == ScreenShakeMode.Reduced)
            {
                intensity = Mathf.Min(0.28f, intensity * 0.35f);
                duration *= 0.65f;
            }
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        public void CallNextWaveEarly()
        {
            if (Mode != GameMode.Playing || Wave >= CurrentMaxWaves) return;
            int bonus = Mathf.Max(3, Mathf.RoundToInt(WaveTimer * 0.4f));
            Gold += bonus;
            WaveTimer = 0.01f;
            FloatingText.Spawn(BoardManager.Instance.BoardCenter, Loc.F("조기 호출! +{0}G", "Early Call! +{0}G", "早呼び! +{0}G", "提前召唤! +{0}G", bonus), GameData.Hex("#ffd152"), 0.14f);
            SetLog(Loc.F("다음 웨이브 즉시 호출! (+{0}G)", "Next wave called early! (+{0}G)", "次ウェーブを早期呼出! (+{0}G)", "已提前召唤下一波! (+{0}G)", bonus));
            OnStateChanged?.Invoke();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Loc.EnsureInit();
            StatusLog = Loc.Text("원하는 난이도를 선택해 전투를 시작하세요!", "Select a difficulty to start the battle!", "難易度を選んで戦闘を開始してください!", "请选择难度开始战斗!");
            Loc.OnLanguageChanged += OnLanguageChanged;
            _cam = Camera.main;
            ShakeMode = (ScreenShakeMode)Mathf.Clamp(PlayerPrefs.GetInt(ShakeModePrefKey, 0), 0, 2);
            EffectMode = (EffectMode)Mathf.Clamp(PlayerPrefs.GetInt(EffectModePrefKey, 0), 0, 2);
            Units = new UnitActor[GameData.GridCols * GameData.GridRows];
        }

        private void OnDestroy()
        {
            Loc.OnLanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            RecalcRecipeTargetMarks();
            OnStateChanged?.Invoke();
        }

        private void Start()
        {
            BoardManager.Instance.RefreshSlots(Units, SelectedIndex, _hoverIndex, DraggedUnit);
            OnStateChanged?.Invoke();
        }

        public int GetSummonCost()
        {
            int raw = Mathf.Min(120, 10 + _summonCount / 4);
            float disc = Mathf.Clamp(BlessingSummonDiscountPct, 0f, 0.60f);
            return Mathf.Max(5, Mathf.RoundToInt(raw * (1f - disc)));
        }

        public int ApplyGoldRewardMult(int rawGold) => Mathf.RoundToInt(rawGold * (1f + BlessingGoldRewardPct));
        public float GetCritMultiplier() => 1.8f + BlessingCritDmgBonus;
        public bool RollDoubleStrike() => BlessingDoubleStrikeChance > 0f && Random.value < BlessingDoubleStrikeChance;
        public float GetExecuteMult(float hp, float maxHp) => (BlessingExecutePct > 0f && maxHp > 0f && (hp / maxHp) <= 0.35f) ? (1f + BlessingExecutePct) : 1f;
        public float GetFirstStrikeMult(float hp, float maxHp) => (BlessingFirstStrikePct > 0f && maxHp > 0f && (hp / maxHp) >= 0.80f) ? (1f + BlessingFirstStrikePct) : 1f;
        public float GetBossDamageMult() => 1f + BlessingBossDmgPct;
        public float GetMineDrillMult() => 1f + BlessingMineDrillPct;
        public int GetSellGold(UnitTier tier) => Mathf.RoundToInt(GameData.TierSellGold[tier] * (1f + BlessingSellGoldPct));
        public int ApplyUpgradeDiscount(int rawCost) => Mathf.Max(5, Mathf.RoundToInt(rawCost * (1f - Mathf.Clamp(BlessingUpgradeDiscountPct, 0f, 0.45f))));
        public int GetUpgradeCost(string group) => group switch
        {
            "common" => ApplyUpgradeDiscount(25 + (UpgradeCommonLv - 1) * 30 + (UpgradeCommonLv - 1) * (UpgradeCommonLv - 1) * 2),
            "epic" => ApplyUpgradeDiscount(45 + (UpgradeEpicLv - 1) * 55 + (UpgradeEpicLv - 1) * (UpgradeEpicLv - 1) * 4),
            _ => 2 + (UpgradeMythicLv - 1),
        };

        public const float SovereignBuffAtkPct = 0.35f;
        public const float SovereignBuffSpdPct = 0.25f;
        public const float SovereignBuffCritBonus = 0.15f;
        public const float KairosBuffAtkPct = 0.50f;
        public const float KairosBuffSpdPct = 0.35f;
        public const float KairosBuffCritBonus = 0.22f;
        public const float HellfireKairosBuffAtkPct = 0.68f;
        public const float HellfireKairosBuffSpdPct = 0.48f;
        public const float HellfireKairosBuffCritBonus = 0.30f;
        public const float CrimsonKairosBuffAtkPct = 0.95f;
        public const float CrimsonKairosBuffSpdPct = 0.65f;
        public const float CrimsonKairosBuffCritBonus = 0.42f;
        public const float CantorBuffAtkPct = 0.15f;
        public const float CantorBuffSpdPct = 0.30f;
        public const float CantorBuffCritBonus = 0.18f;
        public const float FrostSaintBuffAtkPct = 0.25f;
        public const float FrostSaintBuffSpdPct = 0.42f;
        public const float FrostSaintBuffCritBonus = 0.25f;
        public const float EternalFrostBuffAtkPct = 0.35f;
        public const float EternalFrostBuffSpdPct = 0.55f;
        public const float EternalFrostBuffCritBonus = 0.32f;
        public const float AbsoluteZeroBuffAtkPct = 0.48f;
        public const float AbsoluteZeroBuffSpdPct = 0.70f;
        public const float AbsoluteZeroBuffCritBonus = 0.40f;
        public const float HymnAriaBuffAtkPct = 0.65f;
        public const float HymnAriaBuffSpdPct = 0.90f;
        public const float HymnAriaBuffCritBonus = 0.50f;
        public const float WinterDreamBuffAtkPct = 0.90f;
        public const float WinterDreamBuffSpdPct = 1.20f;
        public const float WinterDreamBuffCritBonus = 0.65f;

        public float GetUnitDamage(UnitDef def, UnitActor unit = null)
        {
            int lv = def.Tier switch
            {
                UnitTier.Epic or UnitTier.Legend => UpgradeEpicLv,
                >= UnitTier.Mythic => UpgradeMythicLv,
                _ => UpgradeCommonLv,
            };
            float gearBonus = unit != null ? unit.GetGearDamagePct() : 0f;
            float sovBonus = unit != null
                ? (unit.SovereignBuffLevel >= 4 ? CrimsonKairosBuffAtkPct
                    : (unit.SovereignBuffLevel == 3 ? HellfireKairosBuffAtkPct
                    : (unit.SovereignBuffLevel == 2 ? KairosBuffAtkPct
                    : (unit.SovereignBuffLevel == 1 ? SovereignBuffAtkPct : 0f))))
                : 0f;
            float cantorBonus = unit != null
                ? (unit.CantorBuffLevel >= 6 ? WinterDreamBuffAtkPct
                    : (unit.CantorBuffLevel == 5 ? HymnAriaBuffAtkPct
                    : (unit.CantorBuffLevel == 4 ? AbsoluteZeroBuffAtkPct
                    : (unit.CantorBuffLevel == 3 ? EternalFrostBuffAtkPct
                    : (unit.CantorBuffLevel == 2 ? FrostSaintBuffAtkPct
                    : (unit.CantorBuffLevel == 1 ? CantorBuffAtkPct : 0f))))))
                : 0f;
            float mythicGearMult = def.Tier >= UnitTier.Mythic ? (1f + BlessingMythicAtkPct) : 1f;
            return Mathf.Round(def.Damage * (1f + (lv - 1) * 0.2f + gearBonus + sovBonus + cantorBonus) * (1f + BlessingAtkPct) * mythicGearMult);
        }

        private static int GetSovereignBuffSourceLevel(string unitId) => unitId switch
        {
            "crimson_ruin_kairos" => 4,
            "hellfire_kairos" => 3,
            "sacred_flame_kairos" => 2,
            "dragon_sovereign" => 1,
            _ => 0,
        };

        private static int GetCantorBuffSourceLevel(string unitId) => unitId switch
        {
            "winter_dream_aria" => 6,
            "hymn_frost_aria" => 5,
            "absolute_zero_aria" => 4,
            "eternal_frost_saint" => 3,
            "frost_saint" => 2,
            "silver_cantor" => 1,
            _ => 0,
        };

        public void RecalcSovereignBuffs()
        {
            if (Units != null)
            {
                var bestLevels = new int[Units.Length];
                var bestCantorLevels = new int[Units.Length];
                for (int s = 0; s < Units.Length; s++)
                {
                    var src = Units[s];
                    if (src == null || src.InBossRoom || src.InMine) continue;
                    int sovLvl = GetSovereignBuffSourceLevel(src.UnitId);
                    int cantorLvl = GetCantorBuffSourceLevel(src.UnitId);
                    if (sovLvl == 0 && cantorLvl == 0) continue;

                    int sc = s % GameData.GridCols;
                    int sr = s / GameData.GridCols;
                    for (int i = 0; i < Units.Length; i++)
                    {
                        if (Units[i] == null || Units[i].InBossRoom || Units[i].InMine) continue;
                        int ic = i % GameData.GridCols;
                        int ir = i / GameData.GridCols;
                        if (Mathf.Abs(ic - sc) <= 1 && Mathf.Abs(ir - sr) <= 1)
                        {
                            if (sovLvl > bestLevels[i]) bestLevels[i] = sovLvl;
                            if (cantorLvl > bestCantorLevels[i]) bestCantorLevels[i] = cantorLvl;
                        }
                    }
                }
                for (int i = 0; i < Units.Length; i++)
                {
                    if (Units[i] == null) continue;
                    Units[i].SetSovereignBuff(bestLevels[i]);
                    Units[i].SetCantorBuff(bestCantorLevels[i]);
                }
            }

            // Boss Room: room-wide aura (any stationed buffer buffs all other room units)
            var br = BossRoomManager.Instance;
            if (br != null && br.RoomUnits != null)
            {
                var room = br.RoomUnits;
                var roomSov = new int[room.Length];
                var roomCantor = new int[room.Length];
                for (int s = 0; s < room.Length; s++)
                {
                    var src = room[s];
                    if (src == null) continue;
                    int sovLvl = GetSovereignBuffSourceLevel(src.UnitId);
                    int cantorLvl = GetCantorBuffSourceLevel(src.UnitId);
                    if (sovLvl == 0 && cantorLvl == 0) continue;

                    for (int i = 0; i < room.Length; i++)
                    {
                        if (room[i] == null) continue;
                        if (sovLvl > roomSov[i]) roomSov[i] = sovLvl;
                        if (cantorLvl > roomCantor[i]) roomCantor[i] = cantorLvl;
                    }
                }
                for (int i = 0; i < room.Length; i++)
                {
                    if (room[i] == null) continue;
                    room[i].SetSovereignBuff(roomSov[i]);
                    room[i].SetCantorBuff(roomCantor[i]);
                }
            }

            // Mine: room-wide aura (any stationed buffer buffs all mine units including self)
            var mine = MineManager.Instance;
            if (mine != null && mine.MineUnits != null)
            {
                var mRoom = mine.MineUnits;
                var mSov = new int[mRoom.Length];
                var mCantor = new int[mRoom.Length];
                for (int s = 0; s < mRoom.Length; s++)
                {
                    var src = mRoom[s];
                    if (src == null) continue;
                    int sovLvl = GetSovereignBuffSourceLevel(src.UnitId);
                    int cantorLvl = GetCantorBuffSourceLevel(src.UnitId);
                    if (sovLvl == 0 && cantorLvl == 0) continue;

                    for (int i = 0; i < mRoom.Length; i++)
                    {
                        if (mRoom[i] == null) continue;
                        if (sovLvl > mSov[i]) mSov[i] = sovLvl;
                        if (cantorLvl > mCantor[i]) mCantor[i] = cantorLvl;
                    }
                }
                for (int i = 0; i < mRoom.Length; i++)
                {
                    if (mRoom[i] == null) continue;
                    mRoom[i].SetSovereignBuff(mSov[i]);
                    mRoom[i].SetCantorBuff(mCantor[i]);
                }
            }
        }

        public UnitActor GetActiveSelectedUnit()
        {
            if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
                return BossRoomManager.Instance.GetSelectedUnit();
            if (MineManager.Instance != null && MineManager.Instance.IsInMine)
                return MineManager.Instance.GetSelectedUnit();
            if (SelectedIndex >= 0 && SelectedIndex < Units.Length)
                return Units[SelectedIndex];
            return null;
        }

        public string GetActiveSelectedUnitId()
        {
            var actor = GetActiveSelectedUnit();
            if (actor != null) return actor.UnitId;
            if (!string.IsNullOrEmpty(SelectedStorageUnitId) && GetStoredCount(SelectedStorageUnitId) > 0)
                return SelectedStorageUnitId;
            return null;
        }

        public void SelectStorageUnit(string unitId)
        {
            if (string.IsNullOrEmpty(unitId) || GetStoredCount(unitId) <= 0)
            {
                SelectedStorageUnitId = null;
            }
            else
            {
                SelectedStorageUnitId = unitId;
                SelectedIndex = -1;
                BossRoomManager.Instance?.ClearSelection();
                MineManager.Instance?.ClearSelection();
            }
            OnStateChanged?.Invoke();
        }

        public void StartGame() => StartGame(DifficultyIndex);

        public void StartGame(int diffIndex)
        {
            DifficultyIndex = Mathf.Clamp(diffIndex, 0, Difficulties.Length - 1);
            var diff = CurrentDifficulty;
            ClearAll();
            Mode = GameMode.Playing;
            Gold = diff.StartGold;
            Gem = diff.StartGem;
            Wave = 1;
            WaveTimer = GameData.WaveDuration;
            _summonCount = 0;
            _spawnedInWave = 0;
            _bossSpawnedWave = 0;
            _spawnTimer = 0.4f;
            UpgradeCommonLv = 1;
            UpgradeEpicLv = 1;
            UpgradeMythicLv = 1;
            SelectedIndex = -1;
            DraggedUnit = null;
            _dragFromIndex = -1;

            // Starter units
            SpawnUnitAtEmpty(PickRandom(GameData.UnitsByTier[UnitTier.Common]));
            SpawnUnitAtEmpty(PickRandom(GameData.UnitsByTier[UnitTier.Common]));

            string dName = Loc.Diff(DifficultyIndex, diff.Name);
            string label = Loc.F("{0}단계 {1}({2}W)", "Tier {0} {1} ({2}W)", "{0}段階 {1}({2}W)", "第{0}阶 {1}({2}W)", DifficultyIndex + 1, dName, diff.MaxWaves);
            SetLog(Loc.F("[{0}] 전투 시작! 골드로 유닛을 뽑고 조합식으로 진화시켜 보세요!", "[{0}] Battle start! Summon units and evolve via recipes!", "[{0}] 戦闘開始! ユニットを召喚しレシピで進化させよう!", "[{0}] 战斗开始! 召唤单位并通过配方进阶吧!", label));
            OnBanner?.Invoke(Loc.F("{0} · WAVE 1 시작!", "{0} · WAVE 1 Start!", "{0} · WAVE 1 開始!", "{0} · 第1波开始!", label), 2.4f);
            RefreshVisuals();
        }

        private void ClearAll()
        {
            for (int i = 0; i < Units.Length; i++)
            {
                if (Units[i] != null) Destroy(Units[i].gameObject);
                Units[i] = null;
            }
            BossRoomManager.Instance?.ClearRoom();
            MineManager.Instance?.ClearMine();
            GearSystem.Reset();
            BountySystem.Reset();
            UnitStorage.Clear();
            StorageAutoMode = false;
            SelectedStorageUnitId = null;
            TargetStoredMarks.Clear();
            OwnedScrolls.Clear();
            _lastBoardClickSlot = -1;
            _lastBoardClickTime = -10f;
            bool wasBlessing = IsBlessingOpen;
            IsBlessingOpen = false;
            BlessingLockTimer = 0f;
            BlessingChoices = null;
            BlessingWaveCleared = 0;
            BlessingCount = 0;
            OwnedGears.Clear();
            UnlockedGearSlots = BlessingSystem.InitialUnlockedGearSlots;
            _nextGearUid = 1;
            BlessingAtkPct = 0f;
            BlessingSpdPct = 0f;
            BlessingCritBonus = 0f;
            BlessingSummonDiscountPct = 0f;
            BlessingGoldRewardPct = 0f;
            BlessingEnemySlowPct = 0f;
            BlessingCritDmgBonus = 0f;
            BlessingDoubleStrikeChance = 0f;
            BlessingSummonLuckLv = 0;
            BlessingExecutePct = 0f;
            BlessingBossDmgPct = 0f;
            BlessingUpgradeDiscountPct = 0f;
            BlessingInterestCount = 0;
            BlessingFirstStrikePct = 0f;
            BlessingSellGoldPct = 0f;
            BlessingGemPrismCount = 0;
            BlessingMythicAtkPct = 0f;
            BlessingBountyCdPct = 0f;
            BlessingMineDrillPct = 0f;
            if (wasBlessing) OnBlessingClosed?.Invoke();
            _revealedRecipeSlots.Clear();
            TargetRecipeResultId = null;
            foreach (var e in Enemies)
            {
                if (e != null) Destroy(e.gameObject);
            }
            Enemies.Clear();
            foreach (var p in FindObjectsByType<ProjectileActor>(FindObjectsSortMode.None))
                Destroy(p.gameObject);
        }

        private void Update()
        {
            if (_cam != null)
            {
                if (_shakeTimer > 0f)
                {
                    _shakeTimer -= Time.deltaTime;
                    _cam.transform.position = _camBasePos + (Vector3)(Random.insideUnitCircle * _shakeIntensity);
                    if (_shakeTimer <= 0f)
                    {
                        _shakeIntensity = 0f;
                        _cam.transform.position = _camBasePos;
                    }
                }
            }

            if (IsBlessingOpen && BlessingLockTimer > 0f)
                BlessingLockTimer = Mathf.Max(0f, BlessingLockTimer - Time.unscaledDeltaTime);

            HandleKeyboardAndMouse();
            if (Mode != GameMode.Playing) return;

            float dt = Time.deltaTime * GameSpeed;
            WaveTimer -= dt;
            BountySystem.Tick(dt);
            foreach (var bDef in BountySystem.Targets)
            {
                if (BountySystem.IsAutoEnabled(bDef.Id) && BountySystem.IsReady(bDef.Id))
                    SummonBounty(bDef);
            }

            float spawnInterval = Mathf.Max(0.45f, 1.25f - Wave * 0.025f);
            int maxSpawns = 12 + Wave * 2;
            if (_spawnedInWave < maxSpawns)
            {
                _spawnTimer -= dt;
                if (_spawnTimer <= 0f)
                {
                    SpawnEnemy(false);
                    _spawnedInWave++;
                    _spawnTimer = spawnInterval;
                }
            }

            if (Wave % 5 == 0 && _bossSpawnedWave != Wave && WaveTimer < GameData.WaveDuration - 3f)
            {
                _bossSpawnedWave = Wave;
                SpawnEnemy(true);
                OnBanner?.Invoke(Loc.F("⚠ WAVE {0} 보스 등장! ⚠", "⚠ WAVE {0} BOSS! ⚠", "⚠ WAVE {0} ボス出現! ⚠", "⚠ 第{0}波 首领出现! ⚠", Wave), 2.4f);
            }

            Enemies.RemoveAll(e => e == null || e.Hp <= 0f);

            if (WaveTimer <= 0f)
            {
                if (Enemies.Count >= GameData.MaxMonsters)
                {
                    Mode = GameMode.Lose;
                    SetLog(Loc.F("게임 오버! 웨이브 종료 시 몬스터가 {0}마리 이상이었습니다. ({1}마리)", "Game Over! {1} monsters remained at wave end (limit {0}).", "ゲームオーバー! ウェーブ終了時に敵が{0}体以上でした。({1}体)", "游戏结束! 波次结束时怪物达到{0}只以上。({1}只)", GameData.MaxMonsters, Enemies.Count));
                    OnStateChanged?.Invoke();
                    return;
                }

                var diff = CurrentDifficulty;
                int rawBonusG = 15 + Wave * 3;
                int bonusG = Mathf.RoundToInt(rawBonusG * diff.RewardMult);
                int interestG = BlessingInterestCount > 0
                    ? Mathf.Min(1000, Mathf.RoundToInt(Gold * 0.10f)) * BlessingInterestCount
                    : 0;
                int bonusGem = 1 + DifficultyIndex / 2 + ((Wave % 5 == 0) ? 1 : 0);
                int prismGems = 0;
                for (int p = 0; p < BlessingGemPrismCount; p++)
                    if (Random.value < 0.50f) prismGems++;
                Gold += bonusG + interestG;
                Gem += bonusGem + prismGems;
                if (Wave >= CurrentMaxWaves)
                {
                    Mode = GameMode.Win;
                    RetroAudio.Instance?.PlayMythic();
                    SetLog(Loc.F("대승리! [{0}단계 {1} {2}웨이브] 를 모두 막아냈습니다!", "Victory! Cleared [Tier {0} {1} · {2} Waves]!", "大勝利! [{0}段階 {1} 全{2}ウェーブ] 完遂!", "大胜利! 已守住 [第{0}阶 {1} · {2}波]!", DifficultyIndex + 1, Loc.Diff(DifficultyIndex, diff.Name), diff.MaxWaves));
                    OnStateChanged?.Invoke();
                    return;
                }
                int clearedWave = Wave;
                Wave++;
                WaveTimer = GameData.WaveDuration;
                _spawnedInWave = 0;
                _spawnTimer = 0.5f;
                RetroAudio.Instance?.PlayWave();
                string intPart = interestG > 0 ? Loc.F(" +이자 {0}G", " +Int {0}G", " +利子{0}G", " +利息{0}G", interestG) : "";
                OnBanner?.Invoke($"[{Loc.Diff(DifficultyIndex, diff.Name)}] WAVE {Wave}/{diff.MaxWaves} (+{bonusG}G{intPart}, +{bonusGem + prismGems}💎)", 2.0f);
                if (clearedWave % 10 == 0)
                {
                    OpenBlessingModal(clearedWave);
                }
                OnStateChanged?.Invoke();
            }
        }

        private void OpenBlessingModal(int clearedWave)
        {
            IsBlessingOpen = true;
            BlessingWaveCleared = clearedWave;
            BlessingChoices = BlessingSystem.PickThree();
            BlessingLockTimer = BlessingLockDuration;
            Mode = GameMode.Paused;
            _spaceHoldTime = 0f;
            _spaceRepeatTimer = 0f;
            _spaceRepeatBlocked = false;
            RetroAudio.Instance?.PlayMythic();
            OnBlessingOpened?.Invoke();
        }

        public int GetUnplacedGearCount()
        {
            int c = 0;
            for (int i = 0; i < OwnedGears.Count; i++)
                if (!OwnedGears[i].IsPlaced) c++;
            return c;
        }

        public GearInstance GetGearAt(int gx, int gy)
        {
            for (int i = 0; i < OwnedGears.Count; i++)
            {
                var g = OwnedGears[i];
                if (!g.IsPlaced) continue;
                var cells = BlessingSystem.GetRotatedShape(g.Def.Shape, g.Rotation);
                for (int c = 0; c < cells.Length; c++)
                {
                    if (g.GridX + cells[c].x == gx && g.GridY + cells[c].y == gy)
                        return g;
                }
            }
            return null;
        }

        public bool IsGearSlotUnlocked(int gx, int gy)
        {
            if (gx < 0 || gx >= BlessingSystem.GearBoardCols || gy < 0 || gy >= BlessingSystem.GearBoardRows)
                return false;
            var order = BlessingSystem.GearUnlockOrder;
            int lim = Mathf.Min(UnlockedGearSlots, order.Length);
            for (int i = 0; i < lim; i++)
            {
                if (order[i].x == gx && order[i].y == gy)
                    return true;
            }
            return false;
        }

        public bool UnlockNextGearSlot()
        {
            if (UnlockedGearSlots >= BlessingSystem.TotalGearBoardSlots) return false;
            UnlockedGearSlots++;
            return true;
        }

        public bool CanPlaceGearAt(GearInstance gear, int gx, int gy, int rotation)
        {
            if (gear == null || gear.Def == null) return false;
            var cells = BlessingSystem.GetRotatedShape(gear.Def.Shape, rotation);
            for (int i = 0; i < cells.Length; i++)
            {
                int cx = gx + cells[i].x;
                int cy = gy + cells[i].y;
                if (!IsGearSlotUnlocked(cx, cy))
                    return false;
                var occ = GetGearAt(cx, cy);
                if (occ != null && occ != gear)
                    return false;
            }
            return true;
        }

        public bool TryPlaceGear(GearInstance gear, int gx, int gy, int rotation)
        {
            if (!CanPlaceGearAt(gear, gx, gy, rotation)) return false;
            int rot = ((rotation % 4) + 4) % 4;

            if (gear.Def.IsOneShot)
            {
                var shape = BlessingSystem.GetRotatedShape(gear.Def.Shape, rot);
                var placedCells = new Vector2Int[shape.Length];
                for (int i = 0; i < shape.Length; i++)
                    placedCells[i] = new Vector2Int(gx + shape[i].x, gy + shape[i].y);

                gear.OneShotClaimed = true;
                string rewardNote = GrantOneShotGearReward(gear);
                OwnedGears.Remove(gear);
                RecalcActiveGears();
                RetroAudio.Instance?.PlayMythic();

                string oMsg = Loc.F("✦ 1회성 기어 발동 · 소멸: [{0}]{1} ✦", "✦ One-Shot Gear Consumed: [{0}]{1} ✦", "✦ 1回ギア発動・消滅: [{0}]{1} ✦", "✦ 一次性齿轮触发并消散: [{0}]{1} ✦", gear.Def.GetName(), rewardNote);
                SetLog(oMsg);
                OnBanner?.Invoke(oMsg, 2.6f);
                OnOneShotGearConsumed?.Invoke(gear.Def, placedCells, string.IsNullOrEmpty(rewardNote) ? gear.Def.GetName() : rewardNote.Trim());
                RefreshVisuals();
                return true;
            }

            gear.IsPlaced = true;
            gear.GridX = gx;
            gear.GridY = gy;
            gear.Rotation = rot;
            RetroAudio.Instance?.PlayTone(480f, 720f, 0.08f, 0.2f);
            RecalcActiveGears();
            string msg = Loc.F("⚙ 기어 조립 완료: [{0}]", "⚙ Assembled: [{0}]", "⚙ ギア組立完了: [{0}]", "⚙ 已装配齿轮: [{0}]", gear.Def.GetName());
            SetLog(msg);
            RefreshVisuals();
            return true;
        }

        public void UnplaceGear(GearInstance gear)
        {
            if (gear == null || !gear.IsPlaced) return;
            gear.IsPlaced = false;
            RecalcActiveGears();
            RetroAudio.Instance?.PlayTone(520f, 360f, 0.06f, 0.16f);
            SetLog(Loc.F("기어 분리: [{0}] (효과 비활성)", "Removed: [{0}] (effect paused)", "ギア取外し: [{0}] (効果停止)", "已卸下齿轮: [{0}] (效果暂停)", gear.Def.GetName()));
            RefreshVisuals();
        }

        public void RecalcActiveGears()
        {
            BlessingAtkPct = 0f;
            BlessingSpdPct = 0f;
            BlessingCritBonus = 0f;
            BlessingSummonDiscountPct = 0f;
            BlessingGoldRewardPct = 0f;
            BlessingEnemySlowPct = 0f;
            BlessingCritDmgBonus = 0f;
            BlessingDoubleStrikeChance = 0f;
            BlessingSummonLuckLv = 0;
            BlessingExecutePct = 0f;
            BlessingBossDmgPct = 0f;
            BlessingUpgradeDiscountPct = 0f;
            BlessingInterestCount = 0;
            BlessingFirstStrikePct = 0f;
            BlessingSellGoldPct = 0f;
            BlessingGemPrismCount = 0;
            BlessingMythicAtkPct = 0f;
            BlessingBountyCdPct = 0f;
            BlessingMineDrillPct = 0f;
            int activeCount = 0;

            for (int i = 0; i < OwnedGears.Count; i++)
            {
                var g = OwnedGears[i];
                if (!g.IsPlaced) continue;
                activeCount++;
                switch (g.Def.Id)
                {
                    case "atk_boost": BlessingAtkPct += 0.25f; break;
                    case "spd_boost": BlessingSpdPct += 0.20f; break;
                    case "crit_boost": BlessingCritBonus += 0.12f; break;
                    case "summon_discount": BlessingSummonDiscountPct = Mathf.Min(0.60f, BlessingSummonDiscountPct + 0.20f); break;
                    case "bounty_master": BlessingGoldRewardPct += 0.30f; break;
                    case "crit_dmg": BlessingCritDmgBonus += 0.50f; break;
                    case "double_strike": BlessingDoubleStrikeChance = Mathf.Min(0.54f, BlessingDoubleStrikeChance + 0.18f); break;
                    case "lucky_summon": BlessingSummonLuckLv = Mathf.Min(3, BlessingSummonLuckLv + 1); break;
                    case "execute_mark": BlessingExecutePct += 0.55f; break;
                    case "boss_slayer": BlessingBossDmgPct += 0.35f; break;
                    case "wave_interest": BlessingInterestCount++; break;
                    case "upgrade_discount": BlessingUpgradeDiscountPct = Mathf.Min(0.45f, BlessingUpgradeDiscountPct + 0.15f); break;
                    case "first_strike": BlessingFirstStrikePct += 0.45f; break;
                    case "sell_refund": BlessingSellGoldPct += 0.50f; break;
                    case "gem_prism": BlessingGemPrismCount++; break;
                    case "mythic_might": BlessingMythicAtkPct += 0.40f; break;
                    case "bounty_haste": BlessingBountyCdPct = Mathf.Min(0.60f, BlessingBountyCdPct + 0.20f); break;
                    case "mine_drill": BlessingMineDrillPct += 0.80f; break;
                }
            }
            BlessingCount = activeCount;
        }

        private string GrantOneShotGearReward(GearInstance gear)
        {
            int waveRef = gear.WaveAcquired > 0 ? gear.WaveAcquired : Wave;
            switch (gear.Def.Id)
            {
                case "gold_rain":
                    int g = 300 + waveRef * 60;
                    Gold += g;
                    return $" (+{g}G)";
                case "gem_trove":
                    int gmAmt = 10 + waveRef / 5;
                    Gem += gmAmt;
                    return $" (+{gmAmt}◆)";
                case "free_legend":
                    int toBoard = 0;
                    int toBox = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        string legId = PickRandom(GameData.UnitsByTier[UnitTier.Legend]);
                        int slot = StorageAutoMode ? -1 : FindEmptySlot();
                        if (StorageAutoMode || slot == -1)
                        {
                            AddUnitToStorage(legId);
                            toBox++;
                        }
                        else
                        {
                            SpawnUnitAt(slot, legId);
                            toBoard++;
                        }
                    }
                    if (toBox > 0 && toBoard > 0)
                        return Loc.F(" (전설 ×{0} · 보관 ×{1})", " (Board ×{0} · Box ×{1})", " (盤面×{0} · 保管×{1})", " (战场×{0} · 仓库×{1})", toBoard, toBox);
                    if (toBox > 0)
                        return Loc.F(" (전설 ×{0} → 보관함)", " (Legend ×{0} → Box)", " (伝説×{0} → 保管庫)", " (传说×{0} → 仓库)", toBox);
                    return Loc.F(" (전설 ×{0})", " (Legend ×{0})", " (伝説×{0})", " (传说×{0})", toBoard);
                case "benevolence":
                    const string seraphId = "seraphim";
                    int sSlot = FindEmptySlot();
                    if (sSlot != -1)
                    {
                        SpawnUnitAt(sSlot, seraphId);
                        SelectedIndex = sSlot;
                        Gold += 500;
                        return $" ({Loc.UnitName(seraphId)} +500G)";
                    }
                    if (BossRoomManager.Instance != null)
                    {
                        var go = new GameObject($"Unit_{seraphId}");
                        var actor = go.AddComponent<UnitActor>();
                        actor.Init(seraphId, -1);
                        if (BossRoomManager.Instance.AssignUnit(actor))
                        {
                            Gold += 500;
                            return $" ({Loc.UnitName(seraphId)} → {Loc.Text("보스룸", "Boss", "ボス部屋", "首领房")} +500G)";
                        }
                        Destroy(go);
                    }
                    if (MineManager.Instance != null)
                    {
                        var go = new GameObject($"Unit_{seraphId}");
                        var actor = go.AddComponent<UnitActor>();
                        actor.Init(seraphId, -1);
                        if (MineManager.Instance.AssignUnit(actor))
                        {
                            Gold += 500;
                            return $" ({Loc.UnitName(seraphId)} → {Loc.Text("광산", "Mine", "鉱山", "矿山")} +500G)";
                        }
                        Destroy(go);
                    }
                    Gold += 2000;
                    return " (+2000G)";
                case "lucky_gear":
                    int gGot = 0, gFullGold = 0;
                    string lastGName = "";
                    for (int k = 0; k < 3; k++)
                    {
                        var gItem = GearSystem.RollBlessingGear();
                        if (gItem != null)
                        {
                            gGot++;
                            lastGName = Loc.GearItemName(gItem);
                        }
                        else
                        {
                            gFullGold += 300;
                        }
                    }
                    if (gFullGold > 0) Gold += gFullGold;
                    if (gGot > 0 && gFullGold > 0)
                        return Loc.F(" (장비 ×{0} · +{1}G)", " (Equip ×{0} · +{1}G)", " (装備×{0} · +{1}G)", " (装备×{0} · +{1}G)", gGot, gFullGold);
                    if (gGot > 0)
                        return gGot == 1 ? $" ({lastGName})" : Loc.F(" (장비 ×{0})", " (Equip ×{0})", " (装備×{0})", " (装备×{0})", gGot);
                    return $" (+{gFullGold}G)";
                case "expand_slots":
                    int opened = 0;
                    for (int k = 0; k < 6; k++)
                        if (UnlockNextGearSlot()) opened++;
                    int overflowGold = (6 - opened) * 250;
                    if (overflowGold > 0) Gold += overflowGold;
                    if (opened > 0 && overflowGold > 0)
                        return Loc.F(" (+{0}칸 · +{1}G)", " (+{0} slots · +{1}G)", " (+{0}枠 · +{1}G)", " (+{0}格 · +{1}G)", opened, overflowGold);
                    if (opened > 0)
                        return Loc.F(" (기어칸 +{0} → {1}/{2})", " (+{0} slots → {1}/{2})", " (ギア枠+{0} → {1}/{2})", " (齿轮格+{0} → {1}/{2})", opened, UnlockedGearSlots, BlessingSystem.TotalGearBoardSlots);
                    return $" (+{overflowGold}G)";
                case "all_upgrade":
                    UpgradeCommonLv += 3;
                    UpgradeEpicLv += 3;
                    UpgradeMythicLv += 3;
                    return Loc.F(" (전 강화 +3Lv → {0}/{1}/{2})", " (All Upg +3 → Lv.{0}/{1}/{2})", " (全強化+3 → Lv.{0}/{1}/{2})", " (全强化+3 → Lv.{0}/{1}/{2})", UpgradeCommonLv, UpgradeEpicLv, UpgradeMythicLv);
                case "recipe_bundle":
                    int rBoard = 0, rBox = 0;
                    for (int k = 0; k < 12; k++)
                    {
                        UnitTier rt = k < 2 ? UnitTier.Legend : (k < 7 ? UnitTier.Epic : UnitTier.Rare);
                        string rId = PickRandom(GameData.UnitsByTier[rt]);
                        int rSlot = StorageAutoMode ? -1 : FindEmptySlot();
                        if (StorageAutoMode || rSlot == -1)
                        {
                            AddUnitToStorage(rId);
                            rBox++;
                        }
                        else
                        {
                            SpawnUnitAt(rSlot, rId);
                            rBoard++;
                        }
                    }
                    if (rBox > 0 && rBoard > 0)
                        return Loc.F(" (전2·영5·희5 · 보드{0}/보관{1})", " (2L+5E+5R · B{0}/Box{1})", " (伝2·英5·希5 · 盤{0}/保管{1})", " (传2·史5·稀5 · 场{0}/库{1})", rBoard, rBox);
                    if (rBox > 0)
                        return Loc.Text(" (전2·영5·희5 → 보관함)", " (2L+5E+5R → Box)", " (伝2·英5·希5 → 保管庫)", " (传2·史5·稀5 → 仓库)");
                    return Loc.Text(" (전2·영5·희5)", " (2L+5E+5R)", " (伝2·英5·希5)", " (传2·史5·稀5)");
                case "scroll_chest":
                    AddOwnedScroll(UnitTier.Legend, 1);
                    AddOwnedScroll(UnitTier.Epic, 3);
                    AddOwnedScroll(UnitTier.Rare, 3);
                    AddOwnedScroll(UnitTier.Uncommon, 2);
                    return Loc.Text(" (두루마리 전1·영3·희3·고2)", " (Scrolls 1L+3E+3R+2U)", " (巻物 伝1·英3·希3·高2)", " (卷轴 传1·史3·稀3·高2)");
                case "legend_scroll":
                    AddOwnedScroll(UnitTier.Legend, 3);
                    return Loc.Text(" (전설 두루마리 ×3)", " (Legend Scroll ×3)", " (伝説巻物 ×3)", " (传说卷轴 ×3)");
                case "mine_surge":
                    int mCleared = 0;
                    for (int k = 0; k < 3; k++)
                    {
                        if (MineManager.Instance != null && MineManager.Instance.InstantClearCurrentStage())
                            mCleared++;
                    }
                    int mExtra = 3 - mCleared;
                    if (mExtra > 0)
                    {
                        Gold += mExtra * 500;
                        Gem += mExtra * 6;
                    }
                    if (mCleared > 0 && mExtra > 0)
                        return Loc.F(" (광산 {0}층 돌파 · +{1}G +{2}◆)", " (Mine +{0} · +{1}G +{2}◆)", " (鉱山{0}層突破 · +{1}G +{2}◆)", " (矿山突破{0}层 · +{1}G +{2}◆)", mCleared, mExtra * 500, mExtra * 6);
                    if (mCleared > 0)
                        return Loc.F(" (광산 {0}층 즉시 돌파!)", " (Mine +{0} Floors!)", " (鉱山{0}層突破!)", " (矿山突破{0}层!)", mCleared);
                    return $" (+{mExtra * 500}G +{mExtra * 6}◆)";
                case "epic_upgrade":
                    UpgradeMythicLv += 5;
                    return Loc.F(" (신화+ 강화 +5Lv → Lv.{0})", " (Mythic+ Upg +5 → Lv.{0})", " (神話+ 強化+5 → Lv.{0})", " (神话+ 强化+5 → Lv.{0})", UpgradeMythicLv);
                default:
                    return "";
            }
        }

        public void SelectBlessing(int choiceIndex)
        {
            if (!IsBlessingOpen || BlessingLockTimer > 0f || BlessingChoices == null) return;
            if (choiceIndex < 0 || choiceIndex >= BlessingChoices.Length) return;

            var b = BlessingChoices[choiceIndex];
            OwnedGears.Add(new GearInstance
            {
                Uid = _nextGearUid++,
                Def = b,
                WaveAcquired = BlessingWaveCleared,
                IsPlaced = false,
                Rotation = 0,
                OneShotClaimed = false,
            });

            IsBlessingOpen = false;
            BlessingLockTimer = 0f;
            BlessingChoices = null;
            Mode = GameMode.Playing;
            RetroAudio.Instance?.PlayMythic();
            string msg = Loc.F("✦ 기어 획득: [{0}] — 좌측 상단 톱니바퀴에서 조립하세요! ✦", "✦ Gear Acquired: [{0}] — Assemble in the top-bar Cog icon! ✦", "✦ ギア獲得: [{0}] — 上部歯車アイコンで組立てよう! ✦", "✦ 获得齿轮: [{0}] — 请在顶部齿轮图标中装配! ✦", b.GetName());
            SetLog(msg);
            OnBanner?.Invoke(msg, 3.0f);
            OnBlessingClosed?.Invoke();
            RefreshVisuals();
        }

        private void HandleKeyboardAndMouse()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (IsBlessingOpen) return;

            if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.C))
            {
                if (TestMode) DisableTestMode();
                else if (IsDevModalOpen) CloseDevModal();
                else OpenDevModal();
                return;
            }

            if (IsDevModalOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) CloseDevModal();
                return;
            }

            // Skip hotkeys while typing in any UI InputField (e.g. recipe search)
            var esFocus = UnityEngine.EventSystems.EventSystem.current;
            if (esFocus != null && esFocus.currentSelectedGameObject != null)
            {
                var focusedInput = esFocus.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>();
                if (focusedInput != null && focusedInput.isFocused) return;
            }

            if (Input.GetKeyDown(KeyCode.Space) && Mode == GameMode.Playing)
            {
                if (UnityEngine.EventSystems.EventSystem.current != null)
                    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
                _spaceHoldTime = 0f;
                _spaceRepeatTimer = 0.18f;
                _spaceRepeatBlocked = Gold < GetSummonCost() || (!StorageAutoMode && FindEmptySlot() == -1);
                SummonRandom();
            }
            else if (Input.GetKey(KeyCode.Space) && Mode == GameMode.Playing)
            {
                if (!_spaceRepeatBlocked)
                {
                    float udt = Time.unscaledDeltaTime;
                    _spaceHoldTime += udt;
                    _spaceRepeatTimer -= udt;
                    int spawnedThisFrame = 0;
                    while (_spaceRepeatTimer <= 0f && spawnedThisFrame < 5)
                    {
                        if (Gold < GetSummonCost() || (!StorageAutoMode && FindEmptySlot() == -1))
                        {
                            _spaceRepeatBlocked = true;
                            SummonRandom(); // single warning log
                            break;
                        }
                        SummonRandom();
                        spawnedThisFrame++;
                        float nextInterval = Mathf.Max(0.012f, 0.18f * Mathf.Exp(-_spaceHoldTime * 2.4f));
                        _spaceRepeatTimer += nextInterval;
                    }
                }
            }
            else
            {
                _spaceHoldTime = 0f;
                _spaceRepeatTimer = 0f;
                _spaceRepeatBlocked = false;
            }
            if (Input.GetKeyDown(KeyCode.F) && Mode == GameMode.Playing) ConvertSelected();
            if (Input.GetKeyDown(KeyCode.S) && Mode == GameMode.Playing) SellSelected();
            if (Input.GetKeyDown(KeyCode.B) && Mode == GameMode.Playing)
            {
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (shift)
                {
                    if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
                        BossRoomManager.Instance.RecallAllUnits();
                    else
                        SendAllToBossRoom();
                }
                else if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom && BossRoomManager.Instance.GetSelectedUnit() != null)
                    BossRoomManager.Instance.RecallSelectedUnit();
                else
                    SendSelectedToBossRoom();
            }
            if (Input.GetKeyDown(KeyCode.G) && Mode == GameMode.Playing)
            {
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (shift)
                {
                    if (MineManager.Instance != null && MineManager.Instance.IsInMine)
                        MineManager.Instance.RecallAllUnits();
                    else
                        SendAllToMine();
                }
                else if (MineManager.Instance != null && MineManager.Instance.IsInMine && MineManager.Instance.GetSelectedUnit() != null)
                    MineManager.Instance.RecallSelectedUnit();
                else
                    SendSelectedToMine();
            }
            if (Input.GetKeyDown(KeyCode.P)) TogglePause();
            if (Input.GetKeyDown(KeyCode.E) && Mode == GameMode.Playing) OnStorageToggleRequested?.Invoke();

            if (Mode != GameMode.Playing || _cam == null) return;
            // Ignore clicks over UI
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            // Allow clicking individual units inside the Mine
            if (MineManager.Instance != null && MineManager.Instance.IsInMine)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Vector3 mMouse = _cam.ScreenToWorldPoint(Input.mousePosition);
                    mMouse.z = 0f;
                    int mSlot = MineManager.Instance.GetSlotAtWorldPos(mMouse);
                    MineManager.Instance.SelectSlot(mSlot);
                    SelectedIndex = -1;
                    SelectedStorageUnitId = null;
                    OnStateChanged?.Invoke();
                }
                return;
            }

            // Allow clicking individual units inside the Boss Room
            if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Vector3 brMouse = _cam.ScreenToWorldPoint(Input.mousePosition);
                    brMouse.z = 0f;
                    int brSlot = BossRoomManager.Instance.GetSlotAtWorldPos(brMouse);
                    BossRoomManager.Instance.SelectSlot(brSlot);
                    SelectedIndex = -1;
                    SelectedStorageUnitId = null;
                    OnStateChanged?.Invoke();
                }
                return;
            }

            Vector3 mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            _hoverIndex = BoardManager.Instance.GetSlotAtWorldPos(mouseWorld);

            if (Input.GetMouseButtonDown(0))
            {
                if (_hoverIndex == -1)
                {
                    SelectedIndex = -1;
                    SelectedStorageUnitId = null;
                    _lastBoardClickSlot = -1;
                    RefreshVisuals();
                    return;
                }

                // Double-click a unit (Legend or below) on main field to move 1 copy into Storage
                if (Units[_hoverIndex] != null && _hoverIndex == _lastBoardClickSlot && (Time.unscaledTime - _lastBoardClickTime) <= 0.32f)
                {
                    _lastBoardClickSlot = -1;
                    _lastBoardClickTime = -10f;
                    StoreUnitFromBoardSlot(_hoverIndex);
                    return;
                }
                _lastBoardClickSlot = Units[_hoverIndex] != null ? _hoverIndex : -1;
                _lastBoardClickTime = Time.unscaledTime;

                SelectedStorageUnitId = null;
                SelectedIndex = Units[_hoverIndex] != null ? _hoverIndex : -1;
                if (Units[_hoverIndex] != null)
                {
                    _dragFromIndex = _hoverIndex;
                    DraggedUnit = Units[_hoverIndex];
                    DraggedUnit.SetDragging(true, mouseWorld);
                }
                RefreshVisuals();
            }
            else if (Input.GetMouseButton(0) && DraggedUnit != null)
            {
                DraggedUnit.SetDragging(true, mouseWorld);
                BoardManager.Instance.RefreshSlots(Units, SelectedIndex, _hoverIndex, DraggedUnit);
            }
            else if (Input.GetMouseButtonUp(0) && DraggedUnit != null)
            {
                int from = _dragFromIndex;
                int to = _hoverIndex;
                var dragged = DraggedUnit;
                DraggedUnit = null;
                _dragFromIndex = -1;
                dragged.SetDragging(false, BoardManager.Instance.GetSlotWorldPos(from));

                if (to != -1 && to != from)
                {
                    _lastBoardClickSlot = -1;
                    if (Units[to] == null)
                    {
                        Units[to] = dragged;
                        Units[from] = null;
                        dragged.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(to), to);
                        SelectedIndex = to;
                    }
                    else
                    {
                        var other = Units[to];
                        Units[to] = dragged;
                        Units[from] = other;
                        dragged.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(to), to);
                        other.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(from), from);
                        SelectedIndex = to;
                    }
                }
                else
                {
                    dragged.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(from), from);
                }
                RefreshVisuals();
            }
#endif
        }

        public int GetStoredCount(string unitId) => UnitStorage.TryGetValue(unitId, out int c) ? c : 0;

        public int GetStoredTotalCount()
        {
            int sum = 0;
            foreach (var kv in UnitStorage) sum += kv.Value;
            return sum;
        }

        public void ToggleStorageAutoMode()
        {
            StorageAutoMode = !StorageAutoMode;
            SetLog(StorageAutoMode
                ? Loc.Text("보관함 자동 보관 ON — 전설 이하 뽑기 유닛이 보관함으로 이동합니다.", "Storage Auto-Store ON — summoned Legend- units go to Storage.", "保管庫 自動保管 ON — 伝説以下の召喚ユニットを自動保管します。", "仓库自动存入 ON — 传说及以下抽取单位将自动存入仓库。")
                : Loc.Text("보관함 자동 보관 OFF — 유닛이 메인 필드에 소환됩니다.", "Storage Auto-Store OFF — summoned units spawn on board.", "保管庫 自動保管 OFF — ユニットはメインボードに召喚されます。", "仓库自动存入 OFF — 单位将直接召唤至主战场。"));
            OnStateChanged?.Invoke();
        }

        public bool AddUnitToStorage(string unitId)
        {
            if (string.IsNullOrEmpty(unitId) || !GameData.Units.TryGetValue(unitId, out var def)) return false;
            if (def.Tier > MaxStorageTier) return false;
            UnitStorage[unitId] = GetStoredCount(unitId) + 1;
            return true;
        }

        public bool ConsumeUnitFromStorage(string unitId)
        {
            int c = GetStoredCount(unitId);
            if (c <= 0) return false;
            if (c == 1)
            {
                UnitStorage.Remove(unitId);
                if (SelectedStorageUnitId == unitId) SelectedStorageUnitId = null;
            }
            else UnitStorage[unitId] = c - 1;
            return true;
        }

        public bool StoreUnitFromBoardSlot(int slotIdx)
        {
            if (Mode != GameMode.Playing || slotIdx < 0 || slotIdx >= Units.Length) return false;
            var u = Units[slotIdx];
            if (u == null) return false;
            if (u.Def.Tier > MaxStorageTier)
            {
                SetLog(Loc.Text("전설 등급 이하만 보관소에 보관할 수 있습니다!", "Only Legend tier or below can be stored!", "伝説等級以下のみ保管庫に入れられます!", "仅限传说品级及以下可存入仓库!"));
                OnStateChanged?.Invoke();
                return false;
            }
            string id = u.UnitId;
            GearSystem.ReturnUnitGear(u);
            AddUnitToStorage(id);
            Destroy(u.gameObject);
            Units[slotIdx] = null;
            if (SelectedIndex == slotIdx) SelectedIndex = -1;
            RetroAudio.Instance?.PlayTone(520f, 740f, 0.05f, 0.14f);
            SetLog(Loc.F("[{0}] 보관소로 이동! (보유 ×{1})", "Stored [{0}]! (×{1})", "[{0}] を保管庫へ移動! (×{1})", "已将 [{0}] 存入仓库! (×{1})", Loc.UnitName(id), GetStoredCount(id)));
            RefreshVisuals();
            return true;
        }

        public int StoreAllLegendOrBelowFromBoard()
        {
            if (Mode != GameMode.Playing) return 0;
            int moved = 0;
            for (int i = 0; i < Units.Length; i++)
            {
                var u = Units[i];
                if (u == null || u.Def.Tier > MaxStorageTier) continue;
                GearSystem.ReturnUnitGear(u);
                AddUnitToStorage(u.UnitId);
                Destroy(u.gameObject);
                Units[i] = null;
                if (SelectedIndex == i) SelectedIndex = -1;
                moved++;
            }
            if (moved > 0)
            {
                RetroAudio.Instance?.PlayTone(520f, 800f, 0.08f, 0.18f);
                SetLog(Loc.F("전설 이하 유닛 {0}기를 모두 보관소로 이동했습니다!", "Stored {0} Legend- unit(s) from the main board!", "伝説以下 {0}体をすべて保管庫へ移動しました!", "已将主战场 {0} 名传说及以下单位全部存入仓库!", moved));
            }
            else
            {
                SetLog(Loc.Text("메인 필드에 보관할 전설 이하 유닛이 없습니다.", "No Legend- units on the main board to store.", "メイン盤面に保管できる伝説以下のユニットがありません。", "主战场没有可存入仓库的传说及以下单位。"));
            }
            RefreshVisuals();
            return moved;
        }

        public bool WithdrawUnitFromStorage(string unitId)
        {
            if (Mode != GameMode.Playing || GetStoredCount(unitId) <= 0) return false;
            int idx = FindEmptySlot();
            if (idx == -1)
            {
                SetLog(Loc.Text("메인 보드가 가득 차서 보관소에서 꺼낼 수 없습니다!", "Main board is full — cannot withdraw unit!", "メインボードが満員で取り出せません!", "主战场已满，无法取出单位!"));
                OnStateChanged?.Invoke();
                return false;
            }
            if (!ConsumeUnitFromStorage(unitId)) return false;
            var def = GameData.Units[unitId];
            SpawnUnitAt(idx, unitId);
            SelectedIndex = idx;
            SelectedStorageUnitId = null;
            RetroAudio.Instance?.PlaySummon(def.Tier);
            SetLog(Loc.F("[{0}] 메인 필드로 배치! (남음 ×{1})", "Deployed [{0}] to board! (Left ×{1})", "[{0}] をメインボードへ配置! (残 ×{1})", "已将 [{0}] 部署至主战场! (剩余 ×{1})", Loc.UnitName(unitId), GetStoredCount(unitId)));
            RefreshVisuals();
            return true;
        }

        public void SummonRandom()
        {
            if (Mode != GameMode.Playing) return;
            int cost = GetSummonCost();
            if (Gold < cost) { SetLog(Loc.F("골드가 부족합니다! (필요: {0}G)", "Not enough Gold! (Need: {0}G)", "ゴールド不足! (必要: {0}G)", "金币不足! (需要: {0}G)", cost)); OnStateChanged?.Invoke(); return; }
            int idx = StorageAutoMode ? -1 : FindEmptySlot();
            if (!StorageAutoMode && idx == -1) { SetLog(Loc.Text("보드가 가득 찼습니다! 유닛을 판매하거나 조합하세요.", "Board is full! Sell or craft units.", "ボードが満員です! 売却か合成してください。", "战场已满! 请出售或合成单位。")); OnStateChanged?.Invoke(); return; }

            Gold -= cost;
            _summonCount++;
            float r = Random.value;
            float pLeg = 0.02f + BlessingSummonLuckLv * 0.02f;
            float pEpi = 0.08f + BlessingSummonLuckLv * 0.06f;
            float pRar = 0.18f + BlessingSummonLuckLv * 0.08f;
            float pUnc = Mathf.Max(0f, 0.30f - BlessingSummonLuckLv * 0.04f);
            float cLeg = pLeg;
            float cEpi = cLeg + pEpi;
            float cRar = cEpi + pRar;
            float cUnc = cRar + pUnc;
            UnitTier tier = r < cLeg ? UnitTier.Legend : r < cEpi ? UnitTier.Epic : r < cRar ? UnitTier.Rare : r < cUnc ? UnitTier.Uncommon : UnitTier.Common;
            string id = PickRandom(GameData.UnitsByTier[tier]);
            if (StorageAutoMode && tier <= MaxStorageTier)
            {
                AddUnitToStorage(id);
                RetroAudio.Instance?.PlaySummon(tier);
                SetLog(Loc.F("[보관함] [{0}] {1} 자동 보관! (×{2})", "[Storage] Stored [{0}] {1}! (×{2})", "[保管庫] [{0}] {1} 自動保管! (×{2})", "[仓库] 自动存入 [{0}] {1}! (×{2})", Loc.Tier(tier), Loc.UnitName(id), GetStoredCount(id)));
            }
            else
            {
                if (idx == -1) idx = FindEmptySlot();
                SpawnUnitAt(idx, id);
                RetroAudio.Instance?.PlaySummon(tier);
                SetLog(Loc.F("[{0}] {1} 소환!", "Summoned [{0}] {1}!", "[{0}] {1} を召喚!", "召唤 [{0}] {1}!", Loc.Tier(tier), Loc.UnitName(id)));
            }
            if (tier == UnitTier.Legend) OnBanner?.Invoke(Loc.F("★ 전설 소환! {0} ★", "★ Legend Summon! {0} ★", "★ 伝説召喚! {0} ★", "★ 传说召唤! {0} ★", Loc.UnitName(id)), 2.2f);
            RefreshVisuals();
        }

        public void Gamble(string kind)
        {
            if (Mode != GameMode.Playing) return;
            int idx = StorageAutoMode ? -1 : FindEmptySlot();
            if (!StorageAutoMode && idx == -1) { SetLog(Loc.Text("빈 칸이 없어 도박을 할 수 없습니다!", "No empty slot to gamble!", "空きマスがないためガチャ不可!", "没有空位无法抽取!")); OnStateChanged?.Invoke(); return; }

            int cost = 1;
            float r = Random.value;
            UnitTier tier;
            if (kind == "rare")
            {
                cost = 1;
                if (Gem < cost) { SetLog(Loc.F("젬이 부족합니다! ({0}💎)", "Not enough Gems! ({0}💎)", "ジェム不足! ({0}💎)", "宝石不足! ({0}💎)", cost)); OnStateChanged?.Invoke(); return; }
                tier = r < 0.05f ? UnitTier.Legend : r < 0.3f ? UnitTier.Epic : UnitTier.Rare;
            }
            else if (kind == "epic")
            {
                cost = 2;
                if (Gem < cost) { SetLog(Loc.F("젬이 부족합니다! ({0}💎)", "Not enough Gems! ({0}💎)", "ジェム不足! ({0}💎)", "宝石不足! ({0}💎)", cost)); OnStateChanged?.Invoke(); return; }
                tier = r < 0.18f ? UnitTier.Legend : UnitTier.Epic;
            }
            else
            {
                cost = 3;
                if (Gem < cost) { SetLog(Loc.F("젬이 부족합니다! ({0}💎)", "Not enough Gems! ({0}💎)", "ジェム不足! ({0}💎)", "宝石不足! ({0}💎)", cost)); OnStateChanged?.Invoke(); return; }
                if (r < 0.45f) tier = UnitTier.Legend;
                else { tier = UnitTier.Epic; Gold += 5; }
            }

            Gem -= cost;
            string id = PickRandom(GameData.UnitsByTier[tier]);
            if (StorageAutoMode && tier <= MaxStorageTier)
            {
                AddUnitToStorage(id);
                RetroAudio.Instance?.PlaySummon(tier);
                SetLog(Loc.F("[보관함] 도박 결과: [{0}] {1} 자동 보관! (×{2})", "[Storage] Gamble: [{0}] {1}! (×{2})", "[保管庫] 結果: [{0}] {1} 自動保管! (×{2})", "[仓库] 抽取结果: [{0}] {1} 自动存入! (×{2})", Loc.Tier(tier), Loc.UnitName(id), GetStoredCount(id)));
            }
            else
            {
                if (idx == -1) idx = FindEmptySlot();
                SpawnUnitAt(idx, id);
                RetroAudio.Instance?.PlaySummon(tier);
                SetLog(Loc.F("도박 결과: [{0}] {1}!", "Gamble result: [{0}] {1}!", "結果: [{0}] {1}!", "抽取结果: [{0}] {1}!", Loc.Tier(tier), Loc.UnitName(id)));
            }
            if (tier == UnitTier.Legend) OnBanner?.Invoke(Loc.F("★ 대성공! 전설 {0}! ★", "★ Jackpot! Legend {0}! ★", "★ 大当たり! 伝説 {0}! ★", "★ 大奖! 传说 {0}! ★", Loc.UnitName(id)), 2.4f);
            RefreshVisuals();
        }

        public string TargetRecipeResultId { get; private set; }

        public void ToggleTargetRecipe(string resultId)
        {
            if (string.IsNullOrEmpty(resultId) || !GameData.Units.TryGetValue(resultId, out var def)) return;
            if (TargetRecipeResultId == resultId)
            {
                TargetRecipeResultId = null;
                SetLog(Loc.Text("조합 목표 표시를 해제했습니다.", "Recipe target mark cleared.", "合成目標を解除しました。", "已取消合成目标标记。"));
            }
            else
            {
                TargetRecipeResultId = resultId;
                SetLog(Loc.F("조합 목표 설정! [{0}] {1} (필요 재료 ✓ 표시)", "Target set! [{0}] {1} (materials marked ✓)", "目標設定! [{0}] {1} (必要素材に✓表示)", "已设为目标! [{0}] {1} (所需材料标记✓)", Loc.Tier(def.Tier), Loc.UnitName(resultId)));
            }
            RetroAudio.Instance?.PlayTone(540f, 760f, 0.055f, 0.14f);
            RefreshVisuals();
        }

        public readonly Dictionary<string, int> TargetSubRecipeMissing = new();

        public void RecalcRecipeTargetMarks()
        {
            TargetSubRecipeMissing.Clear();
            TargetStoredMarks.Clear();
            var available = new Dictionary<string, List<UnitActor>>();
            void Collect(UnitActor[] arr)
            {
                if (arr == null) return;
                for (int i = 0; i < arr.Length; i++)
                {
                    var u = arr[i];
                    if (u == null) continue;
                    u.SetRecipeTargetMark(0);
                    if (!available.TryGetValue(u.UnitId, out var list))
                    {
                        list = new List<UnitActor>();
                        available[u.UnitId] = list;
                    }
                    list.Add(u);
                }
            }

            // Collect in priority order: Main Field -> Boss Room -> Mine
            var br = BossRoomManager.Instance;
            var mine = MineManager.Instance;
            Collect(Units);
            if (br != null) Collect(br.RoomUnits);
            if (mine != null) Collect(mine.MineUnits);

            if (string.IsNullOrEmpty(TargetRecipeResultId)) return;
            var recipeByResult = new Dictionary<string, MythicRecipe>(GameData.MythicRecipes.Count);
            foreach (var r in GameData.MythicRecipes)
                recipeByResult[r.ResultId] = r;

            if (!recipeByResult.TryGetValue(TargetRecipeResultId, out var rootRec)) return;
            string rootName = Loc.UnitName(TargetRecipeResultId);

            // Track direct needs (emerald ✓) separately from cascaded sub-recipe needs (amber ✓)
            var directNeed = new Dictionary<string, int>();
            var subNeed = new Dictionary<string, int>();
            var subParents = new Dictionary<string, List<string>>();
            for (int mi = 0; mi < rootRec.MaterialIds.Length; mi++)
            {
                // Skip unrevealed ??? slots so secret recipes are never spoiled
                if (!IsRecipeSlotRevealed(rootRec, mi)) continue;
                string mId = rootRec.MaterialIds[mi];
                directNeed.TryGetValue(mId, out int cur);
                directNeed[mId] = cur + 1;
            }

            // Strict top-down tier DP (O(V+E), DAG guaranteed): mark owned copies first, expand only missing counts
            for (int t = (int)UnitTier.Divine; t >= (int)UnitTier.Common; t--)
            {
                var tier = (UnitTier)t;
                if (!GameData.UnitsByTier.TryGetValue(tier, out var tierIds)) continue;
                foreach (var unitId in tierIds)
                {
                    directNeed.TryGetValue(unitId, out int dNeed);
                    subNeed.TryGetValue(unitId, out int sNeed);
                    int total = dNeed + sNeed;
                    if (total <= 0) continue;

                    string subReason = null;
                    if (sNeed > 0 && subParents.TryGetValue(unitId, out var pList) && pList.Count > 0)
                    {
                        subReason = pList.Count <= 2
                            ? Loc.F("→ {0} 조합", "→ {0}", "→ {0} 合成", "→ 合成{0}", string.Join("/", pList))
                            : Loc.F("→ {0}/{1} 외 {2}건", "→ {0}/{1} +{2}", "→ {0}/{1} 他{2}件", "→ {0}/{1} 等{2}项", pList[0], pList[1], pList.Count - 2);
                    }

                    int dTake = 0;
                    int sTake = 0;
                    int storedAvail = GetStoredCount(unitId);
                    string directReason = Loc.F("→ {0} 조합", "→ {0}", "→ {0} 合成", "→ 合成{0}", rootName);
                    if (storedAvail > 0)
                    {
                        int sd = Mathf.Min(storedAvail, dNeed);
                        dTake += sd;
                        storedAvail -= sd;
                        int ss = Mathf.Min(storedAvail, sNeed);
                        sTake += ss;
                        if (sd > 0 || ss > 0)
                        {
                            TargetStoredMarks[unitId] = (sd > 0 ? 1 : 2, sd > 0 ? directReason : subReason, sd + ss);
                        }
                    }
                    if (available.TryGetValue(unitId, out var pool) && pool.Count > 0)
                    {
                        int cursor = 0;
                        while (cursor < pool.Count && dTake < dNeed)
                        {
                            pool[cursor++].SetRecipeTargetMark(1, directReason); // Direct material: emerald ✓
                            dTake++;
                        }
                        while (cursor < pool.Count && sTake < sNeed)
                        {
                            pool[cursor++].SetRecipeTargetMark(2, subReason); // Sub-recipe material: amber ✓
                            sTake++;
                        }
                    }

                    int missing = total - (dTake + sTake);
                    if (missing > 0 && recipeByResult.TryGetValue(unitId, out var subRec))
                    {
                        TargetSubRecipeMissing[unitId] = missing;
                        string parentName = Loc.UnitName(unitId);
                        for (int mi = 0; mi < subRec.MaterialIds.Length; mi++)
                        {
                            if (!IsRecipeSlotRevealed(subRec, mi)) continue;
                            string subMat = subRec.MaterialIds[mi];
                            subNeed.TryGetValue(subMat, out int curSub);
                            subNeed[subMat] = curSub + missing;

                            if (!subParents.TryGetValue(subMat, out var pl))
                            {
                                pl = new List<string>();
                                subParents[subMat] = pl;
                            }
                            if (!pl.Contains(parentName)) pl.Add(parentName);
                        }
                    }
                }
            }
        }

        public bool IsScrollUnlocked(UnitTier tier) => tier <= UnitTier.Legend;

        public void UseScrollAndSpawn(string unitId)
        {
            if (Mode != GameMode.Playing) return;
            if (!GameData.Units.TryGetValue(unitId, out var def)) return;
            if (!IsScrollUnlocked(def.Tier))
            {
                SetLog(Loc.F("{0} 두루마리는 사용할 수 없습니다.", "{0} Scroll is unavailable.", "{0} の巻物は使用できません。", "{0} 卷轴不可用。", Loc.Tier(def.Tier)));
                OnStateChanged?.Invoke();
                return;
            }

            int owned = GetOwnedScrollCount(def.Tier);
            if (owned <= 0)
            {
                SetLog(Loc.F("보유한 {0} 두루마리가 없습니다!", "No {0} Scroll owned!", "{0} の巻物を所持していません!", "未持有 {0} 卷轴!", Loc.Tier(def.Tier)));
                OnStateChanged?.Invoke();
                return;
            }

            int idx = StorageAutoMode ? -1 : FindEmptySlot();
            if (!StorageAutoMode && idx == -1)
            {
                SetLog(Loc.Text("빈 칸이 없어 두루마리를 사용할 수 없습니다!", "No empty slot to use a scroll!", "空きマスがないため巻物を使えません!", "没有空位无法使用卷轴!"));
                OnStateChanged?.Invoke();
                return;
            }

            OwnedScrolls[def.Tier] = owned - 1;
            if (StorageAutoMode && def.Tier <= MaxStorageTier)
            {
                AddUnitToStorage(unitId);
                RetroAudio.Instance?.PlaySummon(def.Tier);
                SetLog(Loc.F("[보관함] 두루마리 사용! [{0}] {1} 보관 (남음 ×{2})", "[Storage] Used scroll! [{0}] {1} stored (Left ×{2})", "[保管庫] 巻物使用! [{0}] {1} 保管 (残 ×{2})", "[仓库] 使用卷轴! [{0}] {1} 已存入 (剩 ×{2})", Loc.Tier(def.Tier), Loc.UnitName(unitId), GetOwnedScrollCount(def.Tier)));
            }
            else
            {
                SpawnUnitAt(idx, unitId);
                RetroAudio.Instance?.PlaySummon(def.Tier);
                SetLog(Loc.F("두루마리 사용! [{0}] {1} 배치 (남음 ×{2})", "Used scroll! [{0}] {1} placed (Left ×{2})", "巻物使用! [{0}] {1} 配置 (残 ×{2})", "使用卷轴! [{0}] {1} 已放置 (剩 ×{2})", Loc.Tier(def.Tier), Loc.UnitName(unitId), GetOwnedScrollCount(def.Tier)));
            }
            if (def.Tier == UnitTier.Legend) OnBanner?.Invoke(Loc.F("★ 두루마리 소환! {0} ★", "★ Scroll Summon! {0} ★", "★ 巻物召喚! {0} ★", "★ 卷轴召唤! {0} ★", Loc.UnitName(unitId)), 2.2f);
            RefreshVisuals();
        }

        public int CountUnitAnywhere(string unitId)
        {
            int c = Units.Count(u => u != null && u.UnitId == unitId) + GetStoredCount(unitId);
            if (BossRoomManager.Instance != null) c += BossRoomManager.Instance.CountUnit(unitId);
            if (MineManager.Instance != null) c += MineManager.Instance.CountUnit(unitId);
            return c;
        }

        public int CountTierAnywhere(UnitTier tier)
        {
            int c = Units.Count(u => u != null && u.Def.Tier == tier);
            foreach (var kv in UnitStorage)
                if (GameData.Units.TryGetValue(kv.Key, out var sDef) && sDef.Tier == tier) c += kv.Value;
            if (BossRoomManager.Instance != null)
            {
                foreach (var ru in BossRoomManager.Instance.RoomUnits)
                    if (ru != null && ru.Def.Tier == tier) c++;
            }
            if (MineManager.Instance != null)
            {
                foreach (var mu in MineManager.Instance.MineUnits)
                    if (mu != null && mu.Def.Tier == tier) c++;
            }
            return c;
        }

        public bool IsDivineLimitReached(MythicRecipe recipe)
        {
            if (recipe == null || !GameData.Units.TryGetValue(recipe.ResultId, out var rDef)) return false;
            return rDef.Tier == UnitTier.Divine && CountUnitAnywhere(recipe.ResultId) >= 1;
        }

        public bool HasUnitAnywhere(string unitId) => CountUnitAnywhere(unitId) > 0;

        public bool CanCraft(MythicRecipe recipe)
        {
            if (IsDivineLimitReached(recipe)) return false;
            var need = new Dictionary<string, int>();
            foreach (var mat in recipe.MaterialIds)
            {
                if (!need.ContainsKey(mat)) need[mat] = 0;
                need[mat]++;
            }
            foreach (var kv in need)
            {
                if (CountUnitAnywhere(kv.Key) < kv.Value) return false;
            }
            return true;
        }

        public bool IsRecipeSlotRevealed(MythicRecipe recipe, int idx)
        {
            if (!recipe.IsHiddenIndex(idx)) return true;
            return _revealedRecipeSlots.Contains($"{recipe.ResultId}:{idx}");
        }

        public bool HasAnyUnrevealedSlot(MythicRecipe recipe)
        {
            if (recipe.HiddenIndices == null) return false;
            foreach (var idx in recipe.HiddenIndices)
                if (!IsRecipeSlotRevealed(recipe, idx)) return true;
            return false;
        }

        public void RevealHiddenMaterial(MythicRecipe recipe, int idx)
        {
            if (Mode != GameMode.Playing || IsRecipeSlotRevealed(recipe, idx)) return;
            int cost = recipe.HiddenRevealCost > 0 ? recipe.HiddenRevealCost : RevealHiddenCostGold;
            if (Gold < cost)
            {
                SetLog(Loc.F("골드가 부족합니다! (비밀 재료 공개: {0}G)", "Not enough Gold! (Reveal secret: {0}G)", "ゴールド不足! (秘密素材公開: {0}G)", "金币不足! (揭晓隐藏材料: {0}G)", cost));
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= cost;
            _revealedRecipeSlots.Add($"{recipe.ResultId}:{idx}");
            var mDef = GameData.Units[recipe.MaterialIds[idx]];
            RetroAudio.Instance?.PlaySummon(mDef.Tier);
            SetLog(Loc.F("비밀 재료 공개! [{0}] {1} (-{2}G)", "Revealed! [{0}] {1} (-{2}G)", "秘密素材公開! [{0}] {1} (-{2}G)", "已揭晓材料! [{0}] {1} (-{2}G)", Loc.Tier(mDef.Tier), Loc.UnitName(mDef.Id), cost));
            OnBanner?.Invoke(Loc.F("비밀 재료: [{0}] {1}", "Secret Material: [{0}] {1}", "秘密素材: [{0}] {1}", "隐藏材料: [{0}] {1}", Loc.Tier(mDef.Tier), Loc.UnitName(mDef.Id)), 2.2f);
            RecalcRecipeTargetMarks();
            OnStateChanged?.Invoke();
        }

        public void CraftMythic(MythicRecipe recipe)
        {
            if (Mode != GameMode.Playing) return;
            bool keepView = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            if (TestMode)
            {
                var tDef = GameData.Units[recipe.ResultId];
                string tName = Loc.UnitName(recipe.ResultId);
                string tTier = Loc.Tier(tDef.Tier);
                if (StorageAutoMode && tDef.Tier <= MaxStorageTier)
                {
                    AddUnitToStorage(recipe.ResultId);
                    RetroAudio.Instance?.PlaySummon(tDef.Tier);
                    OnBanner?.Invoke(Loc.F("⚙ [TEST] {0} {1} 보관!", "⚙ [TEST] Stored {0} {1}!", "⚙ [TEST] {0} {1} 保管!", "⚙ [TEST] 已存入 {0} {1}!", tTier, tName), 2.0f);
                    SetLog(Loc.F("⚙ [테스트 모드] [보관함] [{0}] {1} 보관 완료! (×{2})", "⚙ [Test Mode] [Storage] Stored [{0}] {1}! (×{2})", "⚙ [テスト] [保管庫] [{0}] {1} 保管! (×{2})", "⚙ [测试模式] [仓库] 已存入 [{0}] {1}! (×{2})", tTier, tName, GetStoredCount(recipe.ResultId)));
                    RefreshVisuals();
                    return;
                }
                int testSlot = FindEmptySlot();
                if (testSlot != -1)
                {
                    SpawnUnitAt(testSlot, recipe.ResultId);
                    if (!keepView) SelectedIndex = testSlot;
                }
                else if (BossRoomManager.Instance != null)
                {
                    var go = new GameObject($"Unit_{recipe.ResultId}");
                    var actor = go.AddComponent<UnitActor>();
                    actor.Init(recipe.ResultId, -1);
                    if (!BossRoomManager.Instance.AssignUnit(actor))
                    {
                        Destroy(go);
                        SetLog(Loc.Text("메인 보드와 보스룸이 모두 가득 찼습니다!", "Both main board and Boss Room are full!", "メインボードとボス部屋が両方満員です!", "主战场与首领房均已满!"));
                        OnStateChanged?.Invoke();
                        return;
                    }
                }
                else
                {
                    SetLog(Loc.Text("메인 보드가 가득 찼습니다!", "Main board is full!", "メインボードが満員です!", "主战场已满!"));
                    OnStateChanged?.Invoke();
                    return;
                }
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke(Loc.F("⚙ [TEST] {0} {1} 소환!", "⚙ [TEST] Spawned {0} {1}!", "⚙ [TEST] {0} {1} 召喚!", "⚙ [TEST] 已召唤 {0} {1}!", tTier, tName), 2.0f);
                SetLog(Loc.F("⚙ [테스트 모드] [{0}] {1} 즉시 소환 완료!", "⚙ [Test Mode] Spawned [{0}] {1}!", "⚙ [テスト] [{0}] {1} を即召喚!", "⚙ [测试模式] 已立即召唤 [{0}] {1}!", tTier, tName));
                RefreshVisuals();
                return;
            }

            if (IsDivineLimitReached(recipe))
            {
                string dName = Loc.UnitName(recipe.ResultId);
                SetLog(Loc.F("신성 등급 [{0}]은(는) 최대 1명만 제작·보유할 수 있습니다!", "Only 1 Divine [{0}] can be crafted/owned!", "神聖 [{0}] は最大1体のみ所持できます!", "神圣级 [{0}] 最多只能持有1名!", dName));
                OnStateChanged?.Invoke();
                return;
            }

            if (!CanCraft(recipe))
            {
                SetLog(recipe.HasHiddenMaterials
                    ? Loc.Text("조합 조건이 충족되지 않았습니다! (숨겨진 재료 ??? 를 찾아보세요)", "Missing materials! (Discover the hidden ??? slot)", "素材が不足しています! (??? を探してください)", "合成条件未满足! (请找出隐藏材料 ???)")
                    : Loc.Text("조합에 필요한 유닛이 부족합니다.", "Missing required units for crafting.", "合成に必要なユニットが不足しています。", "合成所需单位不足。"));
                OnStateChanged?.Invoke();
                return;
            }
            int placeIdx = -1;
            int bestDonorTier = -1;
            int bestDonorEqCount = 0;
            var bestDonorGear = new Dictionary<GearSlot, GearItem>();
            GearSlot[] allGearSlots = { GearSlot.Weapon, GearSlot.Armor, GearSlot.Accessory };

            void CaptureLockedGearDonor(UnitActor actor)
            {
                if (actor == null || !actor.IsSellLocked) return;
                int eqCnt = actor.GetEquippedCount();
                if (eqCnt <= 0) return;
                int tierVal = (int)actor.Def.Tier;
                if (tierVal > bestDonorTier || (tierVal == bestDonorTier && eqCnt > bestDonorEqCount))
                {
                    bestDonorTier = tierVal;
                    bestDonorEqCount = eqCnt;
                    bestDonorGear.Clear();
                    foreach (var gs in allGearSlots)
                    {
                        var gi = actor.GetEquipped(gs);
                        if (gi != null) bestDonorGear[gs] = gi;
                    }
                }
            }

            foreach (var mat in recipe.MaterialIds)
            {
                if (GetStoredCount(mat) > 0)
                {
                    ConsumeUnitFromStorage(mat);
                    continue;
                }
                int idx = System.Array.FindIndex(Units, u => u != null && u.UnitId == mat);
                if (idx != -1)
                {
                    if (placeIdx == -1) placeIdx = idx;
                    CaptureLockedGearDonor(Units[idx]);
                    GearSystem.ReturnUnitGear(Units[idx]);
                    Destroy(Units[idx].gameObject);
                    Units[idx] = null;
                }
                else if (BossRoomManager.Instance != null && BossRoomManager.Instance.HasUnit(mat))
                {
                    CaptureLockedGearDonor(System.Array.Find(BossRoomManager.Instance.RoomUnits, u => u != null && u.UnitId == mat));
                    BossRoomManager.Instance.ConsumeUnit(mat);
                }
                else if (MineManager.Instance != null)
                {
                    CaptureLockedGearDonor(System.Array.Find(MineManager.Instance.MineUnits, u => u != null && u.UnitId == mat));
                    MineManager.Instance.ConsumeUnit(mat);
                }
            }
            var rDef = GameData.Units[recipe.ResultId];
            bool storedResult = false;
            UnitActor craftedActor = null;
            if (StorageAutoMode && rDef.Tier <= MaxStorageTier)
            {
                AddUnitToStorage(recipe.ResultId);
                storedResult = true;
            }
            else
            {
                if (placeIdx == -1) placeIdx = FindEmptySlot();
                if (placeIdx != -1)
                {
                    SpawnUnitAt(placeIdx, recipe.ResultId);
                    craftedActor = Units[placeIdx];
                    if (!keepView) SelectedIndex = placeIdx;
                }
                else if (rDef.Tier <= MaxStorageTier)
                {
                    AddUnitToStorage(recipe.ResultId);
                    storedResult = true;
                }
                else if (BossRoomManager.Instance != null)
                {
                    // Fallback: place directly into Boss Room if main board is full
                    var go = new GameObject($"Unit_{recipe.ResultId}");
                    var actor = go.AddComponent<UnitActor>();
                    actor.Init(recipe.ResultId, -1);
                    if (BossRoomManager.Instance.AssignUnit(actor))
                        craftedActor = actor;
                    else
                        Destroy(go);
                }
            }

            int inheritedGearCount = 0;
            if (craftedActor != null && bestDonorGear.Count > 0)
            {
                foreach (var kv in bestDonorGear)
                {
                    if (GearSystem.Inventory.Contains(kv.Value) && GearSystem.Equip(craftedActor, kv.Value))
                        inheritedGearCount++;
                }
            }
            if (TargetRecipeResultId == recipe.ResultId)
                TargetRecipeResultId = null;

            string name = Loc.UnitName(recipe.ResultId);
            string tierName = Loc.Tier(rDef.Tier);
            string eqNote = inheritedGearCount > 0
                ? Loc.F(" (장비 {0}개 유지)", " (Kept {0} equip)", " (装備{0}個引継)", " (继承{0}件装备)", inheritedGearCount)
                : "";
            if (rDef.Tier >= UnitTier.Mythic)
            {
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke(Loc.F("✦ {0} 강림! {1} ✦", "✦ {0} Awakened! {1} ✦", "✦ {0} 降臨! {1} ✦", "✦ {0} 降临! {1} ✦", tierName, name), 2.8f);
                SetLog(Loc.F("{0} 조합 성공! [{1}] 이(가) 합류했습니다!{2}", "{0} crafted! [{1}] joined!{2}", "{0} 合成成功! [{1}] が加入!{2}", "{0} 合成成功! [{1}] 已加入!{2}", tierName, name, eqNote));
            }
            else
            {
                RetroAudio.Instance?.PlaySummon(rDef.Tier);
                if (rDef.Tier == UnitTier.Legend)
                    OnBanner?.Invoke(Loc.F("★ 전설 조합! {0} ★", "★ Legend Crafted! {0} ★", "★ 伝説合成! {0} ★", "★ 传说合成! {0} ★", name), 2.2f);
                SetLog(storedResult
                    ? Loc.F("[보관함] 조합 성공! [{0}] {1} 자동 보관! (×{2})", "[Storage] Crafted [{0}] {1}! (×{2})", "[保管庫] 合成成功! [{0}] {1} 自動保管! (×{2})", "[仓库] 合成成功! [{0}] {1} 自动存入! (×{2})", tierName, name, GetStoredCount(recipe.ResultId))
                    : Loc.F("조합 성공! [{0}] {1} 합류!{2}", "Crafted! [{0}] {1} joined!{2}", "合成成功! [{0}] {1} 加入!{2}", "合成成功! [{0}] {1} 加入!{2}", tierName, name, eqNote));
            }
            RefreshVisuals();
        }

        public void SendSelectedToBossRoom()
        {
            if (Mode != GameMode.Playing || SelectedIndex < 0 || Units[SelectedIndex] == null) return;
            var br = BossRoomManager.Instance;
            if (br == null) return;
            var u = Units[SelectedIndex];
            if (!br.AssignUnit(u))
            {
                SetLog(Loc.F("보스룸이 가득 찼습니다! (최대 {0}명)", "Boss Room is full! (Max {0})", "ボス部屋が満員です! (最大{0}体)", "首领房已满! (最多{0}名)", BossRoomManager.MaxRoomSlots));
                OnStateChanged?.Invoke();
                return;
            }
            Units[SelectedIndex] = null;
            SelectedIndex = -1;
            RetroAudio.Instance?.PlaySummon(u.Def.Tier);
            SetLog(Loc.F("[{0}] 을(를) 보스룸에 배치했습니다!", "Assigned [{0}] to Boss Room!", "[{0}] をボス部屋に配置しました!", "已将 [{0}] 部署至首领房!", Loc.UnitName(u.UnitId)));
            RefreshVisuals();
        }

        public void SendSelectedToMine()
        {
            if (Mode != GameMode.Playing || SelectedIndex < 0 || Units[SelectedIndex] == null) return;
            var mine = MineManager.Instance;
            if (mine == null) return;
            var u = Units[SelectedIndex];
            if (!mine.AssignUnit(u))
            {
                SetLog(Loc.F("광산이 가득 찼습니다! (최대 {0}명)", "Mine is full! (Max {0})", "鉱山が満員です! (最大{0}体)", "矿山已满! (最多{0}名)", MineManager.MaxMineSlots));
                OnStateChanged?.Invoke();
                return;
            }
            Units[SelectedIndex] = null;
            SelectedIndex = -1;
            RetroAudio.Instance?.PlaySummon(u.Def.Tier);
            SetLog(Loc.F("[{0}] 을(를) 광산에 배치했습니다!", "Assigned [{0}] to Mine!", "[{0}] を鉱山に配置しました!", "已将 [{0}] 部署至矿山!", Loc.UnitName(u.UnitId)));
            RefreshVisuals();
        }

        public void SendAllToBossRoom()
        {
            if (Mode != GameMode.Playing) return;
            var br = BossRoomManager.Instance;
            if (br == null) return;
            if (br.GetAssignedUnitCount() >= BossRoomManager.MaxRoomSlots)
            {
                SetLog(Loc.F("보스룸이 가득 찼습니다! (최대 {0}명)", "Boss Room is full! (Max {0})", "ボス部屋が満員です! (最大{0}体)", "首领房已满! (最多{0}名)", BossRoomManager.MaxRoomSlots));
                OnStateChanged?.Invoke();
                return;
            }

            var candidates = new List<(int idx, UnitActor u, float dmg, bool hasSeat)>();
            for (int i = 0; i < Units.Length; i++)
            {
                var u = Units[i];
                if (u == null) continue;
                candidates.Add((i, u, GetUnitDamage(u.Def, u), u.LastBossSlot >= 0));
            }
            if (candidates.Count == 0)
            {
                SetLog(Loc.Text("보스룸으로 보낼 유닛이 없습니다.", "No units on the main board to send.", "ボス部屋へ送るユニットがありません。", "主战场没有可派往首领房的单位。"));
                OnStateChanged?.Invoke();
                return;
            }
            candidates.Sort((a, b) =>
            {
                int seat = b.hasSeat.CompareTo(a.hasSeat);
                if (seat != 0) return seat;
                int tier = ((int)b.u.Def.Tier).CompareTo((int)a.u.Def.Tier);
                return tier != 0 ? tier : b.dmg.CompareTo(a.dmg);
            });

            int moved = 0;
            foreach (var c in candidates)
            {
                if (!br.AssignUnit(c.u)) break;
                Units[c.idx] = null;
                if (SelectedIndex == c.idx) SelectedIndex = -1;
                moved++;
            }
            if (moved > 0)
            {
                RetroAudio.Instance?.PlayMerge();
                SetLog(Loc.F("유닛 {0}명을 보스룸에 일괄 배치했습니다!", "Sent {0} unit(s) to Boss Room!", "ユニット {0}体をボス部屋に一括配置しました!", "已将 {0} 名单位批量派往首领房!", moved));
            }
            RefreshVisuals();
        }

        public void SendAllToMine()
        {
            if (Mode != GameMode.Playing) return;
            var mine = MineManager.Instance;
            if (mine == null) return;
            if (mine.GetAssignedUnitCount() >= MineManager.MaxMineSlots)
            {
                SetLog(Loc.F("광산이 가득 찼습니다! (최대 {0}명)", "Mine is full! (Max {0})", "鉱山が満員です! (最大{0}体)", "矿山已满! (最多{0}名)", MineManager.MaxMineSlots));
                OnStateChanged?.Invoke();
                return;
            }

            var candidates = new List<(int idx, UnitActor u, float dmg, bool hasSeat)>();
            for (int i = 0; i < Units.Length; i++)
            {
                var u = Units[i];
                if (u == null) continue;
                candidates.Add((i, u, GetUnitDamage(u.Def, u), u.LastMineSlot >= 0));
            }
            if (candidates.Count == 0)
            {
                SetLog(Loc.Text("광산으로 보낼 유닛이 없습니다.", "No units on the main board to send.", "鉱山へ送るユニットがありません。", "主战场没有可派往矿山的单位。"));
                OnStateChanged?.Invoke();
                return;
            }
            candidates.Sort((a, b) =>
            {
                int seat = b.hasSeat.CompareTo(a.hasSeat);
                if (seat != 0) return seat;
                int tier = ((int)b.u.Def.Tier).CompareTo((int)a.u.Def.Tier);
                return tier != 0 ? tier : b.dmg.CompareTo(a.dmg);
            });

            int moved = 0;
            foreach (var c in candidates)
            {
                if (!mine.AssignUnit(c.u)) break;
                Units[c.idx] = null;
                if (SelectedIndex == c.idx) SelectedIndex = -1;
                moved++;
            }
            if (moved > 0)
            {
                RetroAudio.Instance?.PlayMerge();
                SetLog(Loc.F("유닛 {0}명을 광산에 일괄 배치했습니다!", "Sent {0} unit(s) to Mine!", "ユニット {0}体を鉱山に一括配置しました!", "已将 {0} 名单位批量派往矿山!", moved));
            }
            RefreshVisuals();
        }

        public bool ReturnUnitFromBossRoom(UnitActor unit)
        {
            int idx = (unit != null && unit.LastMainSlot >= 0 && unit.LastMainSlot < Units.Length && Units[unit.LastMainSlot] == null)
                ? unit.LastMainSlot
                : FindEmptySlot();
            if (idx == -1)
            {
                SetLog(Loc.Text("메인 보드가 가득 차서 유닛을 복귀시킬 수 없습니다!", "Main board is full — cannot return unit!", "メインボードが満員で戻せません!", "主战场已满，无法撤回单位!"));
                OnStateChanged?.Invoke();
                return false;
            }
            Units[idx] = unit;
            unit.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(idx), idx);
            RefreshVisuals();
            return true;
        }

        public int GetConvertCost(UnitTier tier) => ApplyUpgradeDiscount(GameData.TierSellGold[tier] * 2);

        public void ConvertSelected()
        {
            if (Mode != GameMode.Playing) return;

            // Storage unit conversion (when no board/boss/mine unit is actively selected)
            if (SelectedIndex < 0 || Units[SelectedIndex] == null)
            {
                if (GetActiveSelectedUnit() != null) return;
                string storedId = SelectedStorageUnitId;
                if (string.IsNullOrEmpty(storedId) || GetStoredCount(storedId) <= 0 || !GameData.Units.TryGetValue(storedId, out var sDef))
                    return;

                var sTier = sDef.Tier;
                if (sTier >= UnitTier.Mythic)
                {
                    SetLog(Loc.Text("신화 이상 등급은 변환할 수 없습니다.", "Mythic+ units cannot be converted.", "神話以上は変換できません。", "神话及以上无法转换。"));
                    OnStateChanged?.Invoke();
                    return;
                }
                var sPool = GameData.UnitsByTier[sTier].Where(id => id != storedId).ToList();
                if (sPool.Count == 0)
                {
                    SetLog(Loc.F("[{0}] 등급에 변환할 다른 유닛이 없습니다.", "No other [{0}] unit to convert into.", "[{0}] に変換先のユニットがありません。", "[{0}] 品级没有其他可转换单位。", Loc.Tier(sTier)));
                    OnStateChanged?.Invoke();
                    return;
                }
                int sCost = GetConvertCost(sTier);
                if (Gold < sCost)
                {
                    SetLog(Loc.F("골드가 부족합니다! (변환 비용: {0}G)", "Not enough Gold! (Convert: {0}G)", "ゴールド不足! (変換費用: {0}G)", "金币不足! (转换费用: {0}G)", sCost));
                    OnStateChanged?.Invoke();
                    return;
                }

                Gold -= sCost;
                string sOldName = Loc.UnitName(storedId);
                string sNewId = PickRandom(sPool);
                ConsumeUnitFromStorage(storedId);
                AddUnitToStorage(sNewId);
                // Auto-track Inspector, Recipes tab, and Storage highlight to the converted target
                SelectedStorageUnitId = sNewId;
                SelectedIndex = -1;
                BossRoomManager.Instance?.ClearSelection();
                MineManager.Instance?.ClearSelection();
                RetroAudio.Instance?.PlaySummon(sTier);
                SetLog(Loc.F("보관함 변환! {0} → [{1}] {2} (-{3}G)", "Storage Swap! {0} → [{1}] {2} (-{3}G)", "保管庫変換! {0} → [{1}] {2} (-{3}G)", "仓库转换! {0} → [{1}] {2} (-{3}G)", sOldName, Loc.Tier(sTier), Loc.UnitName(sNewId), sCost));
                RefreshVisuals();
                return;
            }

            var u = Units[SelectedIndex];
            var tier = u.Def.Tier;
            if (tier >= UnitTier.Mythic)
            {
                SetLog(Loc.Text("신화 이상 등급은 변환할 수 없습니다.", "Mythic+ units cannot be converted.", "神話以上は変換できません。", "神话及以上无法转换。"));
                OnStateChanged?.Invoke();
                return;
            }
            var pool = GameData.UnitsByTier[tier].Where(id => id != u.UnitId).ToList();
            if (pool.Count == 0)
            {
                SetLog(Loc.F("[{0}] 등급에 변환할 다른 유닛이 없습니다.", "No other [{0}] unit to convert into.", "[{0}] に変換先のユニットがありません。", "[{0}] 品级没有其他可转换单位。", Loc.Tier(tier)));
                OnStateChanged?.Invoke();
                return;
            }
            int cost = GetConvertCost(tier);
            if (Gold < cost)
            {
                SetLog(Loc.F("골드가 부족합니다! (변환 비용: {0}G)", "Not enough Gold! (Convert: {0}G)", "ゴールド不足! (変換費用: {0}G)", "金币不足! (转换费用: {0}G)", cost));
                OnStateChanged?.Invoke();
                return;
            }

            Gold -= cost;
            string oldName = Loc.UnitName(u.UnitId);
            string newId = PickRandom(pool);
            int idx = SelectedIndex;
            Vector3 pos = u.transform.position;
            GearSystem.ReturnUnitGear(u);
            Destroy(u.gameObject);
            Units[idx] = null;
            SpawnUnitAt(idx, newId);
            SelectedIndex = idx;
            RetroAudio.Instance?.PlaySummon(tier);
            FloatingText.Spawn(pos + Vector3.up * 0.45f, Loc.F("변환! {0}", "Swap! {0}", "変換! {0}", "转换! {0}", Loc.UnitName(newId)), GameData.TierColors[tier], 0.11f);
            SetLog(Loc.F("변환 완료! {0} → [{1}] {2} (-{3}G)", "Converted! {0} → [{1}] {2} (-{3}G)", "変換完了! {0} → [{1}] {2} (-{3}G)", "转换完成! {0} → [{1}] {2} (-{3}G)", oldName, Loc.Tier(tier), Loc.UnitName(newId), cost));
            RefreshVisuals();
        }

        public void ToggleSellLockSelected()
        {
            var u = GetActiveSelectedUnit();
            if (u == null) return;
            u.IsSellLocked = !u.IsSellLocked;
            SetLog(u.IsSellLocked
                ? Loc.F("🔒 [{0}] 판매 잠금 설정!", "🔒 [{0}] sell lock ON!", "🔒 [{0}] 売却ロックON!", "🔒 [{0}] 已锁定出售!", Loc.UnitName(u.UnitId))
                : Loc.F("🔓 [{0}] 판매 잠금 해제!", "🔓 [{0}] sell lock OFF!", "🔓 [{0}] 売却ロックOFF!", "🔓 [{0}] 已解除锁定!", Loc.UnitName(u.UnitId)));
            OnStateChanged?.Invoke();
        }

        public void SellSelected()
        {
            if (Mode != GameMode.Playing || SelectedIndex < 0 || Units[SelectedIndex] == null) return;
            var u = Units[SelectedIndex];
            if (u.IsSellLocked)
            {
                SetLog(Loc.F("🔒 [{0}] 은(는) 판매 잠금 상태입니다! 먼저 잠금을 해제하세요.", "🔒 [{0}] is locked! Unlock it first.", "🔒 [{0}] は売却ロック中です! 先に解除してください。", "🔒 [{0}] 已锁定出售! 请先解锁。", Loc.UnitName(u.UnitId)));
                OnStateChanged?.Invoke();
                return;
            }
            int refund = GetSellGold(u.Def.Tier);
            Gold += refund;
            FloatingText.Spawn(u.transform.position, $"+{refund}G", GameData.Hex("#ffd152"), 0.1f);
            SetLog(Loc.F("{0} 판매 (+{1}G)", "Sold {0} (+{1}G)", "{0} 売却 (+{1}G)", "出售 {0} (+{1}G)", Loc.UnitName(u.UnitId), refund));
            GearSystem.ReturnUnitGear(u);
            Destroy(u.gameObject);
            Units[SelectedIndex] = null;
            SelectedIndex = -1;
            RetroAudio.Instance?.PlaySell();
            RefreshVisuals();
        }

        public void Upgrade(string group)
        {
            if (Mode != GameMode.Playing) return;
            int cost = GetUpgradeCost(group);
            if (group == "mythic")
            {
                if (Gem < cost) { SetLog(Loc.F("젬이 부족합니다! ({0}💎)", "Not enough Gems! ({0}💎)", "ジェム不足! ({0}💎)", "宝石不足! ({0}💎)", cost)); OnStateChanged?.Invoke(); return; }
                Gem -= cost;
                UpgradeMythicLv++;
            }
            else if (group == "epic")
            {
                if (Gold < cost) { SetLog(Loc.F("골드가 부족합니다! ({0}G)", "Not enough Gold! ({0}G)", "ゴールド不足! ({0}G)", "金币不足! ({0}G)", cost)); OnStateChanged?.Invoke(); return; }
                Gold -= cost;
                UpgradeEpicLv++;
            }
            else
            {
                if (Gold < cost) { SetLog(Loc.F("골드가 부족합니다! ({0}G)", "Not enough Gold! ({0}G)", "ゴールド不足! ({0}G)", "金币不足! ({0}G)", cost)); OnStateChanged?.Invoke(); return; }
                Gold -= cost;
                UpgradeCommonLv++;
            }
            RetroAudio.Instance?.PlayMerge();
            SetLog(Loc.Text("공격력 강화 완료!", "Attack upgraded!", "攻撃力強化完了!", "攻击力强化完成!"));
            OnStateChanged?.Invoke();
        }

        public void RollGear()
        {
            if (Mode != GameMode.Playing) return;
            if (Gold < GearSystem.RollCostGold)
            {
                SetLog(Loc.F("골드가 부족합니다! (장비 뽑기: {0}G)", "Not enough Gold! (Equip Roll: {0}G)", "ゴールド不足! (装備ガチャ: {0}G)", "金币不足! (装备抽取: {0}G)", GearSystem.RollCostGold));
                OnStateChanged?.Invoke();
                return;
            }
            if (GearSystem.Inventory.Count >= GearSystem.MaxInventory)
            {
                SetLog(Loc.Text("장비 가방이 가득 찼습니다! 장비를 장착하거나 분해하세요.", "Equip bag is full! Equip or salvage items.", "装備バッグが満員です! 装備か分解を。", "装备背包已满! 请穿戴或分解。"));
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= GearSystem.RollCostGold;
            var item = GearSystem.RollRandomGear();
            if (item != null)
            {
                RetroAudio.Instance?.PlaySummon(item.Tier);
                SetLog(Loc.F("장비 획득! [{0}] {1} ({2})", "Equip! [{0}] {1} ({2})", "装備獲得! [{0}] {1} ({2})", "获得装备! [{0}] {1} ({2})", Loc.Tier(item.Tier), Loc.GearItemName(item), item.GetSummary()));
            }
            OnStateChanged?.Invoke();
        }

        public void RollPremiumGear()
        {
            if (Mode != GameMode.Playing) return;
            if (Gold < GearSystem.PremiumRollCostGold)
            {
                SetLog(Loc.F("골드가 부족합니다! (고급 장비 뽑기: {0}G)", "Not enough Gold! (Premium Equip: {0}G)", "ゴールド不足! (高級装備: {0}G)", "金币不足! (高级装备: {0}G)", GearSystem.PremiumRollCostGold));
                OnStateChanged?.Invoke();
                return;
            }
            if (GearSystem.Inventory.Count >= GearSystem.MaxInventory)
            {
                SetLog(Loc.Text("장비 가방이 가득 찼습니다! 장비를 장착하거나 분해하세요.", "Equip bag is full! Equip or salvage items.", "装備バッグが満員です! 装備か分解を。", "装备背包已满! 请穿戴或分解。"));
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= GearSystem.PremiumRollCostGold;
            var item = GearSystem.RollPremiumGear();
            if (item != null)
            {
                RetroAudio.Instance?.PlaySummon(item.Tier);
                SetLog(Loc.F("★ 고급 장비! [{0}] {1} ({2})", "★ Premium! [{0}] {1} ({2})", "★ 高級装備! [{0}] {1} ({2})", "★ 高级装备! [{0}] {1} ({2})", Loc.Tier(item.Tier), Loc.GearItemName(item), item.GetSummary()));
            }
            OnStateChanged?.Invoke();
        }

        public void RollJackpotGear()
        {
            if (Mode != GameMode.Playing) return;
            if (Gold < GearSystem.JackpotRollCostGold)
            {
                SetLog(Loc.F("골드가 부족합니다! (대박 장비 뽑기: {0}G)", "Not enough Gold! (Jackpot Equip: {0}G)", "ゴールド不足! (大当たり装備: {0}G)", "金币不足! (大奖装备: {0}G)", GearSystem.JackpotRollCostGold));
                OnStateChanged?.Invoke();
                return;
            }
            if (GearSystem.Inventory.Count >= GearSystem.MaxInventory)
            {
                SetLog(Loc.Text("장비 가방이 가득 찼습니다! 장비를 장착하거나 분해하세요.", "Equip bag is full! Equip or salvage items.", "装備バッグが満員です! 装備か分解を。", "装备背包已满! 请穿戴或分解。"));
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= GearSystem.JackpotRollCostGold;
            var item = GearSystem.RollJackpotGear();
            if (item != null)
            {
                if (item.Tier >= UnitTier.Mythic)
                    RetroAudio.Instance?.PlayMythic();
                else
                    RetroAudio.Instance?.PlaySummon(item.Tier);

                if (item.Tier >= UnitTier.Transcendent)
                    OnBanner?.Invoke(Loc.F("★ 대박 당첨! [{0}] {1} ★", "★ JACKPOT! [{0}] {1} ★", "★ 大当たり! [{0}] {1} ★", "★ 大奖! [{0}] {1} ★", Loc.Tier(item.Tier), Loc.GearItemName(item)), 2.6f);

                SetLog(Loc.F("대박 장비 뽑기! [{0}] {1} ({2})", "Jackpot Equip! [{0}] {1} ({2})", "大当たり装備! [{0}] {1} ({2})", "大奖装备! [{0}] {1} ({2})", Loc.Tier(item.Tier), Loc.GearItemName(item), item.GetSummary()));
            }
            OnStateChanged?.Invoke();
        }

        public void ToggleSpeed()
        {
            GameSpeed = (GameSpeed % 4) + 1;
            OnStateChanged?.Invoke();
        }

        public void TogglePause()
        {
            if (IsBlessingOpen) return;
            if (Mode == GameMode.Playing) Mode = GameMode.Paused;
            else if (Mode == GameMode.Paused) Mode = GameMode.Playing;
            OnStateChanged?.Invoke();
        }

        public void SetPaused(bool paused)
        {
            if (IsBlessingOpen) return;
            if (paused && Mode == GameMode.Playing) Mode = GameMode.Paused;
            else if (!paused && Mode == GameMode.Paused) Mode = GameMode.Playing;
            OnStateChanged?.Invoke();
        }

        public void ReturnToTitle()
        {
            ClearAll();
            Mode = GameMode.Title;
            SelectedIndex = -1;
            DraggedUnit = null;
            _dragFromIndex = -1;
            SetLog(Loc.Text("원하는 난이도를 선택해 전투를 시작하세요!", "Select a difficulty to start the battle!", "難易度を選んで戦闘を開始してください!", "请选择难度开始战斗!"));
            OnStateChanged?.Invoke();
        }

        private static string LocalizeBountyName(string koName)
        {
            var def = System.Array.Find(BountySystem.Targets, b => b.Name == koName);
            return def != null ? Loc.Bounty(def.Id, def.Name) : koName;
        }

        public void OnEnemyKilled(EnemyActor enemy)
        {
            int goldEarned = ApplyGoldRewardMult(enemy.GoldReward);
            Gold += goldEarned;
            if (enemy.GemReward > 0) Gem += enemy.GemReward;
            ParticleBurst.Spawn(enemy.transform.position, enemy.IsBounty ? GameData.Hex("#ffd152") : (enemy.IsBoss ? GameData.Hex("#ff5c8a") : GameData.Hex("#86efac")), (enemy.IsBoss || enemy.IsBounty) ? 24 : 8, (enemy.IsBoss || enemy.IsBounty) ? 4.2f : 2.2f, (enemy.IsBoss || enemy.IsBounty) ? 0.2f : 0.12f);
            if (enemy.IsBoss)
            {
                Gem += 2;
                AddShake(0.28f, 0.35f);
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke(Loc.F("보스 처치! +{0}G +2💎", "Boss Defeated! +{0}G +2💎", "ボス撃破! +{0}G +2💎", "击杀首领! +{0}G +2💎", goldEarned), 2.4f);
            }
            else if (enemy.IsBounty)
            {
                AddShake(0.2f, 0.25f);
                RetroAudio.Instance?.PlayMythic();
                string msg = Loc.F("현상금 처치! [{0}] +{1}G +{2}💎", "Bounty Claimed! [{0}] +{1}G +{2}💎", "賞金討伐! [{0}] +{1}G +{2}💎", "悬赏击杀! [{0}] +{1}G +{2}💎", LocalizeBountyName(enemy.BountyName), goldEarned, enemy.GemReward);
                SetLog(msg);
                OnBanner?.Invoke(msg, 2.4f);
            }
            else
            {
                RetroAudio.Instance?.PlayKill();
            }
            string popTxt = enemy.GemReward > 0 ? $"+{goldEarned}G +{enemy.GemReward}💎" : $"+{goldEarned}G";
            FloatingText.Spawn(enemy.transform.position + Vector3.up * 0.45f, popTxt, GameData.Hex("#ffd152"), 0.09f);
            _uiDirty = true;
        }

        private void LateUpdate()
        {
            if (!_uiDirty) return;
            if (Time.unscaledTime < _nextDirtyFlushTime) return;
            _uiDirty = false;
            _nextDirtyFlushTime = Time.unscaledTime + 0.06f;
            OnStateChanged?.Invoke();
        }

        public void OnBountyExpired(EnemyActor enemy)
        {
            int lost = Gold - (Gold / 2);
            Gold /= 2;
            Enemies.Remove(enemy);
            AddShake(0.28f, 0.35f);
            FloatingText.Spawn(enemy.transform.position + Vector3.up * 0.5f, Loc.F("실패! -{0}G", "Missed! -{0}G", "逃亡! -{0}G", "失败! -{0}G", lost), GameData.Hex("#ff4d6d"), 0.14f);
            string msg = Loc.F("현상금 실패! [{0}] 도주! 골드 절반 감소 (-{1}G)", "Bounty Failed! [{0}] escaped! Gold halved (-{1}G)", "賞金失敗! [{0}] 逃亡! ゴールド半減 (-{1}G)", "悬赏失败! [{0}] 逃走! 金币减半 (-{1}G)", LocalizeBountyName(enemy.BountyName), lost);
            SetLog(msg);
            OnBanner?.Invoke(msg, 2.8f);
            OnStateChanged?.Invoke();
        }

        public void SummonBounty(BountyDef def)
        {
            if (Mode != GameMode.Playing || def == null) return;
            if (!BountySystem.IsReady(def.Id))
            {
                SetLog(Loc.F("아직 수배 쿨타임입니다! ({0}s)", "Bounty on cooldown! ({0}s)", "賞金クールダウン中! ({0}s)", "悬赏冷却中! ({0}s)", Mathf.CeilToInt(BountySystem.GetCooldown(def.Id))));
                OnStateChanged?.Invoke();
                return;
            }
            float hp = Mathf.Round(def.BaseHp * (1f + (Wave - 1) * 0.12f));
            var go = new GameObject($"Bounty_{def.SpriteId}");
            var enemy = go.AddComponent<EnemyActor>();
            enemy.Init(def.SpriteId, false, hp, def.Speed, def.RewardGold, def.RewardGem, true, def.Name);
            Enemies.Add(enemy);
            BountySystem.StartCooldown(def);
            RetroAudio.Instance?.PlayWave();
            string bName = Loc.Bounty(def.Id, def.Name);
            SetLog(Loc.F("현상금 수배 발동! [{0}] 이(가) 트랙에 출현했습니다!", "Bounty spawned! [{0}] appeared on track!", "賞金首出現! [{0}] がトラックに出現!", "悬赏触发! [{0}] 已出现在赛道上!", bName));
            OnBanner?.Invoke(Loc.F("★ 현상금 출현! {0} ★", "★ Bounty! {0} ★", "★ 賞金首出現! {0} ★", "★ 悬赏出现! {0} ★", bName), 2.2f);
            OnStateChanged?.Invoke();
        }

        public void ApplySplashDamage(Vector3 center, float radius, float dmg, EnemyActor ignore, UnitActor attacker, float slow, float slowDur)
        {
            var copy = Enemies.ToArray();
            foreach (var e in copy)
            {
                if (e == null || e == ignore || e.Hp <= 0f) continue;
                if (Vector2.Distance(center, e.transform.position) <= radius)
                {
                    e.TakeDamage(dmg, attacker, false, slow, slowDur);
                }
            }
        }

        public EnemyActor FindClosestEnemy(Vector3 pos, float maxDist, HashSet<int> exclude)
        {
            EnemyActor best = null;
            float bestD = maxDist;
            foreach (var e in Enemies)
            {
                if (e == null || e.Hp <= 0f || exclude.Contains(e.GetInstanceID())) continue;
                float d = Vector2.Distance(pos, e.transform.position);
                if (d < bestD)
                {
                    bestD = d;
                    best = e;
                }
            }
            return best;
        }

        private void SpawnEnemy(bool isBoss)
        {
            var diff = CurrentDifficulty;
            // Sweet-spot HP curve matched to full-power hero DPS (Wave 1~110 playable & tense)
            float waveScale = Wave <= 20
                ? Mathf.Pow(1.30f, Wave - 1)
                : Wave <= 80
                    ? Mathf.Pow(1.30f, 19) * Mathf.Pow(1.12f, Wave - 20)
                    : Mathf.Pow(1.30f, 19) * Mathf.Pow(1.12f, 60) * Mathf.Pow(1.07f, Wave - 80);
            float baseHp = Mathf.Min(1e24f, Mathf.Round(55f * waveScale * diff.HpMult));
            string[] wavePool =
            {
                "slime",       // Wave 1-2
                "goblin",      // Wave 3-4
                "wave4",       // Wave 5-6 (좀비)
                "skeleton",    // Wave 7-8
                "wave6",       // Wave 9-10 (오크 도끼병)
                "orc",         // Wave 11-12
                "wave3",       // Wave 13-14 (지옥늑대)
                "wave5",       // Wave 15-16 (가고일)
                "wave1",       // Wave 17-18 (돌 골렘)
                "wave2",       // Wave 19-20 (흑마법사)
                "dark_knight", // Wave 21-22
            };
            string type = wavePool[((Wave - 1) / 2) % wavePool.Length];
            if (isBoss)
            {
                string[] bossPool = { "boss2", "boss5", "boss3", "boss4", "boss" };
                int bIdx = Mathf.Max(0, (Wave / 5) - 1) % bossPool.Length;
                type = bossPool[bIdx];
            }
            float hp = isBoss ? baseHp * 12f : baseHp;
            float speed = (isBoss ? 1.15f : 1.55f + Mathf.Min(0.80f, Wave * 0.022f)) * diff.SpeedMult;
            int rawReward = isBoss ? 35 + Wave * 4 : 3 + Wave / 5;
            int reward = Mathf.RoundToInt(rawReward * diff.RewardMult);

            var go = new GameObject($"Enemy_{type}");
            var enemy = go.AddComponent<EnemyActor>();
            enemy.Init(type, isBoss, hp, speed, reward);
            Enemies.Add(enemy);
        }

        private void SpawnUnitAtEmpty(string unitId)
        {
            int idx = FindEmptySlot();
            if (idx != -1) SpawnUnitAt(idx, unitId);
        }

        private void SpawnUnitAt(int idx, string unitId)
        {
            var go = new GameObject($"Unit_{unitId}");
            Vector3 pos = BoardManager.Instance.GetSlotWorldPos(idx);
            go.transform.position = pos;
            var actor = go.AddComponent<UnitActor>();
            actor.Init(unitId, idx);
            Units[idx] = actor;

            var tier = actor.Def.Tier;
            int cnt = tier >= UnitTier.Mythic ? 26 : tier == UnitTier.Legend ? 18 : 10;
            ParticleBurst.Spawn(pos, GameData.TierColors[tier], cnt, tier >= UnitTier.Legend ? 3.5f : 2.3f, tier >= UnitTier.Legend ? 0.17f : 0.12f);
            if (tier >= UnitTier.Transcendent)
            {
                AddShake(0.38f, 0.45f);
                ShockwaveRing.Spawn(pos, GameData.TierColors[tier], 0.2f, 2.5f, 0.5f);
                ShockwaveRing.Spawn(pos, Color.white, 0.15f, 1.7f, 0.35f);
            }
            else if (tier >= UnitTier.Mythic) AddShake(0.3f, 0.35f);
            else if (tier == UnitTier.Legend) AddShake(0.15f, 0.2f);
        }

        private int FindEmptySlot()
        {
            var empties = new List<int>();
            for (int i = 0; i < Units.Length; i++)
                if (Units[i] == null) empties.Add(i);
            return empties.Count == 0 ? -1 : empties[Random.Range(0, empties.Count)];
        }

        private static string PickRandom(List<string> list) => list[Random.Range(0, list.Count)];

        private void SetLog(string msg) => StatusLog = msg;

        private void RefreshVisuals()
        {
            RecalcSovereignBuffs();
            RecalcRecipeTargetMarks();
            BoardManager.Instance.RefreshSlots(Units, SelectedIndex, _hoverIndex, DraggedUnit);
            OnStateChanged?.Invoke();
        }
    }
}
