using UnityEngine;

namespace PixelRandomDefense
{
    public class MineManager : MonoBehaviour
    {
        public static MineManager Instance { get; private set; }

        public static readonly Vector3 RoomCenter = new(24f, -0.2f, 0f);
        private static readonly Vector3 MainCamPos = new(0f, 0f, -10f);
        private static readonly Vector3 MineCamPos = new(24f, 0f, -10f);

        public const int TotalStages = 100;
        public const int MaxMineSlots = 6;

        public struct MineStageDef
        {
            public int Stage;        // 1..100
            public string OreName;
            public string SpriteId;
            public float MaxHp;
            public int RewardGold;
            public int RewardGem;
            public Color Accent;
        }

        private static readonly (string Name, string SpriteId, string Hex)[] OreTiers =
        {
            ("철광석",     "ore_iron",      "#cbd5e1"),
            ("구리 광석",  "ore_copper",    "#fb923c"),
            ("은 광석",    "ore_silver",    "#e2e8f0"),
            ("황금 광석",  "ore_gold",      "#facc15"),
            ("에메랄드",   "ore_emerald",   "#34d399"),
            ("사파이어",   "ore_sapphire",  "#38bdf8"),
            ("루비 광석",  "ore_ruby",      "#f43f5e"),
            ("자수정",     "ore_amethyst",  "#c084fc"),
            ("미스릴",     "ore_mythril",   "#67e8f9"),
            ("성좌 광석",  "ore_celestial", "#fde68a"),
        };

        public static readonly MineStageDef[] Stages = BuildStages();

        private static MineStageDef[] BuildStages()
        {
            var arr = new MineStageDef[TotalStages];
            for (int i = 0; i < TotalStages; i++)
            {
                int stage = i + 1;
                int tierIdx = i / 10;
                var tier = OreTiers[tierIdx];
                int sub = (i % 10) + 1;
                float hp = Mathf.Round(220f * Mathf.Pow(1.198f, i));
                int gold = Mathf.RoundToInt(22f * Mathf.Pow(1.066f, i));
                int gem = 0;
                if (stage % 10 == 0)
                    gem = 2 + tierIdx * 2 + (stage == 100 ? 10 : 0);
                else if (stage % 5 == 0)
                    gem = 1 + tierIdx;

                arr[i] = new MineStageDef
                {
                    Stage = stage,
                    OreName = $"{tier.Name} Lv.{sub}",
                    SpriteId = tier.SpriteId,
                    MaxHp = hp,
                    RewardGold = gold,
                    RewardGem = gem,
                    Accent = GameData.Hex(tier.Hex),
                };
            }
            return arr;
        }

        public UnitActor[] MineUnits { get; } = new UnitActor[MaxMineSlots];

        public bool IsInMine { get; private set; }
        public int SelectedMineSlot { get; private set; } = -1;
        public int CurrentStage { get; private set; }
        public bool AllStagesCleared { get; private set; }
        public float OreHp { get; private set; }
        public float OreMaxHp { get; private set; }

        public event System.Action OnMineStateChanged;

        private SpriteRenderer _oreSr;
        private GameObject _hpBgObj;
        private Transform _hpFill;
        private TextMesh _nameLabel;
        private SpriteRenderer _veinGlow;
        private readonly Vector3[] _slotPositions = new Vector3[MaxMineSlots];
        private readonly SpriteRenderer[] _slotBorders = new SpriteRenderer[MaxMineSlots];
        private float _hitFlash;
        private Vector3 _oreBasePos;
        private bool _mineUiDirty;
        private float _nextMineUiFlush;

        public static string GetLocalizedOreName(MineStageDef st)
        {
            string raw = st.OreName ?? "";
            int idx = raw.LastIndexOf(" Lv.");
            if (idx > 0)
            {
                string tierKo = raw.Substring(0, idx);
                string suffix = raw.Substring(idx);
                return Loc.Ore(st.SpriteId, tierKo) + suffix;
            }
            return Loc.Ore(st.SpriteId, raw);
        }

        private void Awake()
        {
            Instance = this;
            Loc.OnLanguageChanged += OnLanguageChanged;
            BuildMine();
            RefreshOreVisual();
        }

