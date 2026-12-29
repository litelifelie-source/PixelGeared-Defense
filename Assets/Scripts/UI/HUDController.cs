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

        private GameObject _canvasObj;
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
        private Image _gearBtnBg;
        private Image _gearBtnIcon;
        private GameObject _gearBtnBadgeObj;
        private Text _gearBtnBadgeTxt;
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
        private RectTransform _tabContentAreaRt;
        private GameObject _quickFooterObj;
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

        // ESC Menu, Language Selector & Unit Codex modals
        private GameObject _escMenuObj;
        private bool _escPausedByMenu;
        private Text _txtEscDisplayMode;
        private const string WindowedPrefKey = "PixelRandomDefense.Windowed";
        private readonly (ScreenShakeMode mode, Image bg, Image border, Text txt)[] _shakeBtns = new (ScreenShakeMode, Image, Image, Text)[3];
        private readonly (EffectMode mode, Image bg, Image border, Text txt)[] _effectBtns = new (EffectMode, Image, Image, Text)[3];
        private GameObject _langModalObj;
        private GameObject _storageModalObj;
        private Image _storageToggleBg;
        private Image _storageToggleBorder;
        private Text _storageToggleTxt;
        private Text _storageCountTxt;
        private Transform _storageGrid;
        private GameObject _storageEmptyObj;
        private Image _storageKeyBg;
        private Image _storageKeyBorder;
        private Text _storageKeyTxt;
        private UnitTier? _storageFilterTier;
        private readonly List<(UnitTier? tier, Image bg, Image border, Text txt)> _storageFilterBtns = new();
        private string _lastStorageClickId;
        private float _lastStorageClickTime = -10f;

        // 10-Wave Blessing Selection Modal (forced pause + rise-up VFX + anti-misclick lock)
        private GameObject _blessingModalObj;
        private Text _blessingHeaderTxt;
        private RectTransform _blessingLockFill;
        private Image _blessingLockImg;
        private Text _blessingLockTxt;
        private float _blessingAnimTime;
        private readonly (RectTransform rt, CanvasGroup cg, Button btn, Image bg, Image border, Image stripe, Image ctaBg, Text ctaTxt, float baseX)[] _blessingCards = new (RectTransform, CanvasGroup, Button, Image, Image, Image, Image, Text, float)[3];

        // Tetris-style 6x5 Gear Assembly Board Modal
        private GameObject _gearBoardModalObj;
        private bool _gearPausedByModal;

        private Text _gearBoardCountTxt;
        private Text _gearBoardStatsTxt;
        private Transform _gearTrayList;
        private GameObject _gearTrayEmptyObj;
        private Text _gearRotBtnTxt;

        // Enlarged original portrait viewer modal
        private GameObject _portraitModalObj;
        private Image _portraitModalBorder;
        private Image _portraitModalInnerBorder;
        private Image _portraitModalImg;
        private Image _portraitModalWellBg;
        private Text _portraitModalTierTxt;
        private Image _portraitModalTierBg;
        private Text _portraitModalNameTxt;
        private Text _portraitModalStatsTxt;
        private Text _portraitModalDescTxt;
        private readonly (Image bg, Image border, Text tagTxt)[,] _gearCells = new (Image, Image, Text)[BlessingSystem.GearBoardCols, BlessingSystem.GearBoardRows];
        private int _selectedGearUid = -1;
        private int _gearRot;
        private int _gearHoverX = -1;
        private int _gearHoverY = -1;
        private Transform _gearBoardFrame;
        private class UiVfxItem
        {
            public RectTransform Rt;
            public Graphic Graphic;
            public Vector2 Vel;
            public float Gravity;
            public float Age;
            public float Life;
            public float StartScale;
            public float EndScale;
            public Color BaseColor;
        }
        private readonly List<UiVfxItem> _gearUiVfx = new();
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
            Loc.EnsureInit();
            _font = Loc.GetFont();
#if !UNITY_EDITOR
            if (PlayerPrefs.HasKey(WindowedPrefKey))
                ApplyDisplayMode(PlayerPrefs.GetInt(WindowedPrefKey, 0) == 1, false);
