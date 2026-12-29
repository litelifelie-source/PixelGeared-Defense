using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelRandomDefense
{
    public class HUDController : MonoBehaviour
    {
        private enum DockTab { Summon = 0, Recipes = 1, Gear = 2, Bounty = 3 }
        private enum RecipeFilterMode { Selected = 0, Ready = 1, All = 2 }

        private Font _font;
        private DockTab _activeTab = DockTab.Summon;
        private RecipeFilterMode _recipeFilter = RecipeFilterMode.Selected;
        private string _lastSelectedUnitId;

        // Top bar
        private Text _txtDiffBadge;
        private Image _diffBadgeBg;
        private Image _diffBadgeBorder;
        private Text _txtGold, _txtGem, _txtWave, _txtTimer, _txtMobs;
        private RectTransform _waveBarFill;
        private RectTransform _mobBarFill;
        private Image _mobBarImg;
        private Text _txtMineToggle;
        private Image _mineToggleBg;
        private Text _txtBossToggle;
        private Image _bossToggleBg;
        private Text _txtSpeed, _txtPause, _txtSound;

        // Pinned Selected Unit Inspector
        private Image _inspectorBorder;
        private GameObject _inspectorEmpty;
        private GameObject _inspectorFilled;
        private Image _selPortraitBg;
        private Image _selPortraitBorder;
        private Image _selPortraitImg;
        private GameObject _selLockBadge;
        private Image _selTierPillBg;
        private Text _selTierPillTxt;
        private Text _selNameTxt;
        private Text _selTagTxt;
        private Text _selStatAtk, _selStatSpd, _selStatRng, _selStatKill;
        private Text _selDescTxt;
        private GameObject _sellLockBtnObj;
        private Image _sellLockBtnImg;
        private Text _txtSellLockBtn;
        private GameObject _sellBtnObj;
        private Text _txtSellBtn;
        private GameObject _convertBtnObj;
        private Text _txtConvertBtn;
        private GameObject _sendMineBtnObj;
        private Text _txtSendMineBtn;
        private GameObject _sendBossBtnObj;
        private Text _txtSendBossBtn;

        // Tabs
        private readonly Button[] _tabBtns = new Button[4];
        private readonly Image[] _tabBgs = new Image[4];
        private readonly GameObject[] _tabIndicators = new GameObject[4];
        private readonly Text[] _tabTexts = new Text[4];
        private readonly GameObject[] _tabPages = new GameObject[4];
        private GameObject _recipeCountBadgeObj;
        private Text _recipeCountBadgeTxt;
        private Text _gearTabSubTxt;
        private GameObject _bountyReadyDot;

        // Tab 0: Summon & Upgrade
        private Text _txtUpgCommonLv, _txtUpgCommonBonus, _txtUpgCommonCost;
        private Text _txtUpgEpicLv, _txtUpgEpicBonus, _txtUpgEpicCost;
        private Text _txtUpgMythicLv, _txtUpgMythicBonus, _txtUpgMythicCost;
        private Text _txtBriefDiff, _txtBriefBoss, _txtBriefGear;

        // Footer quick actions
        private Text _txtFooterSummon;

        // Tab 1: Recipes
        private Image _filterSelBg, _filterAllBg, _filterReadyBg;
        private Text _filterSelTxt, _filterAllTxt, _filterReadyTxt;
        private Text _recipeContextTxt;
        private GameObject _recipeEmptyObj;
        private Text _recipeEmptyTxt;
        private InputField _recipeSearchInput;
        private string _recipeSearchQuery = "";
        private GameObject _recipeSearchClearObj;
        private readonly List<RecipeWidget> _recipeWidgets = new();
        private RectTransform _recipeContent;

        private class RecipeWidget
        {
            public MythicRecipe Recipe;
            public GameObject CardObj;
            public Image CardBg;
            public Image CardBorder;
            public Color BaseCardBg;
            public Color BaseCardBorder;
            public Image PortraitBorder;
            public GameObject TargetCheckObj;
            public Image TargetCheckBg;
            public Text TargetCheckTxt;
            public Text TitleTxt;
            public string BaseTitle;
            public List<(int matIdx, string matId, Text label, GameObject underline, Image bg, Button revealBtn)> Mats;
            public Button CraftBtn;
            public Image CraftBg;
            public Image CraftBorder;
            public Text CraftTxt;
        }

        // Tab 2: Gear
        private Text _txtGearInvCount;
        private Text _txtGearUnitTitle;
        private Transform _gearEquipContainer;
        private Transform _gearInvContainer;

        // Tab 3: Bounty
        private readonly List<(BountyDef def, Text infoTxt, Text btnTxt, Button btn, Image btnBg, RectTransform cdFill, Button autoBtn, Image autoBg, Text autoTxt)> _bountyWidgets = new();

        // Boss Room Overlay
        private GameObject _bossPanelObj;
        private Image _bossPortraitImg;
        private Image _bossPortraitBg;
        private Image _bossPortraitBorder;
        private Text _txtBossStage, _txtBossName, _txtBossReward, _txtBossAssigned, _txtBossHpCenter;
        private RectTransform _bossHpFillRt;
        private Image _bossHpFillImg;
        private Text _txtBossStatus;

        // Mine Overlay
        private GameObject _minePanelObj;
        private Image _minePortraitImg;
        private Image _minePortraitBg;
        private Image _minePortraitBorder;
        private Text _txtMineStage, _txtMineName, _txtMineReward, _txtMineAssigned, _txtMineHpCenter;
        private RectTransform _mineHpFillRt;
        private Image _mineHpFillImg;
        private Text _txtMineStatus;

        // Bottom Bar, Banner, Modal
        private Text _txtLog;
        private Image _logDotImg;
        private GameObject _bannerObj;
        private Text _txtBanner;
        private float _bannerTimer;
        private GameObject _overlayObj;
        private Text _overlayTitle, _overlayDesc;

        // Dev Test Mode modal & badge
        private GameObject _testModeBadgeObj;
        private GameObject _devModalObj;
        private InputField _devCodeInput;
        private Text _devCodeError;

        // Scroll Unit Picker modal
        private GameObject _scrollModalObj;
        private Text _scrollModalTitle;
        private Transform _scrollModalList;

        // ESC Menu & Unit Codex modals
        private GameObject _escMenuObj;
        private bool _escPausedByMenu;
        private readonly (ScreenShakeMode mode, Image bg, Image border, Text txt)[] _shakeBtns = new (ScreenShakeMode, Image, Image, Text)[3];
        private readonly (EffectMode mode, Image bg, Image border, Text txt)[] _effectBtns = new (EffectMode, Image, Image, Text)[3];
        private GameObject _codexModalObj;
        private Transform _codexList;
        private Text _codexCountTxt;
        private UnitTier? _codexFilterTier;
        private readonly List<(UnitTier? tier, Image bg, Image border, Text txt)> _codexFilterBtns = new();

        private const float DockWidth = 340f;
        private const float TopBarH = 58f;
        private const float BottomBarH = 34f;

        private void Start()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildCanvas();
            SelectTab(DockTab.Summon);

            var gm = GameManager.Instance;
            gm.OnStateChanged += Refresh;
            gm.OnBanner += ShowBanner;
            gm.OnDevModalToggle += OnDevModalToggled;
            if (BossRoomManager.Instance != null)
                BossRoomManager.Instance.OnBossStateChanged += RefreshBossUI;
            if (MineManager.Instance != null)
                MineManager.Instance.OnMineStateChanged += RefreshMineUI;
            GearSystem.OnGearChanged += RefreshGearUI;
            Refresh();
            RefreshBossUI();
            RefreshMineUI();
            RefreshGearUI();
            RefreshBountyUI();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= Refresh;
                GameManager.Instance.OnBanner -= ShowBanner;
                GameManager.Instance.OnDevModalToggle -= OnDevModalToggled;
            }
            if (BossRoomManager.Instance != null)
                BossRoomManager.Instance.OnBossStateChanged -= RefreshBossUI;
            if (MineManager.Instance != null)
                MineManager.Instance.OnMineStateChanged -= RefreshMineUI;
            GearSystem.OnGearChanged -= RefreshGearUI;
        }

        private void Update()
        {
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.deltaTime;
                if (_bannerTimer <= 0f && _bannerObj != null)
                    _bannerObj.SetActive(false);
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                var gmEsc = GameManager.Instance;
                if (gmEsc != null && gmEsc.IsDevModalOpen)
                {
                    // Dev modal handles its own ESC close in GameManager
                }
                else if (_recipeSearchInput != null && _recipeSearchInput.isFocused)
                {
                    ClearEventSelection();
                }
                else if (_scrollModalObj != null && _scrollModalObj.activeSelf)
                {
                    _scrollModalObj.SetActive(false);
                }
                else if (_codexModalObj != null && _codexModalObj.activeSelf)
                {
                    CloseCodexModal();
                }
                else if (_escMenuObj != null && _escMenuObj.activeSelf)
                {
                    CloseEscMenu();
                }
                else if (gmEsc != null && (gmEsc.Mode == GameMode.Playing || gmEsc.Mode == GameMode.Paused))
                {
                    OpenEscMenu();
                }
            }