        private void OnDestroy()
        {
            Loc.OnLanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            RefreshOreVisual();
            OnMineStateChanged?.Invoke();
        }

        private void BuildMine()
        {
            var root = new GameObject("MineArena");
            root.transform.SetParent(transform, false);

            var tileSprite = BuildCavernTileSprite();
            for (int gy = -6; gy <= 6; gy++)
            {
                for (int gx = -9; gx <= 9; gx++)
                {
                    var tObj = new GameObject("CavernTile");
                    tObj.transform.SetParent(root.transform, false);
                    tObj.transform.position = RoomCenter + new Vector3(gx * 1.0f, gy * 1.0f, 0f);
                    var sr = tObj.AddComponent<SpriteRenderer>();
                    sr.sprite = tileSprite;
                    sr.color = ((gx + gy) & 1) == 0 ? Color.white : new Color(0.86f, 0.88f, 0.94f);
                    sr.sortingOrder = -20;
                }
            }

            // Offset left slightly to keep clear of right dock HUD
            Vector3 arenaCenter = RoomCenter + new Vector3(-2.1f, 0f, 0f);
            _oreBasePos = arenaCenter + new Vector3(0f, 0.30f, 0f);

            // Warm bronze-slate outer frame
            var outer = new GameObject("MineFrame");
            outer.transform.SetParent(root.transform, false);
            outer.transform.position = arenaCenter;
            outer.transform.localScale = new Vector3(11.4f, 7.6f, 1f);
            var outerSr = outer.AddComponent<SpriteRenderer>();
            outerSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            outerSr.color = GameData.Hex("#473620");
            outerSr.sortingOrder = -12;

            var inner = new GameObject("MineFloor");
            inner.transform.SetParent(root.transform, false);
            inner.transform.position = arenaCenter;
            inner.transform.localScale = new Vector3(10.6f, 6.8f, 1f);
            var innerSr = inner.AddComponent<SpriteRenderer>();
            innerSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            innerSr.color = GameData.Hex("#141720");
            innerSr.sortingOrder = -10;

            // Glowing crystal aura beneath the ore vein
            var glowObj = new GameObject("OreGlow");
            glowObj.transform.SetParent(root.transform, false);
            glowObj.transform.position = _oreBasePos + new Vector3(0f, -0.25f, 0f);
            glowObj.transform.localScale = new Vector3(5.2f, 5.2f, 1f);
            _veinGlow = glowObj.AddComponent<SpriteRenderer>();
            _veinGlow.sprite = PixelSpriteGenerator.GetCircleSprite();
            _veinGlow.color = new Color(0.98f, 0.80f, 0.08f, 0.28f);
            _veinGlow.sortingOrder = -6;

            // 4 warm miner lantern pillars
            Vector3[] corners =
            {
                arenaCenter + new Vector3(-4.9f, 3.0f, 0f),
                arenaCenter + new Vector3( 4.9f, 3.0f, 0f),
                arenaCenter + new Vector3(-4.9f, -3.0f, 0f),
                arenaCenter + new Vector3( 4.9f, -3.0f, 0f),
            };
            foreach (var c in corners)
            {
                var p = new GameObject("MineLanternPillar");
                p.transform.SetParent(root.transform, false);
                p.transform.position = c;
                p.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                var pSr = p.AddComponent<SpriteRenderer>();
                pSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                pSr.color = GameData.Hex("#3b3328");
                pSr.sortingOrder = -4;

                var lamp = new GameObject("LanternGlow");
                lamp.transform.SetParent(p.transform, false);
                lamp.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                var lSr = lamp.AddComponent<SpriteRenderer>();
                lSr.sprite = PixelSpriteGenerator.GetCircleSprite();
                lSr.color = GameData.Hex("#fbbf24");
                lSr.sortingOrder = -3;
            }

            // 3 left + 3 right miner unit slots around the ore vein
            Vector3[] slotOffsets =
            {
                new(-3.8f,  1.15f, 0f),
                new(-3.8f, -0.05f, 0f),
                new(-3.8f, -1.25f, 0f),
                new( 3.8f,  1.15f, 0f),
                new( 3.8f, -0.05f, 0f),
                new( 3.8f, -1.25f, 0f),
            };
            for (int i = 0; i < MaxMineSlots; i++)
            {
                Vector3 spos = arenaCenter + slotOffsets[i];
                _slotPositions[i] = spos;

                var bObj = new GameObject($"MineSlotBorder_{i}");
                bObj.transform.SetParent(root.transform, false);
                bObj.transform.position = spos;
                bObj.transform.localScale = new Vector3(1.02f, 1.02f, 1f);
                var bSr = bObj.AddComponent<SpriteRenderer>();
                bSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                bSr.color = GameData.Hex("#5c4a2a");
                bSr.sortingOrder = -2;
                _slotBorders[i] = bSr;

                var fObj = new GameObject($"MineSlotFill_{i}");
                fObj.transform.SetParent(root.transform, false);
                fObj.transform.position = spos;
                fObj.transform.localScale = new Vector3(0.92f, 0.92f, 1f);
                var fSr = fObj.AddComponent<SpriteRenderer>();
                fSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                fSr.color = GameData.Hex("#1b1f29");
                fSr.sortingOrder = -1;
            }

            // Giant Ore Vein sprite
            var oreObj = new GameObject("MineOreVein");
            oreObj.transform.SetParent(root.transform, false);
            oreObj.transform.position = _oreBasePos;
            _oreSr = oreObj.AddComponent<SpriteRenderer>();
            _oreSr.sortingOrder = 10;

            // Name label
            var labelObj = new GameObject("OreNameLabel");
            labelObj.transform.SetParent(root.transform, false);
            labelObj.transform.position = _oreBasePos + new Vector3(0f, 2.25f, 0f);
            _nameLabel = labelObj.AddComponent<TextMesh>();
            _nameLabel.fontSize = 28;
            _nameLabel.characterSize = 0.095f;
            _nameLabel.anchor = TextAnchor.MiddleCenter;
            _nameLabel.alignment = TextAlignment.Center;
            labelObj.GetComponent<MeshRenderer>().sortingOrder = 15;

            // HP bar
            _hpBgObj = new GameObject("OreHpBg");
            _hpBgObj.transform.SetParent(root.transform, false);
            _hpBgObj.transform.position = _oreBasePos + new Vector3(0f, 1.75f, 0f);
            _hpBgObj.transform.localScale = new Vector3(6.16f, 0.34f, 1f);
            var bgSr = _hpBgObj.AddComponent<SpriteRenderer>();
            bgSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            bgSr.color = GameData.Hex("#090b12");
            bgSr.sortingOrder = 14;

            var fillObj = new GameObject("OreHpFill");
            fillObj.transform.SetParent(root.transform, false);
            fillObj.transform.position = _oreBasePos + new Vector3(0f, 1.75f, 0f);
            fillObj.transform.localScale = new Vector3(6.0f, 0.24f, 1f);
            var fillSr = fillObj.AddComponent<SpriteRenderer>();
            fillSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            fillSr.color = GameData.Hex("#fbbf24");
            fillSr.sortingOrder = 15;
            _hpFill = fillObj.transform;
        }

