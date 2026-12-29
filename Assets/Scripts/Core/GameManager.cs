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
        public string DifficultyName => CurrentDifficulty.Name;
        public int Gold { get; private set; } = 80;
        public int Gem { get; private set; } = 2;
        public int Wave { get; private set; } = 1;
        public float WaveTimer { get; private set; } = GameData.WaveDuration;
        public int GameSpeed { get; private set; } = 1;
        public int SelectedIndex { get; private set; } = -1;
        public UnitActor DraggedUnit { get; private set; }
        public string StatusLog { get; private set; } = "게임 시작 버튼을 눌러 전투를 시작하세요!";

        public int UpgradeCommonLv { get; private set; } = 1;
        public int UpgradeEpicLv { get; private set; } = 1;
        public int UpgradeMythicLv { get; private set; } = 1;

        public UnitActor[] Units { get; private set; }
        public List<EnemyActor> Enemies { get; } = new();

        public const string DevTestCode = "1210D";
        public bool TestMode { get; private set; }
        public bool IsDevModalOpen { get; private set; }

        public event System.Action OnStateChanged;
        public event System.Action<string, float> OnBanner;
        public event System.Action<bool> OnDevModalToggle;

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
                OnBanner?.Invoke("⚙ 테스트 모드 활성화! (조합식 클릭 즉시 소환)", 2.6f);
                SetLog("⚙ 테스트 모드 ON — 조합식 버튼 클릭 시 재료 없이 유닛이 즉시 소환됩니다. (Shift+C: 해제)");
                OnStateChanged?.Invoke();
                return true;
            }
            SetLog("개발자 코드가 일치하지 않습니다.");
            return false;
        }

        public void DisableTestMode()
        {
            TestMode = false;
            OnBanner?.Invoke("테스트 모드 해제", 1.8f);
            SetLog("테스트 모드 OFF — 정상 조합 규칙으로 복귀했습니다.");
            OnStateChanged?.Invoke();
        }

        public const int RevealHiddenCostGold = 500;
        private readonly HashSet<string> _revealedRecipeSlots = new();
        private int _summonCount;
        private int _spawnedInWave;
        private int _bossSpawnedWave;
        private float _spawnTimer;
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
            FloatingText.Spawn(BoardManager.Instance.BoardCenter, $"조기 호출! +{bonus}G", GameData.Hex("#ffd152"), 0.14f);
            SetLog($"다음 웨이브 즉시 호출! (+{bonus}G)");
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
            _cam = Camera.main;
            ShakeMode = (ScreenShakeMode)Mathf.Clamp(PlayerPrefs.GetInt(ShakeModePrefKey, 0), 0, 2);
            EffectMode = (EffectMode)Mathf.Clamp(PlayerPrefs.GetInt(EffectModePrefKey, 0), 0, 2);
            Units = new UnitActor[GameData.GridCols * GameData.GridRows];
        }

        private void Start()
        {
            BoardManager.Instance.RefreshSlots(Units, SelectedIndex, _hoverIndex, DraggedUnit);
            OnStateChanged?.Invoke();
        }

        public int GetSummonCost() => Mathf.Min(60, 10 + _summonCount / 3);
        public int GetUpgradeCost(string group) => group switch
        {
            "common" => 25 + (UpgradeCommonLv - 1) * 25,
            "epic" => 45 + (UpgradeEpicLv - 1) * 40,
            _ => 2 + (UpgradeMythicLv - 1),
        };

        public const float SovereignBuffAtkPct = 0.35f;
        public const float SovereignBuffSpdPct = 0.25f;
        public const float SovereignBuffCritBonus = 0.15f;
        public const float KairosBuffAtkPct = 0.50f;
        public const float KairosBuffSpdPct = 0.35f;
        public const float KairosBuffCritBonus = 0.22f;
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
                ? (unit.SovereignBuffLevel >= 2 ? KairosBuffAtkPct : (unit.SovereignBuffLevel == 1 ? SovereignBuffAtkPct : 0f))
                : 0f;
            float cantorBonus = unit != null
                ? (unit.CantorBuffLevel >= 6 ? WinterDreamBuffAtkPct
                    : (unit.CantorBuffLevel == 5 ? HymnAriaBuffAtkPct
                    : (unit.CantorBuffLevel == 4 ? AbsoluteZeroBuffAtkPct
                    : (unit.CantorBuffLevel == 3 ? EternalFrostBuffAtkPct
                    : (unit.CantorBuffLevel == 2 ? FrostSaintBuffAtkPct
                    : (unit.CantorBuffLevel == 1 ? CantorBuffAtkPct : 0f))))))
                : 0f;
            return Mathf.Round(def.Damage * (1f + (lv - 1) * 0.2f + gearBonus + sovBonus + cantorBonus));
        }

        private static int GetSovereignBuffSourceLevel(string unitId) =>
            unitId == "sacred_flame_kairos" ? 2 : (unitId == "dragon_sovereign" ? 1 : 0);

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

            string label = $"{DifficultyIndex + 1}단계 {diff.Name}({diff.MaxWaves}W)";
            SetLog($"[{label}] 전투 시작! 골드로 유닛을 뽑고 조합식으로 진화시켜 보세요!");
            OnBanner?.Invoke($"{label} · WAVE 1 시작!", 2.4f);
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
                OnBanner?.Invoke($"⚠ WAVE {Wave} 보스 등장! ⚠", 2.4f);
            }

            Enemies.RemoveAll(e => e == null || e.Hp <= 0f);

            if (WaveTimer <= 0f)
            {
                if (Enemies.Count >= GameData.MaxMonsters)
                {
                    Mode = GameMode.Lose;
                    SetLog($"게임 오버! 웨이브 종료 시 몬스터가 {GameData.MaxMonsters}마리 이상이었습니다. ({Enemies.Count}마리)");
                    OnStateChanged?.Invoke();
                    return;
                }

                var diff = CurrentDifficulty;
                int rawBonusG = 8 + Wave * 2;
                int bonusG = Mathf.RoundToInt(rawBonusG * diff.RewardMult);
                int bonusGem = 1 + DifficultyIndex / 2 + ((Wave % 5 == 0) ? 1 : 0);
                Gold += bonusG;
                Gem += bonusGem;
                if (Wave >= CurrentMaxWaves)
                {
                    Mode = GameMode.Win;
                    RetroAudio.Instance?.PlayMythic();
                    SetLog($"대승리! [{DifficultyIndex + 1}단계 {diff.Name} {diff.MaxWaves}웨이브] 를 모두 막아냈습니다!");
                    OnStateChanged?.Invoke();
                    return;
                }
                Wave++;
                WaveTimer = GameData.WaveDuration;
                _spawnedInWave = 0;
                _spawnTimer = 0.5f;
                RetroAudio.Instance?.PlayWave();
                OnBanner?.Invoke($"[{diff.Name}] WAVE {Wave}/{diff.MaxWaves} (+{bonusG}G, +{bonusGem}💎)", 2.0f);
                OnStateChanged?.Invoke();
            }
        }

        private void HandleKeyboardAndMouse()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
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
                SummonRandom();
            }
            if (Input.GetKeyDown(KeyCode.F) && Mode == GameMode.Playing) ConvertSelected();
            if (Input.GetKeyDown(KeyCode.S) && Mode == GameMode.Playing) SellSelected();
            if (Input.GetKeyDown(KeyCode.B) && Mode == GameMode.Playing)
            {
                if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom && BossRoomManager.Instance.GetSelectedUnit() != null)
                    BossRoomManager.Instance.RecallSelectedUnit();
                else
                    SendSelectedToBossRoom();
            }
            if (Input.GetKeyDown(KeyCode.G) && Mode == GameMode.Playing)
            {
                if (MineManager.Instance != null && MineManager.Instance.IsInMine && MineManager.Instance.GetSelectedUnit() != null)
                    MineManager.Instance.RecallSelectedUnit();
                else
                    SendSelectedToMine();
            }
            if (Input.GetKeyDown(KeyCode.P)) TogglePause();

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
                    RefreshVisuals();
                    return;
                }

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

        public void SummonRandom()
        {
            if (Mode != GameMode.Playing) return;
            int cost = GetSummonCost();
            if (Gold < cost) { SetLog($"골드가 부족합니다! (필요: {cost}G)"); OnStateChanged?.Invoke(); return; }
            int idx = FindEmptySlot();
            if (idx == -1) { SetLog("보드가 가득 찼습니다! 유닛을 판매하거나 조합하세요."); OnStateChanged?.Invoke(); return; }

            Gold -= cost;
            _summonCount++;
            float r = Random.value;
            UnitTier tier = r < 0.02f ? UnitTier.Legend : r < 0.10f ? UnitTier.Epic : r < 0.28f ? UnitTier.Rare : r < 0.58f ? UnitTier.Uncommon : UnitTier.Common;
            string id = PickRandom(GameData.UnitsByTier[tier]);
            SpawnUnitAt(idx, id);
            RetroAudio.Instance?.PlaySummon(tier);
            SetLog($"[{GameData.TierNames[tier]}] {GameData.Units[id].Name} 소환!");
            if (tier == UnitTier.Legend) OnBanner?.Invoke($"★ 전설 소환! {GameData.Units[id].Name} ★", 2.2f);
            RefreshVisuals();
        }

        public void Gamble(string kind)
        {
            if (Mode != GameMode.Playing) return;
            int idx = FindEmptySlot();
            if (idx == -1) { SetLog("빈 칸이 없어 도박을 할 수 없습니다!"); OnStateChanged?.Invoke(); return; }

            int cost = 1;
            float r = Random.value;
            UnitTier tier;
            if (kind == "rare")
            {
                cost = 1;
                if (Gem < cost) { SetLog("젬이 부족합니다! (1💎)"); OnStateChanged?.Invoke(); return; }
                tier = r < 0.05f ? UnitTier.Legend : r < 0.3f ? UnitTier.Epic : UnitTier.Rare;
            }
            else if (kind == "epic")
            {
                cost = 2;
                if (Gem < cost) { SetLog("젬이 부족합니다! (2💎)"); OnStateChanged?.Invoke(); return; }
                tier = r < 0.18f ? UnitTier.Legend : UnitTier.Epic;
            }
            else
            {
                cost = 3;
                if (Gem < cost) { SetLog("젬이 부족합니다! (3💎)"); OnStateChanged?.Invoke(); return; }
                if (r < 0.45f) tier = UnitTier.Legend;
                else { tier = UnitTier.Epic; Gold += 5; }
            }

            Gem -= cost;
            string id = PickRandom(GameData.UnitsByTier[tier]);
            SpawnUnitAt(idx, id);
            RetroAudio.Instance?.PlaySummon(tier);
            SetLog($"도박 결과: [{GameData.TierNames[tier]}] {GameData.Units[id].Name}!");
            if (tier == UnitTier.Legend) OnBanner?.Invoke($"★ 대성공! 전설 {GameData.Units[id].Name}! ★", 2.4f);
            RefreshVisuals();
        }

        public string TargetRecipeResultId { get; private set; }

        public void ToggleTargetRecipe(string resultId)
        {
            if (string.IsNullOrEmpty(resultId) || !GameData.Units.TryGetValue(resultId, out var def)) return;
            if (TargetRecipeResultId == resultId)
            {
                TargetRecipeResultId = null;
                SetLog("조합 목표 표시를 해제했습니다.");
            }
            else
            {
                TargetRecipeResultId = resultId;
                SetLog($"조합 목표 설정! [{GameData.TierNames[def.Tier]}] {def.Name} (필요 재료 ✓ 표시)");
            }
            RetroAudio.Instance?.PlayTone(540f, 760f, 0.055f, 0.14f);
            RefreshVisuals();
        }

        public readonly Dictionary<string, int> TargetSubRecipeMissing = new();

        public void RecalcRecipeTargetMarks()
        {
            TargetSubRecipeMissing.Clear();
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
            string rootName = GameData.Units[TargetRecipeResultId].Name;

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
                            ? $"→ {string.Join("/", pList)} 조합"
                            : $"→ {pList[0]}/{pList[1]} 외 {pList.Count - 2}건";
                    }

                    int dTake = 0;
                    int sTake = 0;
                    if (available.TryGetValue(unitId, out var pool) && pool.Count > 0)
                    {
                        int cursor = 0;
                        while (cursor < pool.Count && dTake < dNeed)
                        {
                            pool[cursor++].SetRecipeTargetMark(1, $"→ {rootName} 조합"); // Direct material: emerald ✓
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
                        string parentName = GameData.Units[unitId].Name;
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

        public const int ScrollPriceMult = 10;
        public static int GetScrollCost(UnitTier tier) => GameData.TierSellGold[tier] * ScrollPriceMult;

        public void BuyScrollAndSpawn(string unitId)
        {
            if (Mode != GameMode.Playing) return;
            if (!GameData.Units.TryGetValue(unitId, out var def)) return;
            if (!IsScrollUnlocked(def.Tier))
            {
                SetLog($"{GameData.TierNames[def.Tier]} 두루마리는 사용할 수 없습니다.");
                OnStateChanged?.Invoke();
                return;
            }

            int idx = FindEmptySlot();
            if (idx == -1)
            {
                SetLog("빈 칸이 없어 두루마리를 사용할 수 없습니다!");
                OnStateChanged?.Invoke();
                return;
            }

            int cost = GetScrollCost(def.Tier);
            if (Gold < cost)
            {
                SetLog($"골드가 부족합니다! ({GameData.TierNames[def.Tier]} 두루마리: {cost}G)");
                OnStateChanged?.Invoke();
                return;
            }

            Gold -= cost;
            SpawnUnitAt(idx, unitId);
            RetroAudio.Instance?.PlaySummon(def.Tier);
            SetLog($"두루마리 배치! [{GameData.TierNames[def.Tier]}] {def.Name} (-{cost}G)");
            if (def.Tier == UnitTier.Legend) OnBanner?.Invoke($"★ 두루마리 소환! {def.Name} ★", 2.2f);
            RefreshVisuals();
        }

        public int CountUnitAnywhere(string unitId)
        {
            int c = Units.Count(u => u != null && u.UnitId == unitId);
            if (BossRoomManager.Instance != null) c += BossRoomManager.Instance.CountUnit(unitId);
            if (MineManager.Instance != null) c += MineManager.Instance.CountUnit(unitId);
            return c;
        }

        public int CountTierAnywhere(UnitTier tier)
        {
            int c = Units.Count(u => u != null && u.Def.Tier == tier);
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
                SetLog($"골드가 부족합니다! (비밀 재료 공개: {cost}G)");
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= cost;
            _revealedRecipeSlots.Add($"{recipe.ResultId}:{idx}");
            var mDef = GameData.Units[recipe.MaterialIds[idx]];
            RetroAudio.Instance?.PlaySummon(mDef.Tier);
            SetLog($"비밀 재료 공개! [{GameData.TierNames[mDef.Tier]}] {mDef.Name} (-{cost}G)");
            OnBanner?.Invoke($"비밀 재료: [{GameData.TierNames[mDef.Tier]}] {mDef.Name}", 2.2f);
            RecalcRecipeTargetMarks();
            OnStateChanged?.Invoke();
        }

        public void CraftMythic(MythicRecipe recipe)
        {
            if (Mode != GameMode.Playing) return;

            if (TestMode)
            {
                int testSlot = FindEmptySlot();
                if (testSlot != -1)
                {
                    SpawnUnitAt(testSlot, recipe.ResultId);
                    SelectedIndex = testSlot;
                }
                else if (BossRoomManager.Instance != null)
                {
                    var go = new GameObject($"Unit_{recipe.ResultId}");
                    var actor = go.AddComponent<UnitActor>();
                    actor.Init(recipe.ResultId, -1);
                    if (!BossRoomManager.Instance.AssignUnit(actor))
                    {
                        Destroy(go);
                        SetLog("메인 보드와 보스룸이 모두 가득 찼습니다!");
                        OnStateChanged?.Invoke();
                        return;
                    }
                }
                else
                {
                    SetLog("메인 보드가 가득 찼습니다!");
                    OnStateChanged?.Invoke();
                    return;
                }
                RetroAudio.Instance?.PlayMythic();
                var tDef = GameData.Units[recipe.ResultId];
                string tName = tDef.Name;
                string tTier = GameData.TierNames[tDef.Tier];
                OnBanner?.Invoke($"⚙ [TEST] {tTier} {tName} 소환!", 2.0f);
                SetLog($"⚙ [테스트 모드] [{tTier}] {tName} 즉시 소환 완료!");
                RefreshVisuals();
                return;
            }

            if (IsDivineLimitReached(recipe))
            {
                string dName = GameData.Units[recipe.ResultId].Name;
                SetLog($"신성 등급 [{dName}]은(는) 최대 1명만 제작·보유할 수 있습니다!");
                OnStateChanged?.Invoke();
                return;
            }

            if (!CanCraft(recipe))
            {
                SetLog(recipe.HasHiddenMaterials
                    ? "조합 조건이 충족되지 않았습니다! (숨겨진 재료 ??? 를 찾아보세요)"
                    : "조합에 필요한 유닛이 부족합니다.");
                OnStateChanged?.Invoke();
                return;
            }
            int placeIdx = -1;
            foreach (var mat in recipe.MaterialIds)
            {
                int idx = System.Array.FindIndex(Units, u => u != null && u.UnitId == mat);
                if (idx != -1)
                {
                    if (placeIdx == -1) placeIdx = idx;
                    GearSystem.ReturnUnitGear(Units[idx]);
                    Destroy(Units[idx].gameObject);
                    Units[idx] = null;
                }
                else if (BossRoomManager.Instance != null && BossRoomManager.Instance.HasUnit(mat))
                {
                    BossRoomManager.Instance.ConsumeUnit(mat);
                }
                else if (MineManager.Instance != null)
                {
                    MineManager.Instance.ConsumeUnit(mat);
                }
            }
            if (placeIdx == -1) placeIdx = FindEmptySlot();
            if (placeIdx != -1)
            {
                SpawnUnitAt(placeIdx, recipe.ResultId);
                SelectedIndex = placeIdx;
            }
            else if (BossRoomManager.Instance != null)
            {
                // Fallback: place directly into Boss Room if main board is full
                var go = new GameObject($"Unit_{recipe.ResultId}");
                var actor = go.AddComponent<UnitActor>();
                actor.Init(recipe.ResultId, -1);
                BossRoomManager.Instance.AssignUnit(actor);
            }
            if (TargetRecipeResultId == recipe.ResultId)
                TargetRecipeResultId = null;

            var rDef = GameData.Units[recipe.ResultId];
            string name = rDef.Name;
            string tierName = GameData.TierNames[rDef.Tier];
            if (rDef.Tier >= UnitTier.Mythic)
            {
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke($"✦ {tierName} 강림! {name} ✦", 2.8f);
                SetLog($"{tierName} 조합 성공! [{name}] 이(가) 합류했습니다!");
            }
            else
            {
                RetroAudio.Instance?.PlaySummon(rDef.Tier);
                if (rDef.Tier == UnitTier.Legend)
                    OnBanner?.Invoke($"★ 전설 조합! {name} ★", 2.2f);
                SetLog($"조합 성공! [{tierName}] {name} 합류!");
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
                SetLog($"보스룸이 가득 찼습니다! (최대 {BossRoomManager.MaxRoomSlots}명)");
                OnStateChanged?.Invoke();
                return;
            }
            Units[SelectedIndex] = null;
            SelectedIndex = -1;
            RetroAudio.Instance?.PlaySummon(u.Def.Tier);
            SetLog($"[{u.Def.Name}] 을(를) 보스룸에 배치했습니다!");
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
                SetLog($"광산이 가득 찼습니다! (최대 {MineManager.MaxMineSlots}명)");
                OnStateChanged?.Invoke();
                return;
            }
            Units[SelectedIndex] = null;
            SelectedIndex = -1;
            RetroAudio.Instance?.PlaySummon(u.Def.Tier);
            SetLog($"[{u.Def.Name}] 을(를) 광산에 배치했습니다!");
            RefreshVisuals();
        }

        public bool ReturnUnitFromBossRoom(UnitActor unit)
        {
            int idx = FindEmptySlot();
            if (idx == -1)
            {
                SetLog("메인 보드가 가득 차서 유닛을 복귀시킬 수 없습니다!");
                OnStateChanged?.Invoke();
                return false;
            }
            Units[idx] = unit;
            unit.SetSlotPosition(BoardManager.Instance.GetSlotWorldPos(idx), idx);
            RefreshVisuals();
            return true;
        }

        public int GetConvertCost(UnitTier tier) => GameData.TierSellGold[tier] * 2;

        public void ConvertSelected()
        {
            if (Mode != GameMode.Playing || SelectedIndex < 0 || Units[SelectedIndex] == null) return;
            var u = Units[SelectedIndex];
            var tier = u.Def.Tier;
            if (tier >= UnitTier.Mythic)
            {
                SetLog("신화 이상 등급은 변환할 수 없습니다.");
                OnStateChanged?.Invoke();
                return;
            }
            var pool = GameData.UnitsByTier[tier].Where(id => id != u.UnitId).ToList();
            if (pool.Count == 0)
            {
                SetLog($"[{GameData.TierNames[tier]}] 등급에 변환할 다른 유닛이 없습니다.");
                OnStateChanged?.Invoke();
                return;
            }
            int cost = GetConvertCost(tier);
            if (Gold < cost)
            {
                SetLog($"골드가 부족합니다! (변환 비용: {cost}G)");
                OnStateChanged?.Invoke();
                return;
            }

            Gold -= cost;
            string oldName = u.Def.Name;
            string newId = PickRandom(pool);
            int idx = SelectedIndex;
            Vector3 pos = u.transform.position;
            GearSystem.ReturnUnitGear(u);
            Destroy(u.gameObject);
            Units[idx] = null;
            SpawnUnitAt(idx, newId);
            SelectedIndex = idx;
            RetroAudio.Instance?.PlaySummon(tier);
            FloatingText.Spawn(pos + Vector3.up * 0.45f, $"변환! {GameData.Units[newId].Name}", GameData.TierColors[tier], 0.11f);
            SetLog($"변환 완료! {oldName} → [{GameData.TierNames[tier]}] {GameData.Units[newId].Name} (-{cost}G)");
            RefreshVisuals();
        }

        public void ToggleSellLockSelected()
        {
            var u = GetActiveSelectedUnit();
            if (u == null) return;
            u.IsSellLocked = !u.IsSellLocked;
            SetLog(u.IsSellLocked
                ? $"🔒 [{u.Def.Name}] 판매 잠금 설정!"
                : $"🔓 [{u.Def.Name}] 판매 잠금 해제!");
            OnStateChanged?.Invoke();
        }

        public void SellSelected()
        {
            if (Mode != GameMode.Playing || SelectedIndex < 0 || Units[SelectedIndex] == null) return;
            var u = Units[SelectedIndex];
            if (u.IsSellLocked)
            {
                SetLog($"🔒 [{u.Def.Name}] 은(는) 판매 잠금 상태입니다! 먼저 잠금을 해제하세요.");
                OnStateChanged?.Invoke();
                return;
            }
            int refund = GameData.TierSellGold[u.Def.Tier];
            Gold += refund;
            FloatingText.Spawn(u.transform.position, $"+{refund}G", GameData.Hex("#ffd152"), 0.1f);
            SetLog($"{u.Def.Name} 판매 (+{refund}G)");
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
                if (Gem < cost) { SetLog($"젬이 부족합니다! ({cost}💎)"); OnStateChanged?.Invoke(); return; }
                Gem -= cost;
                UpgradeMythicLv++;
            }
            else if (group == "epic")
            {
                if (Gold < cost) { SetLog($"골드가 부족합니다! ({cost}G)"); OnStateChanged?.Invoke(); return; }
                Gold -= cost;
                UpgradeEpicLv++;
            }
            else
            {
                if (Gold < cost) { SetLog($"골드가 부족합니다! ({cost}G)"); OnStateChanged?.Invoke(); return; }
                Gold -= cost;
                UpgradeCommonLv++;
            }
            RetroAudio.Instance?.PlayMerge();
            SetLog("공격력 강화 완료!");
            OnStateChanged?.Invoke();
        }

        public void RollGear()
        {
            if (Mode != GameMode.Playing) return;
            if (Gold < GearSystem.RollCostGold)
            {
                SetLog($"골드가 부족합니다! (장비 뽑기: {GearSystem.RollCostGold}G)");
                OnStateChanged?.Invoke();
                return;
            }
            if (GearSystem.Inventory.Count >= GearSystem.MaxInventory)
            {
                SetLog("장비 가방이 가득 찼습니다! 장비를 장착하거나 분해하세요.");
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= GearSystem.RollCostGold;
            var item = GearSystem.RollRandomGear();
            if (item != null)
            {
                RetroAudio.Instance?.PlaySummon(item.Tier);
                SetLog($"장비 획득! [{GameData.TierNames[item.Tier]}] {item.Name} ({item.GetSummary()})");
            }
            OnStateChanged?.Invoke();
        }

        public void RollPremiumGear()
        {
            if (Mode != GameMode.Playing) return;
            if (Gold < GearSystem.PremiumRollCostGold)
            {
                SetLog($"골드가 부족합니다! (고급 장비 뽑기: {GearSystem.PremiumRollCostGold}G)");
                OnStateChanged?.Invoke();
                return;
            }
            if (GearSystem.Inventory.Count >= GearSystem.MaxInventory)
            {
                SetLog("장비 가방이 가득 찼습니다! 장비를 장착하거나 분해하세요.");
                OnStateChanged?.Invoke();
                return;
            }
            Gold -= GearSystem.PremiumRollCostGold;
            var item = GearSystem.RollPremiumGear();
            if (item != null)
            {
                RetroAudio.Instance?.PlaySummon(item.Tier);
                SetLog($"★ 고급 장비! [{GameData.TierNames[item.Tier]}] {item.Name} ({item.GetSummary()})");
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
            if (Mode == GameMode.Playing) Mode = GameMode.Paused;
            else if (Mode == GameMode.Paused) Mode = GameMode.Playing;
            OnStateChanged?.Invoke();
        }

        public void SetPaused(bool paused)
        {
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
            SetLog("원하는 난이도를 선택해 전투를 시작하세요!");
            OnStateChanged?.Invoke();
        }

        public void OnEnemyKilled(EnemyActor enemy)
        {
            Gold += enemy.GoldReward;
            if (enemy.GemReward > 0) Gem += enemy.GemReward;
            ParticleBurst.Spawn(enemy.transform.position, enemy.IsBounty ? GameData.Hex("#ffd152") : (enemy.IsBoss ? GameData.Hex("#ff5c8a") : GameData.Hex("#86efac")), (enemy.IsBoss || enemy.IsBounty) ? 24 : 8, (enemy.IsBoss || enemy.IsBounty) ? 4.2f : 2.2f, (enemy.IsBoss || enemy.IsBounty) ? 0.2f : 0.12f);
            if (enemy.IsBoss)
            {
                Gem += 2;
                AddShake(0.28f, 0.35f);
                RetroAudio.Instance?.PlayMythic();
                OnBanner?.Invoke($"보스 처치! +{enemy.GoldReward}G +2💎", 2.4f);
            }
            else if (enemy.IsBounty)
            {
                AddShake(0.2f, 0.25f);
                RetroAudio.Instance?.PlayMythic();
                string msg = $"현상금 처치! [{enemy.BountyName}] +{enemy.GoldReward}G +{enemy.GemReward}💎";
                SetLog(msg);
                OnBanner?.Invoke(msg, 2.4f);
            }
            else
            {
                RetroAudio.Instance?.PlayKill();
            }
            string popTxt = enemy.GemReward > 0 ? $"+{enemy.GoldReward}G +{enemy.GemReward}💎" : $"+{enemy.GoldReward}G";
            FloatingText.Spawn(enemy.transform.position + Vector3.up * 0.45f, popTxt, GameData.Hex("#ffd152"), 0.09f);
            OnStateChanged?.Invoke();
        }

        public void OnBountyExpired(EnemyActor enemy)
        {
            int lost = Gold - (Gold / 2);
            Gold /= 2;
            Enemies.Remove(enemy);
            AddShake(0.28f, 0.35f);
            FloatingText.Spawn(enemy.transform.position + Vector3.up * 0.5f, $"실패! -{lost}G", GameData.Hex("#ff4d6d"), 0.14f);
            string msg = $"현상금 실패! [{enemy.BountyName}] 도주! 골드 절반 감소 (-{lost}G)";
            SetLog(msg);
            OnBanner?.Invoke(msg, 2.8f);
            OnStateChanged?.Invoke();
        }

        public void SummonBounty(BountyDef def)
        {
            if (Mode != GameMode.Playing || def == null) return;
            if (!BountySystem.IsReady(def.Id))
            {
                SetLog($"아직 수배 쿨타임입니다! ({Mathf.CeilToInt(BountySystem.GetCooldown(def.Id))}s)");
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
            SetLog($"현상금 수배 발동! [{def.Name}] 이(가) 트랙에 출현했습니다!");
            OnBanner?.Invoke($"★ 현상금 출현! {def.Name} ★", 2.2f);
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
                    : Mathf.Pow(1.30f, 19) * Mathf.Pow(1.12f, 60) * Mathf.Pow(1.15f, Wave - 80);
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
            int rawReward = isBoss ? 25 + Wave * 2 : 2 + Wave / 6;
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