#endif

            var gm = GameManager.Instance;
            if (gm != null && gm.Mode == GameMode.Playing)
            {
                float timer = Mathf.Max(0f, gm.WaveTimer);
                _txtTimer.text = $"{Mathf.CeilToInt(timer)}s";
                SetBarFill(_waveBarFill, Mathf.Clamp01(timer / GameData.WaveDuration));

                int cnt = gm.Enemies.Count;
                _txtMobs.text = $"{cnt}/{GameData.MaxMonsters}";
                float ratio = Mathf.Clamp01(cnt / (float)GameData.MaxMonsters);
                SetBarFill(_mobBarFill, ratio);
                Color threatCol = ratio >= 0.8f ? HudSkin.Crimson : (ratio >= 0.55f ? HudSkin.GoldBright : HudSkin.Emerald);
                _mobBarImg.color = threatCol;
                _txtMobs.color = ratio >= 0.8f ? HudSkin.Crimson : (ratio >= 0.55f ? HudSkin.GoldBright : GameData.Hex("#ff9eb3"));

                if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
                    RefreshBossUI();

                if (MineManager.Instance != null && MineManager.Instance.IsInMine)
                    RefreshMineUI();

                if (_activeTab == DockTab.Bounty)
                    RefreshBountyUI();

                UpdateBountyReadyDot();
            }
        }

        private void ShowBanner(string msg, float dur)
        {
            if (_bannerObj == null || _txtBanner == null) return;
            _txtBanner.text = msg;
            _bannerObj.SetActive(true);
            _bannerTimer = dur;
        }

        private void BuildCanvas()
        {
            var canvasObj = new GameObject("HUDCanvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            BuildTopBar(canvasObj.transform);
            BuildBottomBar(canvasObj.transform);
            BuildRightDock(canvasObj.transform);
            BuildBossRoomBar(canvasObj.transform);
            BuildMineBar(canvasObj.transform);
            BuildBanner(canvasObj.transform);
            BuildOverlayModal(canvasObj.transform);
            BuildDevCodeModal(canvasObj.transform);
            BuildScrollPickerModal(canvasObj.transform);
            BuildEscMenuModal(canvasObj.transform);
            BuildCodexModal(canvasObj.transform);
        }

        #region Top Bar
        private void BuildTopBar(Transform canvas)
        {
            var top = MakeRawRect("TopBar", canvas, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, TopBarH));
            var bg = top.gameObject.AddComponent<Image>();
            bg.color = HudSkin.BgBar;

            // Subtle top highlight & forged gold bottom rule
            var topLine = MakeSolid("TopGlow", top, new Color(1f, 1f, 1f, 0.06f), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -1), Vector2.zero);
            topLine.raycastTarget = false;
            var goldRule = MakeSolid("GoldRule", top, new Color(HudSkin.BorderGold.r, HudSkin.BorderGold.g, HudSkin.BorderGold.b, 0.72f), new Vector2(0, 0), new Vector2(1, 0), Vector2.zero, new Vector2(0, 2));
            goldRule.raycastTarget = false;

            // Brand emblem + title
            var crest = MakeCard("Crest", top, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(30, 30), false);
            crest.pivot = new Vector2(0, 0.5f);
            HudSkin.AddTopGloss(crest, 0.25f, 0.5f);
            MakeText(crest, "◆", 15, HudSkin.GoldBright, Vector2.zero, new Vector2(30, 30), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            MakeText(top, "PIXELGEARED", 15, HudSkin.GoldBright, new Vector2(49, 7), new Vector2(142, 20), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            MakeText(top, "DEFENSE", 9, HudSkin.TextMuted, new Vector2(50, -9), new Vector2(120, 14), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);

            // Vertical divider
            MakeSolid("Div1", top, HudSkin.BorderSubtle, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(182, -16), new Vector2(183, 16));

            // Difficulty pill badge
            var diffPill = MakePill("DiffPill", top, GameData.Hex("#162c22"), GameData.Hex("#8ef58a"), new Vector2(0, 0.5f), new Vector2(192, 0), new Vector2(48, 26));
            diffPill.pivot = new Vector2(0, 0.5f);
            _diffBadgeBg = diffPill.GetComponent<Image>();
            _diffBadgeBorder = diffPill.Find("FrameBorder").GetComponent<Image>();
            _txtDiffBadge = MakeText(diffPill, "N", 12, GameData.Hex("#8ef58a"), Vector2.zero, new Vector2(48, 26), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            // Hidden TEST MODE indicator pill (visible only when Shift+C test mode is active)
            var testPill = MakePill("TestModeBadge", top, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(1, 0.5f), new Vector2(-440, 0), new Vector2(68, 24));
            testPill.pivot = new Vector2(1, 0.5f);
            MakeText(testPill, "⚙ TEST", 10, HudSkin.GoldBright, Vector2.zero, new Vector2(68, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
            var testBtn = testPill.gameObject.AddComponent<Button>();
            var tNav = testBtn.navigation;
            tNav.mode = Navigation.Mode.None;
            testBtn.navigation = tNav;
            testBtn.onClick.AddListener(() => { GameManager.Instance?.DisableTestMode(); ClearEventSelection(); });
            _testModeBadgeObj = testPill.gameObject;
            _testModeBadgeObj.SetActive(false);

            // Center Resource & Status Cluster
            var center = MakeRawRect("ResourceCluster", top, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(252, 0), new Vector2(548, 42));
            var hlg = center.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            _txtGold = BuildResourcePill(center, "골드", "●", HudSkin.GoldBright, 114f, "90");
            _txtGem = BuildResourcePill(center, "젬", "◆", HudSkin.Sky, 94f, "2");

            // Wave pill with countdown progress bar
            var waveCard = BuildBarPill(center, "WavePill", 168f, out _txtWave, out _txtTimer, out _waveBarFill, out _, HudSkin.Sky, "웨이브", "W 1/20", "25s");
            _waveBarFill.GetComponent<Image>().color = HudSkin.Sky;
            waveCard.name = "WavePill";

            // Monster threat pill with live ratio bar
            BuildBarPill(center, "MobPill", 148f, out _txtMobs, out var mobHintTxt, out _mobBarFill, out _mobBarImg, HudSkin.Emerald, "몬스터", "0/40", "위험");
            mobHintTxt.fontSize = 9;
            mobHintTxt.color = HudSkin.TextDim;

            // Right Tactical Action Cluster (zero brittle negative X math!)
            var right = MakeRawRect("ActionCluster", top, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(436, 38));
            var rhlg = right.gameObject.AddComponent<HorizontalLayoutGroup>();
            rhlg.spacing = 6f;
            rhlg.childAlignment = TextAnchor.MiddleRight;
            rhlg.childControlWidth = false;
            rhlg.childControlHeight = false;
            rhlg.childForceExpandWidth = false;
            rhlg.childForceExpandHeight = false;

            var mineBtn = MakeStyledButton(right, "광산", GameData.Hex("#423012"), HudSkin.GoldBright, new Vector2(78, 34), () =>
            {
                MineManager.Instance?.ToggleView();
                RefreshMineUI();
                RefreshBossUI();
                Refresh();
            }, 12, FontStyle.Bold, true);
            _mineToggleBg = mineBtn.GetComponent<Image>();
            _txtMineToggle = mineBtn.GetComponentInChildren<Text>();

            var bossBtn = MakeStyledButton(right, "보스룸", GameData.Hex("#581c45"), HudSkin.Crimson, new Vector2(88, 34), () =>
            {
                BossRoomManager.Instance?.ToggleView();
                RefreshBossUI();
                RefreshMineUI();
                Refresh();
            }, 12, FontStyle.Bold, true);
            _bossToggleBg = bossBtn.GetComponent<Image>();
            _txtBossToggle = bossBtn.GetComponentInChildren<Text>();

            MakeStyledButton(right, "다음 ▶", HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(88, 34), () => GameManager.Instance.CallNextWaveEarly(), 12, FontStyle.Bold, true);

            var spdBtn = MakeStyledButton(right, "1x", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(46, 34), () => GameManager.Instance.ToggleSpeed(), 12, FontStyle.Bold);
            _txtSpeed = spdBtn.GetComponentInChildren<Text>();

            var pauseBtn = MakeStyledButton(right, "⏸", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(40, 34), () => GameManager.Instance.TogglePause(), 13, FontStyle.Normal);
            _txtPause = pauseBtn.GetComponentInChildren<Text>();

            var soundBtn = MakeStyledButton(right, "🔊", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(40, 34), () =>
            {
                if (RetroAudio.Instance != null) RetroAudio.Instance.Muted = !RetroAudio.Instance.Muted;
                Refresh();
            }, 13, FontStyle.Normal);
            _txtSound = soundBtn.GetComponentInChildren<Text>();
        }

        private Text BuildResourcePill(Transform parent, string label, string icon, Color accent, float width, string initialVal)
        {
            var card = MakeCard($"Res_{label}", parent, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 0.5f), Vector2.zero, new Vector2(width, 40), false);
            card.gameObject.AddComponent<LayoutElement>().preferredWidth = width;

            // Thin left accent stripe
            var stripe = MakeSolid("Accent", card, accent, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 5), new Vector2(5, -5));
            stripe.raycastTarget = false;

            MakeText(card, icon, 14, accent, new Vector2(12, 0), new Vector2(20, 24), TextAnchor.MiddleCenter, new Vector2(0, 0.5f), FontStyle.Bold);
            MakeText(card, label, 9, HudSkin.TextDim, new Vector2(34, 8), new Vector2(width - 40, 12), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            return MakeText(card, initialVal, 15, accent, new Vector2(34, -7), new Vector2(width - 40, 20), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
        }

        private RectTransform BuildBarPill(Transform parent, string name, float width, out Text mainTxt, out Text rightTxt, out RectTransform fillRt, out Image fillImg, Color accent, string label, string mainVal, string rightVal)
        {
            var card = MakeCard(name, parent, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 0.5f), Vector2.zero, new Vector2(width, 40), false);
            card.gameObject.AddComponent<LayoutElement>().preferredWidth = width;

            MakeText(card, label, 9, HudSkin.TextDim, new Vector2(10, 11), new Vector2(52, 12), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            rightTxt = MakeText(card, rightVal, 11, HudSkin.TextPrimary, new Vector2(-10, 11), new Vector2(54, 14), TextAnchor.MiddleRight, new Vector2(1, 0.5f), FontStyle.Bold);
            mainTxt = MakeText(card, mainVal, 13, accent, new Vector2(10, -2), new Vector2(width - 20, 18), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);

            var track = MakeRawRect("Track", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 4), new Vector2(-16, 5));
            var trackImg = track.gameObject.AddComponent<Image>();
            trackImg.sprite = HudSkin.PillFill;
            trackImg.type = Image.Type.Sliced;
            trackImg.color = GameData.Hex("#1a263e");

            fillRt = MakeRawRect("Fill", track, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            fillImg = fillRt.gameObject.AddComponent<Image>();
            fillImg.sprite = HudSkin.PillFill;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = accent;
            fillImg.raycastTarget = false;
            return card;
        }
        #endregion

        #region Bottom Telemetry Bar
        private void BuildBottomBar(Transform canvas)
        {
            var bot = MakeRawRect("BottomBar", canvas, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, BottomBarH));
            bot.gameObject.AddComponent<Image>().color = HudSkin.BgBar;
            MakeSolid("TopRule", bot, HudSkin.BorderSubtle, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -1), Vector2.zero);

            var dotObj = new GameObject("LogDot");
            dotObj.transform.SetParent(bot, false);
            _logDotImg = dotObj.AddComponent<Image>();
            _logDotImg.sprite = HudSkin.Dot;
            _logDotImg.color = HudSkin.Emerald;
            _logDotImg.raycastTarget = false;
            var dotRt = dotObj.GetComponent<RectTransform>();
            dotRt.anchorMin = new Vector2(0, 0.5f);
            dotRt.anchorMax = new Vector2(0, 0.5f);
            dotRt.anchoredPosition = new Vector2(16, 0);
            dotRt.sizeDelta = new Vector2(8, 8);

            _txtLog = MakeText(bot, "", 12, HudSkin.TextBody, new Vector2(28, 0), new Vector2(730, 26), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));

            var keysRow = MakeRawRect("Keycaps", bot, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(490, 24));
            var hlg = keysRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleRight;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            BuildKeycapHint(keysRow, "Space", "소환", 84f);
            BuildKeycapHint(keysRow, "F", "변환", 62f);
            BuildKeycapHint(keysRow, "S", "판매", 62f);
            BuildKeycapHint(keysRow, "P", "일시정지", 78f);
        }

        private void BuildKeycapHint(Transform parent, string key, string action, float totalWidth)
        {
            var wrap = MakeRawRect($"Key_{key}", parent, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(totalWidth, 22));
            wrap.gameObject.AddComponent<LayoutElement>().preferredWidth = totalWidth;

            float kw = key.Length > 2 ? 46f : 22f;
            var cap = MakeCard("Cap", wrap, HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(0, 0.5f), Vector2.zero, new Vector2(kw, 18), false);
            cap.pivot = new Vector2(0, 0.5f);
            MakeText(cap, key, 10, HudSkin.GoldBright, Vector2.zero, new Vector2(kw, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            MakeText(wrap, action, 10, HudSkin.TextMuted, new Vector2(kw + 5f, 0), new Vector2(totalWidth - kw - 5f, 18), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));
        }
        #endregion

        #region Right Command Dock
        private void BuildRightDock(Transform canvas)
        {
            var dock = MakeRawRect("CommandDock", canvas, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-8, 0), new Vector2(DockWidth, 0));
            dock.offsetMin = new Vector2(-DockWidth - 8f, BottomBarH + 6f);
            dock.offsetMax = new Vector2(-8f, -TopBarH - 6f);

            var bg = dock.gameObject.AddComponent<Image>();
            bg.sprite = HudSkin.PanelFill;
            bg.type = Image.Type.Sliced;
            bg.color = HudSkin.BgPanel;
            HudSkin.AddBorder(dock, HudSkin.BorderDefault, false, true);

            BuildInspectorCard(dock);
            BuildTabStrip(dock);

            // Tab Content Container (occupies generous middle area!)
            var contentArea = MakeRawRect("TabContentArea", dock, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            contentArea.offsetMin = new Vector2(8, 62);
            contentArea.offsetMax = new Vector2(-8, -192);

            _tabPages[0] = BuildSummonTab(contentArea);
            _tabPages[1] = BuildRecipesTab(contentArea);
            _tabPages[2] = BuildGearTab(contentArea);
            _tabPages[3] = BuildBountyTab(contentArea);

            BuildQuickFooter(dock);
        }

        private void BuildInspectorCard(Transform dock)
        {
            var card = MakeCard("UnitInspector", dock, HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(DockWidth - 16f, 138f), true);
            card.pivot = new Vector2(0.5f, 1);
            _inspectorBorder = card.Find("FrameBorder").GetComponent<Image>();
            HudSkin.AddTopGloss(card, 0.06f, 0.35f);

            // Empty State
            _inspectorEmpty = MakeRawRect("EmptyState", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            MakeText(_inspectorEmpty.transform, "◈  선택된 유닛 없음", 13, HudSkin.TextMuted, new Vector2(0, 14), new Vector2(280, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            MakeText(_inspectorEmpty.transform, "보드 또는 보스룸의 유닛을 클릭하면\n사거리 · 스탯 · 장비 · 변환 메뉴가 표시됩니다.", 11, HudSkin.TextDim, new Vector2(0, -14), new Vector2(290, 38), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));

            // Filled State
            _inspectorFilled = MakeRawRect("FilledState", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;

            // Framed Portrait Box
            var pBox = MakeCard("PortraitBox", _inspectorFilled.transform, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0, 1), new Vector2(10, -10), new Vector2(68, 68), true);
            pBox.pivot = new Vector2(0, 1);
            _selPortraitBg = pBox.GetComponent<Image>();
            _selPortraitBorder = pBox.Find("FrameBorder").GetComponent<Image>();
            var pImgObj = new GameObject("Portrait");
            pImgObj.transform.SetParent(pBox, false);
            _selPortraitImg = pImgObj.AddComponent<Image>();
            _selPortraitImg.preserveAspect = true;
            var pRt = pImgObj.GetComponent<RectTransform>();
            pRt.anchorMin = Vector2.zero;
            pRt.anchorMax = Vector2.one;
            pRt.offsetMin = new Vector2(5, 5);
            pRt.offsetMax = new Vector2(-5, -5);

            var lockBadge = MakePill("LockBadge", pBox, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(1, 0), new Vector2(2, -2), new Vector2(20, 20));
            lockBadge.pivot = new Vector2(1, 0);
            MakeText(lockBadge, "🔒", 10, Color.white, Vector2.zero, new Vector2(20, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));
            _selLockBadge = lockBadge.gameObject;
            _selLockBadge.SetActive(false);

            // Header row: Tier pill + Name + Lock button
            var tierPill = MakePill("TierPill", _inspectorFilled.transform, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0, 1), new Vector2(86, -10), new Vector2(44, 18));
            tierPill.pivot = new Vector2(0, 1);
            _selTierPillBg = tierPill.GetComponent<Image>();
            _selTierPillTxt = MakeText(tierPill, "일반", 10, Color.white, Vector2.zero, new Vector2(44, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _selNameTxt = MakeText(_inspectorFilled.transform, "", 14, HudSkin.TextPrimary, new Vector2(135, -9), new Vector2(118, 20), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _selNameTxt.horizontalOverflow = HorizontalWrapMode.Overflow;

            var lockBtn = MakeStyledButton(_inspectorFilled.transform, "🔓 잠금", GameData.Hex("#28354d"), HudSkin.BorderDefault, new Vector2(60, 22), () => GameManager.Instance.ToggleSellLockSelected(), 10, FontStyle.Bold);
            var lockRt = lockBtn.GetComponent<RectTransform>();
            lockRt.anchorMin = new Vector2(1, 1);
            lockRt.anchorMax = new Vector2(1, 1);
            lockRt.pivot = new Vector2(1, 1);
            lockRt.anchoredPosition = new Vector2(-10, -8);
            _sellLockBtnObj = lockBtn.gameObject;
            _sellLockBtnImg = lockBtn.GetComponent<Image>();
            _txtSellLockBtn = lockBtn.GetComponentInChildren<Text>();

            // Secondary tag line (BossRoom / Gear count)
            _selTagTxt = MakeText(_inspectorFilled.transform, "", 10, HudSkin.Sky, new Vector2(86, -31), new Vector2(228, 14), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);

            // Stat chips row (ATK / SPD / RNG / KILL)
            var statsRow = MakeRawRect("StatsRow", _inspectorFilled.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(86, -48), new Vector2(228, 24));
            var shlg = statsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            shlg.spacing = 4f;
            shlg.childControlWidth = false;
            shlg.childControlHeight = false;
            shlg.childForceExpandWidth = false;
            shlg.childForceExpandHeight = false;

            _selStatAtk = MakeStatChip(statsRow, "공", HudSkin.GoldBright, 62f);
            _selStatSpd = MakeStatChip(statsRow, "속", HudSkin.Sky, 58f);
            _selStatRng = MakeStatChip(statsRow, "사", HudSkin.Emerald, 48f);
            _selStatKill = MakeStatChip(statsRow, "킬", GameData.Hex("#ff9eb3"), 48f);

            // Short description line
            _selDescTxt = MakeText(_inspectorFilled.transform, "", 10, HudSkin.TextBody, new Vector2(10, -80), new Vector2(304, 18), TextAnchor.MiddleLeft, new Vector2(0, 1));
            _selDescTxt.horizontalOverflow = HorizontalWrapMode.Wrap;

            // Action Buttons Row (Sell / Convert / Mine / BossRoom)
            var actRow = MakeRawRect("ActionRow", _inspectorFilled.transform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(-18, 30));
            var ahlg = actRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ahlg.spacing = 4f;
            ahlg.childControlWidth = true;
            ahlg.childControlHeight = true;
            ahlg.childForceExpandWidth = true;
            ahlg.childForceExpandHeight = true;

            var sellBtn = MakeStyledButton(actRow, "판매 (S)", HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(72, 30), () => GameManager.Instance.SellSelected(), 10, FontStyle.Bold, true);
            _sellBtnObj = sellBtn.gameObject;
            _txtSellBtn = sellBtn.GetComponentInChildren<Text>();

            var convertBtn = MakeStyledButton(actRow, "변환 (F)", HudSkin.SkyDark, HudSkin.Sky, new Vector2(78, 30), () => GameManager.Instance.ConvertSelected(), 10, FontStyle.Bold, true);
            _convertBtnObj = convertBtn.gameObject;
            _txtConvertBtn = convertBtn.GetComponentInChildren<Text>();

            var sendMineBtn = MakeStyledButton(actRow, "광산 (G)", GameData.Hex("#4a3614"), HudSkin.GoldBright, new Vector2(72, 30), () =>
            {
                if (MineManager.Instance != null && MineManager.Instance.IsInMine && MineManager.Instance.GetSelectedUnit() != null)
                    MineManager.Instance.RecallSelectedUnit();
                else
                    GameManager.Instance.SendSelectedToMine();
                Refresh();
            }, 10, FontStyle.Bold, true);
            _sendMineBtnObj = sendMineBtn.gameObject;
            _txtSendMineBtn = sendMineBtn.GetComponentInChildren<Text>();

            var sendBossBtn = MakeStyledButton(actRow, "보스 (B)", HudSkin.VioletDark, HudSkin.Violet, new Vector2(72, 30), () =>
            {
                if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom && BossRoomManager.Instance.GetSelectedUnit() != null)
                    BossRoomManager.Instance.RecallSelectedUnit();
                else
                    GameManager.Instance.SendSelectedToBossRoom();
                Refresh();
            }, 10, FontStyle.Bold, true);
            _sendBossBtnObj = sendBossBtn.gameObject;
            _txtSendBossBtn = sendBossBtn.GetComponentInChildren<Text>();

            _inspectorFilled.SetActive(false);
        }

        private Text MakeStatChip(Transform parent, string label, Color accent, float width)
        {
            var chip = MakeCard($"Chip_{label}", parent, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 0.5f), Vector2.zero, new Vector2(width, 22), false);
            chip.gameObject.AddComponent<LayoutElement>().preferredWidth = width;
            MakeText(chip, label, 9, HudSkin.TextDim, new Vector2(5, 0), new Vector2(14, 18), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            return MakeText(chip, "0", 10, accent, new Vector2(18, 0), new Vector2(width - 21, 18), TextAnchor.MiddleRight, new Vector2(0, 0.5f), FontStyle.Bold);
        }

        private void BuildTabStrip(Transform dock)
        {
            var strip = MakeRawRect("TabStrip", dock, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -152), new Vector2(DockWidth - 16f, 34f));
            var hlg = strip.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            string[] labels = { "소환·강화", "조합식", "장비", "현상금" };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var go = new GameObject($"Tab_{labels[i]}");
                go.transform.SetParent(strip, false);
                var img = go.AddComponent<Image>();
                img.sprite = HudSkin.PanelFill;
                img.type = Image.Type.Sliced;
                img.color = HudSkin.BgWell;
                HudSkin.AddBorder(go.transform, HudSkin.BorderSubtle, false);

                var btn = go.AddComponent<Button>();
                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                btn.onClick.AddListener(() =>
                {
                    SelectTab((DockTab)idx);
                    ClearEventSelection();
                });

                var ind = MakeSolid("ActiveBar", go.transform, HudSkin.GoldBright, new Vector2(0, 0), new Vector2(1, 0), new Vector2(6, 0), new Vector2(-6, 3)).gameObject;
                ind.SetActive(false);

                var txt = MakeText(go.transform, labels[i], 11, HudSkin.TextMuted, new Vector2(0, 1), new Vector2(72, 28), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                txt.raycastTarget = false;

                if (i == 1)
                {
                    var badge = MakePill("CraftBadge", go.transform, HudSkin.Emerald, HudSkin.Emerald, new Vector2(1, 1), new Vector2(-3, -3), new Vector2(18, 15));
                    badge.pivot = new Vector2(1, 1);
                    _recipeCountBadgeTxt = MakeText(badge, "0", 9, HudSkin.BgDeep, Vector2.zero, new Vector2(18, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                    _recipeCountBadgeObj = badge.gameObject;
                    _recipeCountBadgeObj.SetActive(false);
                }
                else if (i == 2)
                {
                    _gearTabSubTxt = MakeText(go.transform, "0/18", 8, HudSkin.TextDim, new Vector2(0, -10), new Vector2(64, 12), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                    txt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 4);
                }
                else if (i == 3)
                {
                    var dot = new GameObject("ReadyDot");
                    dot.transform.SetParent(go.transform, false);
                    var di = dot.AddComponent<Image>();
                    di.sprite = HudSkin.Dot;
                    di.color = HudSkin.Crimson;
                    di.raycastTarget = false;
                    var drt = dot.GetComponent<RectTransform>();
                    drt.anchorMin = new Vector2(1, 1);
                    drt.anchorMax = new Vector2(1, 1);
                    drt.anchoredPosition = new Vector2(-9, -9);
                    drt.sizeDelta = new Vector2(8, 8);
                    _bountyReadyDot = dot;
                    _bountyReadyDot.SetActive(false);
                }

                _tabBtns[i] = btn;
                _tabBgs[i] = img;
                _tabIndicators[i] = ind;
                _tabTexts[i] = txt;
            }
        }

        private void SelectTab(DockTab tab)
        {
            _activeTab = tab;
            for (int i = 0; i < 4; i++)
            {
                bool active = i == (int)tab;
                if (_tabPages[i] != null) _tabPages[i].SetActive(active);
                if (_tabBgs[i] != null) _tabBgs[i].color = active ? GameData.Hex("#1b2a47") : HudSkin.BgWell;
                if (_tabIndicators[i] != null) _tabIndicators[i].SetActive(active);
                if (_tabTexts[i] != null) _tabTexts[i].color = active ? HudSkin.GoldBright : HudSkin.TextMuted;
            }
            if (tab == DockTab.Gear) RefreshGearUI();
            if (tab == DockTab.Bounty) RefreshBountyUI();
            if (tab == DockTab.Recipes) RefreshRecipes();
        }

        private void BuildQuickFooter(Transform dock)
        {
            var footer = MakeRawRect("QuickFooter", dock, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(-16, 46));
            var hlg = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var summonBtn = MakeStyledButton(footer, "✦ 유닛 소환 (10G)", GameData.Hex("#e0981f"), HudSkin.GoldBright, new Vector2(DockWidth - 16f, 46), () => GameManager.Instance.SummonRandom(), 14, FontStyle.Bold, true);
            _txtFooterSummon = summonBtn.GetComponentInChildren<Text>();
            _txtFooterSummon.color = GameData.Hex("#1a1000");
        }
        #endregion

        #region Tab 0: Summon & Upgrade
        private GameObject BuildSummonTab(Transform parent)
        {
            var page = MakeRawRect("Page_Summon", parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            page.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);
            page.gameObject.AddComponent<RectMask2D>();
            var scroll = page.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 32f;

            var inner = MakeRawRect("SummonInner", page, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 444));
            scroll.content = inner;

            float y = -2f;
            MakeSectionHeader(inner, "고급 도박 소환", "젬 소모", y, HudSkin.Sky);
            y -= 20f;

            var gRow = MakeRawRect("GambleRow", inner, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(0, 66));
            var ghlg = gRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ghlg.spacing = 6f;
            ghlg.childControlWidth = true;
            ghlg.childControlHeight = true;
            ghlg.childForceExpandWidth = true;
            ghlg.childForceExpandHeight = true;

            BuildGambleCard(gRow, "희귀+ 도전", "1◆", GameData.TierBgColors[UnitTier.Rare], GameData.TierColors[UnitTier.Rare], () => GameManager.Instance.Gamble("rare"));
            BuildGambleCard(gRow, "영웅+ 도전", "2◆", GameData.TierBgColors[UnitTier.Epic], GameData.TierColors[UnitTier.Epic], () => GameManager.Instance.Gamble("epic"));
            BuildGambleCard(gRow, "전설 도전", "3◆", GameData.TierBgColors[UnitTier.Legend], GameData.TierColors[UnitTier.Legend], () => GameManager.Instance.Gamble("legend"));
            y -= 76f;

            MakeSectionHeader(inner, "선택 두루마리", $"판매가 ×{GameManager.ScrollPriceMult} · 직접 배치", y, HudSkin.GoldBright);
            y -= 20f;

            var sRow = MakeRawRect("ScrollRow", inner, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(0, 60));
            var shlg = sRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            shlg.spacing = 3f;
            shlg.childControlWidth = true;
            shlg.childControlHeight = true;
            shlg.childForceExpandWidth = true;
            shlg.childForceExpandHeight = true;

            UnitTier[] scrollTiers = { UnitTier.Common, UnitTier.Uncommon, UnitTier.Rare, UnitTier.Epic, UnitTier.Legend };
            foreach (var st in scrollTiers)
            {
                var tierCopy = st;
                BuildScrollCard(sRow, tierCopy, () => OpenScrollPicker(tierCopy));
            }
            y -= 70f;

            MakeSectionHeader(inner, "등급 강화", "공격력 +20% / Lv", y, HudSkin.GoldBright);
            y -= 20f;

            BuildUpgradeRow(inner, "일반 · 고급 · 희귀", GameData.TierColors[UnitTier.Rare], HudSkin.BgCard, HudSkin.BorderDefault, y,
                out _txtUpgCommonLv, out _txtUpgCommonBonus, out _txtUpgCommonCost, () => GameManager.Instance.Upgrade("common"));
            y -= 49f;
            BuildUpgradeRow(inner, "영웅 · 전설", GameData.TierColors[UnitTier.Epic], HudSkin.BgCard, GameData.Hex("#6d3a9e"), y,
                out _txtUpgEpicLv, out _txtUpgEpicBonus, out _txtUpgEpicCost, () => GameManager.Instance.Upgrade("epic"));
            y -= 49f;
            BuildUpgradeRow(inner, "신화 ~ 신성", GameData.TierColors[UnitTier.Mythic], GameData.Hex("#2a1324"), HudSkin.Crimson, y,
                out _txtUpgMythicLv, out _txtUpgMythicBonus, out _txtUpgMythicCost, () => GameManager.Instance.Upgrade("mythic"));
            y -= 54f;

            MakeSectionHeader(inner, "전투 브리핑", "실시간", y, HudSkin.Emerald);
            y -= 20f;

            var brief = MakeCard("BriefCard", inner, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(DockWidth - 16f, 64f), false);
            brief.pivot = new Vector2(0.5f, 1);
            _txtBriefDiff = MakeText(brief, "", 10, HudSkin.TextPrimary, new Vector2(10, -7), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtBriefBoss = MakeText(brief, "", 10, GameData.Hex("#f9a8d4"), new Vector2(10, -24), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
            _txtBriefGear = MakeText(brief, "", 10, HudSkin.TextMuted, new Vector2(10, -41), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));

            return page.gameObject;
        }

        private void BuildScrollCard(Transform parent, UnitTier tier, UnityEngine.Events.UnityAction onClick)
        {
            Color bg = GameData.TierBgColors[tier];
            Color accent = GameData.TierColors[tier];
            int cost = GameManager.GetScrollCost(tier);

            var go = new GameObject($"Scroll_{tier}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = HudSkin.PanelFill;
            img.type = Image.Type.Sliced;
            img.color = bg;
            HudSkin.AddTopGloss(go.transform, 0.14f, 0.4f);
            HudSkin.AddBorder(go.transform, accent, true);

            MakeText(go.transform, "두루마리", 7, HudSkin.TextDim, new Vector2(0, 16), new Vector2(56, 12), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
            MakeText(go.transform, GameData.TierNames[tier], 11, accent, new Vector2(0, 3), new Vector2(56, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

            var costPill = MakePill("Cost", go.transform, HudSkin.BgDeep, accent, new Vector2(0.5f, 0), new Vector2(0, 5), new Vector2(52, 16));
            costPill.pivot = new Vector2(0.5f, 0);
            MakeText(costPill, $"{cost}G", 9, HudSkin.GoldBright, Vector2.zero, new Vector2(52, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

            var btn = go.AddComponent<Button>();
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            btn.onClick.AddListener(() => { onClick?.Invoke(); ClearEventSelection(); });
        }

        private void BuildScrollPickerModal(Transform canvas)
        {
            _scrollModalObj = MakeRawRect("ScrollPickerModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dimImg = _scrollModalObj.AddComponent<Image>();
            dimImg.color = new Color(0.02f, 0.03f, 0.06f, 0.78f);
            var dimBtn = _scrollModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(() => _scrollModalObj.SetActive(false));

            var card = MakeCard("Modal", _scrollModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460, 420), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);
            // Swallow clicks on the modal body so clicking blank area inside won't close it
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            _scrollModalTitle = MakeText(card, "선택 두루마리", 15, HudSkin.GoldBright, new Vector2(0, -16), new Vector2(420, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, "원하는 유닛을 선택하면 빈 칸에 즉시 배치됩니다.", 10, HudSkin.TextMuted, new Vector2(0, -42), new Vector2(420, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            var scrollObj = MakeRawRect("PickerScroll", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(16, 56);
            scrollObj.offsetMax = new Vector2(-16, -66);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.45f);
            scrollObj.gameObject.AddComponent<RectMask2D>();
            var sr = scrollObj.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 32f;

            var content = MakeRawRect("Content", scrollObj, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = content;
            _scrollModalList = content;

            var closeBtn = MakeStyledButton(card, "닫기 (ESC)", HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(140, 34), () => _scrollModalObj.SetActive(false), 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14));

            _scrollModalObj.SetActive(false);
        }

        private void OpenScrollPicker(UnitTier tier)
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Mode != GameMode.Playing) return;
            if (!gm.IsScrollUnlocked(tier)) return;
            if (_scrollModalObj == null || _scrollModalList == null) return;

            int cost = GameManager.GetScrollCost(tier);
            Color tc = GameData.TierColors[tier];
            _scrollModalTitle.text = $"{GameData.TierNames[tier]} 선택 두루마리 ({cost}G)";
            _scrollModalTitle.color = tc;

            for (int i = _scrollModalList.childCount - 1; i >= 0; i--)
                Destroy(_scrollModalList.GetChild(i).gameObject);

            if (GameData.UnitsByTier.TryGetValue(tier, out var list))
            {
                foreach (var unitId in list)
                {
                    if (!GameData.Units.TryGetValue(unitId, out var def)) continue;
                    var idCopy = unitId;

                    var row = MakeCard($"Pick_{unitId}", _scrollModalList, GameData.TierBgColors[tier], new Color(tc.r, tc.g, tc.b, 0.65f), new Vector2(0, 1), Vector2.zero, new Vector2(0, 62), false);
                    var le = row.gameObject.AddComponent<LayoutElement>();
                    le.preferredHeight = 62f;
                    le.minHeight = 62f;

                    var iconBox = MakeCard("IconBox", row, HudSkin.BgWell, tc, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(46, 46), false);
                    iconBox.pivot = new Vector2(0, 0.5f);
                    var iconGo = new GameObject("Icon");
                    iconGo.transform.SetParent(iconBox, false);
                    var iconImg = iconGo.AddComponent<Image>();
                    iconImg.sprite = PixelSpriteGenerator.GetUnitSprite(unitId);
                    iconImg.preserveAspect = true;
                    var irt = iconGo.GetComponent<RectTransform>();
                    irt.anchorMin = Vector2.zero;
                    irt.anchorMax = Vector2.one;
                    irt.offsetMin = new Vector2(3, 3);
                    irt.offsetMax = new Vector2(-3, -3);

                    MakeText(row, def.Name, 13, tc, new Vector2(62, -7), new Vector2(240, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    MakeText(row, $"공 {def.Damage:0} · 속 {def.FireRate:0.00} · 사 {def.Range:0.0}", 10, HudSkin.TextPrimary, new Vector2(62, -26), new Vector2(250, 15), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    MakeText(row, def.Description, 9, HudSkin.TextMuted, new Vector2(62, -42), new Vector2(255, 14), TextAnchor.MiddleLeft, new Vector2(0, 1));

                    var buyBtn = MakeStyledButton(row, $"배치 ({cost}G)", HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(88, 34), () =>
                    {
                        GameManager.Instance.BuyScrollAndSpawn(idCopy);
                        _scrollModalObj.SetActive(false);
                        Refresh();
                    }, 10, FontStyle.Bold, true);
                    SetAnchorPos(buyBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-8, 0));
                    buyBtn.interactable = gm.Gold >= cost;
                }
            }

            _scrollModalObj.SetActive(true);
            _scrollModalObj.transform.SetAsLastSibling();
        }

        private void BuildEscMenuModal(Transform canvas)
        {
            _escMenuObj = MakeRawRect("EscMenuModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dim = _escMenuObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.06f, 0.78f);
            var dimBtn = _escMenuObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(CloseEscMenu);

            var card = MakeCard("Modal", _escMenuObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 364), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            MakeText(card, "MENU", 20, HudSkin.GoldBright, new Vector2(0, -20), new Vector2(280, 28), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, "게임이 일시정지되었습니다.", 11, HudSkin.TextMuted, new Vector2(0, -50), new Vector2(280, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            var resumeBtn = MakeStyledButton(card, "▶ 계속하기 (ESC)", HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(250, 42), CloseEscMenu, 13, FontStyle.Bold, true);
            SetAnchorPos(resumeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -86));

            var codexBtn = MakeStyledButton(card, "📖 유닛 도감", HudSkin.SkyDark, HudSkin.Sky, new Vector2(250, 42), OpenCodexModal, 13, FontStyle.Bold, true);
            SetAnchorPos(codexBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -138));

            // 3-way Screen Shake toggle row (진동 ON / 진동 감소 / 진동 OFF)
            var shakeDefs = new (ScreenShakeMode mode, string label)[]
            {
                (ScreenShakeMode.On, "진동 ON"),
                (ScreenShakeMode.Reduced, "진동 감소"),
                (ScreenShakeMode.Off, "진동 OFF"),
            };
            const float bw = 79f;
            const float bgap = 6.5f;
            float startX = -(bw + bgap);
            for (int i = 0; i < 3; i++)
            {
                var def = shakeDefs[i];
                var sBtn = MakeStyledButton(card, def.label, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(bw, 36), () =>
                {
                    GameManager.Instance?.SetShakeMode(def.mode);
                    RefreshEscShakeButtons();
                }, 11, FontStyle.Bold);
                SetAnchorPos(sBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(startX + i * (bw + bgap), -194));
                var imgs = sBtn.GetComponentsInChildren<Image>(true);
                Image borderImg = imgs.Length > 1 ? imgs[1] : null;
                _shakeBtns[i] = (def.mode, sBtn.GetComponent<Image>(), borderImg, sBtn.GetComponentInChildren<Text>());
            }

            // 3-way Effect toggle row (이펙트 ON / 이펙트 감소 / 이펙트 OFF)
            var effectDefs = new (EffectMode mode, string label)[]
            {
                (EffectMode.On, "이펙트 ON"),
                (EffectMode.Reduced, "이펙트 감소"),
                (EffectMode.Off, "이펙트 OFF"),
            };
            for (int i = 0; i < 3; i++)
            {
                var def = effectDefs[i];
                var eBtn = MakeStyledButton(card, def.label, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(bw, 36), () =>
                {
                    GameManager.Instance?.SetEffectMode(def.mode);
                    RefreshEscEffectButtons();
                }, 10, FontStyle.Bold);
                SetAnchorPos(eBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(startX + i * (bw + bgap), -240));
                var eImgs = eBtn.GetComponentsInChildren<Image>(true);
                Image eBorderImg = eImgs.Length > 1 ? eImgs[1] : null;
                _effectBtns[i] = (def.mode, eBtn.GetComponent<Image>(), eBorderImg, eBtn.GetComponentInChildren<Text>());
            }

            var titleBtn = MakeStyledButton(card, "⌂ 메뉴로 돌아가기", HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(250, 42), () =>
            {
                _escPausedByMenu = false;
                _escMenuObj.SetActive(false);
                if (_codexModalObj != null) _codexModalObj.SetActive(false);
                GameManager.Instance?.ReturnToTitle();
            }, 13, FontStyle.Bold, true);
            SetAnchorPos(titleBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -290));

            _escMenuObj.SetActive(false);
        }

        private void RefreshEscShakeButtons()
        {
            var cur = GameManager.Instance != null ? GameManager.Instance.ShakeMode : ScreenShakeMode.On;
            for (int i = 0; i < _shakeBtns.Length; i++)
            {
                var (mode, bg, border, txt) = _shakeBtns[i];
                if (bg == null) continue;
                bool active = mode == cur;
                Color actBg = mode == ScreenShakeMode.On ? HudSkin.EmeraldDark : (mode == ScreenShakeMode.Reduced ? HudSkin.GoldDark : HudSkin.CrimsonDark);
                Color actFg = mode == ScreenShakeMode.On ? HudSkin.Emerald : (mode == ScreenShakeMode.Reduced ? HudSkin.GoldBright : HudSkin.Crimson);
                bg.color = active ? actBg : HudSkin.BgWell;
                if (border != null) border.color = active ? actFg : HudSkin.BorderSubtle;
                if (txt != null) txt.color = active ? actFg : HudSkin.TextMuted;
            }
        }

        private void RefreshEscEffectButtons()
        {
            var cur = GameManager.Instance != null ? GameManager.Instance.EffectMode : EffectMode.On;
            for (int i = 0; i < _effectBtns.Length; i++)
            {
                var (mode, bg, border, txt) = _effectBtns[i];
                if (bg == null) continue;
                bool active = mode == cur;
                Color actBg = mode == EffectMode.On ? HudSkin.EmeraldDark : (mode == EffectMode.Reduced ? HudSkin.GoldDark : HudSkin.CrimsonDark);
                Color actFg = mode == EffectMode.On ? HudSkin.Emerald : (mode == EffectMode.Reduced ? HudSkin.GoldBright : HudSkin.Crimson);
                bg.color = active ? actBg : HudSkin.BgWell;
                if (border != null) border.color = active ? actFg : HudSkin.BorderSubtle;
                if (txt != null) txt.color = active ? actFg : HudSkin.TextMuted;
            }
        }

        private void OpenEscMenu()
        {
            var gm = GameManager.Instance;
            if (gm == null || _escMenuObj == null) return;
            if (gm.Mode == GameMode.Playing)
            {
                _escPausedByMenu = true;
                gm.SetPaused(true);
            }
            else
            {
                _escPausedByMenu = false;
            }
            RefreshEscShakeButtons();
            RefreshEscEffectButtons();
            _escMenuObj.SetActive(true);
            _escMenuObj.transform.SetAsLastSibling();
        }

        private void CloseEscMenu()
        {
            if (_escMenuObj != null) _escMenuObj.SetActive(false);
            if (_codexModalObj != null) _codexModalObj.SetActive(false);
            if (_escPausedByMenu)
            {
                _escPausedByMenu = false;
                GameManager.Instance?.SetPaused(false);
            }
        }

        private void BuildCodexModal(Transform canvas)
        {
            _codexModalObj = MakeRawRect("CodexModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dim = _codexModalObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.06f, 0.84f);
            var dimBtn = _codexModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(CloseCodexModal);

            var card = MakeCard("Modal", _codexModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780, 540), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 18f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            MakeText(card, "📖 유닛 도감", 19, HudSkin.GoldBright, new Vector2(20, -14), new Vector2(260, 28), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _codexCountTxt = MakeText(card, "", 11, HudSkin.TextMuted, new Vector2(-20, -18), new Vector2(180, 22), TextAnchor.MiddleRight, new Vector2(1, 1), FontStyle.Bold);

            // Tier filter chips (2 clean rows: All + 5 | 6)
            _codexFilterBtns.Clear();
            UnitTier?[] filterList =
            {
                null,
                UnitTier.Common, UnitTier.Uncommon, UnitTier.Rare, UnitTier.Epic, UnitTier.Legend,
                UnitTier.Mythic, UnitTier.Transcendent, UnitTier.Immortal, UnitTier.Eternal, UnitTier.Mystic, UnitTier.Divine
            };
            for (int r = 0; r < 2; r++)
            {
                var fRow = MakeRawRect($"CodexFilterRow_{r}", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, r == 0 ? -48 : -78), new Vector2(-32, 24));
                var fhlg = fRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                fhlg.spacing = 4f;
                fhlg.childControlWidth = true;
                fhlg.childControlHeight = true;
                fhlg.childForceExpandWidth = true;
                fhlg.childForceExpandHeight = true;

                int start = r == 0 ? 0 : 6;
                int end = r == 0 ? 6 : filterList.Length;
                for (int i = start; i < end; i++)
                {
                    var tierOpt = filterList[i];
                    string label = tierOpt.HasValue ? GameData.TierNames[tierOpt.Value] : "전체";
                    Color accent = tierOpt.HasValue ? GameData.TierColors[tierOpt.Value] : HudSkin.GoldBright;
                    var fBtn = MakeStyledButton(fRow, label, HudSkin.BgWell, accent, new Vector2(80, 24), () =>
                    {
                        _codexFilterTier = tierOpt;
                        RefreshCodexList();
                    }, 10, FontStyle.Bold);
                    var fBg = fBtn.GetComponent<Image>();
                    var fBorder = fBtn.transform.Find("FrameBorder").GetComponent<Image>();
                    var fTxt = fBtn.GetComponentInChildren<Text>();
                    _codexFilterBtns.Add((tierOpt, fBg, fBorder, fTxt));
                }
            }

            // Scrollable unit list
            var scrollObj = MakeRawRect("CodexScroll", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(16, 54);
            scrollObj.offsetMax = new Vector2(-16, -110);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.50f);
            scrollObj.gameObject.AddComponent<RectMask2D>();
            var sr = scrollObj.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 36f;

            var content = MakeRawRect("Content", scrollObj, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = content;
            _codexList = content;

            var closeBtn = MakeStyledButton(card, "닫기 (ESC)", HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(150, 34), CloseCodexModal, 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12));

            _codexModalObj.SetActive(false);
        }

        private void OpenCodexModal()
        {
            if (_codexModalObj == null) return;
            _codexFilterTier = null;
            RefreshCodexList();
            _codexModalObj.SetActive(true);
            _codexModalObj.transform.SetAsLastSibling();
        }

        private void CloseCodexModal()
        {
            if (_codexModalObj != null) _codexModalObj.SetActive(false);
        }

        private void RefreshCodexList()
        {
            var gm = GameManager.Instance;
            if (_codexList == null) return;

            foreach (var (tierOpt, bg, border, txt) in _codexFilterBtns)
            {
                bool active = tierOpt == _codexFilterTier;
                Color accent = tierOpt.HasValue ? GameData.TierColors[tierOpt.Value] : HudSkin.GoldBright;
                bg.color = active ? Color.Lerp(HudSkin.BgWell, accent, 0.28f) : HudSkin.BgWell;
                border.color = active ? accent : HudSkin.BorderSubtle;
                txt.color = active ? Color.white : accent;
            }

            for (int i = _codexList.childCount - 1; i >= 0; i--)
                Destroy(_codexList.GetChild(i).gameObject);

            var recipeByResult = new Dictionary<string, MythicRecipe>();
            foreach (var r in GameData.MythicRecipes)
                recipeByResult[r.ResultId] = r;

            int shown = 0;
            foreach (var tierKv in GameData.UnitsByTier)
            {
                if (_codexFilterTier.HasValue && tierKv.Key != _codexFilterTier.Value) continue;
                Color tc = GameData.TierColors[tierKv.Key];
                Color tbg = GameData.TierBgColors[tierKv.Key];
                string tName = GameData.TierNames[tierKv.Key];

                foreach (var unitId in tierKv.Value)
                {
                    if (!GameData.Units.TryGetValue(unitId, out var def)) continue;
                    shown++;
                    bool hasRecipe = recipeByResult.TryGetValue(unitId, out var rec);
                    float rowH = hasRecipe ? 74f : 58f;

                    var row = MakeCard($"Codex_{unitId}", _codexList, tbg, new Color(tc.r, tc.g, tc.b, 0.58f), new Vector2(0, 1), Vector2.zero, new Vector2(0, rowH), false);
                    var le = row.gameObject.AddComponent<LayoutElement>();
                    le.preferredHeight = rowH;
                    le.minHeight = rowH;

                    MakeSolid("Stripe", row, tc, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 5), new Vector2(5, -5));

                    var iconBox = MakeCard("IconBox", row, HudSkin.BgWell, tc, new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(46, 46), false);
                    iconBox.pivot = new Vector2(0, 0.5f);
                    var iconGo = new GameObject("Icon");
                    iconGo.transform.SetParent(iconBox, false);
                    var iconImg = iconGo.AddComponent<Image>();
                    iconImg.sprite = PixelSpriteGenerator.GetUnitSprite(unitId);
                    iconImg.preserveAspect = true;
                    var irt = iconGo.GetComponent<RectTransform>();
                    irt.anchorMin = Vector2.zero;
                    irt.anchorMax = Vector2.one;
                    irt.offsetMin = new Vector2(3, 3);
                    irt.offsetMax = new Vector2(-3, -3);

                    string extra = "";
                    if (def.MultiCount > 1) extra += $" · {def.MultiCount}대상";
                    if (def.ChainCount > 0) extra += $" · {def.ChainCount}연쇄";
                    if (def.SplashRadius > 0f) extra += $" · 광역 {def.SplashRadius:0.0}";
                    if (def.SlowAmount > 0f) extra += $" · 둔화 {Mathf.RoundToInt(def.SlowAmount * 100f)}%";

                    MakeText(row, $"[{tName}] {def.Name}", 13, tc, new Vector2(68, -6), new Vector2(320, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    MakeText(row, $"공 {def.Damage:0} · 속 {def.FireRate:0.00} · 사 {def.Range:0.0} · 치 {Mathf.RoundToInt(def.CritChance * 100f)}%{extra}",
                        10, HudSkin.TextPrimary, new Vector2(-12, -7), new Vector2(380, 17), TextAnchor.MiddleRight, new Vector2(1, 1));
                    MakeText(row, def.Description, 10, HudSkin.TextBody, new Vector2(68, -28), new Vector2(650, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));

                    if (hasRecipe)
                    {
                        var parts = new List<string>();
                        for (int mi = 0; mi < rec.MaterialIds.Length; mi++)
                        {
                            bool rev = gm == null || gm.IsRecipeSlotRevealed(rec, mi);
                            parts.Add(rev ? GameData.Units[rec.MaterialIds[mi]].Name : "???");
                        }
                        Color recCol = (rec.HiddenRevealCost >= 1000 && rec.HasHiddenMaterials) ? HudSkin.GoldBright : HudSkin.TextMuted;
                        MakeText(row, $"조합: {string.Join(" + ", parts)}", 9, recCol, new Vector2(68, -49), new Vector2(650, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    }
                }
            }

            if (_codexCountTxt != null)
                _codexCountTxt.text = $"표시 {shown}종 / 전체 {GameData.Units.Count}종";
        }

        private void BuildGambleCard(Transform parent, string title, string cost, Color bg, Color accent, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject($"Gamble_{title}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = HudSkin.PanelFill;
            img.type = Image.Type.Sliced;
            img.color = bg;
            HudSkin.AddTopGloss(go.transform, 0.14f, 0.4f);
            HudSkin.AddBorder(go.transform, accent, true);

            // Top accent bar
            MakeSolid("TopBar", go.transform, accent, new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -5), new Vector2(-8, -2));

            MakeText(go.transform, "◆", 13, accent, new Vector2(0, 16), new Vector2(70, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
            MakeText(go.transform, title, 11, HudSkin.TextPrimary, new Vector2(0, -1), new Vector2(92, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

            var costPill = MakePill("Cost", go.transform, HudSkin.BgDeep, accent, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(52, 18));
            costPill.pivot = new Vector2(0.5f, 0);
            MakeText(costPill, cost, 10, HudSkin.Sky, Vector2.zero, new Vector2(52, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

            var btn = go.AddComponent<Button>();
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            btn.onClick.AddListener(() => { onClick?.Invoke(); ClearEventSelection(); });
        }

        private void BuildUpgradeRow(Transform parent, string label, Color accent, Color bg, Color border, float y, out Text lvTxt, out Text bonusTxt, out Text costTxt, UnityEngine.Events.UnityAction onClick)
        {
            var row = MakeCard($"Upg_{label}", parent, bg, border, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(DockWidth - 16f, 44f), false);
            row.pivot = new Vector2(0.5f, 1);

            MakeSolid("Stripe", row, accent, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 5), new Vector2(6, -5));
            MakeText(row, label, 12, HudSkin.TextPrimary, new Vector2(14, 8), new Vector2(170, 16), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);

            var lvPill = MakePill("LvPill", row, HudSkin.BgDeep, accent, new Vector2(0, 0.5f), new Vector2(14, -9), new Vector2(46, 16));
            lvPill.pivot = new Vector2(0, 0.5f);
            lvTxt = MakeText(lvPill, "Lv.1", 10, accent, Vector2.zero, new Vector2(46, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            bonusTxt = MakeText(row, "공격력 +0%", 10, HudSkin.TextMuted, new Vector2(66, -9), new Vector2(115, 15), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));

            var btn = MakeStyledButton(row, "20G", GameData.Hex("#203252"), accent, new Vector2(86, 30), onClick, 12, FontStyle.Bold, true);
            var brt = btn.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(1, 0.5f);
            brt.anchorMax = new Vector2(1, 0.5f);
            brt.pivot = new Vector2(1, 0.5f);
            brt.anchoredPosition = new Vector2(-8, 0);
            costTxt = btn.GetComponentInChildren<Text>();
        }
        #endregion

        #region Tab 1: Recipes
        private GameObject BuildRecipesTab(Transform parent)
        {
            var page = MakeRawRect("Page_Recipes", parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            // Filter bar: [선택 유닛] [가능만 (N)] [전체] [검색]
            var fBar = MakeRawRect("FilterBar", page, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 26));
            var selBtn = MakeStyledButton(fBar, "선택 유닛", HudSkin.BgCardHover, HudSkin.GoldBright, new Vector2(66, 22), () =>
            {
                _recipeFilter = RecipeFilterMode.Selected;
                _recipeSearchQuery = "";
                if (_recipeSearchInput != null) _recipeSearchInput.text = "";
                if (_recipeSearchClearObj != null) _recipeSearchClearObj.SetActive(false);
                if (_recipeContent != null) _recipeContent.anchoredPosition = new Vector2(_recipeContent.anchoredPosition.x, 0f);
                RefreshRecipes();
            }, 9, FontStyle.Bold);
            SetAnchorPos(selBtn.GetComponent<RectTransform>(), new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero);
            _filterSelBg = selBtn.GetComponent<Image>();
            _filterSelTxt = selBtn.GetComponentInChildren<Text>();

            var readyBtn = MakeStyledButton(fBar, "가능만 (0)", HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(72, 22), () =>
            {
                _recipeFilter = RecipeFilterMode.Ready;
                if (_recipeContent != null) _recipeContent.anchoredPosition = new Vector2(_recipeContent.anchoredPosition.x, 0f);
                RefreshRecipes();
            }, 9, FontStyle.Bold);
            SetAnchorPos(readyBtn.GetComponent<RectTransform>(), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(70, 0));
            _filterReadyBg = readyBtn.GetComponent<Image>();
            _filterReadyTxt = readyBtn.GetComponentInChildren<Text>();

            var allBtn = MakeStyledButton(fBar, "전체", HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(44, 22), () =>
            {
                _recipeFilter = RecipeFilterMode.All;
                if (_recipeContent != null) _recipeContent.anchoredPosition = new Vector2(_recipeContent.anchoredPosition.x, 0f);
                RefreshRecipes();
            }, 9, FontStyle.Bold);
            SetAnchorPos(allBtn.GetComponent<RectTransform>(), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(146, 0));
            _filterAllBg = allBtn.GetComponent<Image>();
            _filterAllTxt = allBtn.GetComponentInChildren<Text>();

            // Live search InputField right of [전체]
            var searchBox = MakeCard("SearchBox", fBar, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0, 0.5f), Vector2.zero, new Vector2(0, 22), false);
            searchBox.anchorMin = new Vector2(0, 0.5f);
            searchBox.anchorMax = new Vector2(1, 0.5f);
            searchBox.pivot = new Vector2(0.5f, 0.5f);
            searchBox.offsetMin = new Vector2(194, -11);
            searchBox.offsetMax = new Vector2(0, 11);

            var sText = MakeText(searchBox, "", 9, HudSkin.TextPrimary, Vector2.zero, Vector2.zero, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), FontStyle.Normal);
            sText.supportRichText = false;
            var sTextRt = sText.GetComponent<RectTransform>();
            sTextRt.anchorMin = Vector2.zero;
            sTextRt.anchorMax = Vector2.one;
            sTextRt.offsetMin = new Vector2(6, 0);
            sTextRt.offsetMax = new Vector2(-18, 0);

            var sPh = MakeText(searchBox, "🔍 검색", 9, HudSkin.TextDim, Vector2.zero, Vector2.zero, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), FontStyle.Normal);
            var sPhRt = sPh.GetComponent<RectTransform>();
            sPhRt.anchorMin = Vector2.zero;
            sPhRt.anchorMax = Vector2.one;
            sPhRt.offsetMin = new Vector2(6, 0);
            sPhRt.offsetMax = new Vector2(-18, 0);

            _recipeSearchInput = searchBox.gameObject.AddComponent<InputField>();
            _recipeSearchInput.textComponent = sText;
            _recipeSearchInput.placeholder = sPh;
            _recipeSearchInput.characterLimit = 24;
            _recipeSearchInput.onValueChanged.AddListener(val =>
            {
                _recipeSearchQuery = val ?? "";
                if (!string.IsNullOrEmpty(_recipeSearchQuery) && _recipeFilter == RecipeFilterMode.Selected)
                    _recipeFilter = RecipeFilterMode.All;
                if (_recipeSearchClearObj != null)
                    _recipeSearchClearObj.SetActive(!string.IsNullOrEmpty(_recipeSearchQuery));
                RefreshRecipes();
            });

            var clearObj = new GameObject("ClearSearchBtn");
            clearObj.transform.SetParent(searchBox, false);
            var clearImg = clearObj.AddComponent<Image>();
            clearImg.color = new Color(0f, 0f, 0f, 0f);
            var clearBtn = clearObj.AddComponent<Button>();
            clearBtn.transition = Selectable.Transition.None;
            clearBtn.onClick.AddListener(() =>
            {
                _recipeSearchQuery = "";
                if (_recipeSearchInput != null) _recipeSearchInput.text = "";
                clearObj.SetActive(false);
                ClearEventSelection();
                RefreshRecipes();
            });
            var clearRt = clearObj.GetComponent<RectTransform>();
            clearRt.anchorMin = new Vector2(1, 0);
            clearRt.anchorMax = new Vector2(1, 1);
            clearRt.pivot = new Vector2(1, 0.5f);
            clearRt.sizeDelta = new Vector2(18, 0);
            clearRt.anchoredPosition = Vector2.zero;
            MakeText(clearObj.transform, "✕", 10, HudSkin.TextMuted, Vector2.zero, new Vector2(18, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _recipeSearchClearObj = clearObj;
            _recipeSearchClearObj.SetActive(false);

            // Context strip showing active selected unit / mode
            var ctxBar = MakeCard("RecipeContextBar", page, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 1), new Vector2(0, -38), new Vector2(0, 20), false);
            ctxBar.anchorMin = new Vector2(0, 1);
            ctxBar.anchorMax = new Vector2(1, 1);
            ctxBar.pivot = new Vector2(0.5f, 1);
            ctxBar.offsetMin = new Vector2(0, -48);
            ctxBar.offsetMax = new Vector2(0, -28);
            _recipeContextTxt = MakeText(ctxBar, "유닛을 선택하면 상위 조합식이 표시됩니다.", 9, HudSkin.TextMuted, Vector2.zero, Vector2.zero, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            var ctxRt = _recipeContextTxt.GetComponent<RectTransform>();
            ctxRt.anchorMin = Vector2.zero;
            ctxRt.anchorMax = Vector2.one;
            ctxRt.offsetMin = new Vector2(8, 0);
            ctxRt.offsetMax = new Vector2(-8, 0);

            // ScrollRect
            var content = BuildScrollArea(page, "RecipeScroll", 0f, -52f);
            _recipeContent = content as RectTransform;

            _recipeEmptyObj = new GameObject("RecipeEmptyHint");
            _recipeEmptyObj.transform.SetParent(content, false);
            var emptyLe = _recipeEmptyObj.AddComponent<LayoutElement>();
            emptyLe.preferredHeight = 120f;
            emptyLe.minHeight = 120f;
            _recipeEmptyTxt = MakeText(_recipeEmptyObj.transform, "", 10, HudSkin.TextMuted, Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));
            var emptyTxtRt = _recipeEmptyTxt.GetComponent<RectTransform>();
            emptyTxtRt.anchorMin = Vector2.zero;
            emptyTxtRt.anchorMax = Vector2.one;
            emptyTxtRt.offsetMin = new Vector2(12, 8);
            emptyTxtRt.offsetMax = new Vector2(-12, -8);
            _recipeEmptyTxt.lineSpacing = 1.25f;
            _recipeEmptyObj.SetActive(false);

            _recipeWidgets.Clear();
            foreach (var rec in GameData.MythicRecipes)
            {
                bool twoRows = rec.MaterialIds.Length > 4;
                float cardH = twoRows ? 72f : 56f;
                var rDef = GameData.Units[rec.ResultId];
                var rColor = GameData.TierColors[rDef.Tier];
                var rBg = GameData.TierBgColors[rDef.Tier];
                var rTier = GameData.TierNames[rDef.Tier];

                var card = MakeCard($"Rec_{rec.ResultId}", content, HudSkin.BgCard, new Color(rColor.r, rColor.g, rColor.b, 0.42f), new Vector2(0, 1), Vector2.zero, new Vector2(0, cardH), false);
                var cardBgImg = card.GetComponent<Image>();
                var cardBorderImg = card.transform.Find("FrameBorder").GetComponent<Image>();
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = cardH;
                le.minHeight = cardH;

                // Result Unit Portrait (click to toggle recipe target checkmark on main field!)
                var pBox = MakeCard("IconBox", card, rBg, rColor, new Vector2(0, 0.5f), new Vector2(5, 0), new Vector2(38, 38), false);
                pBox.pivot = new Vector2(0, 0.5f);
                var pBorder = pBox.transform.Find("FrameBorder").GetComponent<Image>();
                var pObj = new GameObject("Sprite");
                pObj.transform.SetParent(pBox, false);
                var pImg = pObj.AddComponent<Image>();
                pImg.sprite = PixelSpriteGenerator.GetUnitSprite(rec.ResultId);
                pImg.preserveAspect = true;
                pImg.raycastTarget = false;
                var prt = pObj.GetComponent<RectTransform>();
                prt.anchorMin = Vector2.zero;
                prt.anchorMax = Vector2.one;
                prt.offsetMin = new Vector2(2, 2);
                prt.offsetMax = new Vector2(-2, -2);

                var targetChk = MakePill("TargetCheck", pBox, HudSkin.Emerald, Color.white, new Vector2(1, 1), new Vector2(5, 5), new Vector2(22, 15));
                targetChk.pivot = new Vector2(1, 1);
                var chkBg = targetChk.GetComponent<Image>();
                var chkTxt = MakeText(targetChk, "✓", 9, Color.white, Vector2.zero, new Vector2(22, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                chkTxt.raycastTarget = false;
                targetChk.gameObject.SetActive(false);

                var recTargetCopy = rec;
                var pBtn = pBox.gameObject.AddComponent<Button>();
                var pNav = pBtn.navigation;
                pNav.mode = Navigation.Mode.None;
                pBtn.navigation = pNav;
                pBtn.onClick.AddListener(() => { GameManager.Instance?.ToggleTargetRecipe(recTargetCopy.ResultId); ClearEventSelection(); });

                // Tier pill + Result Name
                string baseTitle = $"[{rTier}] {rDef.Name}";
                var titleTxt = MakeText(card, baseTitle, 11, rColor, new Vector2(49, -5), new Vector2(214, 17), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);

                // Materials rows
                int matFontSize = rec.MaterialIds.Length >= 6 ? 8 : (rec.MaterialIds.Length >= 4 ? 9 : 10);
                int rowSplit = twoRows ? 4 : rec.MaterialIds.Length;
                int numRows = twoRows ? 2 : 1;
                var matWidgets = new List<(int matIdx, string matId, Text label, GameObject underline, Image bg, Button revealBtn)>();

                for (int rowIdx = 0; rowIdx < numRows; rowIdx++)
                {
                    var rowObj = MakeRawRect($"MatsRow_{rowIdx}", card, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(49, rowIdx == 0 ? -25 : -46), new Vector2(218, 17));
                    var hlg = rowObj.gameObject.AddComponent<HorizontalLayoutGroup>();
                    hlg.spacing = rec.MaterialIds.Length >= 4 ? 1f : 2f;
                    hlg.childAlignment = TextAnchor.MiddleLeft;
                    hlg.childControlWidth = true;
                    hlg.childControlHeight = false;
                    hlg.childForceExpandWidth = false;
                    hlg.childForceExpandHeight = false;

                    int start = rowIdx == 0 ? 0 : rowSplit;
                    int end = rowIdx == 0 ? rowSplit : rec.MaterialIds.Length;
                    for (int mi = start; mi < end; mi++)
                    {
                        if (mi > start)
                        {
                            var plusObj = new GameObject("Plus");
                            plusObj.transform.SetParent(rowObj, false);
                            var plusTxt = plusObj.AddComponent<Text>();
                            plusTxt.font = _font;
                            plusTxt.text = "+";
                            plusTxt.fontSize = matFontSize;
                            plusTxt.color = HudSkin.TextDim;
                            plusTxt.alignment = TextAnchor.MiddleCenter;
                            plusTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                            plusObj.GetComponent<RectTransform>().sizeDelta = new Vector2(6, 15);
                        }

                        string matId = rec.MaterialIds[mi];
                        bool isHidden = rec.IsHiddenIndex(mi);
                        var mDef = GameData.Units[matId];

                        var itemObj = new GameObject(isHidden ? $"Mat_hidden_{mi}" : $"Mat_{matId}");
                        itemObj.transform.SetParent(rowObj, false);
                        var itemBg = itemObj.AddComponent<Image>();
                        itemBg.sprite = HudSkin.PillFill;
                        itemBg.type = Image.Type.Sliced;
                        itemBg.color = isHidden
                            ? (rec.HiddenRevealCost >= 1000 ? new Color(0.45f, 0.32f, 0.05f, 0.65f) : new Color(0.22f, 0.27f, 0.36f, 0.65f))
                            : new Color(0f, 0f, 0f, 0f);
                        itemBg.raycastTarget = isHidden;
                        itemObj.GetComponent<RectTransform>().sizeDelta = new Vector2(36, 16);
                        var hlgItem = itemObj.AddComponent<HorizontalLayoutGroup>();
                        hlgItem.padding = isHidden ? new RectOffset(4, 4, 0, 0) : new RectOffset(0, 0, 0, 0);
                        hlgItem.childControlWidth = true;
                        hlgItem.childControlHeight = true;

                        var labelObj = new GameObject("Lbl");
                        labelObj.transform.SetParent(itemObj.transform, false);
                        var itemTxt = labelObj.AddComponent<Text>();
                        itemTxt.font = _font;
                        itemTxt.text = isHidden ? "???" : mDef.Name;
                        itemTxt.fontSize = matFontSize;
                        itemTxt.fontStyle = isHidden ? FontStyle.Bold : FontStyle.Normal;
                        Color hiddenCol = rec.HiddenRevealCost >= 1000 ? HudSkin.GoldBright : GameData.Hex("#94a3b8");
                        itemTxt.color = isHidden ? hiddenCol : GameData.TierColors[mDef.Tier];
                        itemTxt.alignment = TextAnchor.MiddleCenter;
                        itemTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                        itemTxt.raycastTarget = false;

                        var lineObj = new GameObject("Underline");
                        lineObj.transform.SetParent(labelObj.transform, false);
                        var lineImg = lineObj.AddComponent<Image>();
                        lineImg.color = GameData.Hex("#f1f5f9");
                        lineImg.raycastTarget = false;
                        var lineRt = lineObj.GetComponent<RectTransform>();
                        lineRt.anchorMin = new Vector2(0, 0);
                        lineRt.anchorMax = new Vector2(1, 0);
                        lineRt.pivot = new Vector2(0.5f, 0);
                        lineRt.anchoredPosition = new Vector2(0, 1f);
                        lineRt.sizeDelta = new Vector2(0, 1.5f);
                        lineObj.SetActive(false);

                        Button revealBtn = null;
                        var recForClick = rec;
                        int miForClick = mi;
                        string matIdForClick = matId;
                        revealBtn = itemObj.AddComponent<Button>();
                        revealBtn.targetGraphic = itemBg;
                        var nav = revealBtn.navigation;
                        nav.mode = Navigation.Mode.None;
                        revealBtn.navigation = nav;
                        revealBtn.onClick.AddListener(() =>
                        {
                            var gmClick = GameManager.Instance;
                            if (gmClick == null) return;
                            if (!gmClick.IsRecipeSlotRevealed(recForClick, miForClick))
                            {
                                gmClick.RevealHiddenMaterial(recForClick, miForClick);
                            }
                            else if (!lineObj.activeSelf && GameData.Units.TryGetValue(matIdForClick, out var matDef) && gmClick.IsScrollUnlocked(matDef.Tier))
                            {
                                gmClick.BuyScrollAndSpawn(matIdForClick);
                            }
                            ClearEventSelection();
                        });

                        matWidgets.Add((mi, matId, itemTxt, lineObj, itemBg, revealBtn));
                    }
                }

                var recCopy = rec;
                var craftBtn = MakeStyledButton(card, "조합!", HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(44, 34), () => GameManager.Instance.CraftMythic(recCopy), 10, FontStyle.Bold, true);
                var cRt = craftBtn.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(1, 0.5f);
                cRt.anchorMax = new Vector2(1, 0.5f);
                cRt.pivot = new Vector2(1, 0.5f);
                cRt.anchoredPosition = new Vector2(-5, 0);

                _recipeWidgets.Add(new RecipeWidget
                {
                    Recipe = rec,
                    CardObj = card.gameObject,
                    CardBg = cardBgImg,
                    CardBorder = cardBorderImg,
                    BaseCardBg = cardBgImg.color,
                    BaseCardBorder = cardBorderImg.color,
                    PortraitBorder = pBorder,
                    TargetCheckObj = targetChk.gameObject,
                    TargetCheckBg = chkBg,
                    TargetCheckTxt = chkTxt,
                    TitleTxt = titleTxt,
                    BaseTitle = baseTitle,
                    Mats = matWidgets,
                    CraftBtn = craftBtn,
                    CraftBg = craftBtn.GetComponent<Image>(),
                    CraftBorder = craftBtn.transform.Find("FrameBorder").GetComponent<Image>(),
                    CraftTxt = craftBtn.GetComponentInChildren<Text>()
                });
            }

            return page.gameObject;
        }
        #endregion

        #region Tab 2: Gear
        private GameObject BuildGearTab(Transform parent)
        {
            var page = MakeRawRect("Page_Gear", parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            float y = -2f;
            var rollBtn = MakeStyledButton(page, $"✦ 일반 ({GearSystem.RollCostGold}G)", GameData.Hex("#8f5d14"), HudSkin.GoldBright, new Vector2(114, 34), () => GameManager.Instance.RollGear(), 11, FontStyle.Bold, true);
            SetAnchorPos(rollBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, y));

            var premBtn = MakeStyledButton(page, $"★ 고급 ({GearSystem.PremiumRollCostGold}G)", GameData.Hex("#6d28d9"), GameData.Hex("#f0abfc"), new Vector2(124, 34), () => GameManager.Instance.RollPremiumGear(), 11, FontStyle.Bold, true);
            SetAnchorPos(premBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(118, y));

            var countPill = MakeCard("InvCount", page, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(1, 1), new Vector2(0, y), new Vector2(72, 34), false);
            countPill.pivot = new Vector2(1, 1);
            _txtGearInvCount = MakeText(countPill, "0 / 18", 11, HudSkin.TextPrimary, Vector2.zero, new Vector2(72, 34), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            y -= 42f;

            _txtGearUnitTitle = MakeText(page, "상단에서 유닛을 선택하세요.", 11, HudSkin.GoldBright, new Vector2(2, y), new Vector2(316, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            y -= 22f;

            var eqObj = MakeRawRect("EquippedList", page, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(0, 134));
            var eqVlg = eqObj.gameObject.AddComponent<VerticalLayoutGroup>();
            eqVlg.spacing = 4f;
            eqVlg.childControlWidth = true;
            eqVlg.childControlHeight = false;
            eqVlg.childForceExpandWidth = true;
            eqVlg.childForceExpandHeight = false;
            _gearEquipContainer = eqObj;
            y -= 140f;

            MakeSectionHeader(page, "보유 장비", "최대 18칸", y, HudSkin.TextBody);
            y -= 20f;

            _gearInvContainer = BuildScrollArea(page, "GearScroll", 0f, y);
            return page.gameObject;
        }
        #endregion

        #region Tab 3: Bounty
        private GameObject BuildBountyTab(Transform parent)
        {
            var page = MakeRawRect("Page_Bounty", parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            var warn = MakeCard("WarnCard", page, GameData.Hex("#2e101c"), HudSkin.Crimson, new Vector2(0.5f, 1), new Vector2(0, -2), new Vector2(DockWidth - 16f, 28f), false);
            warn.pivot = new Vector2(0.5f, 1);
            MakeText(warn, "⚠ 1분 내 미처치 시 보유 골드 50% 감소!", 10, GameData.Hex("#ffb4c2"), Vector2.zero, new Vector2(308, 26), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            var content = BuildScrollArea(page, "BountyScroll", 0f, -36f);

            _bountyWidgets.Clear();
            foreach (var b in BountySystem.Targets)
            {
                var card = MakeCard($"Bounty_{b.Id}", content, HudSkin.BgCard, new Color(b.Accent.r, b.Accent.g, b.Accent.b, 0.5f), new Vector2(0, 1), Vector2.zero, new Vector2(0, 74), false);
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 74f;
                le.minHeight = 74f;

                MakeSolid("AccentStripe", card, b.Accent, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 6), new Vector2(5, -6));

                var iconBox = MakeCard("IconBox", card, HudSkin.BgWell, b.Accent, new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(48, 48), false);
                iconBox.pivot = new Vector2(0, 0.5f);
                var iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(iconBox, false);
                var iconImg = iconObj.AddComponent<Image>();
                iconImg.sprite = PixelSpriteGenerator.GetEnemySprite(b.SpriteId);
                iconImg.preserveAspect = true;
                var irt = iconObj.GetComponent<RectTransform>();
                irt.anchorMin = Vector2.zero;
                irt.anchorMax = Vector2.one;
                irt.offsetMin = new Vector2(3, 3);
                irt.offsetMax = new Vector2(-3, -3);

                MakeText(card, b.Name, 12, b.Accent, new Vector2(68, -8), new Vector2(166, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                var infoTxt = MakeText(card, "", 10, HudSkin.TextBody, new Vector2(68, -28), new Vector2(168, 28), TextAnchor.UpperLeft, new Vector2(0, 1));

                // Cooldown progress bar at bottom of card
                var cdTrack = MakeRawRect("CdTrack", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, Vector2.zero);
                cdTrack.offsetMin = new Vector2(68, 6);
                cdTrack.offsetMax = new Vector2(-78, 11);
                cdTrack.gameObject.AddComponent<Image>().color = HudSkin.BgWell;
                var cdFill = MakeRawRect("CdFill", cdTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
                cdFill.gameObject.AddComponent<Image>().color = b.Accent;

                var bCopy = b;
                var btn = MakeStyledButton(card, "수배!", HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(64, 34), () =>
                {
                    GameManager.Instance.SummonBounty(bCopy);
                    RefreshBountyUI();
                }, 11, FontStyle.Bold, true);
                var brt = btn.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(1, 1);
                brt.anchorMax = new Vector2(1, 1);
                brt.pivot = new Vector2(1, 1);
                brt.anchoredPosition = new Vector2(-8, -7);

                var autoBtn = MakeStyledButton(card, "자동 OFF", HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(64, 22), () =>
                {
                    BountySystem.ToggleAuto(bCopy.Id);
                    RefreshBountyUI();
                }, 9, FontStyle.Bold);
                var art = autoBtn.GetComponent<RectTransform>();
                art.anchorMin = new Vector2(1, 0);
                art.anchorMax = new Vector2(1, 0);
                art.pivot = new Vector2(1, 0);
                art.anchoredPosition = new Vector2(-8, 6);

                _bountyWidgets.Add((b, infoTxt, btn.GetComponentInChildren<Text>(), btn, btn.GetComponent<Image>(), cdFill, autoBtn, autoBtn.GetComponent<Image>(), autoBtn.GetComponentInChildren<Text>()));
            }

            return page.gameObject;
        }
        #endregion

        #region Boss Room Overlay Bar
        private void BuildBossRoomBar(Transform canvas)
        {
            var panel = MakeCard("BossRoomPanel", canvas, new Color(0.08f, 0.04f, 0.10f, 0.95f), HudSkin.Crimson, new Vector2(0.5f, 0), new Vector2(-170, BottomBarH + 16f), new Vector2(640, 86), false);
            panel.pivot = new Vector2(0.5f, 0);
            HudSkin.AddBorder(panel, HudSkin.BorderGold, false, true);
            HudSkin.AddOrnateCorners(panel, HudSkin.GoldBright, 14f, 3f);
            _bossPanelObj = panel.gameObject;

            var pBox = MakeCard("BossPortraitBox", panel, HudSkin.BgWell, HudSkin.Crimson, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(58, 58), true);
            pBox.pivot = new Vector2(0, 0.5f);
            _bossPortraitBg = pBox.GetComponent<Image>();
            _bossPortraitBorder = pBox.Find("FrameBorder").GetComponent<Image>();
            var bpObj = new GameObject("Portrait");
            bpObj.transform.SetParent(pBox, false);
            _bossPortraitImg = bpObj.AddComponent<Image>();
            _bossPortraitImg.preserveAspect = true;
            var bprt = bpObj.GetComponent<RectTransform>();
            bprt.anchorMin = Vector2.zero;
            bprt.anchorMax = Vector2.one;
            bprt.offsetMin = new Vector2(4, 4);
            bprt.offsetMax = new Vector2(-4, -4);

            var stagePill = MakePill("StagePill", panel, HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(0, 1), new Vector2(84, -12), new Vector2(78, 20));
            stagePill.pivot = new Vector2(0, 1);
            _txtBossStage = MakeText(stagePill, "STAGE 1/20", 9, Color.white, Vector2.zero, new Vector2(78, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtBossName = MakeText(panel, "킹 슬라임", 15, HudSkin.GoldBright, new Vector2(170, -10), new Vector2(200, 22), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtBossReward = MakeText(panel, "+45G  +1◆", 11, HudSkin.Emerald, new Vector2(360, -11), new Vector2(140, 20), TextAnchor.MiddleRight, new Vector2(0, 1), FontStyle.Bold);

            // Real layered HP bar
            var hpTrack = MakeCard("HpTrack", panel, HudSkin.BgDeep, HudSkin.BorderDefault, new Vector2(0, 0.5f), new Vector2(84, -4), new Vector2(416, 22), false);
            hpTrack.pivot = new Vector2(0, 0.5f);
            _bossHpFillRt = MakeRawRect("HpFill", hpTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _bossHpFillImg = _bossHpFillRt.gameObject.AddComponent<Image>();
            _bossHpFillImg.sprite = HudSkin.GradientBar;
            _bossHpFillImg.color = HudSkin.Crimson;
            HudSkin.AddTopGloss(_bossHpFillRt, 0.25f, 0.45f);
            _txtBossHpCenter = MakeText(hpTrack, "500 / 500 (100%)", 11, Color.white, Vector2.zero, new Vector2(416, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtBossAssigned = MakeText(panel, "배치 0/8", 10, HudSkin.Sky, new Vector2(84, 10), new Vector2(120, 16), TextAnchor.MiddleLeft, new Vector2(0, 0), FontStyle.Bold);
            _txtBossStatus = MakeText(panel, "유닛을 보스룸으로 보내세요", 10, HudSkin.TextMuted, new Vector2(190, 10), new Vector2(300, 16), TextAnchor.MiddleRight, new Vector2(0, 0));

            var recallBtn = MakeStyledButton(panel, "전원 복귀", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(114, 48), () => BossRoomManager.Instance?.RecallAllUnits(), 12, FontStyle.Bold, true);
            SetAnchorPos(recallBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0));

            _bossPanelObj.SetActive(false);
        }

        private void BuildMineBar(Transform canvas)
        {
            var panel = MakeCard("MinePanel", canvas, new Color(0.06f, 0.07f, 0.11f, 0.95f), HudSkin.GoldBright, new Vector2(0.5f, 0), new Vector2(-170, BottomBarH + 16f), new Vector2(640, 86), false);
            panel.pivot = new Vector2(0.5f, 0);
            HudSkin.AddBorder(panel, HudSkin.BorderGold, false, true);
            HudSkin.AddOrnateCorners(panel, HudSkin.GoldBright, 14f, 3f);
            _minePanelObj = panel.gameObject;

            var pBox = MakeCard("OrePortraitBox", panel, HudSkin.BgWell, HudSkin.GoldBright, new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(58, 58), true);
            pBox.pivot = new Vector2(0, 0.5f);
            _minePortraitBg = pBox.GetComponent<Image>();
            _minePortraitBorder = pBox.Find("FrameBorder").GetComponent<Image>();
            var opObj = new GameObject("Portrait");
            opObj.transform.SetParent(pBox, false);
            _minePortraitImg = opObj.AddComponent<Image>();
            _minePortraitImg.preserveAspect = true;
            var oprt = opObj.GetComponent<RectTransform>();
            oprt.anchorMin = Vector2.zero;
            oprt.anchorMax = Vector2.one;
            oprt.offsetMin = new Vector2(4, 4);
            oprt.offsetMax = new Vector2(-4, -4);

            var stagePill = MakePill("StagePill", panel, GameData.Hex("#423012"), HudSkin.GoldBright, new Vector2(0, 1), new Vector2(84, -12), new Vector2(82, 20));
            stagePill.pivot = new Vector2(0, 1);
            _txtMineStage = MakeText(stagePill, "광산 1/100", 9, HudSkin.GoldBright, Vector2.zero, new Vector2(82, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtMineName = MakeText(panel, "철광석 Lv.1", 15, HudSkin.GoldBright, new Vector2(174, -10), new Vector2(200, 22), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtMineReward = MakeText(panel, "+12G", 11, HudSkin.Emerald, new Vector2(360, -11), new Vector2(130, 20), TextAnchor.MiddleRight, new Vector2(0, 1), FontStyle.Bold);

            var hpTrack = MakeCard("OreHpTrack", panel, HudSkin.BgDeep, HudSkin.BorderDefault, new Vector2(0, 0.5f), new Vector2(84, -4), new Vector2(416, 22), false);
            hpTrack.pivot = new Vector2(0, 0.5f);
            _mineHpFillRt = MakeRawRect("HpFill", hpTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _mineHpFillImg = _mineHpFillRt.gameObject.AddComponent<Image>();
            _mineHpFillImg.sprite = HudSkin.GradientBar;
            _mineHpFillImg.color = HudSkin.GoldBright;
            HudSkin.AddTopGloss(_mineHpFillRt, 0.25f, 0.45f);
            _txtMineHpCenter = MakeText(hpTrack, "220 / 220 (100%)", 11, Color.white, Vector2.zero, new Vector2(416, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtMineAssigned = MakeText(panel, "광부 0/6", 10, HudSkin.GoldBright, new Vector2(84, 10), new Vector2(110, 16), TextAnchor.MiddleLeft, new Vector2(0, 0), FontStyle.Bold);
            _txtMineStatus = MakeText(panel, "유닛을 선택해 [광산 (G)]으로 보내세요", 10, HudSkin.TextMuted, new Vector2(190, 10), new Vector2(300, 16), TextAnchor.MiddleRight, new Vector2(0, 0));

            var recallBtn = MakeStyledButton(panel, "전원 복귀", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(114, 48), () => MineManager.Instance?.RecallAllUnits(), 12, FontStyle.Bold, true);
            SetAnchorPos(recallBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0));

            _minePanelObj.SetActive(false);
        }
        #endregion

        #region Banner & Overlay Modal
        private void BuildBanner(Transform canvas)
        {
            var banner = MakeCard("Banner", canvas, new Color(0.05f, 0.08f, 0.14f, 0.94f), HudSkin.BorderGold, new Vector2(0.5f, 1), new Vector2(-170, -72), new Vector2(460, 44), false);
            banner.pivot = new Vector2(0.5f, 1);
            HudSkin.AddBorder(banner, HudSkin.GoldBright, false, true);
            MakeSolid("TopAccent", banner, HudSkin.GoldBright, new Vector2(0.15f, 1), new Vector2(0.85f, 1), new Vector2(0, -2), Vector2.zero);
            MakeSolid("BotAccent", banner, HudSkin.GoldBright, new Vector2(0.15f, 0), new Vector2(0.85f, 0), Vector2.zero, new Vector2(0, 2));
            _txtBanner = MakeText(banner, "", 17, HudSkin.GoldBright, Vector2.zero, new Vector2(440, 38), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _bannerObj = banner.gameObject;
            _bannerObj.SetActive(false);
        }

        private void BuildOverlayModal(Transform canvas)
        {
            _overlayObj = MakeRawRect("Overlay", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            _overlayObj.AddComponent<Image>().color = HudSkin.BgOverlay;

            var modal = MakeCard("Modal", _overlayObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780, 404), false);
            HudSkin.AddBorder(modal, HudSkin.BorderGold, false, true);
            HudSkin.AddOrnateCorners(modal, HudSkin.GoldBright, 22f, 5f);
            HudSkin.AddTopGloss(modal, 0.05f, 0.25f);

            var emblem = MakePill("TitleEmblem", modal, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(180, 22));
            emblem.pivot = new Vector2(0.5f, 1);
            MakeText(emblem, "✦ RANDOM DEFENSE RPG ✦", 9, HudSkin.GoldBright, Vector2.zero, new Vector2(180, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _overlayTitle = MakeText(modal, "PIXELGEARED DEFENSE", 32, HudSkin.GoldBright, new Vector2(0, -52), new Vector2(680, 44), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeSolid("TitleRule", modal, new Color(HudSkin.BorderGold.r, HudSkin.BorderGold.g, HudSkin.BorderGold.b, 0.55f), new Vector2(0.18f, 1), new Vector2(0.82f, 1), new Vector2(0, -104), new Vector2(0, -102));

            _overlayDesc = MakeText(modal, "원하는 난이도(1단계 20W ~ 10단계 110W)를 선택해 즉시 출격하세요!\n높은 단계일수록 시작 골드·젬과 처치 보상이 크게 증가합니다.", 13, HudSkin.TextBody, new Vector2(0, -114), new Vector2(660, 48), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            // 10 Difficulty Cards (5 top + 5 bottom, symmetrical grid)
            var diffs = GameManager.Difficulties;
            const int colsInRow = 5;
            for (int i = 0; i < diffs.Length; i++)
            {
                var d = diffs[i];
                int row = i / colsInRow;
                int col = i % colsInRow;
                float bw = 136f;
                float bh = 82f;
                float gapX = 10f;
                float totalW = colsInRow * bw + (colsInRow - 1) * gapX;
                float x = -totalW * 0.5f + col * (bw + gapX) + bw * 0.5f;
                float btnY = row == 0 ? 124f : 30f;
                int idxCopy = i;

                var cardGo = new GameObject($"Diff_{d.Name}");
                cardGo.transform.SetParent(modal, false);
                var cardImg = cardGo.AddComponent<Image>();
                cardImg.sprite = HudSkin.PanelFill;
                cardImg.type = Image.Type.Sliced;
                cardImg.color = Color.Lerp(HudSkin.BgCard, d.ButtonBg, 0.45f);
                HudSkin.AddTopGloss(cardGo.transform, 0.14f, 0.4f);
                HudSkin.AddBorder(cardGo.transform, d.Color, true);

                MakeSolid("Stripe", cardGo.transform, d.Color, new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -5), new Vector2(-8, -2));

                var cr = cardGo.GetComponent<RectTransform>();
                cr.anchorMin = new Vector2(0.5f, 0);
                cr.anchorMax = new Vector2(0.5f, 0);
                cr.pivot = new Vector2(0.5f, 0);
                cr.anchoredPosition = new Vector2(x, btnY);
                cr.sizeDelta = new Vector2(bw, bh);

                MakeText(cardGo.transform, $"{i + 1}단계", 9, new Color(d.Color.r, d.Color.g, d.Color.b, 0.92f), new Vector2(0, 25), new Vector2(126, 14), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
                MakeText(cardGo.transform, d.Name, 14, Color.white, new Vector2(0, 8), new Vector2(126, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
                MakeText(cardGo.transform, $"{d.MaxWaves}웨이브 · 체력 x{d.HpMult:0.#}", 10, d.Color, new Vector2(0, -11), new Vector2(126, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
                MakeText(cardGo.transform, $"시작 {d.StartGold}G · {d.StartGem}◆", 10, HudSkin.TextBody, new Vector2(0, -27), new Vector2(126, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f)).raycastTarget = false;

                var btn = cardGo.AddComponent<Button>();
                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                btn.onClick.AddListener(() => { GameManager.Instance.StartGame(idxCopy); ClearEventSelection(); });
            }
        }

        private void BuildDevCodeModal(Transform canvas)
        {
            _devModalObj = MakeRawRect("DevCodeModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            _devModalObj.AddComponent<Image>().color = new Color(0.02f, 0.03f, 0.06f, 0.78f);

            var card = MakeCard("Modal", _devModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 200), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);

            MakeText(card, "⚙ 개발자 테스트 모드", 16, HudSkin.GoldBright, new Vector2(0, -18), new Vector2(320, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, "활성화하려면 개발자 코드를 입력하세요.", 11, HudSkin.TextMuted, new Vector2(0, -46), new Vector2(320, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            // Input field box
            var inputBox = MakeCard("InputBox", card, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -76), new Vector2(280, 36), false);
            inputBox.pivot = new Vector2(0.5f, 1);

            var inputText = MakeText(inputBox, "", 15, Color.white, Vector2.zero, new Vector2(260, 32), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            inputText.supportRichText = false;
            var placeholder = MakeText(inputBox, "개발자 코드 입력...", 13, HudSkin.TextDim, Vector2.zero, new Vector2(260, 32), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));

            _devCodeInput = inputBox.gameObject.AddComponent<InputField>();
            _devCodeInput.textComponent = inputText;
            _devCodeInput.placeholder = placeholder;
            _devCodeInput.contentType = InputField.ContentType.Password;
            _devCodeInput.characterLimit = 16;
            _devCodeInput.onEndEdit.AddListener(val =>
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    SubmitDevCode();
            });

            _devCodeError = MakeText(card, "", 11, HudSkin.Crimson, new Vector2(0, -118), new Vector2(300, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);

            var confirmBtn = MakeStyledButton(card, "확인", HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(134, 34), SubmitDevCode, 12, FontStyle.Bold, true);
            SetAnchorPos(confirmBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-73, 18));

            var cancelBtn = MakeStyledButton(card, "취소 (Esc)", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(134, 34), () => GameManager.Instance?.CloseDevModal(), 12, FontStyle.Bold);
            SetAnchorPos(cancelBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(73, 18));

            _devModalObj.SetActive(false);
        }

        private void OnDevModalToggled(bool open)
        {
            if (_devModalObj == null) return;
            _devModalObj.SetActive(open);
            if (open)
            {
                _devCodeInput.text = "";
                _devCodeError.text = "";
                _devCodeInput.Select();
                _devCodeInput.ActivateInputField();
            }
            else
            {
                ClearEventSelection();
            }
        }

        private void SubmitDevCode()
        {
            if (GameManager.Instance == null || _devCodeInput == null) return;
            bool ok = GameManager.Instance.TryActivateTestMode(_devCodeInput.text);
            if (!ok)
            {
                _devCodeError.text = "개발자 코드가 일치하지 않습니다!";
                _devCodeInput.text = "";
                _devCodeInput.Select();
                _devCodeInput.ActivateInputField();
            }
        }
        #endregion

        #region Refresh Methods
        private void Refresh()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            var curDiff = gm.CurrentDifficulty;
            if (_testModeBadgeObj != null) _testModeBadgeObj.SetActive(gm.TestMode);
            _txtDiffBadge.text = curDiff.ShortTag;
            _txtDiffBadge.color = curDiff.Color;
            _diffBadgeBorder.color = curDiff.Color;
            _diffBadgeBg.color = Color.Lerp(HudSkin.BgWell, curDiff.Color, 0.16f);

            _txtGold.text = HudSkin.FormatCompact(gm.Gold);
            _txtGem.text = HudSkin.FormatCompact(gm.Gem);
            _txtWave.text = $"W {gm.Wave}/{gm.CurrentMaxWaves}";
            _txtWave.color = curDiff.Color;
            _txtTimer.text = $"{Mathf.Max(0, Mathf.CeilToInt(gm.WaveTimer))}s";
            _txtMobs.text = $"{gm.Enemies.Count}/{GameData.MaxMonsters}";

            _txtLog.text = gm.StatusLog;
            _logDotImg.color = gm.Mode == GameMode.Paused ? HudSkin.GoldBright : (gm.Mode == GameMode.Playing ? HudSkin.Emerald : HudSkin.Sky);

            _txtFooterSummon.text = $"✦ 유닛 소환 ({gm.GetSummonCost()}G)";

            // Upgrades
            _txtUpgCommonLv.text = $"Lv.{gm.UpgradeCommonLv}";
            _txtUpgCommonBonus.text = $"공격력 +{(gm.UpgradeCommonLv - 1) * 20}%";
            _txtUpgCommonCost.text = $"{gm.GetUpgradeCost("common")}G";

            _txtUpgEpicLv.text = $"Lv.{gm.UpgradeEpicLv}";
            _txtUpgEpicBonus.text = $"공격력 +{(gm.UpgradeEpicLv - 1) * 20}%";
            _txtUpgEpicCost.text = $"{gm.GetUpgradeCost("epic")}G";

            _txtUpgMythicLv.text = $"Lv.{gm.UpgradeMythicLv}";
            _txtUpgMythicBonus.text = $"공격력 +{(gm.UpgradeMythicLv - 1) * 20}%";
            _txtUpgMythicCost.text = $"{gm.GetUpgradeCost("mythic")}◆";

            // Briefing card
            var br = BossRoomManager.Instance;
            _txtBriefDiff.text = $"난이도: {gm.DifficultyIndex + 1}단계 · {curDiff.Name} ({gm.CurrentMaxWaves}W · 적 HP x{curDiff.HpMult:0.#})";
            _txtBriefDiff.color = curDiff.Color;
            if (br != null)
            {
                _txtBriefBoss.text = br.AllBossesCleared
                    ? $"보스룸: 전 단계 정복 완료! ({br.MaxStages}/{br.MaxStages})"
                    : $"보스룸: {br.CurrentStage + 1}/{br.MaxStages}단계 · 배치 {br.GetAssignedUnitCount()}/{BossRoomManager.MaxRoomSlots}";
            }
            _txtBriefGear.text = $"보유 장비: {GearSystem.Inventory.Count}/{GearSystem.MaxInventory}칸 · 보상 배율 x{curDiff.RewardMult:0.#}";

            if (_gearTabSubTxt != null)
                _gearTabSubTxt.text = $"{GearSystem.Inventory.Count}/{GearSystem.MaxInventory}";

            _txtSpeed.text = $"{gm.GameSpeed}x";
            _txtSpeed.color = gm.GameSpeed switch
            {
                2 => GameData.Hex("#38bdf8"),
                3 => GameData.Hex("#fde047"),
                4 => GameData.Hex("#fb923c"),
                _ => HudSkin.TextPrimary,
            };
            _txtPause.text = gm.Mode == GameMode.Paused ? "▶" : "⏸";
            _txtSound.text = (RetroAudio.Instance != null && RetroAudio.Instance.Muted) ? "🔇" : "🔊";

            RefreshInspector(gm);
            RefreshRecipes();
            if (_activeTab == DockTab.Gear) RefreshGearUI();
            if (_activeTab == DockTab.Bounty) RefreshBountyUI();
            UpdateBountyReadyDot();

            bool showOverlay = gm.Mode == GameMode.Title || gm.Mode == GameMode.Win || gm.Mode == GameMode.Lose;
            _overlayObj.SetActive(showOverlay);
            if (gm.Mode == GameMode.Win)
            {
                _overlayTitle.text = $"{gm.DifficultyIndex + 1}단계 {gm.DifficultyName} ({gm.CurrentMaxWaves}W) 클리어!";
                _overlayDesc.text = $"웨이브 {gm.CurrentMaxWaves}를 모두 막아냈습니다! (최종 {HudSkin.FormatCompact(gm.Gold)}G · {HudSkin.FormatCompact(gm.Gem)}◆)\n다른 단계에 바로 도전하세요!";
            }
            else if (gm.Mode == GameMode.Lose)
            {
                _overlayTitle.text = $"게임 오버 ({gm.DifficultyIndex + 1}단계 {gm.DifficultyName})";
                _overlayDesc.text = $"웨이브 종료 시 몬스터가 {GameData.MaxMonsters}마리 이상이었습니다. (도달 {gm.Wave}/{gm.CurrentMaxWaves}W)\n난이도를 선택해 다시 도전하세요!";
            }
            else if (gm.Mode == GameMode.Title)
            {
                _overlayTitle.text = "PIXELGEARED DEFENSE";
                _overlayDesc.text = "원하는 난이도(1단계 20W ~ 10단계 110W)를 선택해 즉시 출격하세요!\n높은 단계일수록 시작 골드·젬과 처치 보상이 크게 증가합니다.";
            }
        }

        private void RefreshInspector(GameManager gm)
        {
            var brSelected = (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom)
                ? BossRoomManager.Instance.GetSelectedUnit()
                : null;
            var mineSelected = (brSelected == null && MineManager.Instance != null && MineManager.Instance.IsInMine)
                ? MineManager.Instance.GetSelectedUnit()
                : null;
            UnitActor unit = brSelected ?? mineSelected ?? (gm.SelectedIndex >= 0 ? gm.Units[gm.SelectedIndex] : null);
            bool inBoss = brSelected != null;
            bool inMine = mineSelected != null;

            if (unit == null)
            {
                _inspectorEmpty.SetActive(true);
                _inspectorFilled.SetActive(false);
                _inspectorBorder.color = HudSkin.BorderDefault;
                return;
            }

            _inspectorEmpty.SetActive(false);
            _inspectorFilled.SetActive(true);

            var tc = GameData.TierColors[unit.Def.Tier];
            var tbg = GameData.TierBgColors[unit.Def.Tier];
            _inspectorBorder.color = tc;
            _selPortraitBg.color = tbg;
            _selPortraitBorder.color = tc;
            _selPortraitImg.sprite = PixelSpriteGenerator.GetUnitSprite(unit.UnitId);
            _selLockBadge.SetActive(unit.IsSellLocked);

            _selTierPillBg.color = tbg;
            _selTierPillTxt.text = GameData.TierNames[unit.Def.Tier];
            _selTierPillTxt.color = tc;
            _selNameTxt.text = unit.Def.Name;
            _selNameTxt.color = HudSkin.TextPrimary;

            int eqC = unit.GetEquippedCount();
            string locTag = inBoss ? "보스룸 배치 중" : (inMine ? "광산 채굴 중" : "메인 필드 배치 중");
            string eqTag = eqC > 0 ? $"  ·  장비 {eqC}/3" : "  ·  장비 없음";
            string buffTag = (unit.SovereignBuffLevel >= 2 ? "  ·  🔥성염군주버프" : (unit.SovereignBuffLevel == 1 ? "  ·  👑제왕버프" : ""))
                + (unit.CantorBuffLevel >= 6 ? "  ·  ♕겨울과꿈의아리아" : (unit.CantorBuffLevel == 5 ? "  ·  ♛성가영빙아리아" : (unit.CantorBuffLevel == 4 ? "  ·  ✦절대영도아리아" : (unit.CantorBuffLevel == 3 ? "  ·  ✧영빙성가" : (unit.CantorBuffLevel == 2 ? "  ·  ❄성녀찬가" : (unit.CantorBuffLevel == 1 ? "  ·  ♪찬가버프" : ""))))));
            string lockTag = unit.IsSellLocked ? "  ·  🔒판매잠김" : "";
            string targetTag = (unit.TargetMarkKind > 0 && !string.IsNullOrEmpty(unit.TargetMarkReason))
                ? $"  ·  ✓{unit.TargetMarkReason}" : "";
            _selTagTxt.text = $"{locTag}{eqTag}{buffTag}{lockTag}{targetTag}";
            _selTagTxt.color = unit.TargetMarkKind == 1 ? HudSkin.Emerald
                : (unit.TargetMarkKind == 2 ? GameData.Hex("#fbbf24")
                : (unit.HasSovereignBuff ? HudSkin.GoldBright : (unit.HasCantorBuff ? GameData.Hex("#7dd3fc") : (inBoss ? GameData.Hex("#c4b5fd") : (inMine ? HudSkin.GoldBright : (eqC > 0 ? HudSkin.GoldBright : HudSkin.TextMuted))))));

            _selStatAtk.text = HudSkin.FormatCompact(gm.GetUnitDamage(unit.Def, unit));
            _selStatSpd.text = $"{unit.GetEffectiveFireRate():0.00}";
            _selStatRng.text = $"{unit.Def.Range:0.0}";
            _selStatKill.text = $"{unit.Kills}";
            _selDescTxt.text = unit.Def.Description;

            _sellLockBtnObj.SetActive(true);
            _txtSellLockBtn.text = unit.IsSellLocked ? "🔒 잠김" : "🔓 잠금";
            _sellLockBtnImg.color = unit.IsSellLocked ? HudSkin.GoldDark : GameData.Hex("#28354d");

            if (inBoss)
            {
                _sellBtnObj.SetActive(false);
                _convertBtnObj.SetActive(false);
                _sendMineBtnObj.SetActive(false);
                _sendBossBtnObj.SetActive(true);
                _txtSendBossBtn.text = "메인 복귀 ↙ (B)";
            }
            else if (inMine)
            {
                _sellBtnObj.SetActive(false);
                _convertBtnObj.SetActive(false);
                _sendBossBtnObj.SetActive(false);
                _sendMineBtnObj.SetActive(true);
                _txtSendMineBtn.text = "메인 복귀 ↙ (G)";
            }
            else
            {
                _sellBtnObj.SetActive(true);
                _sellBtnObj.GetComponent<Button>().interactable = !unit.IsSellLocked;
                _txtSellBtn.text = unit.IsSellLocked ? "잠김 (S)" : $"판매 +{GameData.TierSellGold[unit.Def.Tier]}G";

                bool canConvert = unit.Def.Tier < UnitTier.Mythic;
                _convertBtnObj.SetActive(true);
                _convertBtnObj.GetComponent<Button>().interactable = canConvert;
                _txtConvertBtn.text = canConvert ? $"변환 {gm.GetConvertCost(unit.Def.Tier)}G" : "변환 불가";

                _sendMineBtnObj.SetActive(true);
                _txtSendMineBtn.text = "광산 (G)";

                _sendBossBtnObj.SetActive(true);
                _txtSendBossBtn.text = "보스 (B)";
            }
        }

        private void RefreshRecipes()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            var selUnit = gm.GetActiveSelectedUnit();
            string selId = selUnit != null ? selUnit.UnitId : null;
            if (selId != _lastSelectedUnitId)
            {
                _lastSelectedUnitId = selId;
                if (selId != null)
                {
                    _recipeFilter = RecipeFilterMode.Selected;
                    _recipeSearchQuery = "";
                    if (_recipeSearchInput != null) _recipeSearchInput.text = "";
                    if (_recipeSearchClearObj != null) _recipeSearchClearObj.SetActive(false);
                    if (_recipeContent != null) _recipeContent.anchoredPosition = new Vector2(_recipeContent.anchoredPosition.x, 0f);
                }
            }

            string q = _recipeSearchQuery != null ? _recipeSearchQuery.Trim() : "";
            int craftableCount = 0;
            int shownCount = 0;
            Color amber = GameData.Hex("#f59e0b");
            foreach (var rw in _recipeWidgets)
            {
                var rec = rw.Recipe;
                var tierColor = GameData.TierColors[GameData.Units[rec.ResultId].Tier];
                bool isTarget = gm.TargetRecipeResultId == rec.ResultId;
                int subMissing = 0;
                bool isSubTarget = !isTarget && gm.TargetSubRecipeMissing.TryGetValue(rec.ResultId, out subMissing);

                if (rw.TargetCheckObj != null) rw.TargetCheckObj.SetActive(isTarget || isSubTarget);
                if (isTarget)
                {
                    if (rw.TargetCheckBg != null) rw.TargetCheckBg.color = HudSkin.Emerald;
                    if (rw.TargetCheckTxt != null) rw.TargetCheckTxt.text = "✓";
                    if (rw.PortraitBorder != null) rw.PortraitBorder.color = HudSkin.Emerald;
                    if (rw.CardBorder != null) rw.CardBorder.color = HudSkin.Emerald;
                    if (rw.CardBg != null) rw.CardBg.color = Color.Lerp(rw.BaseCardBg, HudSkin.EmeraldDark, 0.28f);
                    if (rw.TitleTxt != null) { rw.TitleTxt.text = $"{rw.BaseTitle}  [목표]"; rw.TitleTxt.color = HudSkin.Emerald; }
                }
                else if (isSubTarget)
                {
                    if (rw.TargetCheckBg != null) rw.TargetCheckBg.color = amber;
                    if (rw.TargetCheckTxt != null) rw.TargetCheckTxt.text = $"×{subMissing}";
                    if (rw.PortraitBorder != null) rw.PortraitBorder.color = amber;
                    if (rw.CardBorder != null) rw.CardBorder.color = amber;
                    if (rw.CardBg != null) rw.CardBg.color = Color.Lerp(rw.BaseCardBg, GameData.Hex("#4a2d08"), 0.42f);
                    if (rw.TitleTxt != null) { rw.TitleTxt.text = $"{rw.BaseTitle}  ◀ 하위 ×{subMissing}"; rw.TitleTxt.color = GameData.Hex("#fbbf24"); }
                }
                else
                {
                    if (rw.PortraitBorder != null) rw.PortraitBorder.color = tierColor;
                    if (rw.CardBorder != null) rw.CardBorder.color = rw.BaseCardBorder;
                    if (rw.CardBg != null) rw.CardBg.color = rw.BaseCardBg;
                    if (rw.TitleTxt != null) { rw.TitleTxt.text = rw.BaseTitle; rw.TitleTxt.color = tierColor; }
                }
                var remaining = new Dictionary<string, int>();
                foreach (var (matIdx, matId, _, _, _, _) in rw.Mats)
                {
                    if (!gm.IsRecipeSlotRevealed(rec, matIdx)) continue;
                    if (!remaining.ContainsKey(matId))
                        remaining[matId] = gm.CountUnitAnywhere(matId);
                }

                foreach (var (matIdx, matId, label, underline, bg, revealBtn) in rw.Mats)
                {
                    bool revealed = gm.IsRecipeSlotRevealed(rec, matIdx);
                    if (!revealed)
                    {
                        label.text = "???";
                        label.fontStyle = FontStyle.Bold;
                        bool isGold = rec.HiddenRevealCost >= 1000;
                        label.color = isGold ? HudSkin.GoldBright : GameData.Hex("#cbd5e1");
                        bg.color = isGold ? new Color(0.45f, 0.32f, 0.05f, 0.72f) : new Color(0.22f, 0.27f, 0.36f, 0.72f);
                        bg.raycastTarget = true;
                        underline.SetActive(false);
                        if (revealBtn != null) revealBtn.interactable = true;
                        continue;
                    }

                    var mDef = GameData.Units[matId];
                    label.text = mDef.Name;
                    label.fontStyle = FontStyle.Normal;

                    bool has = remaining[matId] > 0;
                    if (has) remaining[matId]--;
                    var tc = GameData.TierColors[mDef.Tier];
                    bool canScrollBuy = !has && gm.IsScrollUnlocked(mDef.Tier);
                    label.fontStyle = FontStyle.Normal;
                    label.color = has ? GameData.Hex("#f1f5f9") : tc;
                    underline.SetActive(has);

                    if (canScrollBuy)
                    {
                        bool canAfford = gm.Gold >= GameManager.GetScrollCost(mDef.Tier);
                        bg.color = new Color(tc.r, tc.g, tc.b, canAfford ? 0.24f : 0.09f);
                        bg.raycastTarget = true;
                        if (revealBtn != null) revealBtn.interactable = true;
                    }
                    else
                    {
                        bg.color = Color.clear;
                        bg.raycastTarget = false;
                        if (revealBtn != null) revealBtn.interactable = false;
                    }
                }

                bool divineLocked = gm.IsDivineLimitReached(rec);
                bool hasUnrevealed = gm.HasAnyUnrevealedSlot(rec);
                bool canCraft = gm.CanCraft(rec);
                if (canCraft || gm.TestMode) craftableCount++;

                // Keep Craft button clickable while any hidden slot remains unrevealed or Test Mode is active
                rw.CraftBtn.interactable = gm.TestMode || (!divineLocked && (hasUnrevealed || canCraft));
                var rColor = GameData.TierColors[GameData.Units[rec.ResultId].Tier];
                if (gm.TestMode)
                {
                    rw.CraftBg.color = HudSkin.GoldDark;
                    rw.CraftBorder.color = HudSkin.GoldBright;
                    rw.CraftTxt.color = HudSkin.GoldBright;
                    rw.CraftTxt.text = "소환";
                }
                else if (divineLocked)
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = GameData.Hex("#7a6219");
                    rw.CraftTxt.color = GameData.Hex("#b89d46");
                    rw.CraftTxt.text = "보유 중";
                }
                else if (canCraft)
                {
                    rw.CraftBg.color = rColor;
                    rw.CraftBorder.color = Color.white;
                    rw.CraftTxt.color = HudSkin.BgDeep;
                    rw.CraftTxt.text = "조합!";
                }
                else if (hasUnrevealed)
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = rec.HiddenRevealCost >= 1000 ? HudSkin.GoldBright : HudSkin.BorderDefault;
                    rw.CraftTxt.color = rec.HiddenRevealCost >= 1000 ? HudSkin.GoldBright : HudSkin.TextBody;
                    rw.CraftTxt.text = "조합?";
                }
                else
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = HudSkin.BorderSubtle;
                    rw.CraftTxt.color = HudSkin.TextDim;
                    rw.CraftTxt.text = "부족";
                }

                bool matchesMode;
                if (_recipeFilter == RecipeFilterMode.Selected)
                {
                    if (selId == null)
                    {
                        matchesMode = false;
                    }
                    else
                    {
                        matchesMode = false;
                        for (int mi = 0; mi < rec.MaterialIds.Length; mi++)
                        {
                            // Only match revealed slots so hidden (???) ingredients are not spoiled
                            if (!gm.IsRecipeSlotRevealed(rec, mi)) continue;
                            if (rec.MaterialIds[mi] == selId)
                            {
                                matchesMode = true;
                                break;
                            }
                        }
                    }
                }
                else if (_recipeFilter == RecipeFilterMode.Ready)
                {
                    matchesMode = canCraft || gm.TestMode;
                }
                else
                {
                    matchesMode = true;
                }

                bool matchesSearch = true;
                if (q.Length > 0)
                {
                    var rDefS = GameData.Units[rec.ResultId];
                    matchesSearch =
                        rDefS.Name.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        rDefS.Id.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        GameData.TierNames[rDefS.Tier].IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0;

                    if (!matchesSearch)
                    {
                        for (int mi = 0; mi < rec.MaterialIds.Length; mi++)
                        {
                            // Do not match hidden (???) slots so secret recipes are not spoiled
                            if (!gm.IsRecipeSlotRevealed(rec, mi)) continue;
                            string mId = rec.MaterialIds[mi];
                            if (GameData.Units[mId].Name.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                matchesSearch = true;
                                break;
                            }
                        }
                    }
                }

                bool visible = matchesMode && matchesSearch;
                rw.CardObj.SetActive(visible);
                if (visible) shownCount++;
            }

            if (_recipeContextTxt != null)
            {
                if (_recipeFilter == RecipeFilterMode.Selected)
                {
                    if (selUnit != null)
                    {
                        _recipeContextTxt.text = $"선택: [{GameData.TierNames[selUnit.Def.Tier]}] {selUnit.Def.Name}  ·  상위 조합 {shownCount}개";
                        _recipeContextTxt.color = GameData.TierColors[selUnit.Def.Tier];
                    }
                    else
                    {
                        _recipeContextTxt.text = "보드/보스룸에서 유닛을 선택하면 상위 조합식이 표시됩니다.";
                        _recipeContextTxt.color = HudSkin.TextMuted;
                    }
                }
                else if (_recipeFilter == RecipeFilterMode.Ready)
                {
                    _recipeContextTxt.text = $"현재 즉시 조합 가능: {craftableCount}개";
                    _recipeContextTxt.color = HudSkin.Emerald;
                }
                else
                {
                    _recipeContextTxt.text = q.Length > 0
                        ? $"검색 \"{q}\"  ·  결과 {shownCount}개"
                        : $"전체 조합식 {GameData.MythicRecipes.Count}개  ·  재료 클릭 시 두루마리 구매";
                    _recipeContextTxt.color = HudSkin.GoldBright;
                }
            }

            if (_recipeEmptyObj != null && _recipeEmptyTxt != null)
            {
                bool showEmpty = shownCount == 0;
                _recipeEmptyObj.SetActive(showEmpty);
                if (showEmpty)
                {
                    if (q.Length > 0)
                        _recipeEmptyTxt.text = $"\"{q}\" 검색 결과가 없습니다.";
                    else if (_recipeFilter == RecipeFilterMode.Selected && selUnit == null)
                        _recipeEmptyTxt.text = "보드 또는 보스룸에서 유닛을 선택하면\n해당 유닛의 상위 조합식이 여기에 표시됩니다.";
                    else if (_recipeFilter == RecipeFilterMode.Selected && selUnit != null)
                        _recipeEmptyTxt.text = $"[{GameData.TierNames[selUnit.Def.Tier]}] {selUnit.Def.Name}\n\n현재 공개된 상위 조합식이 없습니다.\n(비밀 재료 ??? 해금 시 표시될 수 있습니다)";
                    else
                        _recipeEmptyTxt.text = "현재 바로 조합 가능한 상위 유닛이 없습니다.";
                }
            }

            if (_recipeCountBadgeObj != null)
            {
                _recipeCountBadgeObj.SetActive(craftableCount > 0);
                _recipeCountBadgeTxt.text = $"{craftableCount}";
            }

            if (_filterSelBg != null)
            {
                bool isSel = _recipeFilter == RecipeFilterMode.Selected;
                bool isReady = _recipeFilter == RecipeFilterMode.Ready;
                bool isAll = _recipeFilter == RecipeFilterMode.All;
                _filterSelBg.color = isSel ? HudSkin.BgCardHover : HudSkin.BgWell;
                _filterSelTxt.color = isSel ? HudSkin.GoldBright : HudSkin.TextMuted;
                _filterReadyBg.color = isReady ? HudSkin.EmeraldDark : HudSkin.BgWell;
                _filterReadyTxt.color = isReady ? HudSkin.Emerald : HudSkin.TextMuted;
                _filterReadyTxt.text = $"가능만 ({craftableCount})";
                _filterAllBg.color = isAll ? HudSkin.BgCardHover : HudSkin.BgWell;
                _filterAllTxt.color = isAll ? HudSkin.GoldBright : HudSkin.TextMuted;
            }
        }

        private void RefreshGearUI()
        {
            if (_gearEquipContainer == null || _gearInvContainer == null) return;

            for (int i = _gearEquipContainer.childCount - 1; i >= 0; i--)
                Destroy(_gearEquipContainer.GetChild(i).gameObject);
            for (int i = _gearInvContainer.childCount - 1; i >= 0; i--)
                Destroy(_gearInvContainer.GetChild(i).gameObject);

            if (_txtGearInvCount != null)
                _txtGearInvCount.text = $"{GearSystem.Inventory.Count} / {GearSystem.MaxInventory}";
            if (_gearTabSubTxt != null)
                _gearTabSubTxt.text = $"{GearSystem.Inventory.Count}/{GearSystem.MaxInventory}";

            var selected = GameManager.Instance != null ? GameManager.Instance.GetActiveSelectedUnit() : null;
            if (_txtGearUnitTitle != null)
            {
                if (selected != null)
                {
                    _txtGearUnitTitle.text = $"대상: [{GameData.TierNames[selected.Def.Tier]}] {selected.Def.Name} ({selected.GetEquippedCount()}/3 장착)";
                    _txtGearUnitTitle.color = GameData.TierColors[selected.Def.Tier];
                }
                else
                {
                    _txtGearUnitTitle.text = "상단 인스펙터에서 유닛을 먼저 선택하세요!";
                    _txtGearUnitTitle.color = GameData.Hex("#fca5a5");
                }
            }

            GearSlot[] slots = { GearSlot.Weapon, GearSlot.Armor, GearSlot.Accessory };
            foreach (var slot in slots)
            {
                var item = selected != null ? selected.GetEquipped(slot) : null;
                Color slotAccent = slot == GearSlot.Weapon ? HudSkin.Crimson : (slot == GearSlot.Armor ? HudSkin.Sky : HudSkin.GoldBright);
                var card = MakeCard($"Eq_{slot}", _gearEquipContainer, HudSkin.BgCard, item != null ? GameData.TierColors[item.Tier] : HudSkin.BorderSubtle, new Vector2(0, 1), Vector2.zero, new Vector2(0, 42), false);
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 42f;
                le.minHeight = 42f;

                var slotPill = MakePill("Slot", card, HudSkin.BgWell, slotAccent, new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(44, 24));
                slotPill.pivot = new Vector2(0, 0.5f);
                MakeText(slotPill, GearSystem.SlotName(slot), 9, slotAccent, Vector2.zero, new Vector2(44, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

                if (item != null)
                {
                    MakeText(card, item.Name, 11, GameData.TierColors[item.Tier], new Vector2(56, -4), new Vector2(180, 17), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    MakeText(card, item.GetSummary(), 10, HudSkin.TextBody, new Vector2(56, -22), new Vector2(180, 15), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    var slotCopy = slot;
                    var unitCopy = selected;
                    var btn = MakeStyledButton(card, "해제", GameData.Hex("#334155"), HudSkin.BorderDefault, new Vector2(48, 26), () =>
                    {
                        GearSystem.Unequip(unitCopy, slotCopy);
                        Refresh();
                    }, 10, FontStyle.Bold);
                    SetAnchorPos(btn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-6, 0));
                }
                else
                {
                    MakeText(card, "비어 있음", 11, HudSkin.TextDim, new Vector2(58, 0), new Vector2(180, 26), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));
                }
            }

            if (GearSystem.Inventory.Count == 0)
            {
                var empty = MakeCard("Empty", _gearInvContainer, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 1), Vector2.zero, new Vector2(0, 48), false);
                empty.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;
                MakeText(empty, "보유한 장비가 없습니다.\n상단 [일반 / 고급 뽑기]로 장비를 획득해 보세요!", 10, HudSkin.TextMuted, Vector2.zero, new Vector2(280, 38), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));
                return;
            }

            foreach (var item in GearSystem.Inventory)
            {
                var tc = GameData.TierColors[item.Tier];
                var card = MakeCard($"Inv_{item.Name}", _gearInvContainer, HudSkin.BgCard, new Color(tc.r, tc.g, tc.b, 0.55f), new Vector2(0, 1), Vector2.zero, new Vector2(0, 44), false);
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 44f;
                le.minHeight = 44f;

                MakeSolid("Stripe", card, tc, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 5), new Vector2(5, -5));
                MakeText(card, $"[{GearSystem.SlotName(item.Slot)}] {item.Name}", 11, tc, new Vector2(10, -4), new Vector2(186, 17), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                MakeText(card, item.GetSummary(), 10, HudSkin.TextBody, new Vector2(10, -23), new Vector2(186, 15), TextAnchor.MiddleLeft, new Vector2(0, 1));

                var itemCopy = item;
                var equipBtn = MakeStyledButton(card, "장착", HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(44, 26), () =>
                {
                    var targetUnit = GameManager.Instance.GetActiveSelectedUnit();
                    if (targetUnit == null) return;
                    GearSystem.Equip(targetUnit, itemCopy);
                    Refresh();
                }, 10, FontStyle.Bold);
                SetAnchorPos(equipBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-54, 0));
                equipBtn.interactable = selected != null;

                var salBtn = MakeStyledButton(card, "분해", HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(44, 26), () =>
                {
                    GearSystem.Salvage(itemCopy, out int refund);
                    GameManager.Instance.GrantBonus(refund, 0, $"장비 분해! +{refund}G");
                }, 10, FontStyle.Bold);
                SetAnchorPos(salBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-6, 0));
            }
        }

        private void RefreshBountyUI()
        {
            var gm = GameManager.Instance;
            int wave = gm != null ? gm.Wave : 1;
            foreach (var (def, infoTxt, btnTxt, btn, btnBg, cdFill, autoBtn, autoBg, autoTxt) in _bountyWidgets)
            {
                float hp = Mathf.Round(def.BaseHp * (1f + (wave - 1) * 0.12f));
                float cd = BountySystem.GetCooldown(def.Id);
                infoTxt.text = $"체력 {HudSkin.FormatCompact(hp)} · 쿨 {def.Cooldown:0}s\n보상 +{def.RewardGold}G  +{def.RewardGem}◆";
                bool ready = cd <= 0f;
                btn.interactable = ready;
                btnBg.color = ready ? HudSkin.CrimsonDark : HudSkin.BgWell;
                btnTxt.color = ready ? Color.white : HudSkin.TextDim;
                btnTxt.text = ready ? "수배!" : $"{Mathf.CeilToInt(cd)}s";
                SetBarFill(cdFill, ready ? 1f : Mathf.Clamp01(1f - cd / def.Cooldown));

                bool isAuto = BountySystem.IsAutoEnabled(def.Id);
                autoBg.color = isAuto ? HudSkin.EmeraldDark : HudSkin.BgWell;
                autoTxt.color = isAuto ? HudSkin.Emerald : HudSkin.TextMuted;
                autoTxt.text = isAuto ? "자동 ON" : "자동 OFF";
                var autoBorder = autoBtn.transform.Find("FrameBorder")?.GetComponent<Image>();
                if (autoBorder != null) autoBorder.color = isAuto ? HudSkin.Emerald : HudSkin.BorderDefault;
            }
        }

        private void UpdateBountyReadyDot()
        {
            if (_bountyReadyDot == null) return;
            bool anyReady = false;
            foreach (var b in BountySystem.Targets)
            {
                if (BountySystem.GetCooldown(b.Id) <= 0f) { anyReady = true; break; }
            }
            _bountyReadyDot.SetActive(anyReady);
        }

        private void RefreshBossUI()
        {
            var br = BossRoomManager.Instance;
            if (br == null) return;
            if (_txtBossToggle != null)
            {
                _txtBossToggle.text = br.IsInBossRoom ? "메인 복귀" : (br.AllBossesCleared ? "보스 정복" : $"보스 B{br.CurrentStage + 1}");
                _bossToggleBg.color = br.IsInBossRoom ? HudSkin.VioletDark : (br.AllBossesCleared ? HudSkin.EmeraldDark : GameData.Hex("#581c45"));
            }
            if (_bossPanelObj != null)
                _bossPanelObj.SetActive(br.IsInBossRoom);
            if (!br.IsInBossRoom) return;

            var st = br.GetCurrentStageDef();
            int assigned = br.GetAssignedUnitCount();
            _bossPortraitImg.sprite = PixelSpriteGenerator.GetEnemySprite(st.SpriteId);
            _bossPortraitImg.color = st.SpriteTint;
            _bossPortraitBorder.color = st.Accent;
            _bossPortraitBg.color = Color.Lerp(HudSkin.BgWell, st.Accent, 0.14f);

            if (br.AllBossesCleared)
            {
                _txtBossStage.text = "CLEAR!";
                _txtBossName.text = "보스룸 완전 정복";
                _txtBossReward.text = $"{br.MaxStages}/{br.MaxStages} 완료";
                SetBarFill(_bossHpFillRt, 0f);
                _txtBossHpCenter.text = "모든 보스를 처치했습니다!";
                _txtBossAssigned.text = $"배치 {assigned}/{BossRoomManager.MaxRoomSlots}";
                _txtBossStatus.text = "더 이상 보스가 생성되지 않습니다.";
                return;
            }

            _txtBossStage.text = $"STAGE {br.CurrentStage + 1}/{br.MaxStages}";
            _txtBossName.text = st.Name;
            _txtBossName.color = st.Accent;
            _txtBossReward.text = $"+{HudSkin.FormatCompact(st.RewardGold)}G  +{st.RewardGem}◆";

            float ratio = br.BossMaxHp > 0f ? Mathf.Clamp01(br.BossHp / br.BossMaxHp) : 0f;
            SetBarFill(_bossHpFillRt, ratio);
            _bossHpFillImg.color = Color.Lerp(GameData.Hex("#f97316"), HudSkin.Crimson, ratio);
            _txtBossHpCenter.text = $"{HudSkin.FormatCompact(br.BossHp)} / {HudSkin.FormatCompact(br.BossMaxHp)}  ({Mathf.RoundToInt(ratio * 100f)}%)";

            _txtBossAssigned.text = $"배치 {assigned}/{BossRoomManager.MaxRoomSlots}";
            _txtBossStatus.text = assigned > 0 ? "⚔ 자동 공격 진행 중 · 클릭 시 개별 복귀" : "유닛을 선택해 [보스룸 ↗]으로 보내세요";
        }

        private void RefreshMineUI()
        {
            var mine = MineManager.Instance;
            if (mine == null) return;
            if (_txtMineToggle != null)
            {
                _txtMineToggle.text = mine.IsInMine ? "메인 복귀" : (mine.AllStagesCleared ? "광산 정복" : $"광산 M{mine.CurrentStage + 1}");
                _mineToggleBg.color = mine.IsInMine ? GameData.Hex("#5c4010") : (mine.AllStagesCleared ? HudSkin.EmeraldDark : GameData.Hex("#423012"));
            }
            if (_minePanelObj != null)
                _minePanelObj.SetActive(mine.IsInMine);
            if (!mine.IsInMine) return;

            var st = mine.GetCurrentStageDef();
            int assigned = mine.GetAssignedUnitCount();
            _minePortraitImg.sprite = MineManager.GetOreSprite(st.SpriteId, st.Accent);
            _minePortraitImg.color = Color.white;
            _minePortraitBorder.color = st.Accent;
            _minePortraitBg.color = Color.Lerp(HudSkin.BgWell, st.Accent, 0.14f);

            if (mine.AllStagesCleared)
            {
                _txtMineStage.text = "CLEAR!";
                _txtMineName.text = "광산 완전 채굴";
                _txtMineReward.text = $"{MineManager.TotalStages}/{MineManager.TotalStages} 완료";
                SetBarFill(_mineHpFillRt, 0f);
                _txtMineHpCenter.text = "100층까지 모두 채굴했습니다!";
                _txtMineAssigned.text = $"광부 {assigned}/{MineManager.MaxMineSlots}";
                _txtMineStatus.text = "더 이상 광맥이 생성되지 않습니다.";
                return;
            }

            _txtMineStage.text = $"광산 {st.Stage}/{MineManager.TotalStages}";
            _txtMineName.text = st.OreName;
            _txtMineName.color = st.Accent;
            string gemPart = st.RewardGem > 0 ? $"  +{st.RewardGem}◆" : "";
            _txtMineReward.text = $"+{HudSkin.FormatCompact(st.RewardGold)}G{gemPart}";

            float ratio = mine.OreMaxHp > 0f ? Mathf.Clamp01(mine.OreHp / mine.OreMaxHp) : 0f;
            SetBarFill(_mineHpFillRt, ratio);
            _mineHpFillImg.color = st.Accent;
            _txtMineHpCenter.text = $"{HudSkin.FormatCompact(mine.OreHp)} / {HudSkin.FormatCompact(mine.OreMaxHp)}  ({Mathf.RoundToInt(ratio * 100f)}%)";
            _txtMineAssigned.text = $"광부 {assigned}/{MineManager.MaxMineSlots}";
            _txtMineStatus.text = assigned > 0 ? "⛏ 자동 채굴 진행 중 · 클릭 시 개별 복귀" : "유닛을 선택해 [광산 (G)]으로 보내세요";
        }
        #endregion

        #region UI Factory Helpers
        private static void ClearEventSelection()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private static void SetBarFill(RectTransform fillRt, float normalized)
        {
            if (fillRt == null) return;
            fillRt.anchorMax = new Vector2(Mathf.Clamp01(normalized), fillRt.anchorMax.y);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
        }

        private static void SetAnchorPos(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
        }

        private RectTransform MakeRawRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private Image MakeSolid(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return img;
        }

        private RectTransform MakeCard(string name, Transform parent, Color bg, Color border, Vector2 anchor, Vector2 pos, Vector2 size, bool thickBorder)
        {
            var rt = MakeRawRect(name, parent, anchor, anchor, new Vector2(0.5f, 0.5f), pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = HudSkin.PanelFill;
            img.type = Image.Type.Sliced;
            img.color = bg;
            HudSkin.AddBorder(rt, border, thickBorder);
            return rt;
        }

        private RectTransform MakePill(string name, Transform parent, Color bg, Color border, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var rt = MakeRawRect(name, parent, anchor, anchor, new Vector2(0.5f, 0.5f), pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = HudSkin.PillFill;
            img.type = Image.Type.Sliced;
            img.color = bg;
            HudSkin.AddBorder(rt, border, false);
            return rt;
        }

        private Transform BuildScrollArea(Transform parent, string name, float offsetTop, float yMax)
        {
            var scrollObj = MakeRawRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(0, 0);
            scrollObj.offsetMax = new Vector2(0, yMax);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.45f);
            scrollObj.gameObject.AddComponent<RectMask2D>();

            var scroll = scrollObj.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 32f;

            var content = MakeRawRect("Content", scrollObj, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.padding = new RectOffset(3, 3, 3, 3);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;
            return content;
        }

        private void MakeSectionHeader(Transform parent, string title, string badge, float y, Color accent)
        {
            MakeSolid("Dot", parent, accent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(2, y - 14), new Vector2(5, y - 3));
            MakeText(parent, title, 12, HudSkin.TextPrimary, new Vector2(10, y - 1), new Vector2(180, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            MakeText(parent, badge, 9, accent, new Vector2(-2, y - 2), new Vector2(110, 16), TextAnchor.MiddleRight, new Vector2(1, 1), FontStyle.Bold);
        }

        private Text MakeText(Transform parent, string text, int fontSize, Color color, Vector2 pos, Vector2 size, TextAnchor align, Vector2 anchor, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = text;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.supportRichText = true;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return txt;
        }

        private Button MakeStyledButton(Transform parent, string label, Color bg, Color border, Vector2 size, UnityEngine.Events.UnityAction onClick, int fontSize = 12, FontStyle style = FontStyle.Bold, bool gloss = false)
        {
            var go = new GameObject($"Btn_{label}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = HudSkin.PanelFill;
            img.type = Image.Type.Sliced;
            img.color = bg;

            if (gloss) HudSkin.AddTopGloss(go.transform, 0.14f, 0.45f);
            HudSkin.AddBorder(go.transform, border, false);

            var btn = go.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f);
            btn.colors = colors;

            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;

            btn.onClick.AddListener(onClick);
            btn.onClick.AddListener(ClearEventSelection);

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            var txt = MakeText(go.transform, label, fontSize, Color.white, Vector2.zero, size, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), style);
            var trt = txt.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(2f, 0f);
            trt.offsetMax = new Vector2(-2f, 0f);
            txt.raycastTarget = false;
            return btn;
        }
        #endregion
    }
}