        public int GetAssignedUnitCount()
        {
            int c = 0;
            for (int i = 0; i < MineUnits.Length; i++)
                if (MineUnits[i] != null) c++;
            return c;
        }

        public int CountUnit(string unitId)
        {
            int c = 0;
            for (int i = 0; i < MineUnits.Length; i++)
                if (MineUnits[i] != null && MineUnits[i].UnitId == unitId) c++;
            return c;
        }

        public int GetSlotAtWorldPos(Vector3 pos)
        {
            for (int i = 0; i < MaxMineSlots; i++)
            {
                if (Mathf.Abs(pos.x - _slotPositions[i].x) <= 0.55f &&
                    Mathf.Abs(pos.y - _slotPositions[i].y) <= 0.55f)
                    return i;
            }
            return -1;
        }

        public void SelectSlot(int idx)
        {
            SelectedMineSlot = (idx >= 0 && idx < MineUnits.Length && MineUnits[idx] != null) ? idx : -1;
            RefreshSlotBorders();
            OnMineStateChanged?.Invoke();
        }

        public void ClearSelection()
        {
            if (SelectedMineSlot == -1) return;
            SelectedMineSlot = -1;
            RefreshSlotBorders();
            OnMineStateChanged?.Invoke();
        }

        public UnitActor GetSelectedUnit()
        {
            if (SelectedMineSlot < 0 || SelectedMineSlot >= MineUnits.Length) return null;
            return MineUnits[SelectedMineSlot];
        }