#endif
            BuildCanvas();
            SelectTab(DockTab.Summon);

            var gm = GameManager.Instance;
            gm.OnStateChanged += Refresh;
            gm.OnBanner += ShowBanner;
            gm.OnDevModalToggle += OnDevModalToggled;
            gm.OnStorageToggleRequested += ToggleStorageModal;
            gm.OnBlessingOpened += OnBlessingOpened;
            gm.OnBlessingClosed += OnBlessingClosed;
            gm.OnOneShotGearConsumed += SpawnGearDissolveVfx;
            if (BossRoomManager.Instance != null)
                BossRoomManager.Instance.OnBossStateChanged += RefreshBossUI;
            if (MineManager.Instance != null)
                MineManager.Instance.OnMineStateChanged += RefreshMineUI;
            GearSystem.OnGearChanged += RefreshGearUI;
            Loc.OnLanguageChanged += OnLanguageChanged;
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
                GameManager.Instance.OnStorageToggleRequested -= ToggleStorageModal;
                GameManager.Instance.OnBlessingOpened -= OnBlessingOpened;
                GameManager.Instance.OnBlessingClosed -= OnBlessingClosed;
                GameManager.Instance.OnOneShotGearConsumed -= SpawnGearDissolveVfx;
            }
            if (BossRoomManager.Instance != null)
                BossRoomManager.Instance.OnBossStateChanged -= RefreshBossUI;
            if (MineManager.Instance != null)
                MineManager.Instance.OnMineStateChanged -= RefreshMineUI;
            GearSystem.OnGearChanged -= RefreshGearUI;
            Loc.OnLanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            var prevTab = _activeTab;
            var prevFilter = _recipeFilter;
            var prevSearch = _recipeSearchQuery;
            var prevCodexTier = _codexFilterTier;
            var prevStorageTier = _storageFilterTier;
            bool escOpen = _escMenuObj != null && _escMenuObj.activeSelf;
            bool codexOpen = _codexModalObj != null && _codexModalObj.activeSelf;
            bool storageOpen = _storageModalObj != null && _storageModalObj.activeSelf;
            bool gearBoardOpen = _gearBoardModalObj != null && _gearBoardModalObj.activeSelf;
            bool blessingOpen = GameManager.Instance != null && GameManager.Instance.IsBlessingOpen;
            float savedBlessAnim = _blessingAnimTime;
            bool devOpen = _devModalObj != null && _devModalObj.activeSelf;
            bool bannerOpen = _bannerObj != null && _bannerObj.activeSelf;
            string bannerText = _txtBanner != null ? _txtBanner.text : "";

            if (_canvasObj != null)
            {
                _canvasObj.name = "HUDCanvas_Old";
                _canvasObj.SetActive(false);
                Destroy(_canvasObj);
                _canvasObj = null;
            }

            _recipeWidgets.Clear();
            _bountyWidgets.Clear();
            _codexFilterBtns.Clear();
            _storageFilterBtns.Clear();
            _gearUiVfx.Clear();

            _font = Loc.GetFont();
            BuildCanvas();

            _recipeFilter = prevFilter;
            _recipeSearchQuery = prevSearch ?? "";
            if (_recipeSearchInput != null) _recipeSearchInput.SetTextWithoutNotify(_recipeSearchQuery);
            if (_recipeSearchClearObj != null) _recipeSearchClearObj.SetActive(!string.IsNullOrEmpty(_recipeSearchQuery));
            _codexFilterTier = prevCodexTier;
            _storageFilterTier = prevStorageTier;

            SelectTab(prevTab);
            Refresh();
            RefreshBossUI();
            RefreshMineUI();
            RefreshGearUI();
            RefreshBountyUI();
            RefreshEscShakeButtons();
            RefreshEscEffectButtons();

            if (escOpen && _escMenuObj != null)
            {
                _escMenuObj.SetActive(true);
                _escMenuObj.transform.SetAsLastSibling();
            }
            if (codexOpen && _codexModalObj != null)
            {
                RefreshCodexList();
                _codexModalObj.SetActive(true);
                _codexModalObj.transform.SetAsLastSibling();
            }
            if (storageOpen && _storageModalObj != null)
            {
                RefreshStorageUI();
                _storageModalObj.SetActive(true);
                _storageModalObj.transform.SetAsLastSibling();
            }
            if (gearBoardOpen && _gearBoardModalObj != null)
            {
                RefreshGearBoardUI();
                _gearBoardModalObj.SetActive(true);
                _gearBoardModalObj.transform.SetAsLastSibling();
            }
            if (devOpen && _devModalObj != null)
            {
                _devModalObj.SetActive(true);
                _devModalObj.transform.SetAsLastSibling();
            }
            if (blessingOpen && _blessingModalObj != null)
            {
                _blessingAnimTime = savedBlessAnim;
                PopulateBlessingCards();
                _blessingModalObj.SetActive(true);
                _blessingModalObj.transform.SetAsLastSibling();
                UpdateBlessingAnimation();
            }
            if (bannerOpen && _bannerObj != null && _txtBanner != null && _bannerTimer > 0f)
            {
                _txtBanner.text = bannerText;
                _bannerObj.SetActive(true);
            }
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
                if (gmEsc != null && gmEsc.IsBlessingOpen)
                {
                    // Allow closing peeked Gear Board back to mandatory Gear Choice modal
                    if (_gearBoardModalObj != null && _gearBoardModalObj.activeSelf)
                        CloseGearBoardModal();
                }
                else if (gmEsc != null && gmEsc.IsDevModalOpen)
                {
                    // Dev modal handles its own ESC close in GameManager
                }
                else if (_recipeSearchInput != null && _recipeSearchInput.isFocused)
                {
                    ClearEventSelection();
                }
                else if (_portraitModalObj != null && _portraitModalObj.activeSelf)
                {
                    ClosePortraitModal();
                }
                else if (_langModalObj != null && _langModalObj.activeSelf)
                {
                    CloseLanguageModal();
                }
                else if (_gearBoardModalObj != null && _gearBoardModalObj.activeSelf)
                {
                    CloseGearBoardModal();
                }
                else if (_storageModalObj != null && _storageModalObj.activeSelf)
                {
                    CloseStorageModal();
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
            if (Input.GetKeyDown(KeyCode.R) && _gearBoardModalObj != null && _gearBoardModalObj.activeSelf && _selectedGearUid != -1)
            {
                RotateSelectedGear();
            }
#endif

            var gm = GameManager.Instance;
            if (gm != null && gm.IsBlessingOpen && _blessingModalObj != null && _blessingModalObj.activeSelf)
            {
                _blessingAnimTime += Time.unscaledDeltaTime;
                UpdateBlessingAnimation();
            }

            if (_gearUiVfx.Count > 0)
            {
                float udt = Time.unscaledDeltaTime;
                for (int i = _gearUiVfx.Count - 1; i >= 0; i--)
                {
                    var v = _gearUiVfx[i];
                    if (v == null || v.Rt == null)
                    {
                        _gearUiVfx.RemoveAt(i);
                        continue;
                    }
                    v.Age += udt;
                    if (v.Age >= v.Life)
                    {
                        Destroy(v.Rt.gameObject);
                        _gearUiVfx.RemoveAt(i);
                        continue;
                    }
                    float t = v.Age / v.Life;
                    v.Vel.y -= v.Gravity * udt;
                    v.Rt.anchoredPosition += v.Vel * udt;
                    float sc = Mathf.Lerp(v.StartScale, v.EndScale, 1f - (1f - t) * (1f - t));
                    v.Rt.localScale = new Vector3(sc, sc, 1f);
                    if (v.Graphic != null)
                    {
                        var c = v.BaseColor;
                        c.a = Mathf.Clamp01(v.BaseColor.a * (1f - t * t));
                        v.Graphic.color = c;
                    }
                }
            }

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
            _canvasObj = new GameObject("HUDCanvas");
            var canvasObj = _canvasObj;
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
            BuildStorageModal(canvasObj.transform);
            BuildLanguageModal(canvasObj.transform);
            BuildBlessingModal(canvasObj.transform);
            BuildGearBoardModal(canvasObj.transform);
            BuildPortraitModal(canvasObj.transform);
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

            MakeText(top, "PIXELGEARED", 15, HudSkin.GoldBright, new Vector2(49, 8), new Vector2(142, 24), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            MakeText(top, "DEFENSE", 9, HudSkin.TextMuted, new Vector2(50, -9), new Vector2(120, 18), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);

            // Vertical divider
            MakeSolid("Div1", top, HudSkin.BorderSubtle, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(182, -16), new Vector2(183, 16));

            // Difficulty pill badge
            var diffPill = MakePill("DiffPill", top, GameData.Hex("#162c22"), GameData.Hex("#8ef58a"), new Vector2(0, 0.5f), new Vector2(192, 0), new Vector2(48, 26));
            diffPill.pivot = new Vector2(0, 0.5f);
            _diffBadgeBg = diffPill.GetComponent<Image>();
            _diffBadgeBorder = diffPill.Find("FrameBorder").GetComponent<Image>();
            _txtDiffBadge = MakeText(diffPill, "N", 12, GameData.Hex("#8ef58a"), Vector2.zero, new Vector2(48, 26), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            // Hidden TEST MODE indicator pill (visible only when Shift+C test mode is active)
            var testPill = MakePill("TestModeBadge", top, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(1, 0.5f), new Vector2(-490, 0), new Vector2(68, 24));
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

            _txtGold = BuildResourcePill(center, Loc.Text("골드", "GOLD", "ゴールド", "金币"), "●", HudSkin.GoldBright, 114f, "90");
            _txtGem = BuildResourcePill(center, Loc.Text("젬", "GEM", "ジェム", "宝石"), "◆", HudSkin.Sky, 94f, "2");

            // Wave pill with countdown progress bar
            var waveCard = BuildBarPill(center, "WavePill", 168f, out _txtWave, out _txtTimer, out _waveBarFill, out _, HudSkin.Sky, Loc.Text("웨이브", "WAVE", "ウェーブ", "波次"), "W 1/20", "25s");
            _waveBarFill.GetComponent<Image>().color = HudSkin.Sky;
            waveCard.name = "WavePill";

            // Monster threat pill with live ratio bar
            BuildBarPill(center, "MobPill", 148f, out _txtMobs, out var mobHintTxt, out _mobBarFill, out _mobBarImg, HudSkin.Emerald, Loc.Text("몬스터", "MOBS", "敵数", "怪物"), "0/40", Loc.Text("위험", "WARN", "危険", "危险"));
            mobHintTxt.fontSize = 9;
            mobHintTxt.color = HudSkin.TextDim;

            // Right Tactical Action Cluster (zero brittle negative X math!)
            var right = MakeRawRect("ActionCluster", top, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(480, 38));
            var rhlg = right.gameObject.AddComponent<HorizontalLayoutGroup>();
            rhlg.spacing = 6f;
            rhlg.childAlignment = TextAnchor.MiddleRight;
            rhlg.childControlWidth = false;
            rhlg.childControlHeight = false;
            rhlg.childForceExpandWidth = false;
            rhlg.childForceExpandHeight = false;

            // Compact cogwheel button left of Mine -> opens Tetris-style Gear Assembly Board
            var gearBtn = MakeStyledButton(right, "", GameData.Hex("#2c2210"), HudSkin.GoldBright, new Vector2(36, 34), ToggleGearBoardModal, 12, FontStyle.Bold, true);
            _gearBtnBg = gearBtn.GetComponent<Image>();
            var giObj = new GameObject("CogIcon");
            giObj.transform.SetParent(gearBtn.transform, false);
            _gearBtnIcon = giObj.AddComponent<Image>();
            _gearBtnIcon.sprite = HudSkin.GearIcon;
            _gearBtnIcon.color = HudSkin.GoldBright;
            _gearBtnIcon.preserveAspect = true;
            _gearBtnIcon.raycastTarget = false;
            var giRt = giObj.GetComponent<RectTransform>();
            giRt.anchorMin = new Vector2(0.5f, 0.5f);
            giRt.anchorMax = new Vector2(0.5f, 0.5f);
            giRt.pivot = new Vector2(0.5f, 0.5f);
            giRt.sizeDelta = new Vector2(22, 22);
            var gBadge = MakePill("UnplacedBadge", gearBtn.transform, HudSkin.Emerald, Color.white, new Vector2(1, 1), new Vector2(4, 4), new Vector2(17, 15));
            gBadge.pivot = new Vector2(1, 1);
            _gearBtnBadgeTxt = MakeText(gBadge, "0", 9, HudSkin.BgDeep, Vector2.zero, new Vector2(17, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _gearBtnBadgeTxt.raycastTarget = false;
            _gearBtnBadgeObj = gBadge.gameObject;
            _gearBtnBadgeObj.SetActive(false);

            var mineBtn = MakeStyledButton(right, Loc.Text("광산", "Mine", "鉱山", "矿山"), GameData.Hex("#423012"), HudSkin.GoldBright, new Vector2(78, 34), () =>
            {
                MineManager.Instance?.ToggleView();
                RefreshMineUI();
                RefreshBossUI();
                Refresh();
            }, 12, FontStyle.Bold, true);
            _mineToggleBg = mineBtn.GetComponent<Image>();
            _txtMineToggle = mineBtn.GetComponentInChildren<Text>();

            var bossBtn = MakeStyledButton(right, Loc.Text("보스룸", "Boss", "ボス部屋", "首领房"), GameData.Hex("#581c45"), HudSkin.Crimson, new Vector2(88, 34), () =>
            {
                BossRoomManager.Instance?.ToggleView();
                RefreshBossUI();
                RefreshMineUI();
                Refresh();
            }, 12, FontStyle.Bold, true);
            _bossToggleBg = bossBtn.GetComponent<Image>();
            _txtBossToggle = bossBtn.GetComponentInChildren<Text>();

            MakeStyledButton(right, Loc.Text("다음 ▶", "Next ▶", "次へ ▶", "下一波 ▶"), HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(88, 34), () => GameManager.Instance.CallNextWaveEarly(), 12, FontStyle.Bold, true);

            var spdBtn = MakeStyledButton(right, "1x", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(46, 34), () => GameManager.Instance.ToggleSpeed(), 12, FontStyle.Bold);
            _txtSpeed = spdBtn.GetComponentInChildren<Text>();

            var pauseBtn = MakeStyledButton(right, "⏸", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(40, 34), () => GameManager.Instance.TogglePause(), 13, FontStyle.Normal);
            _txtPause = pauseBtn.GetComponentInChildren<Text>();

            var soundBtn = MakeStyledButton(right, "VOL", HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(44, 34), () =>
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

            MakeText(card, icon, 14, accent, new Vector2(12, 0), new Vector2(20, 26), TextAnchor.MiddleCenter, new Vector2(0, 0.5f), FontStyle.Bold);
            MakeText(card, label, 9, HudSkin.TextDim, new Vector2(34, 10), new Vector2(width - 40, 16), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            return MakeText(card, initialVal, 15, accent, new Vector2(34, -7), new Vector2(width - 40, 24), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
        }

        private RectTransform BuildBarPill(Transform parent, string name, float width, out Text mainTxt, out Text rightTxt, out RectTransform fillRt, out Image fillImg, Color accent, string label, string mainVal, string rightVal)
        {
            var card = MakeCard(name, parent, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 0.5f), Vector2.zero, new Vector2(width, 40), false);
            card.gameObject.AddComponent<LayoutElement>().preferredWidth = width;

            MakeText(card, label, 9, HudSkin.TextDim, new Vector2(10, 11), new Vector2(64, 16), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);
            rightTxt = MakeText(card, rightVal, 11, HudSkin.TextPrimary, new Vector2(-10, 11), new Vector2(54, 18), TextAnchor.MiddleRight, new Vector2(1, 0.5f), FontStyle.Bold);
            mainTxt = MakeText(card, mainVal, 13, accent, new Vector2(10, -2), new Vector2(width - 20, 22), TextAnchor.MiddleLeft, new Vector2(0, 0.5f), FontStyle.Bold);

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

            BuildKeycapHint(keysRow, "Space", Loc.Text("소환", "Summon", "召喚", "召唤"), 88f);
            BuildKeycapHint(keysRow, "F", Loc.Text("변환", "Swap", "変換", "转换"), 66f);
            BuildKeycapHint(keysRow, "S", Loc.Text("판매", "Sell", "売却", "出售"), 62f);
            BuildKeycapHint(keysRow, "P", Loc.Text("일시정지", "Pause", "停止", "暂停"), 78f);

            var stBtn = MakeStyledButton(keysRow, Loc.F("E 보관소 ({0})", "E Box ({0})", "E 保管庫 ({0})", "E 仓库 ({0})", 0), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(114, 24), ToggleStorageModal, 10, FontStyle.Bold);
            stBtn.gameObject.AddComponent<LayoutElement>().preferredWidth = 114f;
            _storageKeyBg = stBtn.GetComponent<Image>();
            var stBorder = stBtn.transform.Find("FrameBorder");
            _storageKeyBorder = stBorder != null ? stBorder.GetComponent<Image>() : null;
            _storageKeyTxt = stBtn.GetComponentInChildren<Text>();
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
            contentArea.offsetMax = new Vector2(-8, -206);
            _tabContentAreaRt = contentArea;

            _tabPages[0] = BuildSummonTab(contentArea);
            _tabPages[1] = BuildRecipesTab(contentArea);
            _tabPages[2] = BuildGearTab(contentArea);
            _tabPages[3] = BuildBountyTab(contentArea);

            BuildQuickFooter(dock);
        }

        private void BuildInspectorCard(Transform dock)
        {
            var card = MakeCard("UnitInspector", dock, HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -8), new Vector2(DockWidth - 16f, 152f), true);
            card.pivot = new Vector2(0.5f, 1);
            _inspectorBorder = card.Find("FrameBorder").GetComponent<Image>();
            HudSkin.AddTopGloss(card, 0.06f, 0.35f);

            // Empty State
            _inspectorEmpty = MakeRawRect("EmptyState", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            MakeText(_inspectorEmpty.transform, Loc.Text("◈  선택된 유닛 없음", "◈  No Unit Selected", "◈  ユニット未選択", "◈  未选择单位"), 13, HudSkin.TextMuted, new Vector2(0, 14), new Vector2(280, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            MakeText(_inspectorEmpty.transform, Loc.Text("보드 또는 보스룸의 유닛을 클릭하면\n사거리 · 스탯 · 장비 · 변환 메뉴가 표시됩니다.", "Click a unit on the board, Mine, or Boss Room\nto view range, stats, equip, and actions.", "ボード/鉱山/ボス部屋のユニットを選ぶと\n射程・能力・装備・変換が表示されます。", "点击战场、矿山或首领房中的单位\n即可查看射程、属性、装备与操作。"), 11, HudSkin.TextDim, new Vector2(0, -14), new Vector2(290, 38), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));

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

            // Clickable portrait -> enlarged original illustration viewer
            var zoomBadge = MakePill("ZoomHint", pBox, new Color(0.04f, 0.07f, 0.14f, 0.85f), HudSkin.GoldBright, new Vector2(1, 1), new Vector2(-2, -2), new Vector2(15, 15));
            zoomBadge.pivot = new Vector2(1, 1);
            MakeText(zoomBadge, "+", 11, HudSkin.GoldBright, Vector2.zero, new Vector2(15, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

            var pBtn = pBox.gameObject.AddComponent<Button>();
            var pNav = pBtn.navigation;
            pNav.mode = Navigation.Mode.None;
            pBtn.navigation = pNav;
            pBtn.targetGraphic = _selPortraitBg;
            pBtn.onClick.AddListener(() => { OpenPortraitViewer(); ClearEventSelection(); });

            // Header row: Tier pill + Name + Lock button
            var tierPill = MakePill("TierPill", _inspectorFilled.transform, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0, 1), new Vector2(86, -9), new Vector2(42, 18));
            tierPill.pivot = new Vector2(0, 1);
            _selTierPillBg = tierPill.GetComponent<Image>();
            _selTierPillTxt = MakeText(tierPill, Loc.Tier(UnitTier.Common), 10, Color.white, Vector2.zero, new Vector2(42, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _selTierPillTxt.verticalOverflow = VerticalWrapMode.Truncate;
            _selTierPillTxt.resizeTextForBestFit = true;
            _selTierPillTxt.resizeTextMinSize = 6;
            _selTierPillTxt.resizeTextMaxSize = 10;

            _selNameTxt = MakeText(_inspectorFilled.transform, "", 13, HudSkin.TextPrimary, new Vector2(133, -7), new Vector2(124, 22), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _selNameTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            _selNameTxt.verticalOverflow = VerticalWrapMode.Truncate;
            _selNameTxt.resizeTextForBestFit = true;
            _selNameTxt.resizeTextMinSize = 7;
            _selNameTxt.resizeTextMaxSize = 13;

            var lockBtn = MakeStyledButton(_inspectorFilled.transform, Loc.Text("🔓 잠금", "🔓 Lock", "🔓 ロック", "🔓 锁定"), GameData.Hex("#28354d"), HudSkin.BorderDefault, new Vector2(54, 22), () => GameManager.Instance.ToggleSellLockSelected(), 10, FontStyle.Bold);
            var lockRt = lockBtn.GetComponent<RectTransform>();
            lockRt.anchorMin = new Vector2(1, 1);
            lockRt.anchorMax = new Vector2(1, 1);
            lockRt.pivot = new Vector2(1, 1);
            lockRt.anchoredPosition = new Vector2(-8, -8);
            _sellLockBtnObj = lockBtn.gameObject;
            _sellLockBtnImg = lockBtn.GetComponent<Image>();
            _txtSellLockBtn = lockBtn.GetComponentInChildren<Text>();

            // Secondary tag line (BossRoom / Gear count)
            _selTagTxt = MakeText(_inspectorFilled.transform, "", 10, HudSkin.Sky, new Vector2(86, -31), new Vector2(230, 16), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _selTagTxt.verticalOverflow = VerticalWrapMode.Truncate;
            _selTagTxt.resizeTextForBestFit = true;
            _selTagTxt.resizeTextMinSize = 7;
            _selTagTxt.resizeTextMaxSize = 10;

            // Stat chips row (ATK / SPD / RNG / KILL)
            var statsRow = MakeRawRect("StatsRow", _inspectorFilled.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(86, -50), new Vector2(230, 24));
            var shlg = statsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            shlg.spacing = 4f;
            shlg.childControlWidth = false;
            shlg.childControlHeight = false;
            shlg.childForceExpandWidth = false;
            shlg.childForceExpandHeight = false;

            _selStatAtk = MakeStatChip(statsRow, Loc.Text("공", "A", "攻", "攻"), HudSkin.GoldBright, 62f);
            _selStatSpd = MakeStatChip(statsRow, Loc.Text("속", "S", "速", "速"), HudSkin.Sky, 58f);
            _selStatRng = MakeStatChip(statsRow, Loc.Text("사", "R", "射", "射"), HudSkin.Emerald, 48f);
            _selStatKill = MakeStatChip(statsRow, Loc.Text("킬", "K", "殺", "杀"), GameData.Hex("#ff9eb3"), 48f);

            // Short description area (clean 2-line space above action buttons)
            _selDescTxt = MakeText(_inspectorFilled.transform, "", 10, HudSkin.TextBody, new Vector2(10, -80), new Vector2(304, 30), TextAnchor.MiddleLeft, new Vector2(0, 1));
            _selDescTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            _selDescTxt.verticalOverflow = VerticalWrapMode.Truncate;
            _selDescTxt.resizeTextForBestFit = true;
            _selDescTxt.resizeTextMinSize = 7;
            _selDescTxt.resizeTextMaxSize = 10;

            // Action Buttons Row (Sell / Convert / Mine / BossRoom)
            var actRow = MakeRawRect("ActionRow", _inspectorFilled.transform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(-18, 30));
            var ahlg = actRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ahlg.spacing = 4f;
            ahlg.childControlWidth = true;
            ahlg.childControlHeight = true;
            ahlg.childForceExpandWidth = true;
            ahlg.childForceExpandHeight = true;

            var sellBtn = MakeStyledButton(actRow, Loc.Text("판매 (S)", "Sell (S)", "売却 (S)", "出售 (S)"), HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(72, 30), () => GameManager.Instance.SellSelected(), 10, FontStyle.Bold, true);
            _sellBtnObj = sellBtn.gameObject;
            _txtSellBtn = sellBtn.GetComponentInChildren<Text>();

            var convertBtn = MakeStyledButton(actRow, Loc.Text("변환 (F)", "Swap (F)", "変換 (F)", "转换 (F)"), HudSkin.SkyDark, HudSkin.Sky, new Vector2(78, 30), () => GameManager.Instance.ConvertSelected(), 10, FontStyle.Bold, true);
            _convertBtnObj = convertBtn.gameObject;
            _txtConvertBtn = convertBtn.GetComponentInChildren<Text>();

            var sendMineBtn = MakeStyledButton(actRow, Loc.Text("광산 (G)", "Mine (G)", "鉱山 (G)", "矿山 (G)"), GameData.Hex("#4a3614"), HudSkin.GoldBright, new Vector2(72, 30), () =>
            {
                if (MineManager.Instance != null && MineManager.Instance.IsInMine && MineManager.Instance.GetSelectedUnit() != null)
                    MineManager.Instance.RecallSelectedUnit();
                else
                    GameManager.Instance.SendSelectedToMine();
                Refresh();
            }, 10, FontStyle.Bold, true);
            _sendMineBtnObj = sendMineBtn.gameObject;
            _txtSendMineBtn = sendMineBtn.GetComponentInChildren<Text>();

            var sendBossBtn = MakeStyledButton(actRow, Loc.Text("보스 (B)", "Boss (B)", "ボス (B)", "首领 (B)"), HudSkin.VioletDark, HudSkin.Violet, new Vector2(72, 30), () =>
            {
                if (BossRoomManager.Instance != null && BossRoomManager.Instance.IsInBossRoom && BossRoomManager.Instance.GetSelectedUnit() != null)
                    BossRoomManager.Instance.RecallSelectedUnit();
                else if (GameManager.Instance != null && GameManager.Instance.GetActiveSelectedUnit() == null && !string.IsNullOrEmpty(GameManager.Instance.SelectedStorageUnitId))
                    GameManager.Instance.WithdrawUnitFromStorage(GameManager.Instance.SelectedStorageUnitId);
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
            var strip = MakeRawRect("TabStrip", dock, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -166), new Vector2(DockWidth - 16f, 34f));
            var hlg = strip.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            string[] labels =
            {
                Loc.Text("소환·강화", "Summon", "召喚·強化", "召唤·强化"),
                Loc.Text("조합식", "Recipes", "レシピ", "合成表"),
                Loc.Text("장비", "Equip", "装備", "装备"),
                Loc.Text("현상금", "Bounty", "賞金首", "悬赏"),
            };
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
            bool hideFooter = tab == DockTab.Gear;
            if (_quickFooterObj != null) _quickFooterObj.SetActive(!hideFooter);
            if (_tabContentAreaRt != null) _tabContentAreaRt.offsetMin = new Vector2(8f, hideFooter ? 8f : 62f);
            if (tab == DockTab.Gear) RefreshGearUI();
            if (tab == DockTab.Bounty) RefreshBountyUI();
            if (tab == DockTab.Recipes) RefreshRecipes();
        }

        private void BuildQuickFooter(Transform dock)
        {
            var footer = MakeRawRect("QuickFooter", dock, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(-16, 46));
            _quickFooterObj = footer.gameObject;
            var hlg = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var summonBtn = MakeStyledButton(footer, Loc.F("✦ 유닛 소환 ({0}G)", "✦ Summon Unit ({0}G)", "✦ ユニット召喚 ({0}G)", "✦ 召唤单位 ({0}G)", 10), GameData.Hex("#e0981f"), HudSkin.GoldBright, new Vector2(DockWidth - 16f, 46), () => GameManager.Instance.SummonRandom(), 14, FontStyle.Bold, true);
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
            MakeSectionHeader(inner, Loc.Text("고급 도박 소환", "Gem Gamble", "高級ガチャ", "宝石抽取"), Loc.Text("젬 소모", "Gems", "ジェム消費", "消耗宝石"), y, HudSkin.Sky);
            y -= 20f;

            var gRow = MakeRawRect("GambleRow", inner, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(0, 66));
            var ghlg = gRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            ghlg.spacing = 6f;
            ghlg.childControlWidth = true;
            ghlg.childControlHeight = true;
            ghlg.childForceExpandWidth = true;
            ghlg.childForceExpandHeight = true;

            BuildGambleCard(gRow, Loc.Text("희귀+ 도전", "Rare+ Roll", "希少+ 挑戦", "稀有+ 抽取"), "1◆", GameData.TierBgColors[UnitTier.Rare], GameData.TierColors[UnitTier.Rare], () => GameManager.Instance.Gamble("rare"));
            BuildGambleCard(gRow, Loc.Text("영웅+ 도전", "Epic+ Roll", "英雄+ 挑戦", "史诗+ 抽取"), "2◆", GameData.TierBgColors[UnitTier.Epic], GameData.TierColors[UnitTier.Epic], () => GameManager.Instance.Gamble("epic"));
            BuildGambleCard(gRow, Loc.Text("전설 도전", "Legend Roll", "伝説 挑戦", "传说 抽取"), "3◆", GameData.TierBgColors[UnitTier.Legend], GameData.TierColors[UnitTier.Legend], () => GameManager.Instance.Gamble("legend"));
            y -= 76f;

            MakeSectionHeader(inner, Loc.Text("선택 두루마리", "Unit Scrolls", "選択の巻物", "自选卷轴"), Loc.Text("보유 시 사용 가능", "Use when owned", "所持時のみ使用可", "持有时可使用"), y, HudSkin.GoldBright);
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

            MakeSectionHeader(inner, Loc.Text("등급 강화", "Tier Upgrades", "等級強化", "品级强化"), Loc.Text("공격력 +20% / Lv", "ATK +20% / Lv", "攻撃力 +20% / Lv", "攻击力 +20% / 级"), y, HudSkin.GoldBright);
            y -= 20f;

            BuildUpgradeRow(inner, Loc.Text("일반 · 고급 · 희귀", "Common · Unc · Rare", "一般 · 高級 · 希少", "普通 · 精良 · 稀有"), GameData.TierColors[UnitTier.Rare], HudSkin.BgCard, HudSkin.BorderDefault, y,
                out _txtUpgCommonLv, out _txtUpgCommonBonus, out _txtUpgCommonCost, () => GameManager.Instance.Upgrade("common"));
            y -= 49f;
            BuildUpgradeRow(inner, Loc.Text("영웅 · 전설", "Epic · Legend", "英雄 · 伝説", "史诗 · 传说"), GameData.TierColors[UnitTier.Epic], HudSkin.BgCard, GameData.Hex("#6d3a9e"), y,
                out _txtUpgEpicLv, out _txtUpgEpicBonus, out _txtUpgEpicCost, () => GameManager.Instance.Upgrade("epic"));
            y -= 49f;
            BuildUpgradeRow(inner, Loc.Text("신화 ~ 신성", "Mythic ~ Divine", "神話 ~ 神聖", "神话 ~ 神圣"), GameData.TierColors[UnitTier.Mythic], GameData.Hex("#2a1324"), HudSkin.Crimson, y,
                out _txtUpgMythicLv, out _txtUpgMythicBonus, out _txtUpgMythicCost, () => GameManager.Instance.Upgrade("mythic"));
            y -= 54f;

            MakeSectionHeader(inner, Loc.Text("전투 브리핑", "Battle Briefing", "戦闘ブリーフ", "战斗简报"), Loc.Text("실시간", "Live", "リアルタイム", "实时"), y, HudSkin.Emerald);
            y -= 20f;

            var brief = MakeCard("BriefCard", inner, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(DockWidth - 16f, 64f), false);
            brief.pivot = new Vector2(0.5f, 1);
            _txtBriefDiff = MakeText(brief, "", 10, HudSkin.TextPrimary, new Vector2(10, -7), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtBriefBoss = MakeText(brief, "", 10, GameData.Hex("#f9a8d4"), new Vector2(10, -24), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
            _txtBriefGear = MakeText(brief, "", 10, HudSkin.TextMuted, new Vector2(10, -41), new Vector2(302, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));

            return page.gameObject;
        }

        private readonly Dictionary<UnitTier, Text> _scrollCostTexts = new();
        private readonly Dictionary<UnitTier, Image> _scrollCardBgs = new();

        private void BuildScrollCard(Transform parent, UnitTier tier, UnityEngine.Events.UnityAction onClick)
        {
            Color bg = GameData.TierBgColors[tier];
            Color accent = GameData.TierColors[tier];
            int count = GameManager.Instance != null ? GameManager.Instance.GetOwnedScrollCount(tier) : 0;

            var go = new GameObject($"Scroll_{tier}");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = HudSkin.PanelFill;
            img.type = Image.Type.Sliced;
            img.color = count > 0 ? bg : new Color(bg.r, bg.g, bg.b, 0.45f);
            _scrollCardBgs[tier] = img;
            HudSkin.AddTopGloss(go.transform, 0.14f, 0.4f);
            HudSkin.AddBorder(go.transform, accent, true);

            MakeText(go.transform, Loc.Text("두루마리", "SCROLL", "巻物", "卷轴"), 7, HudSkin.TextDim, new Vector2(0, 16), new Vector2(56, 12), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
            var scrollTierTxt = MakeText(go.transform, Loc.Tier(tier), 11, accent, new Vector2(0, 3), new Vector2(56, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            scrollTierTxt.raycastTarget = false;
            scrollTierTxt.resizeTextForBestFit = true;
            scrollTierTxt.resizeTextMinSize = 7;
            scrollTierTxt.resizeTextMaxSize = 11;

            var costPill = MakePill("Count", go.transform, HudSkin.BgDeep, accent, new Vector2(0.5f, 0), new Vector2(0, 5), new Vector2(52, 16));
            costPill.pivot = new Vector2(0.5f, 0);
            var costTxt = MakeText(costPill, $"×{count}", 9, count > 0 ? HudSkin.GoldBright : HudSkin.TextDim, Vector2.zero, new Vector2(52, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            costTxt.raycastTarget = false;
            _scrollCostTexts[tier] = costTxt;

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

            _scrollModalTitle = MakeText(card, Loc.Text("선택 두루마리", "Unit Scroll", "選択の巻物", "自选卷轴"), 15, HudSkin.GoldBright, new Vector2(0, -16), new Vector2(420, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, Loc.Text("원하는 유닛을 선택하면 보유 두루마리 1개를 소모해 배치됩니다.", "Pick a unit to consume 1 owned scroll and place it.", "ユニットを選ぶと所持巻物1個を消費して配置されます。", "选择单位后将消耗1张持有卷轴并立即放置。"), 10, HudSkin.TextMuted, new Vector2(0, -42), new Vector2(420, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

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

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC)", "Close (ESC)", "閉じる (ESC)", "关闭 (ESC)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(140, 34), () => _scrollModalObj.SetActive(false), 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14));

            _scrollModalObj.SetActive(false);
        }

        private void OpenScrollPicker(UnitTier tier)
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Mode != GameMode.Playing) return;
            if (!gm.IsScrollUnlocked(tier)) return;
            int owned = gm.GetOwnedScrollCount(tier);
            if (owned <= 0)
            {
                gm.UseScrollAndSpawn(GameData.UnitsByTier[tier][0]); // logs "No scroll owned" cleanly
                return;
            }
            if (_scrollModalObj == null || _scrollModalList == null) return;

            Color tc = GameData.TierColors[tier];
            _scrollModalTitle.text = Loc.F("{0} 선택 두루마리 (보유 ×{1})", "{0} Scroll (Owned ×{1})", "{0} 選択の巻物 (所持 ×{1})", "{0} 自选卷轴 (持有 ×{1})", Loc.Tier(tier), owned);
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

                    MakeText(row, Loc.UnitName(unitId), 13, tc, new Vector2(62, -7), new Vector2(240, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    MakeText(row, Loc.F("공 {0:0} · 속 {1:0.00} · 사 {2:0.0}", "ATK {0:0} · SPD {1:0.00} · RNG {2:0.0}", "攻 {0:0} · 速 {1:0.00} · 射 {2:0.0}", "攻 {0:0} · 速 {1:0.00} · 射 {2:0.0}", def.Damage, def.FireRate, def.Range), 10, HudSkin.TextPrimary, new Vector2(62, -26), new Vector2(250, 15), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    MakeText(row, Loc.UnitDesc(unitId), 9, HudSkin.TextMuted, new Vector2(62, -42), new Vector2(255, 14), TextAnchor.MiddleLeft, new Vector2(0, 1));

                    var buyBtn = MakeStyledButton(row, Loc.Text("사용 · 배치", "Use Scroll", "使用 · 配置", "使用卷轴"), HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(88, 34), () =>
                    {
                        GameManager.Instance.UseScrollAndSpawn(idCopy);
                        _scrollModalObj.SetActive(false);
                        Refresh();
                    }, 10, FontStyle.Bold, true);
                    SetAnchorPos(buyBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-8, 0));
                    buyBtn.interactable = owned > 0;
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

            var card = MakeCard("Modal", _escMenuObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 456), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            MakeText(card, "MENU", 20, HudSkin.GoldBright, new Vector2(0, -20), new Vector2(280, 28), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, Loc.Text("게임이 일시정지되었습니다.", "Game Paused", "ゲームが一時停止中です。", "游戏已暂停。"), 11, HudSkin.TextMuted, new Vector2(0, -50), new Vector2(280, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            var resumeBtn = MakeStyledButton(card, Loc.Text("▶ 계속하기 (ESC)", "▶ Resume (ESC)", "▶ 再開 (ESC)", "▶ 继续 (ESC)"), HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(250, 42), CloseEscMenu, 13, FontStyle.Bold, true);
            SetAnchorPos(resumeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -86));

            var codexBtn = MakeStyledButton(card, Loc.Text("📖 유닛 도감", "📖 Unit Codex", "📖 ユニット図鑑", "📖 单位图鉴"), HudSkin.SkyDark, HudSkin.Sky, new Vector2(250, 42), OpenCodexModal, 13, FontStyle.Bold, true);
            SetAnchorPos(codexBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -138));

            // 3-way Screen Shake toggle row
            var shakeDefs = new (ScreenShakeMode mode, string label)[]
            {
                (ScreenShakeMode.On, Loc.Text("진동 ON", "Shake ON", "振動 ON", "震动 开")),
                (ScreenShakeMode.Reduced, Loc.Text("진동 감소", "Shake Low", "振動 弱", "震动 弱")),
                (ScreenShakeMode.Off, Loc.Text("진동 OFF", "Shake OFF", "振動 OFF", "震动 关")),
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

            // 3-way Effect toggle row
            var effectDefs = new (EffectMode mode, string label)[]
            {
                (EffectMode.On, Loc.Text("이펙트 ON", "FX ON", "演出 ON", "特效 开")),
                (EffectMode.Reduced, Loc.Text("이펙트 감소", "FX Low", "演出 弱", "特效 弱")),
                (EffectMode.Off, Loc.Text("이펙트 OFF", "FX OFF", "演出 OFF", "特效 关")),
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

            var langBtn = MakeStyledButton(card, $"🌐 {Loc.Text("언어", "Language", "言語", "语言")}: {Loc.LangNativeName(Loc.Current)}", HudSkin.BgCard, HudSkin.BorderGold, new Vector2(250, 38), OpenLanguageModal, 12, FontStyle.Bold, true);
            SetAnchorPos(langBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -288));

            var dispBtn = MakeStyledButton(card, GetDisplayModeLabel(), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(250, 36), ToggleDisplayMode, 12, FontStyle.Bold, true);
            SetAnchorPos(dispBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -336));
            _txtEscDisplayMode = dispBtn.GetComponentInChildren<Text>();

            var titleBtn = MakeStyledButton(card, Loc.Text("메인 메뉴", "Main Menu", "タイトルへ", "返回标题"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(121, 40), () =>
            {
                _escPausedByMenu = false;
                _escMenuObj.SetActive(false);
                if (_codexModalObj != null) _codexModalObj.SetActive(false);
                if (_langModalObj != null) _langModalObj.SetActive(false);
                GameManager.Instance?.ReturnToTitle();
            }, 12, FontStyle.Bold, true);
            SetAnchorPos(titleBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-64.5f, -384));

            var quitBtn = MakeStyledButton(card, Loc.Text("게임 종료", "Quit Game", "ゲーム終了", "退出游戏"), HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(121, 40), QuitGame, 12, FontStyle.Bold, true);
            SetAnchorPos(quitBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(64.5f, -384));

            _escMenuObj.SetActive(false);
        }

        private static string GetDisplayModeLabel()
        {
            bool windowed = Screen.fullScreenMode == FullScreenMode.Windowed;
            return windowed
                ? Loc.Text("화면: 창모드 → 전체화면", "Display: Windowed → Full", "画面: ウィンドウ → 全画面", "显示: 窗口 → 全屏")
                : Loc.Text("화면: 전체화면 → 창모드", "Display: Full → Windowed", "画面: 全画面 → ウィンドウ", "显示: 全屏 → 窗口");
        }

        private void ToggleDisplayMode()
        {
            bool toWindowed = Screen.fullScreenMode != FullScreenMode.Windowed;
            ApplyDisplayMode(toWindowed, true);
            if (_txtEscDisplayMode != null) _txtEscDisplayMode.text = GetDisplayModeLabel();
        }

        private static void ApplyDisplayMode(bool windowed, bool savePref)
        {
            if (windowed)
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            else
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);

            if (savePref)
            {
                PlayerPrefs.SetInt(WindowedPrefKey, windowed ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void BuildLanguageModal(Transform canvas)
        {
            _langModalObj = MakeRawRect("LanguageModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dim = _langModalObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.06f, 0.82f);
            var dimBtn = _langModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(CloseLanguageModal);

            var card = MakeCard("Modal", _langModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 290), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            var headerRow = MakeRawRect("LangHeader", card, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(380, 24));
            var hhlg = headerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hhlg.spacing = 6f;
            hhlg.childAlignment = TextAnchor.MiddleCenter;
            hhlg.childControlWidth = false;
            hhlg.childControlHeight = false;
            hhlg.childForceExpandWidth = false;
            hhlg.childForceExpandHeight = false;

            var hParts = new (GameLang lang, string txt, float w)[]
            {
                (GameLang.En, "LANGUAGE", 86f),
                (GameLang.En, "/", 8f),
                (GameLang.Ko, "언어", 36f),
                (GameLang.En, "/", 8f),
                (GameLang.Ja, "言語", 36f),
                (GameLang.En, "/", 8f),
                (GameLang.Zh, "语言", 36f),
            };
            foreach (var hp in hParts)
            {
                var ht = MakeText(headerRow, hp.txt, 15, HudSkin.GoldBright, Vector2.zero, new Vector2(hp.w, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                ht.font = Loc.GetFont(hp.lang);
            }
            MakeText(card, Loc.Text("원하는 표시 언어를 선택하세요.", "Select display language.", "表示言語を選択してください。", "请选择显示语言。"), 11, HudSkin.TextMuted, new Vector2(0, -44), new Vector2(380, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            var langs = new (GameLang lang, string native, string sub, Color accent)[]
            {
                (GameLang.Ko, "한국어", "Korean · KO", GameData.Hex("#38bdf8")),
                (GameLang.En, "English", "English · EN", GameData.Hex("#86efac")),
                (GameLang.Ja, "日本語", "Japanese · JA", GameData.Hex("#f472b6")),
                (GameLang.Zh, "简体中文", "Simplified Chinese · ZH", GameData.Hex("#facc15")),
            };

            for (int i = 0; i < langs.Length; i++)
            {
                var item = langs[i];
                int row = i / 2;
                int col = i % 2;
                float bw = 176f;
                float bh = 68f;
                float gapX = 12f;
                float x = col == 0 ? -(bw * 0.5f + gapX * 0.5f) : (bw * 0.5f + gapX * 0.5f);
                float y = row == 0 ? -78f : -158f;
                bool active = Loc.Current == item.lang;

                var lCard = MakeCard($"Lang_{item.lang}", card, active ? Color.Lerp(HudSkin.BgCard, item.accent, 0.25f) : HudSkin.BgWell, active ? HudSkin.GoldBright : item.accent, new Vector2(0.5f, 1), new Vector2(x, y), new Vector2(bw, bh), active);
                lCard.pivot = new Vector2(0.5f, 1);
                HudSkin.AddTopGloss(lCard, active ? 0.16f : 0.06f, 0.4f);

                var nativeTxt = MakeText(lCard, active ? $"✓ {item.native}" : item.native, 16, active ? HudSkin.GoldBright : Color.white, new Vector2(0, 9), new Vector2(160, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                nativeTxt.font = Loc.GetFont(item.lang);
                nativeTxt.raycastTarget = false;
                var subTxt = MakeText(lCard, item.sub, 10, active ? Color.white : HudSkin.TextMuted, new Vector2(0, -14), new Vector2(160, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));
                subTxt.font = Loc.GetFont(GameLang.En);
                subTxt.raycastTarget = false;

                var langCopy = item.lang;
                var lBtn = lCard.gameObject.AddComponent<Button>();
                var lNav = lBtn.navigation;
                lNav.mode = Navigation.Mode.None;
                lBtn.navigation = lNav;
                lBtn.onClick.AddListener(() =>
                {
                    if (_langModalObj != null) _langModalObj.SetActive(false);
                    Loc.SetLang(langCopy);
                    ClearEventSelection();
                });
            }

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC)", "Close (ESC)", "閉じる (ESC)", "关闭 (ESC)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(150, 34), CloseLanguageModal, 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14));

            _langModalObj.SetActive(false);
        }

        private void OpenLanguageModal()
        {
            if (_langModalObj == null) return;
            _langModalObj.SetActive(true);
            _langModalObj.transform.SetAsLastSibling();
        }

        private void CloseLanguageModal()
        {
            if (_langModalObj != null) _langModalObj.SetActive(false);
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

        private void BuildStorageModal(Transform canvas)
        {
            // Cover only the playable board area so TopBar, BottomBar & RightDock (Inspector/Recipes) stay interactive!
            _storageModalObj = MakeRawRect("StorageModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var modalRt = _storageModalObj.GetComponent<RectTransform>();
            modalRt.offsetMin = new Vector2(0f, BottomBarH);
            modalRt.offsetMax = new Vector2(-DockWidth - 8f, -TopBarH);
            var dim = _storageModalObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.06f, 0.72f);
            var dimBtn = _storageModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(CloseStorageModal);

            var card = MakeCard("Modal", _storageModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(660, 476), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 18f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            MakeText(card, Loc.Text("유닛 보관소 (E)", "Unit Storage (E)", "ユニット保管庫 (E)", "单位仓库 (E)"), 18, HudSkin.GoldBright, new Vector2(20, -14), new Vector2(200, 26), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _storageCountTxt = MakeText(card, "", 11, HudSkin.TextMuted, new Vector2(198, -18), new Vector2(110, 20), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);

            // Store all Legend- units from main field button left of Storage ON/OFF
            var storeAllBtn = MakeStyledButton(card, Loc.Text("모든 유닛 넣기", "Store All", "全ユニット保管", "全部存入"), HudSkin.SkyDark, HudSkin.Sky, new Vector2(142, 30), () =>
            {
                GameManager.Instance?.StoreAllLegendOrBelowFromBoard();
                RefreshStorageUI();
            }, 11, FontStyle.Bold, true);
            SetAnchorPos(storeAllBtn.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-172, -12));

            // Auto-store toggle button (보관함 ON / OFF)
            var toggleBtn = MakeStyledButton(card, Loc.Text("보관함 OFF", "Storage OFF", "保管庫 OFF", "仓库 OFF"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(146, 30), () =>
            {
                GameManager.Instance?.ToggleStorageAutoMode();
                RefreshStorageUI();
            }, 12, FontStyle.Bold, true);
            SetAnchorPos(toggleBtn.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-18, -12));
            _storageToggleBg = toggleBtn.GetComponent<Image>();
            var tb = toggleBtn.transform.Find("FrameBorder");
            _storageToggleBorder = tb != null ? tb.GetComponent<Image>() : null;
            _storageToggleTxt = toggleBtn.GetComponentInChildren<Text>();

            var stSubTxt = MakeText(card, Loc.Text("전설 이하만 보관 · ON 시 뽑기/도박/두루마리 자동 보관 · 더블클릭: 1기씩 이동 · F: 변환", "Legend & below only · ON auto-stores summons/gambles/scrolls · Double-click: move 1 · F: Swap", "伝説以下のみ保管 · ON時は召喚/ガチャ/巻物を自動保管 · ダブルクリック: 1体ずつ移動 · F: 変換", "仅限传说及以下 · 开启后自动存入抽取/卷轴 · 双击: 每次移动1个 · F: 转换"),
                10, HudSkin.TextMuted, new Vector2(20, -45), new Vector2(620, 18), TextAnchor.MiddleLeft, new Vector2(0, 1));
            stSubTxt.resizeTextForBestFit = true;
            stSubTxt.resizeTextMinSize = 7;
            stSubTxt.resizeTextMaxSize = 10;
            stSubTxt.verticalOverflow = VerticalWrapMode.Truncate;

            // Tier filter chips (All + Common..Legend)
            _storageFilterBtns.Clear();
            UnitTier?[] tiers = { null, UnitTier.Common, UnitTier.Uncommon, UnitTier.Rare, UnitTier.Epic, UnitTier.Legend };
            var fRow = MakeRawRect("StorageFilterRow", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -68), new Vector2(-36, 24));
            var fhlg = fRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fhlg.spacing = 4f;
            fhlg.childControlWidth = true;
            fhlg.childControlHeight = true;
            fhlg.childForceExpandWidth = true;
            fhlg.childForceExpandHeight = true;

            for (int i = 0; i < tiers.Length; i++)
            {
                var tOpt = tiers[i];
                string label = tOpt.HasValue ? Loc.Tier(tOpt.Value) : Loc.Text("전체", "All", "全て", "全部");
                Color accent = tOpt.HasValue ? GameData.TierColors[tOpt.Value] : HudSkin.GoldBright;
                var fBtn = MakeStyledButton(fRow, label, HudSkin.BgWell, accent, new Vector2(80, 24), () =>
                {
                    _storageFilterTier = tOpt;
                    RefreshStorageUI();
                }, 10, FontStyle.Bold);
                var fBg = fBtn.GetComponent<Image>();
                var fBorder = fBtn.transform.Find("FrameBorder").GetComponent<Image>();
                var fTxt = fBtn.GetComponentInChildren<Text>();
                _storageFilterBtns.Add((tOpt, fBg, fBorder, fTxt));
            }

            // Scrollable 5-column grid
            var scrollObj = MakeRawRect("StorageScroll", card, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(18, 56);
            scrollObj.offsetMax = new Vector2(-18, -100);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.50f);
            scrollObj.gameObject.AddComponent<RectMask2D>();
            var sr = scrollObj.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 36f;

            var content = MakeRawRect("Content", scrollObj, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(114f, 102f);
            grid.spacing = new Vector2(8f, 8f);
            grid.padding = new RectOffset(8, 8, 8, 8);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = content;
            _storageGrid = content;

            _storageEmptyObj = new GameObject("StorageEmpty");
            _storageEmptyObj.transform.SetParent(scrollObj, false);
            var emptyRt = _storageEmptyObj.AddComponent<RectTransform>();
            emptyRt.anchorMin = Vector2.zero;
            emptyRt.anchorMax = Vector2.one;
            emptyRt.offsetMin = new Vector2(20, 20);
            emptyRt.offsetMax = new Vector2(-20, -20);
            MakeText(_storageEmptyObj.transform, Loc.Text("보관된 유닛이 없습니다.\n\n[보관함 ON]을 켜거나 메인 필드 유닛을 더블클릭해 보관하세요.", "No stored units yet.\n\nTurn [Storage ON] or double-click a Legend- unit on the board.", "保管中のユニットはいません。\n\n[保管庫 ON]にするか、盤面のユニットをダブルクリックで保管。", "仓库中暂无单位。\n\n开启 [仓库 ON] 或双击主战场单位即可存入。"),
                12, HudSkin.TextMuted, Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f)).GetComponent<RectTransform>().sizeDelta = new Vector2(540, 100);

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC / E)", "Close (ESC / E)", "閉じる (ESC / E)", "关闭 (ESC / E)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(160, 34), CloseStorageModal, 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12));

            _storageModalObj.SetActive(false);
        }

        private void ToggleStorageModal()
        {
            if (_storageModalObj == null) return;
            if (_storageModalObj.activeSelf) CloseStorageModal();
            else OpenStorageModal();
        }

        private void OpenStorageModal()
        {
            var gm = GameManager.Instance;
            if (_storageModalObj == null || gm == null || gm.Mode != GameMode.Playing) return;
            _lastStorageClickId = null;
            _lastStorageClickTime = -10f;
            RefreshStorageUI();
            _storageModalObj.SetActive(true);
            _storageModalObj.transform.SetAsLastSibling();
        }

        private void CloseStorageModal()
        {
            if (_storageModalObj != null) _storageModalObj.SetActive(false);
        }

        private void RefreshStorageUI()
        {
            var gm = GameManager.Instance;
            if (gm == null || _storageGrid == null) return;

            bool autoOn = gm.StorageAutoMode;
            if (_storageToggleTxt != null)
                _storageToggleTxt.text = autoOn
                    ? Loc.Text("보관함 ON", "Storage ON", "保管庫 ON", "仓库 ON")
                    : Loc.Text("보관함 OFF", "Storage OFF", "保管庫 OFF", "仓库 OFF");
            if (_storageToggleBg != null)
                _storageToggleBg.color = autoOn ? HudSkin.EmeraldDark : HudSkin.BgWell;
            if (_storageToggleBorder != null)
                _storageToggleBorder.color = autoOn ? HudSkin.Emerald : HudSkin.BorderDefault;
            if (_storageToggleTxt != null)
                _storageToggleTxt.color = autoOn ? HudSkin.Emerald : HudSkin.TextMuted;

            if (_storageCountTxt != null)
                _storageCountTxt.text = Loc.F("총 {0}기", "Total {0}", "合計 {0}体", "共 {0} 个", gm.GetStoredTotalCount());

            foreach (var (tOpt, bg, border, txt) in _storageFilterBtns)
            {
                bool active = tOpt == _storageFilterTier;
                Color accent = tOpt.HasValue ? GameData.TierColors[tOpt.Value] : HudSkin.GoldBright;
                bg.color = active ? Color.Lerp(HudSkin.BgWell, accent, 0.28f) : HudSkin.BgWell;
                border.color = active ? accent : HudSkin.BorderSubtle;
                txt.color = active ? Color.white : accent;
            }

            for (int i = _storageGrid.childCount - 1; i >= 0; i--)
                Destroy(_storageGrid.GetChild(i).gameObject);

            var entries = new List<(string id, int count, UnitDef def)>();
            foreach (var kv in gm.UnitStorage)
            {
                if (kv.Value <= 0 || !GameData.Units.TryGetValue(kv.Key, out var def)) continue;
                if (_storageFilterTier.HasValue && def.Tier != _storageFilterTier.Value) continue;
                entries.Add((kv.Key, kv.Value, def));
            }
            entries.Sort((a, b) =>
            {
                int cmp = ((int)b.def.Tier).CompareTo((int)a.def.Tier);
                return cmp != 0 ? cmp : string.Compare(Loc.UnitName(a.id), Loc.UnitName(b.id), System.StringComparison.Ordinal);
            });

            if (_storageEmptyObj != null)
                _storageEmptyObj.SetActive(entries.Count == 0);

            foreach (var (id, count, def) in entries)
            {
                Color tc = GameData.TierColors[def.Tier];
                Color tbg = GameData.TierBgColors[def.Tier];
                bool isSel = gm.SelectedStorageUnitId == id;
                bool hasMark = gm.TargetStoredMarks.TryGetValue(id, out var sMark);
                Color amber = GameData.Hex("#f59e0b");
                Color borderCol = isSel ? Color.white
                    : (hasMark ? (sMark.markKind == 1 ? HudSkin.Emerald : amber) : tc);
                Color cardBg = hasMark
                    ? Color.Lerp(tbg, sMark.markKind == 1 ? HudSkin.EmeraldDark : GameData.Hex("#4a2d08"), 0.36f)
                    : tbg;

                var cell = MakeCard($"St_{id}", _storageGrid, cardBg, borderCol, new Vector2(0, 1), Vector2.zero, new Vector2(114, 102), isSel || hasMark);
                HudSkin.AddTopGloss(cell, 0.12f, 0.4f);

                var iconObj = new GameObject("Icon");
                iconObj.transform.SetParent(cell, false);
                var iconImg = iconObj.AddComponent<Image>();
                iconImg.sprite = PixelSpriteGenerator.GetUnitSprite(id);
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
                var irt = iconObj.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.5f, 0.5f);
                irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.pivot = new Vector2(0.5f, 0.5f);
                irt.anchoredPosition = new Vector2(0, hasMark ? 13 : 10);
                irt.sizeDelta = new Vector2(48, 48);

                // Count badge (x4, x10)
                var badge = MakePill("Count", cell, HudSkin.BgDeep, HudSkin.GoldBright, new Vector2(1, 1), new Vector2(-5, -5), new Vector2(38, 18));
                badge.pivot = new Vector2(1, 1);
                var cntTxt = MakeText(badge, $"x{count}", 10, HudSkin.GoldBright, Vector2.zero, new Vector2(38, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                cntTxt.raycastTarget = false;
                cntTxt.resizeTextForBestFit = true;
                cntTxt.resizeTextMinSize = 7;
                cntTxt.resizeTextMaxSize = 10;

                // Recipe target checkmark badge (emerald ✓ = direct, amber ✓ = sub-recipe)
                if (hasMark)
                {
                    Color mCol = sMark.markKind == 1 ? HudSkin.Emerald : amber;
                    var chkPill = MakePill("TargetCheck", cell, mCol, Color.white, new Vector2(0, 1), new Vector2(5, -5), new Vector2(22, 16));
                    chkPill.pivot = new Vector2(0, 1);
                    var chkTxt = MakeText(chkPill, "✓", 10, Color.white, Vector2.zero, new Vector2(22, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                    chkTxt.raycastTarget = false;

                    var rTxt = MakeText(cell, sMark.reason, 7, sMark.markKind == 1 ? HudSkin.Emerald : GameData.Hex("#fde68a"), new Vector2(0, 21), new Vector2(106, 13), TextAnchor.MiddleCenter, new Vector2(0.5f, 0), FontStyle.Bold);
                    rTxt.raycastTarget = false;
                    rTxt.resizeTextForBestFit = true;
                    rTxt.resizeTextMinSize = 6;
                    rTxt.resizeTextMaxSize = 7;
                }
                else
                {
                    // Tier mini label
                    var tTxt = MakeText(cell, Loc.Tier(def.Tier), 8, tc, new Vector2(6, -5), new Vector2(62, 14), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    tTxt.raycastTarget = false;
                    tTxt.resizeTextForBestFit = true;
                    tTxt.resizeTextMinSize = 6;
                    tTxt.resizeTextMaxSize = 8;
                }

                // Unit name
                var nTxt = MakeText(cell, Loc.UnitName(id), 10, Color.white, new Vector2(0, hasMark ? 5 : 8), new Vector2(106, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 0), FontStyle.Bold);
                nTxt.raycastTarget = false;
                nTxt.resizeTextForBestFit = true;
                nTxt.resizeTextMinSize = 7;
                nTxt.resizeTextMaxSize = 10;

                string idCopy = id;
                var btn = cell.gameObject.AddComponent<Button>();
                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                btn.onClick.AddListener(() =>
                {
                    float now = Time.unscaledTime;
                    if (_lastStorageClickId == idCopy && (now - _lastStorageClickTime) <= 0.32f)
                    {
                        _lastStorageClickId = null;
                        _lastStorageClickTime = -10f;
                        GameManager.Instance?.WithdrawUnitFromStorage(idCopy);
                    }
                    else
                    {
                        _lastStorageClickId = idCopy;
                        _lastStorageClickTime = now;
                        GameManager.Instance?.SelectStorageUnit(idCopy);
                    }
                    ClearEventSelection();
                });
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

            MakeText(card, Loc.Text("📖 유닛 도감", "📖 Unit Codex", "📖 ユニット図鑑", "📖 单位图鉴"), 19, HudSkin.GoldBright, new Vector2(20, -14), new Vector2(260, 28), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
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
                    string label = tierOpt.HasValue ? Loc.Tier(tierOpt.Value) : Loc.Text("전체", "All", "全て", "全部");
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

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC)", "Close (ESC)", "閉じる (ESC)", "关闭 (ESC)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(150, 34), CloseCodexModal, 12, FontStyle.Bold);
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
                string tName = Loc.Tier(tierKv.Key);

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
                    if (def.MultiCount > 1) extra += Loc.F(" · {0}대상", " · {0} targets", " · {0}対象", " · {0}目标", def.MultiCount);
                    if (def.ChainCount > 0) extra += Loc.F(" · {0}연쇄", " · {0} chain", " · {0}連鎖", " · {0}连锁", def.ChainCount);
                    if (def.SplashRadius > 0f) extra += Loc.F(" · 광역 {0:0.0}", " · Splash {0:0.0}", " · 範囲 {0:0.0}", " · 溅射 {0:0.0}", def.SplashRadius);
                    if (def.SlowAmount > 0f) extra += Loc.F(" · 둔화 {0}%", " · Slow {0}%", " · 減速 {0}%", " · 减速 {0}%", Mathf.RoundToInt(def.SlowAmount * 100f));

                    MakeText(row, $"[{tName}] {Loc.UnitName(unitId)}", 13, tc, new Vector2(68, -6), new Vector2(320, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    MakeText(row, Loc.F("공 {0:0} · 속 {1:0.00} · 사 {2:0.0} · 치 {3}%{4}", "ATK {0:0} · SPD {1:0.00} · RNG {2:0.0} · CRIT {3}%{4}", "攻 {0:0} · 速 {1:0.00} · 射 {2:0.0} · 会 {3}%{4}", "攻 {0:0} · 速 {1:0.00} · 射 {2:0.0} · 暴 {3}%{4}", def.Damage, def.FireRate, def.Range, Mathf.RoundToInt(def.CritChance * 100f), extra),
                        10, HudSkin.TextPrimary, new Vector2(-12, -7), new Vector2(380, 17), TextAnchor.MiddleRight, new Vector2(1, 1));
                    MakeText(row, Loc.UnitDesc(unitId), 10, HudSkin.TextBody, new Vector2(68, -28), new Vector2(650, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));

                    if (hasRecipe)
                    {
                        var parts = new List<string>();
                        for (int mi = 0; mi < rec.MaterialIds.Length; mi++)
                        {
                            bool rev = gm == null || gm.IsRecipeSlotRevealed(rec, mi);
                            parts.Add(rev ? Loc.UnitName(rec.MaterialIds[mi]) : "???");
                        }
                        Color recCol = (rec.HiddenRevealCost >= 1000 && rec.HasHiddenMaterials) ? HudSkin.GoldBright : HudSkin.TextMuted;
                        MakeText(row, Loc.F("조합: {0}", "Recipe: {0}", "合成: {0}", "合成: {0}", string.Join(" + ", parts)), 9, recCol, new Vector2(68, -49), new Vector2(650, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    }
                }
            }

            if (_codexCountTxt != null)
                _codexCountTxt.text = Loc.F("표시 {0}종 / 전체 {1}종", "Showing {0} / {1}", "表示 {0}種 / 全{1}種", "显示 {0} / 共 {1} 种", shown, GameData.Units.Count);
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

            bonusTxt = MakeText(row, Loc.F("공격력 +{0}%", "ATK +{0}%", "攻撃力 +{0}%", "攻击力 +{0}%", 0), 10, HudSkin.TextMuted, new Vector2(66, -9), new Vector2(115, 15), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));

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
            var selBtn = MakeStyledButton(fBar, Loc.Text("선택 유닛", "Selected", "選択中", "当前选中"), HudSkin.BgCardHover, HudSkin.GoldBright, new Vector2(66, 22), () =>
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

            var readyBtn = MakeStyledButton(fBar, Loc.F("가능만 ({0})", "Ready ({0})", "可能 ({0})", "可合 ({0})", 0), HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(72, 22), () =>
            {
                _recipeFilter = RecipeFilterMode.Ready;
                if (_recipeContent != null) _recipeContent.anchoredPosition = new Vector2(_recipeContent.anchoredPosition.x, 0f);
                RefreshRecipes();
            }, 9, FontStyle.Bold);
            SetAnchorPos(readyBtn.GetComponent<RectTransform>(), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(70, 0));
            _filterReadyBg = readyBtn.GetComponent<Image>();
            _filterReadyTxt = readyBtn.GetComponentInChildren<Text>();

            var allBtn = MakeStyledButton(fBar, Loc.Text("전체", "All", "全て", "全部"), HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(44, 22), () =>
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

            var sPh = MakeText(searchBox, Loc.Text("🔍 검색", "🔍 Search", "🔍 検索", "🔍 搜索"), 9, HudSkin.TextDim, Vector2.zero, Vector2.zero, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), FontStyle.Normal);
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
            _recipeContextTxt = MakeText(ctxBar, Loc.Text("유닛을 선택하면 상위 조합식이 표시됩니다.", "Select a unit to view its upper recipes.", "ユニットを選ぶと上位レシピを表示します。", "选择单位即可查看其上位合成配方。"), 9, HudSkin.TextMuted, Vector2.zero, Vector2.zero, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            var ctxRt = _recipeContextTxt.GetComponent<RectTransform>();
            ctxRt.anchorMin = Vector2.zero;
            ctxRt.anchorMax = Vector2.one;
            ctxRt.offsetMin = new Vector2(8, 0);
            ctxRt.offsetMax = new Vector2(-8, 0);

            // ScrollRect
            var content = BuildScrollArea(page, "RecipeScroll", 0f, -52f, true);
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
                var rTier = Loc.Tier(rDef.Tier);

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
                string baseTitle = $"[{rTier}] {Loc.UnitName(rec.ResultId)}";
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
                        itemTxt.text = isHidden ? "???" : Loc.UnitName(matId);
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
                            else if (!lineObj.activeSelf && GameData.Units.TryGetValue(matIdForClick, out var matDef) && gmClick.IsScrollUnlocked(matDef.Tier) && gmClick.GetOwnedScrollCount(matDef.Tier) > 0)
                            {
                                gmClick.UseScrollAndSpawn(matIdForClick);
                            }
                            ClearEventSelection();
                        });

                        matWidgets.Add((mi, matId, itemTxt, lineObj, itemBg, revealBtn));
                    }
                }

                var recCopy = rec;
                var craftBtn = MakeStyledButton(card, Loc.Text("조합!", "Craft!", "合成!", "合成!"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(44, 34), () => GameManager.Instance.CraftMythic(recCopy), 10, FontStyle.Bold, true);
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
            var rollBtn = MakeStyledButton(page, Loc.F("일반 ({0}G)", "Normal ({0}G)", "通常 ({0}G)", "普通 ({0}G)", GearSystem.RollCostGold), GameData.Hex("#8f5d14"), HudSkin.GoldBright, new Vector2(120, 32), () => GameManager.Instance.RollGear(), 11, FontStyle.Bold, true);
            SetAnchorPos(rollBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, y));

            var premBtn = MakeStyledButton(page, Loc.F("고급 ({0}G)", "Prem ({0}G)", "高級 ({0}G)", "高级 ({0}G)", GearSystem.PremiumRollCostGold), GameData.Hex("#6d28d9"), GameData.Hex("#f0abfc"), new Vector2(126, 32), () => GameManager.Instance.RollPremiumGear(), 11, FontStyle.Bold, true);
            SetAnchorPos(premBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(124, y));

            var countPill = MakeCard("InvCount", page, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(1, 1), new Vector2(0, y), new Vector2(70, 32), false);
            countPill.pivot = new Vector2(1, 1);
            _txtGearInvCount = MakeText(countPill, "0 / 18", 11, HudSkin.TextPrimary, Vector2.zero, new Vector2(70, 32), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            y -= 36f;

            var jackpotBtn = MakeStyledButton(page, Loc.F("대박 장비 뽑기 ({0}G) · 전설~영원", "Jackpot Equip ({0}G) · Leg~Etr", "大当たり装備 ({0}G) · 伝〜永", "大奖装备抽取 ({0}G) · 传~永", GearSystem.JackpotRollCostGold), GameData.Hex("#7f1d3a"), GameData.Hex("#fde047"), new Vector2(324, 32), () => GameManager.Instance.RollJackpotGear(), 11, FontStyle.Bold, true);
            SetAnchorPos(jackpotBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, y));
            var jackpotTxt = jackpotBtn.GetComponentInChildren<Text>();
            if (jackpotTxt != null)
            {
                jackpotTxt.color = GameData.Hex("#fef08a");
                jackpotTxt.resizeTextForBestFit = true;
                jackpotTxt.resizeTextMinSize = 8;
                jackpotTxt.resizeTextMaxSize = 11;
                jackpotTxt.verticalOverflow = VerticalWrapMode.Truncate;
            }
            y -= 38f;

            _txtGearUnitTitle = MakeText(page, Loc.Text("상단에서 유닛을 선택하세요.", "Select a unit above.", "上でユニットを選択してください。", "请先在上方选择单位。"), 11, HudSkin.GoldBright, new Vector2(2, y), new Vector2(316, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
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

            MakeSectionHeader(page, Loc.Text("보유 장비", "Inventory", "所持装備", "装备背包"), Loc.F("최대 {0}칸", "Max {0}", "最大{0}枠", "最多{0}格", GearSystem.MaxInventory), y, HudSkin.TextBody);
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
            MakeText(warn, Loc.Text("⚠ 1분 내 미처치 시 보유 골드 50% 감소!", "⚠ Escapes in 60s = lose 50% Gold!", "⚠ 1分未討伐でゴールド50%減少!", "⚠ 60秒内未击杀金币减半!"), 10, GameData.Hex("#ffb4c2"), Vector2.zero, new Vector2(308, 26), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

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

                MakeText(card, Loc.Bounty(b.Id, b.Name), 12, b.Accent, new Vector2(68, -8), new Vector2(166, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                var infoTxt = MakeText(card, "", 10, HudSkin.TextBody, new Vector2(68, -28), new Vector2(168, 28), TextAnchor.UpperLeft, new Vector2(0, 1));

                // Cooldown progress bar at bottom of card
                var cdTrack = MakeRawRect("CdTrack", card, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, Vector2.zero);
                cdTrack.offsetMin = new Vector2(68, 6);
                cdTrack.offsetMax = new Vector2(-78, 11);
                cdTrack.gameObject.AddComponent<Image>().color = HudSkin.BgWell;
                var cdFill = MakeRawRect("CdFill", cdTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
                cdFill.gameObject.AddComponent<Image>().color = b.Accent;

                var bCopy = b;
                var btn = MakeStyledButton(card, Loc.Text("수배!", "Hunt!", "手配!", "通缉!"), HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(64, 34), () =>
                {
                    GameManager.Instance.SummonBounty(bCopy);
                    RefreshBountyUI();
                }, 11, FontStyle.Bold, true);
                var brt = btn.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(1, 1);
                brt.anchorMax = new Vector2(1, 1);
                brt.pivot = new Vector2(1, 1);
                brt.anchoredPosition = new Vector2(-8, -7);

                var autoBtn = MakeStyledButton(card, Loc.Text("자동 OFF", "Auto OFF", "自動 OFF", "自动 关"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(64, 22), () =>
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

            _txtBossName = MakeText(panel, Loc.Boss(0, "킹 슬라임"), 15, HudSkin.GoldBright, new Vector2(170, -10), new Vector2(146, 22), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtBossName.resizeTextForBestFit = true;
            _txtBossName.resizeTextMinSize = 10;
            _txtBossName.resizeTextMaxSize = 15;
            _txtBossReward = MakeText(panel, "+45G  +1◆", 11, HudSkin.Emerald, new Vector2(318, -11), new Vector2(182, 20), TextAnchor.MiddleRight, new Vector2(0, 1), FontStyle.Bold);
            _txtBossReward.resizeTextForBestFit = true;
            _txtBossReward.resizeTextMinSize = 8;
            _txtBossReward.resizeTextMaxSize = 11;

            // Real layered HP bar
            var hpTrack = MakeCard("HpTrack", panel, HudSkin.BgDeep, HudSkin.BorderDefault, new Vector2(0, 0.5f), new Vector2(84, -4), new Vector2(416, 22), false);
            hpTrack.pivot = new Vector2(0, 0.5f);
            _bossHpFillRt = MakeRawRect("HpFill", hpTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _bossHpFillImg = _bossHpFillRt.gameObject.AddComponent<Image>();
            _bossHpFillImg.sprite = HudSkin.GradientBar;
            _bossHpFillImg.color = HudSkin.Crimson;
            HudSkin.AddTopGloss(_bossHpFillRt, 0.25f, 0.45f);
            _txtBossHpCenter = MakeText(hpTrack, "500 / 500 (100%)", 11, Color.white, Vector2.zero, new Vector2(416, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtBossAssigned = MakeText(panel, Loc.F("배치 {0}/{1}", "Units {0}/{1}", "配置 {0}/{1}", "部署 {0}/{1}", 0, BossRoomManager.MaxRoomSlots), 10, HudSkin.Sky, new Vector2(84, 10), new Vector2(120, 16), TextAnchor.MiddleLeft, new Vector2(0, 0), FontStyle.Bold);
            _txtBossStatus = MakeText(panel, Loc.Text("유닛을 보스룸으로 보내세요", "Send units to the Boss Room", "ユニットをボス部屋へ送ってください", "将单位派往首领房"), 10, HudSkin.TextMuted, new Vector2(190, 10), new Vector2(300, 16), TextAnchor.MiddleRight, new Vector2(0, 0));

            var recallBtn = MakeStyledButton(panel, Loc.Text("전원 복귀", "Recall All", "全員帰還", "全部撤回"), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(114, 48), () => BossRoomManager.Instance?.RecallAllUnits(), 12, FontStyle.Bold, true);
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
            _txtMineStage = MakeText(stagePill, Loc.F("광산 {0}/{1}", "Mine {0}/{1}", "鉱山 {0}/{1}", "矿山 {0}/{1}", 1, MineManager.TotalStages), 9, HudSkin.GoldBright, Vector2.zero, new Vector2(82, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtMineName = MakeText(panel, $"{Loc.Ore("ore_iron", "철광석")} Lv.1", 15, HudSkin.GoldBright, new Vector2(174, -10), new Vector2(200, 22), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _txtMineReward = MakeText(panel, "+12G", 11, HudSkin.Emerald, new Vector2(360, -11), new Vector2(130, 20), TextAnchor.MiddleRight, new Vector2(0, 1), FontStyle.Bold);

            var hpTrack = MakeCard("OreHpTrack", panel, HudSkin.BgDeep, HudSkin.BorderDefault, new Vector2(0, 0.5f), new Vector2(84, -4), new Vector2(416, 22), false);
            hpTrack.pivot = new Vector2(0, 0.5f);
            _mineHpFillRt = MakeRawRect("HpFill", hpTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _mineHpFillImg = _mineHpFillRt.gameObject.AddComponent<Image>();
            _mineHpFillImg.sprite = HudSkin.GradientBar;
            _mineHpFillImg.color = HudSkin.GoldBright;
            HudSkin.AddTopGloss(_mineHpFillRt, 0.25f, 0.45f);
            _txtMineHpCenter = MakeText(hpTrack, "220 / 220 (100%)", 11, Color.white, Vector2.zero, new Vector2(416, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            _txtMineAssigned = MakeText(panel, Loc.F("광부 {0}/{1}", "Miners {0}/{1}", "鉱夫 {0}/{1}", "矿工 {0}/{1}", 0, MineManager.MaxMineSlots), 10, HudSkin.GoldBright, new Vector2(84, 10), new Vector2(110, 16), TextAnchor.MiddleLeft, new Vector2(0, 0), FontStyle.Bold);
            _txtMineStatus = MakeText(panel, Loc.Text("유닛을 선택해 [광산 (G)]으로 보내세요", "Select a unit & press [Mine (G)]", "ユニットを選んで [鉱山 (G)] へ", "选择单位并点击 [矿山 (G)]"), 10, HudSkin.TextMuted, new Vector2(190, 10), new Vector2(300, 16), TextAnchor.MiddleRight, new Vector2(0, 0));

            var recallBtn = MakeStyledButton(panel, Loc.Text("전원 복귀", "Recall All", "全員帰還", "全部撤回"), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(114, 48), () => MineManager.Instance?.RecallAllUnits(), 12, FontStyle.Bold, true);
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

        private void BuildBlessingModal(Transform canvas)
        {
            _blessingModalObj = MakeRawRect("BlessingModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dim = _blessingModalObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.07f, 0.86f);
            // Swallow background clicks so player cannot accidentally dismiss or click behind

            var emblem = MakePill("BlessingEmblem", _blessingModalObj.transform, HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(280, 26));
            emblem.pivot = new Vector2(0.5f, 1);
            _blessingHeaderTxt = MakeText(emblem, "", 11, HudSkin.GoldBright, Vector2.zero, new Vector2(272, 26), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);

            // Peek button to inspect current 8x6 Gear Board while choosing
            var peekBtn = MakeStyledButton(_blessingModalObj.transform, Loc.Text("기어판 보기", "View Board", "ギア盤を見る", "查看齿轮盘"), HudSkin.BgCard, HudSkin.GoldBright, new Vector2(152, 34), OpenGearBoardPeek, 12, FontStyle.Bold, true);
            SetAnchorPos(peekBtn.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-34, -44));
            var pCog = new GameObject("CogIcon");
            pCog.transform.SetParent(peekBtn.transform, false);
            var pCogImg = pCog.AddComponent<Image>();
            pCogImg.sprite = HudSkin.GearIcon;
            pCogImg.color = HudSkin.GoldBright;
            pCogImg.preserveAspect = true;
            pCogImg.raycastTarget = false;
            var pCogRt = pCog.GetComponent<RectTransform>();
            pCogRt.anchorMin = new Vector2(0, 0.5f);
            pCogRt.anchorMax = new Vector2(0, 0.5f);
            pCogRt.pivot = new Vector2(0, 0.5f);
            pCogRt.anchoredPosition = new Vector2(10, 0);
            pCogRt.sizeDelta = new Vector2(18, 18);
            var peekTxt = peekBtn.GetComponentInChildren<Text>();
            if (peekTxt != null)
            {
                peekTxt.color = HudSkin.GoldBright;
                peekTxt.GetComponent<RectTransform>().offsetMin = new Vector2(28f, 0f);
            }

            MakeText(_blessingModalObj.transform, Loc.Text("기어를 1개 선택하세요", "Choose 1 Gear", "ギアを1つ選択してください", "请选择 1 项齿轮"),
                28, HudSkin.GoldBright, new Vector2(0, -84), new Vector2(680, 42), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(_blessingModalObj.transform, Loc.Text("선택 완료 전까지 게임이 일시정지됩니다.", "Game is paused until you choose a gear.", "選択するまでゲームは一時停止します。", "选择完成前游戏将保持暂停。"),
                12, HudSkin.TextMuted, new Vector2(0, -130), new Vector2(560, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            // Container for the 3 rising cards (bottom-to-top staggered EaseOutBack VFX)
            var stage = MakeRawRect("BlessingCardsStage", _blessingModalObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -14), new Vector2(800, 326));
            const float cw = 246f;
            const float ch = 312f;
            const float gap = 20f;
            for (int i = 0; i < 3; i++)
            {
                float bx = (i - 1) * (cw + gap);
                var card = MakeCard($"BlessCard_{i}", stage, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), new Vector2(bx, -340f), new Vector2(cw, ch), true);
                var cg = card.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                HudSkin.AddTopGloss(card, 0.14f, 0.42f);
                HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);
                var cardBg = card.GetComponent<Image>();
                var cardBorder = card.Find("FrameBorder").GetComponent<Image>();
                var stripe = MakeSolid("AccentStripe", card, HudSkin.GoldBright, new Vector2(0, 1), new Vector2(1, 1), new Vector2(12, -8), new Vector2(-12, -3));

                var ctaBox = MakeCard("CTA", card, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(cw - 36f, 38f), false);
                ctaBox.pivot = new Vector2(0.5f, 0);
                var ctaBg = ctaBox.GetComponent<Image>();
                var ctaTxt = MakeText(ctaBox, "", 13, HudSkin.TextMuted, Vector2.zero, new Vector2(cw - 44f, 38f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                ctaTxt.raycastTarget = false;

                int idxCopy = i;
                var btn = card.gameObject.AddComponent<Button>();
                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                btn.interactable = false;
                btn.onClick.AddListener(() =>
                {
                    GameManager.Instance?.SelectBlessing(idxCopy);
                    ClearEventSelection();
                });

                _blessingCards[i] = (card, cg, btn, cardBg, cardBorder, stripe, ctaBg, ctaTxt, bx);
            }

            // Anti-misclick lock progress bar at bottom
            var lockTrack = MakeCard("LockTrack", _blessingModalObj.transform, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 0), new Vector2(0, 62), new Vector2(360, 12), false);
            lockTrack.pivot = new Vector2(0.5f, 0);
            _blessingLockFill = MakeRawRect("Fill", lockTrack, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _blessingLockImg = _blessingLockFill.gameObject.AddComponent<Image>();
            _blessingLockImg.sprite = HudSkin.PillFill;
            _blessingLockImg.type = Image.Type.Sliced;
            _blessingLockImg.color = HudSkin.GoldBright;
            _blessingLockImg.raycastTarget = false;

            _blessingLockTxt = MakeText(_blessingModalObj.transform, "", 12, HudSkin.GoldBright, new Vector2(0, 34), new Vector2(460, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0), FontStyle.Bold);

            _blessingModalObj.SetActive(false);
        }

        private void OnBlessingOpened()
        {
            if (_blessingModalObj == null) return;
            _blessingAnimTime = 0f;
            PopulateBlessingCards();
            _blessingModalObj.SetActive(true);
            _blessingModalObj.transform.SetAsLastSibling();
            UpdateBlessingAnimation();
        }

        private void OnBlessingClosed()
        {
            if (_blessingModalObj != null) _blessingModalObj.SetActive(false);
            if (_gearBoardModalObj != null && _gearBoardModalObj.activeSelf) CloseGearBoardModal();
        }

        private void PopulateBlessingCards()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.BlessingChoices == null) return;

            if (_blessingHeaderTxt != null)
                _blessingHeaderTxt.text = Loc.F("✦ WAVE {0} 돌파 · 기어 선택 ✦", "✦ WAVE {0} CLEAR · GEAR ✦", "✦ WAVE {0} 突破 · ギア選択 ✦", "✦ 第{0}波突破 · 选择齿轮 ✦", gm.BlessingWaveCleared);

            for (int i = 0; i < 3; i++)
            {
                var def = gm.BlessingChoices[i];
                var (rt, _, btn, bg, border, stripe, _, _, _) = _blessingCards[i];
                if (rt == null || def == null) continue;

                // Clear previous dynamic labels inside card
                for (int c = rt.childCount - 1; c >= 0; c--)
                {
                    var child = rt.GetChild(c);
                    if (child.name.StartsWith("Dyn_")) Destroy(child.gameObject);
                }

                Color acc = def.Accent;
                bg.color = def.CardBg;
                border.color = acc;
                stripe.color = acc;

                var crest = MakePill("Dyn_Crest", rt, HudSkin.BgDeep, acc, new Vector2(0.5f, 1), new Vector2(-42, -32), new Vector2(74, 46));
                crest.pivot = new Vector2(0.5f, 1);
                MakeText(crest, def.Tag, 15, acc, Vector2.zero, new Vector2(70, 46), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;

                var shapeBox = MakeCard("Dyn_Shape", rt, HudSkin.BgDeep, new Color(acc.r, acc.g, acc.b, 0.5f), new Vector2(0.5f, 1), new Vector2(46, -32), new Vector2(68, 46), false);
                shapeBox.pivot = new Vector2(0.5f, 1);
                DrawMiniGearShape(shapeBox, def.Shape, acc, 9.5f);

                var nTxt = MakeText(rt, def.GetName(), 19, Color.white, new Vector2(0, -108), new Vector2(218, 30), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
                nTxt.name = "Dyn_Name";
                nTxt.raycastTarget = false;
                nTxt.resizeTextForBestFit = true;
                nTxt.resizeTextMinSize = 12;
                nTxt.resizeTextMaxSize = 19;

                MakeSolid("Dyn_Rule", rt, new Color(acc.r, acc.g, acc.b, 0.55f), new Vector2(0.16f, 1), new Vector2(0.84f, 1), new Vector2(0, -148), new Vector2(0, -146));

                var dTxt = MakeText(rt, def.GetDesc(gm.BlessingWaveCleared), 12, HudSkin.TextBody, new Vector2(0, -162), new Vector2(214, 78), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));
                dTxt.name = "Dyn_Desc";
                dTxt.lineSpacing = 1.35f;
                dTxt.raycastTarget = false;

                btn.interactable = gm.BlessingLockTimer <= 0f;
            }
        }

        private void UpdateBlessingAnimation()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.BlessingChoices == null) return;

            bool unlocked = gm.BlessingLockTimer <= 0f;
            float lockProgress = Mathf.Clamp01(1f - gm.BlessingLockTimer / GameManager.BlessingLockDuration);
            if (_blessingLockFill != null) SetBarFill(_blessingLockFill, lockProgress);
            if (_blessingLockImg != null) _blessingLockImg.color = unlocked ? HudSkin.Emerald : HudSkin.GoldBright;
            if (_blessingLockTxt != null)
            {
                _blessingLockTxt.text = unlocked
                    ? Loc.Text("✦ 클릭하여 기어를 선택하세요! ✦", "✦ Click a card to claim your Gear! ✦", "✦ カードをクリックしてギアを選択! ✦", "✦ 点击卡片领取你的齿轮！ ✦")
                    : Loc.F("실수 방지 대기 · 선택 가능까지 {0:0.0}s", "Anti-misclick · Ready in {0:0.0}s", "誤操作防止 · 選択可能まで {0:0.0}s", "防误触保护 · {0:0.0}s 后可选", gm.BlessingLockTimer);
                _blessingLockTxt.color = unlocked ? HudSkin.Emerald : HudSkin.GoldBright;
            }

            for (int i = 0; i < 3; i++)
            {
                var (rt, cg, btn, _, border, _, ctaBg, ctaTxt, bx) = _blessingCards[i];
                if (rt == null) continue;
                var def = gm.BlessingChoices[i];
                if (def == null) continue;

                // Staggered bottom-to-top EaseOutBack rise animation
                float delay = i * 0.14f;
                float t = Mathf.Clamp01((_blessingAnimTime - delay) / 0.56f);
                const float c1 = 1.70158f;
                const float c3 = c1 + 1f;
                float u = t - 1f;
                float ease = 1f + c3 * u * u * u + c1 * u * u;
                float yPos = t >= 1f
                    ? Mathf.Sin(Time.unscaledTime * 2.8f + i * 1.15f) * 3.5f
                    : Mathf.LerpUnclamped(-340f, 0f, ease);
                rt.anchoredPosition = new Vector2(bx, yPos);
                if (cg != null) cg.alpha = Mathf.Clamp01(t * 2.3f);

                btn.interactable = unlocked;
                if (unlocked)
                {
                    ctaBg.color = def.Accent;
                    ctaTxt.color = HudSkin.BgDeep;
                    ctaTxt.text = Loc.Text("선택하기", "SELECT", "選択する", "选择");
                    border.color = Color.Lerp(def.Accent, Color.white, 0.25f + Mathf.Sin(Time.unscaledTime * 4f + i) * 0.15f);
                }
                else
                {
                    ctaBg.color = HudSkin.BgWell;
                    ctaTxt.color = HudSkin.TextDim;
                    ctaTxt.text = Loc.F("대기 {0:0.0}s", "Wait {0:0.0}s", "待機 {0:0.0}s", "等待 {0:0.0}s", gm.BlessingLockTimer);
                    border.color = new Color(def.Accent.r, def.Accent.g, def.Accent.b, 0.55f);
                }
            }
        }

        private void DrawMiniGearShape(Transform parent, Vector2Int[] shape, Color color, float cellSz)
        {
            int maxX = 0, maxY = 0;
            for (int i = 0; i < shape.Length; i++)
            {
                if (shape[i].x > maxX) maxX = shape[i].x;
                if (shape[i].y > maxY) maxY = shape[i].y;
            }
            float step = cellSz + 1.5f;
            float totalW = (maxX + 1) * step - 1.5f;
            float totalH = (maxY + 1) * step - 1.5f;
            for (int i = 0; i < shape.Length; i++)
            {
                var sq = new GameObject($"Cell_{i}");
                sq.transform.SetParent(parent, false);
                var img = sq.AddComponent<Image>();
                img.color = color;
                img.raycastTarget = false;
                var srt = sq.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0.5f, 0.5f);
                srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                float px = -totalW * 0.5f + shape[i].x * step + cellSz * 0.5f;
                float py = -totalH * 0.5f + shape[i].y * step + cellSz * 0.5f;
                srt.anchoredPosition = new Vector2(px, py);
                srt.sizeDelta = new Vector2(cellSz, cellSz);
            }
        }

        private void BuildGearBoardModal(Transform canvas)
        {
            _gearBoardModalObj = MakeRawRect("GearBoardModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dim = _gearBoardModalObj.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.03f, 0.07f, 0.84f);
            var dimBtn = _gearBoardModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(CloseGearBoardModal);

            var card = MakeCard("Modal", _gearBoardModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(724, 502), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 18f, 4f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            // Header with pixel cogwheel icon
            var hCog = new GameObject("CogHeader");
            hCog.transform.SetParent(card, false);
            var hCogImg = hCog.AddComponent<Image>();
            hCogImg.sprite = HudSkin.GearIcon;
            hCogImg.color = HudSkin.GoldBright;
            hCogImg.preserveAspect = true;
            hCogImg.raycastTarget = false;
            var hCogRt = hCog.GetComponent<RectTransform>();
            hCogRt.anchorMin = new Vector2(0, 1);
            hCogRt.anchorMax = new Vector2(0, 1);
            hCogRt.pivot = new Vector2(0, 1);
            hCogRt.anchoredPosition = new Vector2(20, -14);
            hCogRt.sizeDelta = new Vector2(26, 26);

            MakeText(card, Loc.Text("기어 조립판", "Gear Assembly", "ギア組立盤", "齿轮装配盘"), 19, HudSkin.GoldBright, new Vector2(52, -13), new Vector2(240, 28), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
            _gearBoardCountTxt = MakeText(card, "", 11, HudSkin.TextMuted, new Vector2(-22, -18), new Vector2(220, 20), TextAnchor.MiddleRight, new Vector2(1, 1), FontStyle.Bold);

            MakeText(card, Loc.Text("기어를 조립판에 장착해야 효과가 발동! · 보스룸 처치마다 칸 +1 해금 · R: 회전 · 조립 기어 클릭: 분리", "Assemble Gears to activate! · +1 Slot per Boss Room clear · R: Rotate · Click placed: Remove", "ギア組立で効果発動! · ボス部屋討伐で枠+1解放 · R: 回転 · 装着済クリック: 取外し", "装配齿轮后生效! · 每击败首领房首领解锁+1格 · R: 旋转 · 点击已装配: 卸下"),
                10, HudSkin.TextMuted, new Vector2(22, -46), new Vector2(680, 18), TextAnchor.MiddleLeft, new Vector2(0, 1));

            // Left: 8x6 Blueprint Grid (starts with 12 central slots, +1 unlocked per boss kill)
            var boardFrame = MakeCard("BlueprintBoard", card, GameData.Hex("#070e1c"), HudSkin.BorderGold, new Vector2(0, 1), new Vector2(20, -72), new Vector2(368, 308), true);
            boardFrame.pivot = new Vector2(0, 1);
            _gearBoardFrame = boardFrame;
            const float cellSz = 42f;
            const float gap = 3f;
            int cols = BlessingSystem.GearBoardCols;
            int rows = BlessingSystem.GearBoardRows;
            float gridW = cols * cellSz + (cols - 1) * gap;
            float gridH = rows * cellSz + (rows - 1) * gap;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    var cellObj = MakeCard($"Cell_{x}_{y}", boardFrame, GameData.Hex("#0d172a"), HudSkin.BorderSubtle, new Vector2(0.5f, 0.5f),
                        new Vector2(-gridW * 0.5f + x * (cellSz + gap) + cellSz * 0.5f, -gridH * 0.5f + y * (cellSz + gap) + cellSz * 0.5f),
                        new Vector2(cellSz, cellSz), false);
                    var bgImg = cellObj.GetComponent<Image>();
                    var bImg = cellObj.Find("FrameBorder").GetComponent<Image>();
                    var tTxt = MakeText(cellObj, "", 9, Color.white, Vector2.zero, new Vector2(cellSz - 4f, 18f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                    tTxt.raycastTarget = false;
                    tTxt.resizeTextForBestFit = true;
                    tTxt.resizeTextMinSize = 6;
                    tTxt.resizeTextMaxSize = 9;

                    int cx = x, cy = y;
                    var cBtn = cellObj.gameObject.AddComponent<Button>();
                    var cNav = cBtn.navigation;
                    cNav.mode = Navigation.Mode.None;
                    cBtn.navigation = cNav;
                    cBtn.onClick.AddListener(() => OnGearCellClicked(cx, cy));

                    var trig = cellObj.gameObject.AddComponent<EventTrigger>();
                    var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                    enter.callback.AddListener(_ => { _gearHoverX = cx; _gearHoverY = cy; RefreshGearGridVisuals(); });
                    trig.triggers.Add(enter);
                    var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                    exit.callback.AddListener(_ => { if (_gearHoverX == cx && _gearHoverY == cy) { _gearHoverX = -1; _gearHoverY = -1; RefreshGearGridVisuals(); } });
                    trig.triggers.Add(exit);

                    _gearCells[x, y] = (bgImg, bImg, tTxt);
                }
            }

            // Right: Owned Gear Tray
            var trayFrame = MakeCard("GearTrayFrame", card, GameData.Hex("#09101f"), HudSkin.BorderDefault, new Vector2(1, 1), new Vector2(-20, -72), new Vector2(304, 308), false);
            trayFrame.pivot = new Vector2(1, 1);
            MakeText(trayFrame, Loc.Text("보유 기어 (클릭하여 선택)", "Owned Gears (Click to select)", "所持ギア (クリックで選択)", "拥有齿轮 (点击选择)"),
                10, HudSkin.GoldBright, new Vector2(10, -8), new Vector2(284, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);

            var scrollObj = MakeRawRect("TrayScroll", trayFrame, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(6, 6);
            scrollObj.offsetMax = new Vector2(-6, -28);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 0.45f);
            scrollObj.gameObject.AddComponent<RectMask2D>();
            var sr = scrollObj.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 32f;

            var content = MakeRawRect("Content", scrollObj, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 4, 4, 4);
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = content;
            _gearTrayList = content;

            _gearTrayEmptyObj = new GameObject("TrayEmpty");
            _gearTrayEmptyObj.transform.SetParent(scrollObj, false);
            var teRt = _gearTrayEmptyObj.AddComponent<RectTransform>();
            teRt.anchorMin = Vector2.zero;
            teRt.anchorMax = Vector2.one;
            teRt.offsetMin = new Vector2(10, 10);
            teRt.offsetMax = new Vector2(-10, -10);
            MakeText(_gearTrayEmptyObj.transform, Loc.Text("아직 획득한 기어가 없습니다.\n10웨이브를 돌파해 기어를 획득하세요!", "No Gears owned yet.\nClear Wave 10, 20, 30... to earn Gears!", "まだギアがありません。\n10ウェーブ突破でギアを獲得できます!", "尚未获得齿轮。\n突破第10、20、30…波即可获得齿轮！"),
                11, HudSkin.TextMuted, Vector2.zero, new Vector2(260, 70), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));

            // Active assembled stats strip
            var statBar = MakeCard("GearStatsBar", card, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0.5f, 0), new Vector2(0, 58), new Vector2(684, 34), false);
            statBar.pivot = new Vector2(0.5f, 0);
            _gearBoardStatsTxt = MakeText(statBar, "", 11, HudSkin.Emerald, Vector2.zero, new Vector2(666, 30), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _gearBoardStatsTxt.resizeTextForBestFit = true;
            _gearBoardStatsTxt.resizeTextMinSize = 8;
            _gearBoardStatsTxt.resizeTextMaxSize = 11;
            _gearBoardStatsTxt.resizeTextForBestFit = true;
            _gearBoardStatsTxt.resizeTextMinSize = 8;
            _gearBoardStatsTxt.resizeTextMaxSize = 11;

            // Bottom buttons
            var rotBtn = MakeStyledButton(card, Loc.Text("↻ 회전 (R)", "↻ Rotate (R)", "↻ 回転 (R)", "↻ 旋转 (R)"), HudSkin.SkyDark, HudSkin.Sky, new Vector2(148, 34), RotateSelectedGear, 12, FontStyle.Bold, true);
            SetAnchorPos(rotBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-176, 14));
            _gearRotBtnTxt = rotBtn.GetComponentInChildren<Text>();

            var deselBtn = MakeStyledButton(card, Loc.Text("선택 해제", "Clear", "選択解除", "取消选择"), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(130, 34), () =>
            {
                _selectedGearUid = -1;
                RefreshGearBoardUI();
            }, 12, FontStyle.Bold);
            SetAnchorPos(deselBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-24, 14));

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC)", "Close (ESC)", "閉じる (ESC)", "关闭 (ESC)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(150, 34), CloseGearBoardModal, 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(136, 14));

            _gearBoardModalObj.SetActive(false);
        }

        private GearInstance GetSelectedGearInstance()
        {
            var gm = GameManager.Instance;
            if (gm == null || _selectedGearUid == -1) return null;
            for (int i = 0; i < gm.OwnedGears.Count; i++)
                if (gm.OwnedGears[i].Uid == _selectedGearUid) return gm.OwnedGears[i];
            return null;
        }

        private void RotateSelectedGear()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.IsBlessingOpen || GetSelectedGearInstance() == null) return;
            _gearRot = (_gearRot + 1) % 4;
            RetroAudio.Instance?.PlayTone(620f, 700f, 0.03f, 0.1f);
            RefreshGearBoardUI();
        }

        private void OnGearCellClicked(int gx, int gy)
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.IsBlessingOpen) return;
            var sel = GetSelectedGearInstance();
            if (sel != null)
            {
                if (gm.TryPlaceGear(sel, gx, gy, _gearRot))
                {
                    _selectedGearUid = -1;
                    _gearRot = 0;
                    RefreshGearBoardUI();
                }
                else
                {
                    RetroAudio.Instance?.PlayTone(220f, 160f, 0.05f, 0.15f);
                }
                ClearEventSelection();
                return;
            }

            var occ = gm.GetGearAt(gx, gy);
            if (occ != null)
            {
                int rot = occ.Rotation;
                gm.UnplaceGear(occ);
                _selectedGearUid = occ.Uid;
                _gearRot = rot;
                RefreshGearBoardUI();
            }
            ClearEventSelection();
        }

        private void ToggleGearBoardModal()
        {
            if (_gearBoardModalObj == null) return;
            var gm = GameManager.Instance;
            if (gm == null || gm.IsBlessingOpen || (gm.Mode != GameMode.Playing && gm.Mode != GameMode.Paused)) return;
            if (_gearBoardModalObj.activeSelf) CloseGearBoardModal();
            else OpenGearBoardModal();
        }

        private void OpenGearBoardPeek()
        {
            if (_gearBoardModalObj == null) return;
            _gearPausedByModal = false;
            _selectedGearUid = -1;
            _gearHoverX = -1;
            _gearHoverY = -1;
            RefreshGearBoardUI();
            _gearBoardModalObj.SetActive(true);
            _gearBoardModalObj.transform.SetAsLastSibling();
        }

        private void OpenGearBoardModal()
        {
            if (_gearBoardModalObj == null) return;
            var gm = GameManager.Instance;
            if (gm != null && gm.Mode == GameMode.Playing)
            {
                _gearPausedByModal = true;
                gm.SetPaused(true);
            }
            else
            {
                _gearPausedByModal = false;
            }
            _gearHoverX = -1;
            _gearHoverY = -1;
            // Auto-select first unplaced gear if nothing selected
            if (gm != null && GetSelectedGearInstance() == null)
            {
                for (int i = 0; i < gm.OwnedGears.Count; i++)
                {
                    if (!gm.OwnedGears[i].IsPlaced)
                    {
                        _selectedGearUid = gm.OwnedGears[i].Uid;
                        _gearRot = gm.OwnedGears[i].Rotation;
                        break;
                    }
                }
            }
            RefreshGearBoardUI();
            _gearBoardModalObj.SetActive(true);
            _gearBoardModalObj.transform.SetAsLastSibling();
        }

        private void SpawnGearDissolveVfx(BlessingDef def, Vector2Int[] cells, string rewardText)
        {
            if (_gearBoardFrame == null || cells == null || cells.Length == 0) return;

            const float cellSz = 42f;
            const float gap = 3f;
            int cols = BlessingSystem.GearBoardCols;
            int rows = BlessingSystem.GearBoardRows;
            float gridW = cols * cellSz + (cols - 1) * gap;
            float gridH = rows * cellSz + (rows - 1) * gap;
            Color acc = def != null ? def.Accent : HudSkin.GoldBright;
            Color bright = Color.Lerp(acc, Color.white, 0.55f);

            Vector2 centerSum = Vector2.zero;
            for (int i = 0; i < cells.Length; i++)
            {
                Vector2 pos = new Vector2(
                    -gridW * 0.5f + cells[i].x * (cellSz + gap) + cellSz * 0.5f,
                    -gridH * 0.5f + cells[i].y * (cellSz + gap) + cellSz * 0.5f);
                centerSum += pos;

                // Flash dissolve tile on each occupied slot
                var fGo = new GameObject("GearDissolveTile");
                fGo.transform.SetParent(_gearBoardFrame, false);
                var fImg = fGo.AddComponent<Image>();
                fImg.sprite = HudSkin.PanelFill;
                fImg.type = Image.Type.Sliced;
                fImg.color = bright;
                fImg.raycastTarget = false;
                var fRt = fGo.GetComponent<RectTransform>();
                fRt.anchorMin = new Vector2(0.5f, 0.5f);
                fRt.anchorMax = new Vector2(0.5f, 0.5f);
                fRt.pivot = new Vector2(0.5f, 0.5f);
                fRt.anchoredPosition = pos;
                fRt.sizeDelta = new Vector2(cellSz, cellSz);
                _gearUiVfx.Add(new UiVfxItem
                {
                    Rt = fRt, Graphic = fImg, Vel = Vector2.zero, Gravity = 0f,
                    Age = 0f, Life = 0.48f, StartScale = 1.0f, EndScale = 1.70f, BaseColor = bright,
                });

                // 6 outward pixel sparks per cell
                for (int s = 0; s < 6; s++)
                {
                    float ang = (Mathf.PI * 2f * s / 6f) + Random.Range(-0.35f, 0.35f);
                    float spd = Random.Range(65f, 155f);
                    var spGo = new GameObject("GearSpark");
                    spGo.transform.SetParent(_gearBoardFrame, false);
                    var spImg = spGo.AddComponent<Image>();
                    spImg.color = (s % 2 == 0) ? acc : Color.white;
                    spImg.raycastTarget = false;
                    var spRt = spGo.GetComponent<RectTransform>();
                    spRt.anchorMin = new Vector2(0.5f, 0.5f);
                    spRt.anchorMax = new Vector2(0.5f, 0.5f);
                    spRt.pivot = new Vector2(0.5f, 0.5f);
                    spRt.anchoredPosition = pos;
                    float sz = Random.Range(5f, 8.5f);
                    spRt.sizeDelta = new Vector2(sz, sz);
                    _gearUiVfx.Add(new UiVfxItem
                    {
                        Rt = spRt, Graphic = spImg,
                        Vel = new Vector2(Mathf.Cos(ang) * spd, Mathf.Sin(ang) * spd + 25f),
                        Gravity = 160f, Age = 0f, Life = Random.Range(0.45f, 0.68f),
                        StartScale = 1.1f, EndScale = 0.1f, BaseColor = spImg.color,
                    });
                }
            }

            Vector2 center = centerSum / cells.Length;

            // Shockwave ring expanding from Gear centroid
            var ringGo = new GameObject("GearShockwave");
            ringGo.transform.SetParent(_gearBoardFrame, false);
            var ringImg = ringGo.AddComponent<Image>();
            ringImg.sprite = HudSkin.FrameThick;
            ringImg.type = Image.Type.Sliced;
            ringImg.color = acc;
            ringImg.raycastTarget = false;
            var ringRt = ringGo.GetComponent<RectTransform>();
            ringRt.anchorMin = new Vector2(0.5f, 0.5f);
            ringRt.anchorMax = new Vector2(0.5f, 0.5f);
            ringRt.pivot = new Vector2(0.5f, 0.5f);
            ringRt.anchoredPosition = center;
            ringRt.sizeDelta = new Vector2(60f, 60f);
            _gearUiVfx.Add(new UiVfxItem
            {
                Rt = ringRt, Graphic = ringImg, Vel = Vector2.zero, Gravity = 0f,
                Age = 0f, Life = 0.52f, StartScale = 0.4f, EndScale = 3.2f, BaseColor = acc,
            });

            // Rising reward text pop
            var tGo = new GameObject("GearRewardPop");
            tGo.transform.SetParent(_gearBoardFrame, false);
            var rTxt = tGo.AddComponent<Text>();
            rTxt.font = _font;
            rTxt.text = rewardText;
            rTxt.fontSize = 18;
            rTxt.fontStyle = FontStyle.Bold;
            rTxt.color = HudSkin.GoldBright;
            rTxt.alignment = TextAnchor.MiddleCenter;
            rTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            rTxt.verticalOverflow = VerticalWrapMode.Overflow;
            rTxt.raycastTarget = false;
            var tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.5f, 0.5f);
            tRt.anchorMax = new Vector2(0.5f, 0.5f);
            tRt.pivot = new Vector2(0.5f, 0.5f);
            tRt.anchoredPosition = center + new Vector2(0f, 8f);
            tRt.sizeDelta = new Vector2(240f, 32f);
            _gearUiVfx.Add(new UiVfxItem
            {
                Rt = tRt, Graphic = rTxt, Vel = new Vector2(0f, 58f), Gravity = 0f,
                Age = 0f, Life = 1.05f, StartScale = 0.85f, EndScale = 1.18f, BaseColor = HudSkin.GoldBright,
            });
        }

        private void CloseGearBoardModal()
        {
            if (_gearBoardModalObj != null) _gearBoardModalObj.SetActive(false);
            _gearHoverX = -1;
            _gearHoverY = -1;
            if (_gearPausedByModal)
            {
                _gearPausedByModal = false;
                if (GameManager.Instance != null && !GameManager.Instance.IsBlessingOpen)
                    GameManager.Instance.SetPaused(false);
            }
        }

        private void RefreshGearBoardUI()
        {
            var gm = GameManager.Instance;
            if (gm == null || _gearTrayList == null) return;

            int placedCount = gm.BlessingCount;
            int totalCount = gm.OwnedGears.Count;
            if (_gearBoardCountTxt != null)
                _gearBoardCountTxt.text = Loc.F("조립 {0}/{1} · 기어칸 {2}/{3}", "Active {0}/{1} · Slots {2}/{3}", "組立 {0}/{1} · 枠 {2}/{3}", "已装 {0}/{1} · 槽位 {2}/{3}", placedCount, totalCount, gm.UnlockedGearSlots, BlessingSystem.TotalGearBoardSlots);

            var sel = GetSelectedGearInstance();
            if (_gearRotBtnTxt != null)
                _gearRotBtnTxt.text = Loc.F("↻ 회전 (R) · {0}°", "↻ Rotate (R) · {0}°", "↻ 回転 (R) · {0}°", "↻ 旋转 (R) · {0}°", _gearRot * 90);

            if (_gearBoardStatsTxt != null)
            {
                var parts = new List<string>();
                if (gm.BlessingAtkPct > 0f) parts.Add(Loc.F("공+{0}%", "ATK+{0}%", "攻+{0}%", "攻+{0}%", Mathf.RoundToInt(gm.BlessingAtkPct * 100f)));
                if (gm.BlessingSpdPct > 0f) parts.Add(Loc.F("속+{0}%", "SPD+{0}%", "速+{0}%", "速+{0}%", Mathf.RoundToInt(gm.BlessingSpdPct * 100f)));
                if (gm.BlessingCritBonus > 0f) parts.Add(Loc.F("치+{0}%", "CRIT+{0}%", "会+{0}%", "暴+{0}%", Mathf.RoundToInt(gm.BlessingCritBonus * 100f)));
                if (gm.BlessingCritDmgBonus > 0f) parts.Add(Loc.F("치피+{0:0.0}x", "CDMG+{0:0.0}x", "会傷+{0:0.0}x", "暴伤+{0:0.0}x", gm.BlessingCritDmgBonus));
                if (gm.BlessingDoubleStrikeChance > 0f) parts.Add(Loc.F("연타+{0}%", "Echo+{0}%", "連撃+{0}%", "连击+{0}%", Mathf.RoundToInt(gm.BlessingDoubleStrikeChance * 100f)));
                if (gm.BlessingSummonLuckLv > 0) parts.Add(Loc.F("행운Lv.{0}", "LuckLv.{0}", "幸運Lv.{0}", "幸运Lv.{0}", gm.BlessingSummonLuckLv));
                if (gm.BlessingExecutePct > 0f) parts.Add(Loc.F("처형+{0}%", "Exec+{0}%", "処刑+{0}%", "处刑+{0}%", Mathf.RoundToInt(gm.BlessingExecutePct * 100f)));
                if (gm.BlessingFirstStrikePct > 0f) parts.Add(Loc.F("선제+{0}%", "First+{0}%", "先制+{0}%", "先制+{0}%", Mathf.RoundToInt(gm.BlessingFirstStrikePct * 100f)));
                if (gm.BlessingMythicAtkPct > 0f) parts.Add(Loc.F("신화공+{0}%", "MythATK+{0}%", "神話攻+{0}%", "神话攻+{0}%", Mathf.RoundToInt(gm.BlessingMythicAtkPct * 100f)));
                if (gm.BlessingBossDmgPct > 0f) parts.Add(Loc.F("보스+{0}%", "BOSS+{0}%", "ボス+{0}%", "首领+{0}%", Mathf.RoundToInt(gm.BlessingBossDmgPct * 100f)));
                if (gm.BlessingMineDrillPct > 0f) parts.Add(Loc.F("채굴+{0}%", "Mine+{0}%", "採掘+{0}%", "采掘+{0}%", Mathf.RoundToInt(gm.BlessingMineDrillPct * 100f)));
                if (gm.BlessingSummonDiscountPct > 0f) parts.Add(Loc.F("소환-{0}%", "Cost-{0}%", "召喚-{0}%", "召费-{0}%", Mathf.RoundToInt(gm.BlessingSummonDiscountPct * 100f)));
                if (gm.BlessingUpgradeDiscountPct > 0f) parts.Add(Loc.F("강화-{0}%", "Upg-{0}%", "強化-{0}%", "强化-{0}%", Mathf.RoundToInt(gm.BlessingUpgradeDiscountPct * 100f)));
                if (gm.BlessingBountyCdPct > 0f) parts.Add(Loc.F("현상쿨-{0}%", "BountyCD-{0}%", "賞金CD-{0}%", "通缉CD-{0}%", Mathf.RoundToInt(gm.BlessingBountyCdPct * 100f)));
                if (gm.BlessingGoldRewardPct > 0f) parts.Add(Loc.F("골드보상+{0}%", "Gold+{0}%", "報酬+{0}%", "金币+{0}%", Mathf.RoundToInt(gm.BlessingGoldRewardPct * 100f)));
                if (gm.BlessingSellGoldPct > 0f) parts.Add(Loc.F("판매+{0}%", "Sell+{0}%", "売却+{0}%", "出售+{0}%", Mathf.RoundToInt(gm.BlessingSellGoldPct * 100f)));
                if (gm.BlessingInterestCount > 0) parts.Add(Loc.F("이자+{0}%", "Int+{0}%", "利子+{0}%", "利息+{0}%", gm.BlessingInterestCount * 10));
                if (gm.BlessingGemPrismCount > 0) parts.Add(Loc.F("프리즘×{0}", "Prism×{0}", "プリズム×{0}", "棱镜×{0}", gm.BlessingGemPrismCount));
                if (gm.BlessingEnemySlowPct > 0f) parts.Add(Loc.F("적이속-{0}%", "Slow-{0}%", "敵速-{0}%", "敌速-{0}%", Mathf.RoundToInt(gm.BlessingEnemySlowPct * 100f)));
                string peekTag = gm.IsBlessingOpen ? Loc.Text("  [확인 전용]", "  [View Only]", "  [確認専用]", "  [仅查看]") : "";
                _gearBoardStatsTxt.text = (parts.Count > 0
                    ? string.Join("  ·  ", parts)
                    : Loc.Text("장착된 패시브 기어 없음 — 조립판에 배치해야 발동합니다!", "No passive Gears active — assemble onto the board!", "装着中パッシブギアなし — 組立盤に配置すると発動!", "暂无已生效被动齿轮 — 装配至面板后生效!")) + peekTag;
                _gearBoardStatsTxt.color = gm.IsBlessingOpen ? HudSkin.GoldBright : (parts.Count > 0 ? HudSkin.Emerald : HudSkin.TextMuted);
            }

            RefreshGearGridVisuals();

            for (int i = _gearTrayList.childCount - 1; i >= 0; i--)
                Destroy(_gearTrayList.GetChild(i).gameObject);

            if (_gearTrayEmptyObj != null)
                _gearTrayEmptyObj.SetActive(gm.OwnedGears.Count == 0);

            foreach (var g in gm.OwnedGears)
            {
                var acc = g.Def.Accent;
                bool isSel = sel == g;
                var row = MakeCard($"GearItem_{g.Uid}", _gearTrayList, isSel ? Color.Lerp(g.Def.CardBg, acc, 0.25f) : g.Def.CardBg, isSel ? Color.white : (g.IsPlaced ? HudSkin.Emerald : acc), new Vector2(0, 1), Vector2.zero, new Vector2(0, 68), isSel);
                var le = row.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 68f;
                le.minHeight = 68f;

                var shapeBox = MakeCard("ShapePreview", row, HudSkin.BgDeep, new Color(acc.r, acc.g, acc.b, 0.45f), new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(56, 54), false);
                shapeBox.pivot = new Vector2(0, 0.5f);
                var drawShape = isSel ? BlessingSystem.GetRotatedShape(g.Def.Shape, _gearRot) : g.Def.Shape;
                DrawMiniGearShape(shapeBox, drawShape, acc, 8.5f);

                MakeText(row, g.Def.GetName(), 11, Color.white, new Vector2(68, -7), new Vector2(154, 18), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold).raycastTarget = false;
                var descTxt = MakeText(row, g.Def.GetDesc(g.WaveAcquired).Replace("\n", " "), 9, HudSkin.TextBody, new Vector2(68, -26), new Vector2(210, 32), TextAnchor.UpperLeft, new Vector2(0, 1));
                descTxt.raycastTarget = false;
                descTxt.resizeTextForBestFit = true;
                descTxt.resizeTextMinSize = 7;
                descTxt.resizeTextMaxSize = 9;

                string stTxt;
                Color stCol;
                if (g.IsPlaced)
                {
                    stTxt = g.Def.IsOneShot && g.OneShotClaimed
                        ? Loc.Text("발동 완료", "Claimed", "発動済", "已触发")
                        : Loc.Text("조립됨", "Active", "組立済", "已装配");
                    stCol = HudSkin.Emerald;
                }
                else
                {
                    stTxt = g.Def.IsOneShot && g.OneShotClaimed
                        ? Loc.Text("사용됨", "Used", "使用済", "已使用")
                        : Loc.Text("미조립", "Unplaced", "未組立", "未装配");
                    stCol = g.OneShotClaimed ? HudSkin.TextDim : HudSkin.GoldBright;
                }
                var stPill = MakePill("Status", row, HudSkin.BgDeep, stCol, new Vector2(1, 1), new Vector2(-6, -6), new Vector2(54, 16));
                stPill.pivot = new Vector2(1, 1);
                var stLabel = MakeText(stPill, stTxt, 8, stCol, Vector2.zero, new Vector2(50, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                stLabel.raycastTarget = false;
                stLabel.resizeTextForBestFit = true;
                stLabel.resizeTextMinSize = 6;
                stLabel.resizeTextMaxSize = 8;

                var gCopy = g;
                var rBtn = row.gameObject.AddComponent<Button>();
                var rNav = rBtn.navigation;
                rNav.mode = Navigation.Mode.None;
                rBtn.navigation = rNav;
                rBtn.onClick.AddListener(() =>
                {
                    if (GameManager.Instance != null && GameManager.Instance.IsBlessingOpen)
                    {
                        ClearEventSelection();
                        return;
                    }
                    if (gCopy.IsPlaced)
                    {
                        int r = gCopy.Rotation;
                        GameManager.Instance?.UnplaceGear(gCopy);
                        _selectedGearUid = gCopy.Uid;
                        _gearRot = r;
                    }
                    else if (_selectedGearUid == gCopy.Uid)
                    {
                        _selectedGearUid = -1;
                    }
                    else
                    {
                        _selectedGearUid = gCopy.Uid;
                        _gearRot = gCopy.Rotation;
                    }
                    RefreshGearBoardUI();
                    ClearEventSelection();
                });
            }
        }

        private void RefreshGearGridVisuals()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var sel = GetSelectedGearInstance();

            int cols = BlessingSystem.GearBoardCols;
            int rows = BlessingSystem.GearBoardRows;

            var ghostValid = false;
            var ghostSet = new HashSet<int>();
            if (sel != null && _gearHoverX >= 0 && _gearHoverY >= 0)
            {
                ghostValid = gm.CanPlaceGearAt(sel, _gearHoverX, _gearHoverY, _gearRot);
                var gCells = BlessingSystem.GetRotatedShape(sel.Def.Shape, _gearRot);
                for (int i = 0; i < gCells.Length; i++)
                {
                    int gx = _gearHoverX + gCells[i].x;
                    int gy = _gearHoverY + gCells[i].y;
                    if (gx >= 0 && gx < cols && gy >= 0 && gy < rows)
                        ghostSet.Add(gy * cols + gx);
                }
            }

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    var (bg, border, tagTxt) = _gearCells[x, y];
                    if (bg == null) continue;
                    var occ = gm.GetGearAt(x, y);
                    bool unlocked = gm.IsGearSlotUnlocked(x, y);
                    bool inGhost = ghostSet.Contains(y * cols + x);
                    if (inGhost)
                    {
                        Color gCol = ghostValid ? HudSkin.Emerald : HudSkin.Crimson;
                        bg.color = Color.Lerp(unlocked ? GameData.Hex("#0d172a") : GameData.Hex("#060a14"), gCol, 0.55f);
                        border.color = ghostValid ? Color.white : HudSkin.Crimson;
                        tagTxt.text = sel != null ? sel.Def.Tag : "";
                        tagTxt.color = Color.white;
                    }
                    else if (occ != null)
                    {
                        Color acc = occ.Def.Accent;
                        bg.color = Color.Lerp(occ.Def.CardBg, acc, 0.42f);
                        border.color = acc;
                        var firstCell = BlessingSystem.GetRotatedShape(occ.Def.Shape, occ.Rotation)[0];
                        tagTxt.text = (occ.GridX + firstCell.x == x && occ.GridY + firstCell.y == y) ? occ.Def.Tag : "";
                        tagTxt.color = Color.white;
                    }
                    else if (!unlocked)
                    {
                        bg.color = GameData.Hex("#050911");
                        border.color = GameData.Hex("#162033");
                        tagTxt.text = "×";
                        tagTxt.color = GameData.Hex("#23324d");
                    }
                    else
                    {
                        bg.color = GameData.Hex("#0d172a");
                        border.color = HudSkin.BorderSubtle;
                        tagTxt.text = "";
                    }
                }
            }
        }

        private void BuildPortraitModal(Transform canvas)
        {
            _portraitModalObj = MakeRawRect("PortraitViewerModal", canvas, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).gameObject;
            var dimImg = _portraitModalObj.AddComponent<Image>();
            dimImg.color = new Color(0.01f, 0.02f, 0.05f, 0.86f);
            var dimBtn = _portraitModalObj.AddComponent<Button>();
            var dimNav = dimBtn.navigation;
            dimNav.mode = Navigation.Mode.None;
            dimBtn.navigation = dimNav;
            dimBtn.onClick.AddListener(ClosePortraitModal);

            var card = MakeCard("Modal", _portraitModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 616), true);
            _portraitModalBorder = card.Find("FrameBorder").GetComponent<Image>();
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 18f, 4f);
            HudSkin.AddTopGloss(card, 0.06f, 0.22f);
            card.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            // Header: tier badge + unit name
            var tierPill = MakePill("TierPill", card, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(78, 22));
            tierPill.pivot = new Vector2(0.5f, 1);
            _portraitModalTierBg = tierPill.GetComponent<Image>();
            _portraitModalTierTxt = MakeText(tierPill, "", 11, Color.white, Vector2.zero, new Vector2(78, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            _portraitModalTierTxt.resizeTextForBestFit = true;
            _portraitModalTierTxt.resizeTextMinSize = 8;
            _portraitModalTierTxt.resizeTextMaxSize = 11;

            _portraitModalNameTxt = MakeText(card, "", 19, HudSkin.TextPrimary, new Vector2(0, -42), new Vector2(470, 28), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            _portraitModalNameTxt.resizeTextForBestFit = true;
            _portraitModalNameTxt.resizeTextMinSize = 12;
            _portraitModalNameTxt.resizeTextMaxSize = 19;

            // Large high-res portrait canvas
            var well = MakeCard("ArtWell", card, HudSkin.BgDeep, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -76), new Vector2(452, 430), true);
            well.pivot = new Vector2(0.5f, 1);
            _portraitModalWellBg = well.GetComponent<Image>();
            _portraitModalInnerBorder = well.Find("FrameBorder").GetComponent<Image>();
            HudSkin.AddTopGloss(well, 0.05f, 0.25f);

            var artGo = new GameObject("OriginalArt");
            artGo.transform.SetParent(well, false);
            _portraitModalImg = artGo.AddComponent<Image>();
            _portraitModalImg.preserveAspect = true;
            _portraitModalImg.raycastTarget = false;
            var artRt = artGo.GetComponent<RectTransform>();
            artRt.anchorMin = Vector2.zero;
            artRt.anchorMax = Vector2.one;
            artRt.offsetMin = new Vector2(12, 12);
            artRt.offsetMax = new Vector2(-12, -12);

            _portraitModalStatsTxt = MakeText(card, "", 11, HudSkin.GoldBright, new Vector2(0, -514), new Vector2(470, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            _portraitModalDescTxt = MakeText(card, "", 11, HudSkin.TextBody, new Vector2(0, -536), new Vector2(470, 28), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));
            _portraitModalDescTxt.resizeTextForBestFit = true;
            _portraitModalDescTxt.resizeTextMinSize = 8;
            _portraitModalDescTxt.resizeTextMaxSize = 11;

            var closeBtn = MakeStyledButton(card, Loc.Text("닫기 (ESC)", "Close (ESC)", "閉じる (ESC)", "关闭 (ESC)"), HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(150, 32), ClosePortraitModal, 12, FontStyle.Bold);
            SetAnchorPos(closeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14));

            _portraitModalObj.SetActive(false);
        }

        private void OpenPortraitViewer()
        {
            var gm = GameManager.Instance;
            if (gm == null || _portraitModalObj == null) return;

            var unit = gm.GetActiveSelectedUnit();
            string unitId = unit != null ? unit.UnitId : gm.SelectedStorageUnitId;
            if (string.IsNullOrEmpty(unitId) || !GameData.Units.TryGetValue(unitId, out var def)) return;

            var tc = GameData.TierColors[def.Tier];
            var tbg = GameData.TierBgColors[def.Tier];
            _portraitModalBorder.color = tc;
            _portraitModalInnerBorder.color = new Color(tc.r, tc.g, tc.b, 0.55f);
            _portraitModalWellBg.color = Color.Lerp(HudSkin.BgDeep, tbg, 0.35f);
            _portraitModalTierBg.color = tbg;
            _portraitModalTierTxt.text = Loc.Tier(def.Tier);
            _portraitModalTierTxt.color = tc;
            _portraitModalNameTxt.text = Loc.UnitName(unitId);
            _portraitModalNameTxt.color = Color.white;
            _portraitModalImg.sprite = PixelSpriteGenerator.GetPortraitSprite(unitId);

            float atk = gm.GetUnitDamage(def, unit);
            float spd = unit != null ? unit.GetEffectiveFireRate() : def.FireRate;
            float crit = (unit != null ? unit.GetEffectiveCritChance() : def.CritChance) * 100f;
            _portraitModalStatsTxt.text = Loc.F(
                "공 {0}  ·  속 {1:0.00}  ·  사 {2:0.0}  ·  치 {3:0}%",
                "ATK {0}  ·  SPD {1:0.00}  ·  RNG {2:0.0}  ·  CRIT {3:0}%",
                "攻 {0}  ·  速 {1:0.00}  ·  射 {2:0.0}  ·  会 {3:0}%",
                "攻 {0}  ·  速 {1:0.00}  ·  射 {2:0.0}  ·  暴 {3:0}%",
                HudSkin.FormatCompact(atk), spd, def.Range, crit);
            _portraitModalDescTxt.text = Loc.UnitDesc(unitId);

            _portraitModalObj.SetActive(true);
            _portraitModalObj.transform.SetAsLastSibling();
            RetroAudio.Instance?.PlayTone(600f, 820f, 0.045f, 0.12f);
        }

        private void ClosePortraitModal()
        {
            if (_portraitModalObj != null) _portraitModalObj.SetActive(false);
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

            var startQuitBtn = MakeStyledButton(modal, Loc.Text("게임 종료", "Quit", "終了", "退出"), HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(104, 28), QuitGame, 11, FontStyle.Bold, true);
            SetAnchorPos(startQuitBtn.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -20));

            var startLangBtn = MakeStyledButton(modal, $"🌐 {Loc.LangNativeName(Loc.Current)}", HudSkin.BgCard, HudSkin.BorderGold, new Vector2(126, 28), OpenLanguageModal, 11, FontStyle.Bold, true);
            SetAnchorPos(startLangBtn.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-18, -20));

            _overlayDesc = MakeText(modal, Loc.Text("원하는 난이도(1단계 20W ~ 10단계 110W)를 선택해 즉시 출격하세요!\n높은 단계일수록 시작 골드·젬과 처치 보상이 크게 증가합니다.", "Select a difficulty (Tier 1 20W ~ Tier 10 110W) to deploy!\nHigher tiers grant more starting gold, gems, and rewards.", "難易度(1段階20W〜10段階110W)を選んで出撃しましょう!\n高難度ほど初期ゴールド・ジェム・報酬が増加します。", "选择难度（第1阶 20W ~ 第10阶 110W）立即出击！\n难度越高，初始金币、宝石与击杀奖励越多。"), 13, HudSkin.TextBody, new Vector2(0, -114), new Vector2(660, 48), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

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

                MakeText(cardGo.transform, Loc.F("{0}단계", "Tier {0}", "{0}段階", "第{0}阶", i + 1), 9, new Color(d.Color.r, d.Color.g, d.Color.b, 0.92f), new Vector2(0, 25), new Vector2(126, 14), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
                var diffNameTxt = MakeText(cardGo.transform, Loc.Diff(i, d.Name), 14, Color.white, new Vector2(0, 8), new Vector2(126, 20), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                diffNameTxt.raycastTarget = false;
                diffNameTxt.resizeTextForBestFit = true;
                diffNameTxt.resizeTextMinSize = 9;
                diffNameTxt.resizeTextMaxSize = 14;
                MakeText(cardGo.transform, Loc.F("{0}웨이브 · 체력 x{1:0.#}", "{0}W · HP x{1:0.#}", "{0}W · 体力 x{1:0.#}", "{0}波 · 生命 x{1:0.#}", d.MaxWaves, d.HpMult), 10, d.Color, new Vector2(0, -11), new Vector2(126, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold).raycastTarget = false;
                MakeText(cardGo.transform, Loc.F("시작 {0}G · {1}◆", "Start {0}G · {1}◆", "初期 {0}G · {1}◆", "初始 {0}G · {1}◆", d.StartGold, d.StartGem), 10, HudSkin.TextBody, new Vector2(0, -27), new Vector2(126, 15), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f)).raycastTarget = false;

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

            var card = MakeCard("Modal", _devModalObj.transform, HudSkin.BgPanel, HudSkin.BorderGold, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 220), false);
            HudSkin.AddBorder(card, HudSkin.GoldBright, false, true);
            HudSkin.AddOrnateCorners(card, HudSkin.GoldBright, 16f, 4f);

            MakeText(card, Loc.Text("⚙ 개발자 테스트 모드", "⚙ Developer Test Mode", "⚙ 開発者テストモード", "⚙ 开发者测试模式"), 16, HudSkin.GoldBright, new Vector2(0, -18), new Vector2(320, 24), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);
            MakeText(card, Loc.Text("활성화하려면 개발자 코드를 입력하세요.", "Enter the developer code to activate.", "有効化するには開発者コードを入力してください。", "请输入开发者代码以激活。"), 11, HudSkin.TextMuted, new Vector2(0, -46), new Vector2(320, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));

            // Input field box
            var inputBox = MakeCard("InputBox", card, HudSkin.BgWell, HudSkin.BorderDefault, new Vector2(0.5f, 1), new Vector2(0, -74), new Vector2(280, 36), false);
            inputBox.pivot = new Vector2(0.5f, 1);

            var inputText = MakeText(inputBox, "", 15, Color.white, Vector2.zero, new Vector2(260, 32), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
            inputText.supportRichText = false;
            var placeholder = MakeText(inputBox, Loc.Text("개발자 코드 입력...", "Enter code...", "コード入力...", "输入开发者代码..."), 13, HudSkin.TextDim, Vector2.zero, new Vector2(260, 32), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));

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

            var devNotice = MakeText(card, Loc.Text("개발자 모드는 게임플레이와 무관합니다.", "Developer mode is unrelated to normal gameplay.", "開発者モードは通常のゲームプレイとは無関係です。", "开发者模式与正常游戏玩法无关。"), 10, HudSkin.TextDim, new Vector2(0, -116), new Vector2(324, 18), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));
            devNotice.resizeTextForBestFit = true;
            devNotice.resizeTextMinSize = 8;
            devNotice.resizeTextMaxSize = 10;

            _devCodeError = MakeText(card, "", 11, HudSkin.Crimson, new Vector2(0, -138), new Vector2(300, 16), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), FontStyle.Bold);

            var confirmBtn = MakeStyledButton(card, Loc.Text("확인", "Confirm", "確認", "确认"), HudSkin.GoldDark, HudSkin.GoldBright, new Vector2(134, 34), SubmitDevCode, 12, FontStyle.Bold, true);
            SetAnchorPos(confirmBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-73, 18));

            var cancelBtn = MakeStyledButton(card, Loc.Text("취소 (Esc)", "Cancel (Esc)", "キャンセル (Esc)", "取消 (Esc)"), HudSkin.BgCard, HudSkin.BorderDefault, new Vector2(134, 34), () => GameManager.Instance?.CloseDevModal(), 12, FontStyle.Bold);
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
                _devCodeError.text = Loc.Text("개발자 코드가 일치하지 않습니다!", "Invalid developer code!", "開発者コードが一致しません!", "开发者代码不正确！");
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

            _txtFooterSummon.text = Loc.F("✦ 유닛 소환 ({0}G)", "✦ Summon Unit ({0}G)", "✦ ユニット召喚 ({0}G)", "✦ 召唤单位 ({0}G)", gm.GetSummonCost());

            // Upgrades
            _txtUpgCommonLv.text = $"Lv.{gm.UpgradeCommonLv}";
            _txtUpgCommonBonus.text = Loc.F("공격력 +{0}%", "ATK +{0}%", "攻撃力 +{0}%", "攻击力 +{0}%", (gm.UpgradeCommonLv - 1) * 20);
            _txtUpgCommonCost.text = $"{gm.GetUpgradeCost("common")}G";

            _txtUpgEpicLv.text = $"Lv.{gm.UpgradeEpicLv}";
            _txtUpgEpicBonus.text = Loc.F("공격력 +{0}%", "ATK +{0}%", "攻撃力 +{0}%", "攻击力 +{0}%", (gm.UpgradeEpicLv - 1) * 20);
            _txtUpgEpicCost.text = $"{gm.GetUpgradeCost("epic")}G";

            _txtUpgMythicLv.text = $"Lv.{gm.UpgradeMythicLv}";
            _txtUpgMythicBonus.text = Loc.F("공격력 +{0}%", "ATK +{0}%", "攻撃力 +{0}%", "攻击力 +{0}%", (gm.UpgradeMythicLv - 1) * 20);
            _txtUpgMythicCost.text = $"{gm.GetUpgradeCost("mythic")}◆";

            foreach (var kv in _scrollCostTexts)
            {
                int cnt = gm.GetOwnedScrollCount(kv.Key);
                if (kv.Value != null)
                {
                    kv.Value.text = $"×{cnt}";
                    kv.Value.color = cnt > 0 ? HudSkin.GoldBright : HudSkin.TextDim;
                }
                if (_scrollCardBgs.TryGetValue(kv.Key, out var bgImg) && bgImg != null)
                {
                    var baseBg = GameData.TierBgColors[kv.Key];
                    bgImg.color = cnt > 0 ? baseBg : new Color(baseBg.r, baseBg.g, baseBg.b, 0.45f);
                }
            }

            // Briefing card
            var br = BossRoomManager.Instance;
            _txtBriefDiff.text = Loc.F("난이도: {0}단계 · {1} ({2}W · 적 HP x{3:0.#})", "Tier {0} · {1} ({2}W · HP x{3:0.#})", "難度: {0}段階 · {1} ({2}W · 敵HP x{3:0.#})", "难度: 第{0}阶 · {1} ({2}W · 敌HP x{3:0.#})", gm.DifficultyIndex + 1, gm.DifficultyName, gm.CurrentMaxWaves, curDiff.HpMult);
            _txtBriefDiff.color = curDiff.Color;
            if (br != null)
            {
                _txtBriefBoss.text = br.AllBossesCleared
                    ? Loc.F("보스룸: 전 단계 정복 완료! ({0}/{0})", "Boss Room: All Cleared! ({0}/{0})", "ボス部屋: 全段階制覇! ({0}/{0})", "首领房: 全部通关! ({0}/{0})", br.MaxStages)
                    : Loc.F("보스룸: {0}/{1}단계 · 배치 {2}/{3}", "Boss: {0}/{1} · Units {2}/{3}", "ボス: {0}/{1} · 配置 {2}/{3}", "首领: {0}/{1} · 部署 {2}/{3}", br.CurrentStage + 1, br.MaxStages, br.GetAssignedUnitCount(), BossRoomManager.MaxRoomSlots);
            }
            int unplacedGears = gm.GetUnplacedGearCount();
            if (_gearBtnBadgeObj != null)
            {
                _gearBtnBadgeObj.SetActive(unplacedGears > 0);
                if (_gearBtnBadgeTxt != null) _gearBtnBadgeTxt.text = $"{unplacedGears}";
            }
            if (_gearBtnIcon != null)
                _gearBtnIcon.color = unplacedGears > 0 ? HudSkin.Emerald : (gm.BlessingCount > 0 ? HudSkin.GoldBright : HudSkin.TextMuted);
            if (_gearBoardModalObj != null && _gearBoardModalObj.activeSelf)
                RefreshGearBoardUI();

            string blsPart = gm.OwnedGears.Count > 0 ? Loc.F(" · 기어 {0}/{1}", " · Gear {0}/{1}", " · ギア {0}/{1}", " · 齿轮 {0}/{1}", gm.BlessingCount, gm.OwnedGears.Count) : "";
            _txtBriefGear.text = Loc.F("보유 장비: {0}/{1}칸 · 보상 배율 x{2:0.#}", "Equip: {0}/{1} · Reward x{2:0.#}", "装備: {0}/{1}枠 · 報酬 x{2:0.#}", "装备: {0}/{1}格 · 奖励 x{2:0.#}", GearSystem.Inventory.Count, GearSystem.MaxInventory, curDiff.RewardMult) + blsPart;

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
            _txtSound.text = (RetroAudio.Instance != null && RetroAudio.Instance.Muted) ? "OFF" : "VOL";
            _txtSound.color = (RetroAudio.Instance != null && RetroAudio.Instance.Muted) ? HudSkin.Crimson : HudSkin.TextPrimary;

            RefreshInspector(gm);
            RefreshRecipes();
            if (_activeTab == DockTab.Gear) RefreshGearUI();
            if (_activeTab == DockTab.Bounty) RefreshBountyUI();
            if (_storageKeyTxt != null)
            {
                int storedTotal = gm.GetStoredTotalCount();
                bool autoOn = gm.StorageAutoMode;
                _storageKeyTxt.text = autoOn
                    ? Loc.F("E 보관ON ({0})", "E Box ON ({0})", "E 保管ON ({0})", "E 仓ON ({0})", storedTotal)
                    : Loc.F("E 보관소 ({0})", "E Box ({0})", "E 保管庫 ({0})", "E 仓库 ({0})", storedTotal);
                _storageKeyTxt.color = autoOn ? HudSkin.Emerald : HudSkin.TextPrimary;
                if (_storageKeyBg != null) _storageKeyBg.color = autoOn ? HudSkin.EmeraldDark : HudSkin.BgCard;
                if (_storageKeyBorder != null) _storageKeyBorder.color = autoOn ? HudSkin.Emerald : HudSkin.BorderDefault;
            }
            if (_storageModalObj != null && _storageModalObj.activeSelf) RefreshStorageUI();
            UpdateBountyReadyDot();

            bool showOverlay = gm.Mode == GameMode.Title || gm.Mode == GameMode.Win || gm.Mode == GameMode.Lose;
            _overlayObj.SetActive(showOverlay);
            if (gm.Mode == GameMode.Win)
            {
                _overlayTitle.text = Loc.F("{0}단계 {1} ({2}W) 클리어!", "Tier {0} {1} ({2}W) Clear!", "{0}段階 {1} ({2}W) クリア!", "第{0}阶 {1} ({2}W) 通关！", gm.DifficultyIndex + 1, gm.DifficultyName, gm.CurrentMaxWaves);
                bool isMastered = gm.DifficultyIndex >= GameManager.Difficulties.Length - 1;
                string winSubLine = isMastered
                    ? Loc.Text("축하합니다! 이 게임을 마스터하셨습니다!", "Congratulations! You have mastered this game!", "おめでとうございます! このゲームをマスターしました!", "恭喜！您已完全征服这款游戏！")
                    : Loc.Text("다른 단계에 바로 도전하세요!", "Try another difficulty tier!", "他の難易度にも挑戦しよう!", "挑战其他难度吧！");
                _overlayDesc.text = Loc.F("웨이브 {0}를 모두 막아냈습니다! (최종 {1}G · {2}◆)\n{3}", "Cleared all {0} waves! (Final: {1}G · {2}◆)\n{3}", "全{0}ウェーブ防衛成功! (最終 {1}G · {2}◆)\n{3}", "成功守住全部 {0} 波！(最终 {1}G · {2}◆)\n{3}", gm.CurrentMaxWaves, HudSkin.FormatCompact(gm.Gold), HudSkin.FormatCompact(gm.Gem), winSubLine);
            }
            else if (gm.Mode == GameMode.Lose)
            {
                _overlayTitle.text = Loc.F("게임 오버 ({0}단계 {1})", "Game Over (Tier {0} {1})", "ゲームオーバー ({0}段階 {1})", "游戏结束 (第{0}阶 {1})", gm.DifficultyIndex + 1, gm.DifficultyName);
                _overlayDesc.text = Loc.F("웨이브 종료 시 몬스터가 {0}마리 이상이었습니다. (도달 {1}/{2}W)\n난이도를 선택해 다시 도전하세요!", "{0}+ monsters remained at wave end. (Reached {1}/{2}W)\nSelect a difficulty to try again!", "ウェーブ終了時に敵が{0}体以上でした。(到達 {1}/{2}W)\n難易度を選んで再挑戦!", "波次结束时怪物达到 {0} 只以上。(抵达 {1}/{2}W)\n选择难度重新挑战！", GameData.MaxMonsters, gm.Wave, gm.CurrentMaxWaves);
            }
            else if (gm.Mode == GameMode.Title)
            {
                _overlayTitle.text = "PIXELGEARED DEFENSE";
                _overlayDesc.text = Loc.Text("원하는 난이도(1단계 20W ~ 10단계 110W)를 선택해 즉시 출격하세요!\n높은 단계일수록 시작 골드·젬과 처치 보상이 크게 증가합니다.", "Select a difficulty (Tier 1 20W ~ Tier 10 110W) to deploy!\nHigher tiers grant more starting gold, gems, and rewards.", "難易度(1段階20W〜10段階110W)を選んで出撃しましょう!\n高難度ほど初期ゴールド・ジェム・報酬が増加します。", "选择难度（第1阶 20W ~ 第10阶 110W）立即出击！\n难度越高，初始金币、宝石与击杀奖励越多。");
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
                string storedId = gm.SelectedStorageUnitId;
                if (!string.IsNullOrEmpty(storedId) && gm.GetStoredCount(storedId) > 0 && GameData.Units.TryGetValue(storedId, out var sDef))
                {
                    _inspectorEmpty.SetActive(false);
                    _inspectorFilled.SetActive(true);

                    var stc = GameData.TierColors[sDef.Tier];
                    var stbg = GameData.TierBgColors[sDef.Tier];
                    _inspectorBorder.color = stc;
                    _selPortraitBg.color = stbg;
                    _selPortraitBorder.color = stc;
                    _selPortraitImg.sprite = PixelSpriteGenerator.GetUnitSprite(storedId);
                    _selLockBadge.SetActive(false);

                    _selTierPillBg.color = stbg;
                    _selTierPillTxt.text = Loc.Tier(sDef.Tier);
                    _selTierPillTxt.color = stc;
                    _selNameTxt.text = Loc.UnitName(storedId);
                    _selNameTxt.color = HudSkin.TextPrimary;

                    string stTag = Loc.F("보관소 보관 중  ·  x{0}", "In Storage  ·  x{0}", "保管庫内  ·  x{0}", "仓库中  ·  x{0}", gm.GetStoredCount(storedId));
                    int stMarkKind = 0;
                    if (gm.TargetStoredMarks.TryGetValue(storedId, out var sm))
                    {
                        stMarkKind = sm.markKind;
                        stTag += $"  ·  ✓{sm.reason}";
                    }
                    _selTagTxt.text = stTag;
                    _selTagTxt.color = stMarkKind == 1 ? HudSkin.Emerald : (stMarkKind == 2 ? GameData.Hex("#fbbf24") : HudSkin.GoldBright);

                    _selStatAtk.text = HudSkin.FormatCompact(gm.GetUnitDamage(sDef, null));
                    _selStatSpd.text = $"{sDef.FireRate:0.00}";
                    _selStatRng.text = $"{sDef.Range:0.0}";
                    _selStatKill.text = "0";
                    _selDescTxt.text = Loc.UnitDesc(storedId);

                    _sellLockBtnObj.SetActive(false);
                    _sellBtnObj.SetActive(false);
                    bool sCanConvert = sDef.Tier < UnitTier.Mythic;
                    _convertBtnObj.SetActive(true);
                    _convertBtnObj.GetComponent<Button>().interactable = sCanConvert;
                    _txtConvertBtn.text = sCanConvert
                        ? Loc.F("변환 {0}G", "Swap {0}G", "変 {0}G", "换 {0}G", gm.GetConvertCost(sDef.Tier))
                        : Loc.Text("변환 불가", "No Swap", "不可", "不可转换");
                    _sendMineBtnObj.SetActive(false);
                    _sendBossBtnObj.SetActive(true);
                    _txtSendBossBtn.text = Loc.Text("메인 배치 ↙ (x1)", "Deploy ↙ (x1)", "配置 ↙ (x1)", "部署 ↙ (x1)");
                    return;
                }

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
            _selTierPillTxt.text = Loc.Tier(unit.Def.Tier);
            _selTierPillTxt.color = tc;
            _selNameTxt.text = Loc.UnitName(unit.UnitId);
            _selNameTxt.color = HudSkin.TextPrimary;

            int eqC = unit.GetEquippedCount();
            string locTag = inBoss
                ? Loc.Text("보스룸 배치 중", "In Boss Room", "ボス部屋配置中", "首领房部署中")
                : (inMine ? Loc.Text("광산 채굴 중", "Mining", "鉱山採掘中", "矿山采掘中")
                          : Loc.Text("메인 필드 배치 중", "On Main Field", "メイン配置中", "主战场部署中"));
            string eqTag = eqC > 0
                ? Loc.F("  ·  장비 {0}/3", "  ·  Equip {0}/3", "  ·  装備 {0}/3", "  ·  装备 {0}/3", eqC)
                : Loc.Text("  ·  장비 없음", "  ·  No Equip", "  ·  装備なし", "  ·  无装备");
            string buffTag = (unit.SovereignBuffLevel >= 4 ? Loc.Text("  ·  홍련멸세버프", "  ·  Crimson Kairos", "  ·  紅蓮滅世バフ", "  ·  红莲灭世增益")
                : (unit.SovereignBuffLevel == 3 ? Loc.Text("  ·  업화용왕버프", "  ·  Hellfire Kairos", "  ·  業火竜王バフ", "  ·  业火龙王增益")
                : (unit.SovereignBuffLevel == 2 ? Loc.Text("  ·  성염군주버프", "  ·  Kairos Buff", "  ·  聖炎君主バフ", "  ·  圣炎君主增益")
                : (unit.SovereignBuffLevel == 1 ? Loc.Text("  ·  제왕버프", "  ·  Sovereign Buff", "  ·  帝王バフ", "  ·  帝王增益") : ""))))
                + (unit.CantorBuffLevel >= 6 ? Loc.Text("  ·  ♕겨울과꿈의아리아", "  ·  ♕Winter Dream", "  ·  ♕冬と夢のアリア", "  ·  ♕冬与梦之咏叹")
                : (unit.CantorBuffLevel == 5 ? Loc.Text("  ·  ♛성가영빙아리아", "  ·  ♛Hymn Aria", "  ·  ♛聖歌永氷", "  ·  ♛圣歌永冰")
                : (unit.CantorBuffLevel == 4 ? Loc.Text("  ·  ✦절대영도아리아", "  ·  ✦Abs. Zero", "  ·  ✦絶対零度", "  ·  ✦绝对零度")
                : (unit.CantorBuffLevel == 3 ? Loc.Text("  ·  ✧영빙성가", "  ·  ✧Eternal Frost", "  ·  ✧永氷聖歌", "  ·  ✧永冰圣歌")
                : (unit.CantorBuffLevel == 2 ? Loc.Text("  ·  ❄성녀찬가", "  ·  ❄Frost Saint", "  ·  ❄聖女賛歌", "  ·  ❄圣女赞歌")
                : (unit.CantorBuffLevel == 1 ? Loc.Text("  ·  ♪찬가버프", "  ·  ♪Cantor Buff", "  ·  ♪賛歌バフ", "  ·  ♪赞歌增益") : ""))))));
            string lockTag = unit.IsSellLocked ? Loc.Text("  ·  🔒판매잠김", "  ·  🔒Locked", "  ·  🔒ロック中", "  ·  🔒已锁定") : "";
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
            _selDescTxt.text = Loc.UnitDesc(unit.UnitId);

            _sellLockBtnObj.SetActive(true);
            _txtSellLockBtn.text = unit.IsSellLocked ? Loc.Text("🔒 잠김", "🔒 Locked", "🔒 固定", "🔒 锁定") : Loc.Text("🔓 잠금", "🔓 Lock", "🔓 解除", "🔓 解锁");
            _sellLockBtnImg.color = unit.IsSellLocked ? HudSkin.GoldDark : GameData.Hex("#28354d");

            if (inBoss)
            {
                _sellBtnObj.SetActive(false);
                _convertBtnObj.SetActive(false);
                _sendMineBtnObj.SetActive(false);
                _sendBossBtnObj.SetActive(true);
                _txtSendBossBtn.text = Loc.Text("메인 복귀 ↙ (B)", "Return ↙ (B)", "帰還 ↙ (B)", "撤回 ↙ (B)");
            }
            else if (inMine)
            {
                _sellBtnObj.SetActive(false);
                _convertBtnObj.SetActive(false);
                _sendBossBtnObj.SetActive(false);
                _sendMineBtnObj.SetActive(true);
                _txtSendMineBtn.text = Loc.Text("메인 복귀 ↙ (G)", "Return ↙ (G)", "帰還 ↙ (G)", "撤回 ↙ (G)");
            }
            else
            {
                _sellBtnObj.SetActive(true);
                _sellBtnObj.GetComponent<Button>().interactable = !unit.IsSellLocked;
                _txtSellBtn.text = unit.IsSellLocked
                    ? Loc.Text("잠김 (S)", "Locked (S)", "固定 (S)", "锁定 (S)")
                    : Loc.F("판매 +{0}G", "Sell +{0}G", "売 +{0}G", "售 +{0}G", gm.GetSellGold(unit.Def.Tier));

                bool canConvert = unit.Def.Tier < UnitTier.Mythic;
                _convertBtnObj.SetActive(true);
                _convertBtnObj.GetComponent<Button>().interactable = canConvert;
                _txtConvertBtn.text = canConvert
                    ? Loc.F("변환 {0}G", "Swap {0}G", "変 {0}G", "换 {0}G", gm.GetConvertCost(unit.Def.Tier))
                    : Loc.Text("변환 불가", "No Swap", "不可", "不可转换");

                _sendMineBtnObj.SetActive(true);
                _txtSendMineBtn.text = Loc.Text("광산 (G)", "Mine (G)", "鉱山 (G)", "矿山 (G)");

                _sendBossBtnObj.SetActive(true);
                _txtSendBossBtn.text = Loc.Text("보스 (B)", "Boss (B)", "ボス (B)", "首领 (B)");
            }
        }

        private void RefreshRecipes()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            string selId = gm.GetActiveSelectedUnitId();
            UnitDef selDef = !string.IsNullOrEmpty(selId) && GameData.Units.TryGetValue(selId, out var tmpSelDef) ? tmpSelDef : null;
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
                    if (rw.TitleTxt != null) { rw.TitleTxt.text = $"{rw.BaseTitle}  {Loc.Text("[목표]", "[GOAL]", "[目標]", "[目标]")}"; rw.TitleTxt.color = HudSkin.Emerald; }
                }
                else if (isSubTarget)
                {
                    if (rw.TargetCheckBg != null) rw.TargetCheckBg.color = amber;
                    if (rw.TargetCheckTxt != null) rw.TargetCheckTxt.text = $"×{subMissing}";
                    if (rw.PortraitBorder != null) rw.PortraitBorder.color = amber;
                    if (rw.CardBorder != null) rw.CardBorder.color = amber;
                    if (rw.CardBg != null) rw.CardBg.color = Color.Lerp(rw.BaseCardBg, GameData.Hex("#4a2d08"), 0.42f);
                    if (rw.TitleTxt != null) { rw.TitleTxt.text = $"{rw.BaseTitle}  {Loc.F("◀ 하위 ×{0}", "◀ Sub ×{0}", "◀ 下位 ×{0}", "◀ 下级 ×{0}", subMissing)}"; rw.TitleTxt.color = GameData.Hex("#fbbf24"); }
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
                    label.text = Loc.UnitName(matId);
                    label.fontStyle = FontStyle.Normal;

                    bool has = remaining[matId] > 0;
                    if (has) remaining[matId]--;
                    var tc = GameData.TierColors[mDef.Tier];
                    bool canScrollUse = !has && gm.IsScrollUnlocked(mDef.Tier) && gm.GetOwnedScrollCount(mDef.Tier) > 0;
                    label.fontStyle = FontStyle.Normal;
                    label.color = has ? GameData.Hex("#f1f5f9") : tc;
                    underline.SetActive(has);

                    if (canScrollUse)
                    {
                        bg.color = new Color(tc.r, tc.g, tc.b, 0.24f);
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
                    rw.CraftTxt.text = Loc.Text("소환", "Spawn", "召喚", "召唤");
                }
                else if (divineLocked)
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = GameData.Hex("#7a6219");
                    rw.CraftTxt.color = GameData.Hex("#b89d46");
                    rw.CraftTxt.text = Loc.Text("보유 중", "Owned", "所持中", "已拥有");
                }
                else if (canCraft)
                {
                    rw.CraftBg.color = rColor;
                    rw.CraftBorder.color = Color.white;
                    rw.CraftTxt.color = HudSkin.BgDeep;
                    rw.CraftTxt.text = Loc.Text("조합!", "Craft!", "合成!", "合成!");
                }
                else if (hasUnrevealed)
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = rec.HiddenRevealCost >= 1000 ? HudSkin.GoldBright : HudSkin.BorderDefault;
                    rw.CraftTxt.color = rec.HiddenRevealCost >= 1000 ? HudSkin.GoldBright : HudSkin.TextBody;
                    rw.CraftTxt.text = Loc.Text("조합?", "Craft?", "合成?", "合成?");
                }
                else
                {
                    rw.CraftBg.color = HudSkin.BgWell;
                    rw.CraftBorder.color = HudSkin.BorderSubtle;
                    rw.CraftTxt.color = HudSkin.TextDim;
                    rw.CraftTxt.text = Loc.Text("부족", "Need", "不足", "不足");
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
                        Loc.UnitName(rDefS.Id).IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        rDefS.Name.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        rDefS.Id.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        Loc.Tier(rDefS.Tier).IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        GameData.TierNames[rDefS.Tier].IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0;

                    if (!matchesSearch)
                    {
                        for (int mi = 0; mi < rec.MaterialIds.Length; mi++)
                        {
                            // Do not match hidden (???) slots so secret recipes are not spoiled
                            if (!gm.IsRecipeSlotRevealed(rec, mi)) continue;
                            string mId = rec.MaterialIds[mi];
                            if (Loc.UnitName(mId).IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                GameData.Units[mId].Name.IndexOf(q, System.StringComparison.OrdinalIgnoreCase) >= 0)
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
                    if (selDef != null)
                    {
                        _recipeContextTxt.text = Loc.F("선택: [{0}] {1}  ·  상위 조합 {2}개", "Selected: [{0}] {1}  ·  {2} upper recipe(s)", "選択: [{0}] {1}  ·  上位合成 {2}件", "选中: [{0}] {1}  ·  上位配方 {2}个", Loc.Tier(selDef.Tier), Loc.UnitName(selId), shownCount);
                        _recipeContextTxt.color = GameData.TierColors[selDef.Tier];
                    }
                    else
                    {
                        _recipeContextTxt.text = Loc.Text("보드/보스룸에서 유닛을 선택하면 상위 조합식이 표시됩니다.", "Select a unit to view its upper recipes.", "ボード/ボス部屋でユニットを選ぶと上位表示", "在战场/首领房选择单位以查看上位配方。");
                        _recipeContextTxt.color = HudSkin.TextMuted;
                    }
                }
                else if (_recipeFilter == RecipeFilterMode.Ready)
                {
                    _recipeContextTxt.text = Loc.F("현재 즉시 조합 가능: {0}개", "Ready to craft now: {0}", "現在すぐ合成可能: {0}件", "当前可直接合成: {0}个", craftableCount);
                    _recipeContextTxt.color = HudSkin.Emerald;
                }
                else
                {
                    _recipeContextTxt.text = q.Length > 0
                        ? Loc.F("검색 \"{0}\"  ·  결과 {1}개", "Search \"{0}\"  ·  {1} found", "検索 \"{0}\"  ·  {1}件", "搜索 \"{0}\"  ·  共 {1} 条", q, shownCount)
                        : Loc.F("전체 조합식 {0}개  ·  보유 두루마리로 부족 재료 사용", "All {0} recipes  ·  Click mat if scroll owned", "全レシピ {0}件  ·  所持巻物で不足素材を補充", "全部配方 {0}个  ·  持有卷轴可补充缺料", GameData.MythicRecipes.Count);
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
                        _recipeEmptyTxt.text = Loc.F("\"{0}\" 검색 결과가 없습니다.", "No results for \"{0}\".", "\"{0}\" の検索結果がありません。", "未找到 \"{0}\" 的结果。", q);
                    else if (_recipeFilter == RecipeFilterMode.Selected && selDef == null)
                        _recipeEmptyTxt.text = Loc.Text("보드/보관소/보스룸에서 유닛을 선택하면\n해당 유닛의 상위 조합식이 여기에 표시됩니다.", "Select a unit on the board, Storage, Mine, or Boss Room\nto show its upper recipes here.", "ボード・保管庫・鉱山・ボス部屋でユニットを選ぶと\n上位レシピがここに表示されます。", "在战场、仓库、矿山或首领房选择单位后，\n其上位合成配方将显示在此处。");
                    else if (_recipeFilter == RecipeFilterMode.Selected && selDef != null)
                        _recipeEmptyTxt.text = Loc.F("[{0}] {1}\n\n현재 공개된 상위 조합식이 없습니다.\n(비밀 재료 ??? 해금 시 표시될 수 있습니다)", "[{0}] {1}\n\nNo revealed upper recipes yet.\n(Unlock hidden ??? slots to reveal.)", "[{0}] {1}\n\n公開中の上位レシピはありません。\n(秘密素材 ??? 解放で表示されます)", "[{0}] {1}\n\n暂无已公开的上位配方。\n（解锁隐藏材料 ??? 后可能显示）", Loc.Tier(selDef.Tier), Loc.UnitName(selId));
                    else
                        _recipeEmptyTxt.text = Loc.Text("현재 바로 조합 가능한 상위 유닛이 없습니다.", "No upper recipes are ready to craft right now.", "現在すぐ合成できる上位ユニットはありません。", "当前没有可直接合成的上位单位。");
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
                _filterReadyTxt.text = Loc.F("가능만 ({0})", "Ready ({0})", "可能 ({0})", "可合 ({0})", craftableCount);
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
                    _txtGearUnitTitle.text = Loc.F("대상: [{0}] {1} ({2}/3 장착)", "Target: [{0}] {1} ({2}/3)", "対象: [{0}] {1} ({2}/3 装備)", "目标: [{0}] {1} (已穿 {2}/3)", Loc.Tier(selected.Def.Tier), Loc.UnitName(selected.UnitId), selected.GetEquippedCount());
                    _txtGearUnitTitle.color = GameData.TierColors[selected.Def.Tier];
                }
                else
                {
                    _txtGearUnitTitle.text = Loc.Text("상단 인스펙터에서 유닛을 먼저 선택하세요!", "Select a unit in the inspector first!", "上のインスペクターでユニットを選択してください!", "请先在上方选中一个单位!");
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

                var slotPill = MakePill("Slot", card, HudSkin.BgWell, slotAccent, new Vector2(0, 0.5f), new Vector2(5, 0), new Vector2(40, 22));
                slotPill.pivot = new Vector2(0, 0.5f);
                var slotTxt = MakeText(slotPill, GearSystem.SlotName(slot), 9, slotAccent, Vector2.zero, new Vector2(36, 22), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), FontStyle.Bold);
                slotTxt.resizeTextForBestFit = true;
                slotTxt.resizeTextMinSize = 7;
                slotTxt.resizeTextMaxSize = 9;
                slotTxt.verticalOverflow = VerticalWrapMode.Truncate;

                Color eqTierCol = item != null ? GameData.TierColors[item.Tier] : slotAccent;
                var eqIconBox = MakeCard("IconBox", card, Color.Lerp(HudSkin.BgWell, eqTierCol, item != null ? 0.16f : 0.05f), item != null ? eqTierCol : new Color(slotAccent.r, slotAccent.g, slotAccent.b, 0.28f), new Vector2(0, 0.5f), new Vector2(49, 0), new Vector2(34, 34), false);
                eqIconBox.pivot = new Vector2(0, 0.5f);
                eqIconBox.GetComponent<Image>().raycastTarget = false;
                if (item != null)
                {
                    var eqSp = PixelSpriteGenerator.GetEquipSprite(item);
                    if (eqSp != null)
                    {
                        var icGo = new GameObject("EquipIcon");
                        icGo.transform.SetParent(eqIconBox, false);
                        var icImg = icGo.AddComponent<Image>();
                        icImg.sprite = eqSp;
                        icImg.preserveAspect = true;
                        icImg.raycastTarget = false;
                        var icRt = icGo.GetComponent<RectTransform>();
                        icRt.anchorMin = Vector2.zero;
                        icRt.anchorMax = Vector2.one;
                        icRt.offsetMin = new Vector2(2f, 2f);
                        icRt.offsetMax = new Vector2(-2f, -2f);
                    }

                    var eqNameTxt = MakeText(card, Loc.GearItemName(item), 11, eqTierCol, new Vector2(89, -4), new Vector2(177, 19), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                    eqNameTxt.resizeTextForBestFit = true;
                    eqNameTxt.resizeTextMinSize = 8;
                    eqNameTxt.resizeTextMaxSize = 11;
                    eqNameTxt.verticalOverflow = VerticalWrapMode.Truncate;

                    var eqSumTxt = MakeText(card, item.GetSummary(), 10, HudSkin.TextBody, new Vector2(89, -23), new Vector2(177, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
                    eqSumTxt.resizeTextForBestFit = true;
                    eqSumTxt.resizeTextMinSize = 8;
                    eqSumTxt.resizeTextMaxSize = 10;
                    eqSumTxt.verticalOverflow = VerticalWrapMode.Truncate;

                    var slotCopy = slot;
                    var unitCopy = selected;
                    var btn = MakeStyledButton(card, Loc.Text("해제", "Off", "外す", "卸下"), GameData.Hex("#334155"), HudSkin.BorderDefault, new Vector2(46, 26), () =>
                    {
                        GearSystem.Unequip(unitCopy, slotCopy);
                        Refresh();
                    }, 10, FontStyle.Bold);
                    SetAnchorPos(btn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-6, 0));
                }
                else
                {
                    MakeText(card, Loc.Text("비어 있음", "Empty", "空き", "空"), 11, HudSkin.TextDim, new Vector2(89, 0), new Vector2(180, 24), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));
                }
            }

            if (GearSystem.Inventory.Count == 0)
            {
                var empty = MakeCard("Empty", _gearInvContainer, HudSkin.BgWell, HudSkin.BorderSubtle, new Vector2(0, 1), Vector2.zero, new Vector2(0, 48), false);
                empty.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;
                MakeText(empty, Loc.Text("보유한 장비가 없습니다.\n상단 [일반 / 고급 뽑기]로 장비를 획득해 보세요!", "No equip owned yet.\nRoll [Normal / Prem] above to loot equip!", "装備を所持していません。\n上の [通常 / 高級] で獲得しましょう!", "暂无装备。\n点击上方 [普通 / 高级] 抽取装备！"), 10, HudSkin.TextMuted, Vector2.zero, new Vector2(280, 38), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f));
                return;
            }

            foreach (var item in GearSystem.Inventory)
            {
                var tc = GameData.TierColors[item.Tier];
                var card = MakeCard($"Inv_{item.Name}", _gearInvContainer, HudSkin.BgCard, new Color(tc.r, tc.g, tc.b, 0.55f), new Vector2(0, 1), Vector2.zero, new Vector2(0, 46), false);
                var le = card.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = 46f;
                le.minHeight = 46f;

                MakeSolid("Stripe", card, tc, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 5), new Vector2(5, -5));

                var iconBox = MakeCard("IconBox", card, Color.Lerp(HudSkin.BgWell, tc, 0.16f), new Color(tc.r, tc.g, tc.b, 0.85f), new Vector2(0, 0.5f), new Vector2(9, 0), new Vector2(36, 36), false);
                iconBox.pivot = new Vector2(0, 0.5f);
                iconBox.GetComponent<Image>().raycastTarget = false;
                var sp = PixelSpriteGenerator.GetEquipSprite(item);
                if (sp != null)
                {
                    var icGo = new GameObject("EquipIcon");
                    icGo.transform.SetParent(iconBox, false);
                    var icImg = icGo.AddComponent<Image>();
                    icImg.sprite = sp;
                    icImg.preserveAspect = true;
                    icImg.raycastTarget = false;
                    var icRt = icGo.GetComponent<RectTransform>();
                    icRt.anchorMin = Vector2.zero;
                    icRt.anchorMax = Vector2.one;
                    icRt.offsetMin = new Vector2(2f, 2f);
                    icRt.offsetMax = new Vector2(-2f, -2f);
                }

                var invTitleTxt = MakeText(card, $"[{GearSystem.SlotName(item.Slot)}] {Loc.GearItemName(item)}", 11, tc, new Vector2(51, -5), new Vector2(163, 19), TextAnchor.MiddleLeft, new Vector2(0, 1), FontStyle.Bold);
                invTitleTxt.resizeTextForBestFit = true;
                invTitleTxt.resizeTextMinSize = 7;
                invTitleTxt.resizeTextMaxSize = 11;
                invTitleTxt.verticalOverflow = VerticalWrapMode.Truncate;

                var invSumTxt = MakeText(card, item.GetSummary(), 10, HudSkin.TextBody, new Vector2(51, -25), new Vector2(163, 16), TextAnchor.MiddleLeft, new Vector2(0, 1));
                invSumTxt.resizeTextForBestFit = true;
                invSumTxt.resizeTextMinSize = 8;
                invSumTxt.resizeTextMaxSize = 10;
                invSumTxt.verticalOverflow = VerticalWrapMode.Truncate;

                var itemCopy = item;
                var equipBtn = MakeStyledButton(card, Loc.Text("장착", "Equip", "装着", "穿戴"), HudSkin.EmeraldDark, HudSkin.Emerald, new Vector2(44, 26), () =>
                {
                    var targetUnit = GameManager.Instance.GetActiveSelectedUnit();
                    if (targetUnit == null) return;
                    GearSystem.Equip(targetUnit, itemCopy);
                    Refresh();
                }, 10, FontStyle.Bold);
                SetAnchorPos(equipBtn.GetComponent<RectTransform>(), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-54, 0));
                equipBtn.interactable = selected != null;

                var salBtn = MakeStyledButton(card, Loc.Text("분해", "Sell", "分解", "分解"), HudSkin.CrimsonDark, HudSkin.Crimson, new Vector2(44, 26), () =>
                {
                    GearSystem.Salvage(itemCopy, out int refund);
                    GameManager.Instance.GrantBonus(refund, 0, Loc.F("장비 분해! +{0}G", "Equip salvaged! +{0}G", "装備分解! +{0}G", "已分解装备! +{0}G", refund));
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
                float effCd = BountySystem.GetEffectiveCooldown(def);
                float cd = BountySystem.GetCooldown(def.Id);
                infoTxt.text = Loc.F("체력 {0} · 쿨 {1:0}s\n보상 +{2}G  +{3}◆", "HP {0} · CD {1:0}s\nReward +{2}G  +{3}◆", "体力 {0} · CD {1:0}s\n報酬 +{2}G  +{3}◆", "生命 {0} · 冷却 {1:0}s\n奖励 +{2}G  +{3}◆", HudSkin.FormatCompact(hp), effCd, def.RewardGold, def.RewardGem);
                bool ready = cd <= 0f;
                btn.interactable = ready;
                btnBg.color = ready ? HudSkin.CrimsonDark : HudSkin.BgWell;
                btnTxt.color = ready ? Color.white : HudSkin.TextDim;
                btnTxt.text = ready ? Loc.Text("수배!", "Hunt!", "手配!", "通缉!") : $"{Mathf.CeilToInt(cd)}s";
                SetBarFill(cdFill, ready ? 1f : Mathf.Clamp01(1f - cd / effCd));

                bool isAuto = BountySystem.IsAutoEnabled(def.Id);
                autoBg.color = isAuto ? HudSkin.EmeraldDark : HudSkin.BgWell;
                autoTxt.color = isAuto ? HudSkin.Emerald : HudSkin.TextMuted;
                autoTxt.text = isAuto ? Loc.Text("자동 ON", "Auto ON", "自動 ON", "自动 开") : Loc.Text("자동 OFF", "Auto OFF", "自動 OFF", "自动 关");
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
                _txtBossToggle.text = br.IsInBossRoom
                    ? Loc.Text("메인 복귀", "Main", "戻る", "返回")
                    : (br.AllBossesCleared ? Loc.Text("보스 정복", "Boss ✓", "ボス制覇", "首领通关") : Loc.F("보스 B{0}", "Boss B{0}", "ボス B{0}", "首领 B{0}", br.CurrentStage + 1));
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
                _txtBossName.text = Loc.Text("보스룸 완전 정복", "Boss Room Cleared", "ボス部屋 完全制覇", "首领房全部通关");
                _txtBossReward.text = Loc.F("{0}/{0} 완료", "{0}/{0} Done", "{0}/{0} 完了", "{0}/{0} 完成", br.MaxStages);
                SetBarFill(_bossHpFillRt, 0f);
                _txtBossHpCenter.text = Loc.Text("모든 보스를 처치했습니다!", "All bosses defeated!", "全ボスを討伐しました!", "已击败所有首领!");
                _txtBossAssigned.text = Loc.F("배치 {0}/{1}", "Units {0}/{1}", "配置 {0}/{1}", "部署 {0}/{1}", assigned, BossRoomManager.MaxRoomSlots);
                _txtBossStatus.text = Loc.Text("더 이상 보스가 생성되지 않습니다.", "No more bosses will spawn.", "これ以上ボスは出現しません。", "不再生成新首领。");
                return;
            }

            _txtBossStage.text = $"STAGE {br.CurrentStage + 1}/{br.MaxStages}";
            _txtBossName.text = Loc.Boss(br.CurrentStage, st.Name);
            _txtBossName.color = st.Accent;
            var (scrTier, scrCnt) = BossRoomManager.GetScrollRewardForStage(br.CurrentStage);
            string scrTag = scrCnt > 0 ? $"  +{Loc.Tier(scrTier)}×{scrCnt}" : "";
            _txtBossReward.text = $"+{HudSkin.FormatCompact(st.RewardGold)}G  +{st.RewardGem}◆{scrTag}";

            float ratio = br.BossMaxHp > 0f ? Mathf.Clamp01(br.BossHp / br.BossMaxHp) : 0f;
            SetBarFill(_bossHpFillRt, ratio);
            _bossHpFillImg.color = Color.Lerp(GameData.Hex("#f97316"), HudSkin.Crimson, ratio);
            _txtBossHpCenter.text = $"{HudSkin.FormatCompact(br.BossHp)} / {HudSkin.FormatCompact(br.BossMaxHp)}  ({Mathf.RoundToInt(ratio * 100f)}%)";

            _txtBossAssigned.text = Loc.F("배치 {0}/{1}", "Units {0}/{1}", "配置 {0}/{1}", "部署 {0}/{1}", assigned, BossRoomManager.MaxRoomSlots);
            _txtBossStatus.text = assigned > 0
                ? Loc.Text("⚔ 자동 공격 진행 중 · 클릭 시 개별 복귀", "⚔ Auto-attacking · Click unit to recall", "⚔ 自動攻撃中 · クリックで個別帰還", "⚔ 自动攻击中 · 点击单位撤回")
                : Loc.Text("유닛을 선택해 [보스룸 ↗]으로 보내세요", "Select a unit & send to [Boss (B)]", "ユニットを選んで [ボス (B)] へ", "选择单位并派往 [首领 (B)]");
        }

        private void RefreshMineUI()
        {
            var mine = MineManager.Instance;
            if (mine == null) return;
            if (_txtMineToggle != null)
            {
                _txtMineToggle.text = mine.IsInMine
                    ? Loc.Text("메인 복귀", "Main", "戻る", "返回")
                    : (mine.AllStagesCleared ? Loc.Text("광산 정복", "Mine ✓", "鉱山制覇", "矿山通关") : Loc.F("광산 M{0}", "Mine M{0}", "鉱山 M{0}", "矿山 M{0}", mine.CurrentStage + 1));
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
                _txtMineName.text = Loc.Text("광산 완전 채굴", "Mine Cleared", "鉱山 完全採掘", "矿山全部采掘");
                _txtMineReward.text = Loc.F("{0}/{0} 완료", "{0}/{0} Done", "{0}/{0} 完了", "{0}/{0} 完成", MineManager.TotalStages);
                SetBarFill(_mineHpFillRt, 0f);
                _txtMineHpCenter.text = Loc.Text("100층까지 모두 채굴했습니다!", "All 100 floors mined!", "100層まで完全採掘しました!", "已采掘全部 100 层!");
                _txtMineAssigned.text = Loc.F("광부 {0}/{1}", "Miners {0}/{1}", "鉱夫 {0}/{1}", "矿工 {0}/{1}", assigned, MineManager.MaxMineSlots);
                _txtMineStatus.text = Loc.Text("더 이상 광맥이 생성되지 않습니다.", "No more ore veins will spawn.", "これ以上鉱脈は出現しません。", "不再生成新矿脉。");
                return;
            }

            _txtMineStage.text = Loc.F("광산 {0}/{1}", "Mine {0}/{1}", "鉱山 {0}/{1}", "矿山 {0}/{1}", st.Stage, MineManager.TotalStages);
            _txtMineName.text = MineManager.GetLocalizedOreName(st);
            _txtMineName.color = st.Accent;
            string gemPart = st.RewardGem > 0 ? $"  +{st.RewardGem}◆" : "";
            _txtMineReward.text = $"+{HudSkin.FormatCompact(st.RewardGold)}G{gemPart}";

            float ratio = mine.OreMaxHp > 0f ? Mathf.Clamp01(mine.OreHp / mine.OreMaxHp) : 0f;
            SetBarFill(_mineHpFillRt, ratio);
            _mineHpFillImg.color = st.Accent;
            _txtMineHpCenter.text = $"{HudSkin.FormatCompact(mine.OreHp)} / {HudSkin.FormatCompact(mine.OreMaxHp)}  ({Mathf.RoundToInt(ratio * 100f)}%)";
            _txtMineAssigned.text = Loc.F("광부 {0}/{1}", "Miners {0}/{1}", "鉱夫 {0}/{1}", "矿工 {0}/{1}", assigned, MineManager.MaxMineSlots);
            _txtMineStatus.text = assigned > 0
                ? Loc.Text("⛏ 자동 채굴 진행 중 · 클릭 시 개별 복귀", "⛏ Auto-mining · Click unit to recall", "⛏ 自動採掘中 · クリックで個別帰還", "⛏ 自动采掘中 · 点击单位撤回")
                : Loc.Text("유닛을 선택해 [광산 (G)]으로 보내세요", "Select a unit & send to [Mine (G)]", "ユニットを選んで [鉱山 (G)] へ", "选择单位并派往 [矿山 (G)]");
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

        private Transform BuildScrollArea(Transform parent, string name, float offsetTop, float yMax, bool showScrollbar = false)
        {
            var scrollObj = MakeRawRect(name, parent, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            scrollObj.offsetMin = new Vector2(0, 0);
            scrollObj.offsetMax = new Vector2(0, yMax);
            scrollObj.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.45f);

            RectTransform viewportRt;
            if (showScrollbar)
            {
                viewportRt = MakeRawRect("Viewport", scrollObj, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                viewportRt.offsetMin = new Vector2(0, 0);
                viewportRt.offsetMax = new Vector2(-11f, 0);
                viewportRt.gameObject.AddComponent<Image>().color = Color.clear;
                viewportRt.gameObject.AddComponent<RectMask2D>();
            }
            else
            {
                viewportRt = scrollObj;
                scrollObj.gameObject.AddComponent<RectMask2D>();
            }

            var scroll = scrollObj.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 32f;
            scroll.viewport = viewportRt;

            var content = MakeRawRect("Content", viewportRt, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.padding = new RectOffset(3, 3, 3, 3);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;

            if (showScrollbar)
            {
                var sbRt = MakeRawRect("VScrollbar", scrollObj, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), Vector2.zero, Vector2.zero);
                sbRt.offsetMin = new Vector2(-9f, 2f);
                sbRt.offsetMax = new Vector2(-1f, -2f);
                var trackImg = sbRt.gameObject.AddComponent<Image>();
                trackImg.sprite = HudSkin.PanelFill;
                trackImg.type = Image.Type.Sliced;
                trackImg.color = new Color(0.05f, 0.08f, 0.14f, 0.92f);

                var slideArea = MakeRawRect("SlidingArea", sbRt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                slideArea.offsetMin = new Vector2(1f, 2f);
                slideArea.offsetMax = new Vector2(-1f, -2f);

                var handleRt = MakeRawRect("Handle", slideArea, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                var handleImg = handleRt.gameObject.AddComponent<Image>();
                handleImg.sprite = HudSkin.PanelFill;
                handleImg.type = Image.Type.Sliced;
                handleImg.color = GameData.Hex("#c99d46");

                var sb = sbRt.gameObject.AddComponent<Scrollbar>();
                sb.direction = Scrollbar.Direction.BottomToTop;
                sb.handleRect = handleRt;
                sb.targetGraphic = handleImg;
                var cb = sb.colors;
                cb.normalColor = Color.white;
                cb.highlightedColor = HudSkin.GoldBright;
                cb.pressedColor = Color.white;
                cb.selectedColor = Color.white;
                sb.colors = cb;
                var nav = sb.navigation;
                nav.mode = Navigation.Mode.None;
                sb.navigation = nav;

                scroll.verticalScrollbar = sb;
                scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
                scroll.verticalScrollbarSpacing = 2f;
            }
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
            txt.verticalOverflow = VerticalWrapMode.Overflow;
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
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = 7;
            txt.resizeTextMaxSize = fontSize;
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