        public bool ConsumeUnit(string unitId)
        {
            int idx = System.Array.FindIndex(MineUnits, u => u != null && u.UnitId == unitId);
            if (idx == -1) return false;
            GearSystem.ReturnUnitGear(MineUnits[idx]);
            Destroy(MineUnits[idx].gameObject);
            MineUnits[idx] = null;
            if (SelectedMineSlot == idx) SelectedMineSlot = -1;
            GameManager.Instance?.RecalcSovereignBuffs();
            RefreshSlotBorders();
            OnMineStateChanged?.Invoke();
            return true;
        }

        public bool AssignUnit(UnitActor unit)
        {
            if (unit == null) return false;
            int idx = (unit.LastMineSlot >= 0 && unit.LastMineSlot < MineUnits.Length && MineUnits[unit.LastMineSlot] == null)
                ? unit.LastMineSlot
                : System.Array.FindIndex(MineUnits, u => u == null);
            if (idx == -1) return false;
            MineUnits[idx] = unit;
            unit.SetMinePosition(_slotPositions[idx], idx);
            GameManager.Instance?.RecalcSovereignBuffs();
            RefreshSlotBorders();
            ParticleBurst.Spawn(_slotPositions[idx], GameData.TierColors[unit.Def.Tier], 10, 2.2f, 0.12f);
            OnMineStateChanged?.Invoke();
            return true;
        }

        public bool RecallSelectedUnit()
        {
            var gm = GameManager.Instance;
            if (gm == null || SelectedMineSlot < 0 || MineUnits[SelectedMineSlot] == null) return false;
            var u = MineUnits[SelectedMineSlot];
            if (!gm.ReturnUnitFromBossRoom(u)) return false;
            MineUnits[SelectedMineSlot] = null;
            SelectedMineSlot = -1;
            gm.RecalcSovereignBuffs();
            RefreshSlotBorders();
            gm.GrantBonus(0, 0, Loc.F("[{0}] 을(를) 광산에서 복귀시켰습니다.", "[{0}] returned from the Mine.", "[{0}] を鉱山から戻しました。", "已将 [{0}] 从矿山撤回。", Loc.UnitName(u.UnitId)));
            OnMineStateChanged?.Invoke();
            return true;
        }

        public void RecallAllUnits()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            int returned = 0;
            // First pass: units whose remembered main-board slot is currently free reclaim their own seat
            for (int i = 0; i < MineUnits.Length; i++)
            {
                var u = MineUnits[i];
                if (u == null || u.LastMainSlot < 0 || u.LastMainSlot >= gm.Units.Length || gm.Units[u.LastMainSlot] != null) continue;
                if (gm.ReturnUnitFromBossRoom(u))
                {
                    MineUnits[i] = null;
                    returned++;
                }
            }
            for (int i = 0; i < MineUnits.Length; i++)
            {
                var u = MineUnits[i];
                if (u == null) continue;
                if (gm.ReturnUnitFromBossRoom(u))
                {
                    MineUnits[i] = null;
                    returned++;
                }
            }
            SelectedMineSlot = -1;
            gm.RecalcSovereignBuffs();
            RefreshSlotBorders();
            if (returned > 0)
                gm.GrantBonus(0, 0, Loc.F("광산 유닛 {0}명을 메인 보드로 복귀시켰습니다.", "Returned {0} Mine unit(s) to the main board.", "鉱山のユニット {0}体をメインボードに戻しました。", "已将 {0} 名矿山单位撤回主战场。", returned));
            OnMineStateChanged?.Invoke();
        }

        public void ClearMine()
        {
            CurrentStage = 0;
            AllStagesCleared = false;
            SelectedMineSlot = -1;
            IsInMine = false;
            for (int i = 0; i < MineUnits.Length; i++)
            {
                if (MineUnits[i] != null) Destroy(MineUnits[i].gameObject);
                MineUnits[i] = null;
            }
            RefreshSlotBorders();
            var st = GetCurrentStageDef();
            OreMaxHp = st.MaxHp;
            OreHp = st.MaxHp;
            RefreshOreVisual();
            OnMineStateChanged?.Invoke();
        }

        public void ExitMineSilent()
        {
            if (!IsInMine) return;
            IsInMine = false;
            SelectedMineSlot = -1;
            RefreshSlotBorders();
            OnMineStateChanged?.Invoke();
        }

        public void ToggleView()
        {
            IsInMine = !IsInMine;
            if (IsInMine && BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
                BossRoomManager.Instance.ExitBossRoomSilent();
            if (!IsInMine) SelectedMineSlot = -1;
            RefreshSlotBorders();
            GameManager.Instance?.SetCameraBasePos(IsInMine ? MineCamPos : MainCamPos);
            OnMineStateChanged?.Invoke();
        }

        public MineStageDef GetCurrentStageDef() => Stages[Mathf.Clamp(CurrentStage, 0, TotalStages - 1)];

        public void RefreshSlotBorders()
        {
            for (int i = 0; i < _slotBorders.Length; i++)
            {
                if (_slotBorders[i] == null) continue;
                if (i == SelectedMineSlot && MineUnits[i] != null)
                    _slotBorders[i].color = Color.white;
                else if (MineUnits[i] != null)
                    _slotBorders[i].color = GameData.TierColors[MineUnits[i].Def.Tier];
                else
                    _slotBorders[i].color = GameData.Hex("#5c4a2a");
            }
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Mode != GameMode.Playing) return;

            float dt = Time.deltaTime * gm.GameSpeed;
            if (_oreSr != null)
            {
                float bob = Mathf.Sin(Time.time * 2.1f) * 0.08f;
                _oreSr.transform.position = _oreBasePos + new Vector3(0f, bob, 0f);
                if (_hitFlash > 0f)
                {
                    _hitFlash = Mathf.Max(0f, _hitFlash - dt);
                    _oreSr.color = _hitFlash > 0f ? new Color(1f, 0.95f, 0.72f) : Color.white;
                    float sq = 1f + (_hitFlash / 0.12f) * 0.14f;
                    _oreSr.transform.localScale = new Vector3(2.5f * sq, 2.5f * (2f - sq), 1f);
                }
                else
                {
                    _oreSr.color = Color.white;
                    _oreSr.transform.localScale = Vector3.one * 2.5f;
                }
            }

            if (AllStagesCleared) return;

            if (OreHp <= 0f)
                OnOreCleared();
        }

        public void TickUnitCombat(UnitActor unit, float dt)
        {
            if (AllStagesCleared || unit == null || OreHp <= 0f) return;
            unit.PerformArenaCombatTick(dt, _oreBasePos, IsInMine, (rawDmg, isCrit) => ApplyOreDamage(rawDmg, isCrit));
        }

        private void ApplyOreDamage(float rawDmg, bool isCrit)
        {
            if (AllStagesCleared || OreHp <= 0f) return;
            var gm = GameManager.Instance;
            float critMult = gm != null ? gm.GetCritMultiplier() : 1.8f;
            float bossMult = gm != null ? gm.GetBossDamageMult() : 1f;
            float execMult = gm != null ? gm.GetExecuteMult(OreHp, OreMaxHp) : 1f;
            float firstMult = gm != null ? gm.GetFirstStrikeMult(OreHp, OreMaxHp) : 1f;
            float drillMult = gm != null ? gm.GetMineDrillMult() : 1f;
            float amount = Mathf.Round(rawDmg * (isCrit ? critMult : 1f) * bossMult * execMult * firstMult * drillMult);
            OreHp = Mathf.Max(0f, OreHp - amount);
            _hitFlash = 0.12f;

            if (IsInMine)
            {
                var st = GetCurrentStageDef();
                if (isCrit)
                    FloatingText.Spawn(_oreBasePos + new Vector3(Random.Range(-0.75f, 0.75f), 1.05f, 0f), $"CRIT {HudSkin.FormatCompact(amount)}!", GameData.Hex("#fde047"), 0.11f);
                else
                    FloatingText.Spawn(_oreBasePos + new Vector3(Random.Range(-0.6f, 0.6f), 0.9f, 0f), HudSkin.FormatCompact(amount), Color.white, 0.08f);
                ParticleBurst.Spawn(_oreBasePos, st.Accent, isCrit ? 8 : 4, 2.6f, 0.11f);
            }

            if (OreHp <= 0f)
                OnOreCleared();
            else
            {
                UpdateHpBar();
                _mineUiDirty = true;
            }
        }

        private void LateUpdate()
        {
            if (!_mineUiDirty || Time.unscaledTime < _nextMineUiFlush) return;
            _mineUiDirty = false;
            _nextMineUiFlush = Time.unscaledTime + 0.06f;
            OnMineStateChanged?.Invoke();
        }

        public bool InstantClearCurrentStage()
        {
            if (AllStagesCleared) return false;
            OreHp = 0f;
            OnOreCleared();
            return true;
        }

        private void OnOreCleared()
        {
            var st = GetCurrentStageDef();
            string oreName = GetLocalizedOreName(st);
            if (IsInMine)
            {
                ParticleBurst.Spawn(_oreBasePos, st.Accent, 28, 5.0f, 0.22f);
                GameManager.Instance.AddShake(0.24f, 0.28f);
            }
            RetroAudio.Instance?.PlayTone(580f, 1080f, 0.16f, 0.22f);

            int rewardG = GameManager.Instance.ApplyGoldRewardMult(st.RewardGold);
            string gemText = st.RewardGem > 0 ? $" +{st.RewardGem}💎" : "";
            if (CurrentStage < TotalStages - 1)
            {
                GameManager.Instance.GrantBonus(rewardG, st.RewardGem,
                    Loc.F("채굴 완료! [{0}/{1}층 {2}] +{3}G{4}", "Mined! [Lv.{0}/{1} {2}] +{3}G{4}", "採掘完了! [{0}/{1}層 {2}] +{3}G{4}", "开采完成! [{0}/{1}层 {2}] +{3}G{4}", st.Stage, TotalStages, oreName, rewardG, gemText));
                CurrentStage++;
                var next = GetCurrentStageDef();
                OreMaxHp = next.MaxHp;
                OreHp = next.MaxHp;
            }
            else
            {
                AllStagesCleared = true;
                OreHp = 0f;
                GameManager.Instance.GrantBonus(rewardG, st.RewardGem,
                    Loc.F("✦ 광산 100층 완전 채굴! [{0}] +{1}G{2} ✦", "✦ Mine Floor 100 Cleared! [{0}] +{1}G{2} ✦", "✦ 鉱山100層 完全採掘! [{0}] +{1}G{2} ✦", "✦ 矿山100层 全部采掘! [{0}] +{1}G{2} ✦", oreName, rewardG, gemText));
                RetroAudio.Instance?.PlayMythic();
            }
            RefreshOreVisual();
            OnMineStateChanged?.Invoke();
        }

        private static readonly System.Collections.Generic.Dictionary<string, Sprite> OreSpriteCache = new();

        public static Sprite GetOreSprite(string spriteId, Color accent)
        {
            if (OreSpriteCache.TryGetValue(spriteId, out var cached) && cached != null)
                return cached;
            var tex = Resources.Load<Texture2D>($"Sprites/{spriteId}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), Mathf.Max(tex.width, tex.height));
                OreSpriteCache[spriteId] = sp;
                return sp;
            }
            var fallback = BuildFallbackOreSprite(accent);
            OreSpriteCache[spriteId] = fallback;
            return fallback;
        }

        private static Sprite BuildFallbackOreSprite(Color accent)
        {
            const int size = 24;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Color clear = Color.clear;
            Color outline = GameData.Hex("#10131c");
            Color rockDark = GameData.Hex("#2b3040");
            Color rockMid = GameData.Hex("#434a5e");
            Color rockHi = GameData.Hex("#5d667e");
            Color gemDark = Color.Lerp(accent, Color.black, 0.35f);
            Color gemHi = Color.Lerp(accent, Color.white, 0.45f);

            string[] mask =
            {
                "..........OO............",
                ".........OggO..OO.......",
                "........OgHGgOOgO.......",
                ".......OgHHGGOHGO.......",
                "......OOgGGGgGgGOO......",
                ".....ORrOGGGgOGgRrO.....",
                "....ORrrOggggOrrRmrO....",
                "...ORrrMROOOORMMrrmRO...",
                "..ORrMMmRROORRmmMMrmRO..",
                "..ORMMgGMRRRRRMMgGMMRO..",
                ".ORrmOgHGMmmMMGgHgOmmRO.",
                ".ORmOggHGGMmMGggHggOmRO.",
                ".ORmOGgGGMMrMMGgGGgOmRO.",
                "..ORmOggMRrrrrMggOmmRO..",
                "..ORmmOORrMmMrROOmmmRO..",
                "...ORmmrrOMggMOrmmmRO...",
                "....ORmmmrOggOrmmmRO....",
                ".....ORrmmOrrOmmrRO.....",
                "......OORrmmmmrROO......",
                "........OORrrrROO.......",
                "..........OOOOO.........",
                "........................",
                "........................",
                "........................",
            };

            for (int y = 0; y < size; y++)
            {
                string row = mask[size - 1 - y];
                for (int x = 0; x < size; x++)
                {
                    char ch = row[x];
                    Color c = ch switch
                    {
                        'O' => outline,
                        'R' => rockHi,
                        'M' => rockMid,
                        'r' => rockDark,
                        'm' => Color.Lerp(rockMid, rockDark, 0.5f),
                        'g' => gemDark,
                        'G' => accent,
                        'H' => gemHi,
                        _ => clear,
                    };
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void RefreshOreVisual()
        {
            if (AllStagesCleared)
            {
                if (_oreSr != null) _oreSr.enabled = false;
                if (_hpBgObj != null) _hpBgObj.SetActive(false);
                if (_hpFill != null) _hpFill.gameObject.SetActive(false);
                if (_nameLabel != null)
                {
                    _nameLabel.text = Loc.F("✦ 광산 완전 채굴! ({0}/{0}) ✦", "✦ Mine Fully Cleared! ({0}/{0}) ✦", "✦ 鉱山 完全採掘! ({0}/{0}) ✦", "✦ 矿山全部采掘! ({0}/{0}) ✦", TotalStages);
                    _nameLabel.color = HudSkin.GoldBright;
                    Loc.ApplyFont(_nameLabel);
                }
                if (_veinGlow != null)
                {
                    var gc = HudSkin.GoldBright;
                    gc.a = 0.20f;
                    _veinGlow.color = gc;
                }
                return;
            }

            if (_oreSr != null) _oreSr.enabled = true;
            if (_hpBgObj != null) _hpBgObj.SetActive(true);
            if (_hpFill != null) _hpFill.gameObject.SetActive(true);

            var st = GetCurrentStageDef();
            if (_oreSr != null)
            {
                _oreSr.sprite = GetOreSprite(st.SpriteId, st.Accent);
                _oreSr.color = Color.white;
                _oreSr.transform.localScale = Vector3.one * 2.5f;
            }
            if (_nameLabel != null)
            {
                _nameLabel.text = Loc.F("[광산 {0}/{1}층] {2}", "[Mine {0}/{1}] {2}", "[鉱山 {0}/{1}層] {2}", "[矿山 {0}/{1}层] {2}", st.Stage, TotalStages, GetLocalizedOreName(st));
                _nameLabel.color = st.Accent;
                Loc.ApplyFont(_nameLabel);
            }
            if (_veinGlow != null)
            {
                var c = st.Accent;
                c.a = 0.30f;
                _veinGlow.color = c;
            }
            if (OreMaxHp <= 0f)
            {
                OreMaxHp = st.MaxHp;
                OreHp = st.MaxHp;
            }
            UpdateHpBar();
        }

        private void UpdateHpBar()
        {
            if (_hpFill == null) return;
            float ratio = OreMaxHp > 0f ? Mathf.Clamp01(OreHp / OreMaxHp) : 0f;
            float w = 6.0f * ratio;
            _hpFill.localScale = new Vector3(w, 0.24f, 1f);
            _hpFill.position = _oreBasePos + new Vector3(-3.0f + w * 0.5f, 1.75f, 0f);
        }

        private static Sprite BuildCavernTileSprite()
        {
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Color b1 = GameData.Hex("#161a26");
            Color b2 = GameData.Hex("#1e2433");
            Color crack = GameData.Hex("#2d3448");
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = (x == 0 || y == 0 || (y == 7 && x % 3 == 0)) ? crack : (((x + y) % 5 == 0) ? b2 : b1);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
