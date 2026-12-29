using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class UnitActor : MonoBehaviour
    {
        public string UnitId { get; private set; }
        public UnitDef Def { get; private set; }
        public int SlotIndex { get; set; }
        public int LastMainSlot { get; set; } = -1;
        public int LastBossSlot { get; set; } = -1;
        public int LastMineSlot { get; set; } = -1;
        public int Kills { get; set; }
        public bool InBossRoom { get; private set; }
        public bool InMine { get; private set; }
        public bool IsSellLocked { get; set; }
        public int SovereignBuffLevel { get; private set; }
        public bool HasSovereignBuff => SovereignBuffLevel > 0;
        public int CantorBuffLevel { get; private set; }
        public bool HasCantorBuff => CantorBuffLevel > 0;
        private SpriteRenderer _sovereignBuffBadge;
        private SpriteRenderer _cantorBuffBadge;
        public int TargetMarkKind { get; private set; }
        public string TargetMarkReason { get; private set; }
        private GameObject _targetMarkObj;
        private SpriteRenderer _targetMarkRingSr;
        private SpriteRenderer _targetMarkFillSr;

        private readonly Dictionary<GearSlot, GearItem> _equippedGear = new()
        {
            { GearSlot.Weapon, null },
            { GearSlot.Armor, null },
            { GearSlot.Accessory, null },
        };

        public GearItem GetEquipped(GearSlot slot) => _equippedGear.TryGetValue(slot, out var g) ? g : null;
        public void SetEquipped(GearSlot slot, GearItem item) => _equippedGear[slot] = item;

        public float GetGearDamagePct()
        {
            float sum = 0f;
            foreach (var kv in _equippedGear)
                if (kv.Value != null) sum += kv.Value.DamageBonusPct;
            return sum;
        }

        public float GetGearFireRatePct()
        {
            float sum = 0f;
            foreach (var kv in _equippedGear)
                if (kv.Value != null) sum += kv.Value.FireRateBonusPct;
            return sum;
        }

        public float GetGearCritBonus()
        {
            float sum = 0f;
            foreach (var kv in _equippedGear)
                if (kv.Value != null) sum += kv.Value.CritBonus;
            return sum;
        }

        public float GetEffectiveFireRate()
        {
            float sov = SovereignBuffLevel >= 4 ? GameManager.CrimsonKairosBuffSpdPct
                : (SovereignBuffLevel == 3 ? GameManager.HellfireKairosBuffSpdPct
                : (SovereignBuffLevel == 2 ? GameManager.KairosBuffSpdPct
                : (SovereignBuffLevel == 1 ? GameManager.SovereignBuffSpdPct : 0f)));
            float cantor = CantorBuffLevel >= 6 ? GameManager.WinterDreamBuffSpdPct
                : (CantorBuffLevel == 5 ? GameManager.HymnAriaBuffSpdPct
                : (CantorBuffLevel == 4 ? GameManager.AbsoluteZeroBuffSpdPct
                : (CantorBuffLevel == 3 ? GameManager.EternalFrostBuffSpdPct
                : (CantorBuffLevel == 2 ? GameManager.FrostSaintBuffSpdPct
                : (CantorBuffLevel == 1 ? GameManager.CantorBuffSpdPct : 0f)))));
            float bls = GameManager.Instance != null ? GameManager.Instance.BlessingSpdPct : 0f;
            return Def.FireRate * (1f + GetGearFireRatePct() + sov + cantor + bls);
        }

        public float GetEffectiveCritChance()
        {
            float sov = SovereignBuffLevel >= 4 ? GameManager.CrimsonKairosBuffCritBonus
                : (SovereignBuffLevel == 3 ? GameManager.HellfireKairosBuffCritBonus
                : (SovereignBuffLevel == 2 ? GameManager.KairosBuffCritBonus
                : (SovereignBuffLevel == 1 ? GameManager.SovereignBuffCritBonus : 0f)));
            float cantor = CantorBuffLevel >= 6 ? GameManager.WinterDreamBuffCritBonus
                : (CantorBuffLevel == 5 ? GameManager.HymnAriaBuffCritBonus
                : (CantorBuffLevel == 4 ? GameManager.AbsoluteZeroBuffCritBonus
                : (CantorBuffLevel == 3 ? GameManager.EternalFrostBuffCritBonus
                : (CantorBuffLevel == 2 ? GameManager.FrostSaintBuffCritBonus
                : (CantorBuffLevel == 1 ? GameManager.CantorBuffCritBonus : 0f)))));
            float bls = GameManager.Instance != null ? GameManager.Instance.BlessingCritBonus : 0f;
            return Mathf.Clamp01(Def.CritChance + GetGearCritBonus() + sov + cantor + bls);
        }

        public void SetCantorBuff(int level)
        {
            CantorBuffLevel = level;
            bool active = level > 0;
            if (active && _cantorBuffBadge == null)
            {
                var cObj = new GameObject("CantorBuffBadge");
                cObj.transform.SetParent(transform, false);
                cObj.transform.localPosition = new Vector3(-0.32f, 0.34f, 0f);
                _cantorBuffBadge = cObj.AddComponent<SpriteRenderer>();
                _cantorBuffBadge.sharedMaterial = VfxTextureLibrary.AdditiveMaterial;
                _cantorBuffBadge.sortingOrder = 14;
                cObj.transform.localScale = Vector3.one * 0.28f;
            }
            if (_cantorBuffBadge != null)
            {
                if (active)
                {
                    _cantorBuffBadge.sprite = level >= 6 ? VfxTextureLibrary.DreamButterfly
                        : (level == 5 ? VfxTextureLibrary.StarHarpEmblem
                        : (level == 4 ? VfxTextureLibrary.IceLotus
                        : (level >= 2 ? VfxTextureLibrary.SnowflakeCrest : VfxTextureLibrary.StarFlare)));
                    _cantorBuffBadge.color = level >= 6 ? GameData.Hex("#67e8f9")
                        : (level == 5 ? GameData.Hex("#f5d0fe")
                        : (level >= 3 ? GameData.Hex("#f0f9ff") : (level == 2 ? GameData.Hex("#bae6fd") : GameData.Hex("#a5f3fc"))));
                }
                _cantorBuffBadge.gameObject.SetActive(active);
            }
        }

        public void SetSovereignBuff(int level)
        {
            SovereignBuffLevel = level;
            bool active = level > 0;
            if (active && _sovereignBuffBadge == null)
            {
                var bObj = new GameObject("SovereignBuffBadge");
                bObj.transform.SetParent(transform, false);
                bObj.transform.localPosition = new Vector3(0.32f, 0.34f, 0f);
                _sovereignBuffBadge = bObj.AddComponent<SpriteRenderer>();
                _sovereignBuffBadge.sharedMaterial = VfxTextureLibrary.AdditiveMaterial;
                _sovereignBuffBadge.sortingOrder = 14;
                bObj.transform.localScale = Vector3.one * 0.30f;
            }
            if (_sovereignBuffBadge != null)
            {
                if (active)
                {
                    _sovereignBuffBadge.sprite = level >= 2 ? VfxTextureLibrary.SacredHalo : VfxTextureLibrary.DragonCrown;
                    _sovereignBuffBadge.color = level >= 4 ? GameData.Hex("#ff3b30")
                        : (level == 3 ? GameData.Hex("#ff6b4a")
                        : (level == 2 ? GameData.Hex("#fff7b2") : GameData.Hex("#fde047")));
                }
                _sovereignBuffBadge.gameObject.SetActive(active);
            }
        }

        // markKind: 0 = hidden, 1 = direct target material (emerald), 2 = sub-recipe material (amber)
        public void SetRecipeTargetMark(int markKind, string reason = null)
        {
            TargetMarkKind = markKind;
            TargetMarkReason = markKind > 0 ? reason : null;
            bool active = markKind > 0;
            if (active && _targetMarkObj == null)
            {
                _targetMarkObj = new GameObject("RecipeTargetCheck");
                _targetMarkObj.transform.SetParent(transform, false);
                _targetMarkObj.transform.localPosition = new Vector3(0f, 0.48f, 0f);

                var ringObj = new GameObject("Bg");
                ringObj.transform.SetParent(_targetMarkObj.transform, false);
                _targetMarkRingSr = ringObj.AddComponent<SpriteRenderer>();
                _targetMarkRingSr.sprite = PixelSpriteGenerator.GetCircleSprite();
                _targetMarkRingSr.sortingOrder = 15;
                ringObj.transform.localScale = Vector3.one * 0.34f;

                var fillObj = new GameObject("Fill");
                fillObj.transform.SetParent(_targetMarkObj.transform, false);
                _targetMarkFillSr = fillObj.AddComponent<SpriteRenderer>();
                _targetMarkFillSr.sprite = PixelSpriteGenerator.GetCircleSprite();
                _targetMarkFillSr.sortingOrder = 16;
                fillObj.transform.localScale = Vector3.one * 0.27f;

                var txtObj = new GameObject("Check");
                txtObj.transform.SetParent(_targetMarkObj.transform, false);
                txtObj.transform.localPosition = new Vector3(0f, 0.005f, 0f);
                var tm = txtObj.AddComponent<TextMesh>();
                tm.text = "✓";
                tm.fontSize = 30;
                tm.characterSize = 0.072f;
                tm.fontStyle = FontStyle.Bold;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.alignment = TextAlignment.Center;
                tm.color = Color.white;
                txtObj.GetComponent<MeshRenderer>().sortingOrder = 17;
            }
            if (_targetMarkObj != null)
            {
                if (active)
                {
                    if (_targetMarkRingSr != null)
                        _targetMarkRingSr.color = markKind == 1 ? GameData.Hex("#065f46") : GameData.Hex("#78350f");
                    if (_targetMarkFillSr != null)
                        _targetMarkFillSr.color = markKind == 1 ? GameData.Hex("#10b981") : GameData.Hex("#f59e0b");
                }
                _targetMarkObj.SetActive(active);
            }
        }

        public int GetEquippedCount()
        {
            int c = 0;
            foreach (var kv in _equippedGear)
                if (kv.Value != null) c++;
            return c;
        }

        private SpriteRenderer _sr;
        private SpriteRenderer _auraSr;
        private SpriteRenderer _runeRingSr;
        private SpriteRenderer[] _orbitMotes;
        private float _sparkleTimer;
        private float _skillCooldown;
        private float _skill2Cooldown;
        private float _skill3Cooldown;
        private float _skill4Cooldown;
        private TextMesh _label;
        private float _cooldown;
        private float _recoil;
        private Vector3 _lungeDir = Vector3.zero;
        private float _spawnAnim = 1f;
        private Vector3 _baseLocalPos;
        private static readonly List<EnemyActor> _enemyBuf = new(64);

        private static List<EnemyActor> SnapshotEnemies(List<EnemyActor> src)
        {
            _enemyBuf.Clear();
            if (src == null) return _enemyBuf;
            for (int i = 0; i < src.Count; i++)
                _enemyBuf.Add(src[i]);
            return _enemyBuf;
        }

        public void Init(string unitId, int slotIndex)
        {
            UnitId = unitId;
            Def = GameData.Units[unitId];
            SlotIndex = slotIndex;
            if (slotIndex >= 0) LastMainSlot = slotIndex;

            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = PixelSpriteGenerator.GetUnitSprite(unitId);
            _sr.sortingOrder = 10;

            // Rarity aura glow under Epic / Legend / Mythic units
            if (Def.Tier >= UnitTier.Epic)
            {
                var auraObj = new GameObject("Aura");
                auraObj.transform.SetParent(transform, false);
                auraObj.transform.localPosition = new Vector3(0f, -0.18f, 0f);
                _auraSr = auraObj.AddComponent<SpriteRenderer>();
                _auraSr.sprite = PixelSpriteGenerator.GetCircleSprite();
                var ac = GameData.TierColors[Def.Tier];
                ac.a = Def.Tier >= UnitTier.Mythic ? 0.55f : 0.35f;
                _auraSr.color = ac;
                _auraSr.sortingOrder = 6;
                float asize = Def.Tier >= UnitTier.Mythic ? 1.08f : 0.92f;
                auraObj.transform.localScale = new Vector3(asize, asize * 0.65f, 1f);
            }

            // Extra rotating rune ring & orbiting energy motes for Transcendent (초월) and above!
            if (Def.Tier >= UnitTier.Transcendent)
            {
                var runeObj = new GameObject("TranscendentRuneRing");
                runeObj.transform.SetParent(transform, false);
                runeObj.transform.localPosition = new Vector3(0f, -0.04f, 0f);
                _runeRingSr = runeObj.AddComponent<SpriteRenderer>();
                _runeRingSr.sprite = PixelSpriteGenerator.GetRuneRingSprite();
                var rc = GameData.TierColors[Def.Tier];
                rc.a = 0.85f;
                _runeRingSr.color = rc;
                _runeRingSr.sortingOrder = 7;
                runeObj.transform.localScale = Vector3.one * (Def.Tier >= UnitTier.Divine ? 1.38f : 1.18f);

                int moteCount = Def.Tier >= UnitTier.Divine ? 5 : (Def.Tier >= UnitTier.Eternal ? 4 : 3);
                _orbitMotes = new SpriteRenderer[moteCount];
                for (int i = 0; i < moteCount; i++)
                {
                    var moteObj = new GameObject($"OrbitMote_{i}");
                    moteObj.transform.SetParent(transform, false);
                    var mSr = moteObj.AddComponent<SpriteRenderer>();
                    mSr.sprite = PixelSpriteGenerator.GetDiamondSprite();
                    mSr.color = (i % 2 == 0) ? GameData.TierColors[Def.Tier] : Color.white;
                    mSr.sortingOrder = 11;
                    moteObj.transform.localScale = Vector3.one * 0.24f;
                    _orbitMotes[i] = mSr;
                }
                _sparkleTimer = Random.Range(0.1f, 0.5f);
                _skillCooldown = GetSkillInterval() * 0.55f;
                if (Def.Tier >= UnitTier.Eternal)
                    _skill2Cooldown = GetSkill2Interval() * 0.7f;
                if (Def.Tier >= UnitTier.Mystic)
                    _skill3Cooldown = GetSkill3Interval() * 0.85f;
                if (Def.Tier >= UnitTier.Divine)
                    _skill4Cooldown = GetSkill4Interval() * 0.90f;
            }

            var labelObj = new GameObject("Label");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0f, -0.43f, 0f);
            _label = labelObj.AddComponent<TextMesh>();
            _label.text = Loc.UnitName(Def.Id);
            _label.fontSize = 24;
            _label.characterSize = 0.068f;
            _label.anchor = TextAnchor.MiddleCenter;
            _label.alignment = TextAlignment.Center;
            _label.color = GameData.TierColors[Def.Tier];
            var mr = labelObj.GetComponent<MeshRenderer>();
            mr.sortingOrder = 12;
            Loc.ApplyFont(_label);
            Loc.OnLanguageChanged += RefreshLabel;

            _baseLocalPos = transform.position;
        }

        private void RefreshLabel()
        {
            if (_label == null || Def == null) return;
            _label.text = Loc.UnitName(Def.Id);
            Loc.ApplyFont(_label);
        }

        private void OnDestroy()
        {
            Loc.OnLanguageChanged -= RefreshLabel;
        }

        public void SetSlotPosition(Vector3 worldPos, int slotIndex)
        {
            InBossRoom = false;
            InMine = false;
            SlotIndex = slotIndex;
            if (slotIndex >= 0) LastMainSlot = slotIndex;
            _baseLocalPos = worldPos;
            transform.position = worldPos;
        }

        public void SetBossRoomPosition(Vector3 worldPos, int bossSlot = -1)
        {
            InBossRoom = true;
            InMine = false;
            if (bossSlot >= 0) LastBossSlot = bossSlot;
            SetSovereignBuff(0);
            SetCantorBuff(0);
            _baseLocalPos = worldPos;
            transform.position = worldPos;
        }

        public void SetMinePosition(Vector3 worldPos, int mineSlot = -1)
        {
            InBossRoom = false;
            InMine = true;
            if (mineSlot >= 0) LastMineSlot = mineSlot;
            SetSovereignBuff(0);
            SetCantorBuff(0);
            _baseLocalPos = worldPos;
            transform.position = worldPos;
        }

        public void TriggerVisualAttack(Vector3 targetPos)
        {
            Vector3 dir = targetPos - transform.position;
            _lungeDir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.up;
            _sr.flipX = dir.x < -0.05f;
            _recoil = 1f;
        }

        public void SetDragging(bool dragging, Vector3 worldPos)
        {
            _sr.sortingOrder = dragging ? 40 : 10;
            _label.gameObject.SetActive(!dragging);
            if (dragging) transform.position = worldPos;
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.Mode != GameMode.Playing) return;
            float dt = Time.deltaTime * GameManager.Instance.GameSpeed;

            if (_spawnAnim > 0f)
            {
                _spawnAnim = Mathf.Max(0f, _spawnAnim - dt * 3.5f);
                float s = 1f + _spawnAnim * 0.4f;
                transform.localScale = new Vector3(s, s, 1f);
            }
            if (_recoil > 0f)
            {
                _recoil = Mathf.Max(0f, _recoil - dt * 6f);
            }

            if (GameManager.Instance.DraggedUnit != this)
            {
                float bob = Mathf.Sin(Time.time * 4.5f + SlotIndex * 0.9f) * 0.045f;
                transform.position = _baseLocalPos + new Vector3(0f, bob, 0f) + _lungeDir * (_recoil * 0.16f);
            }

            if (_auraSr != null)
            {
                float pulse = 0.88f + Mathf.Sin(Time.time * 4f + SlotIndex) * 0.12f;
                float baseS = Def.Tier >= UnitTier.Mythic ? 1.08f : 0.92f;
                _auraSr.transform.localScale = new Vector3(baseS * pulse, baseS * 0.65f * pulse, 1f);
            }

            if (_runeRingSr != null)
            {
                _runeRingSr.transform.Rotate(0f, 0f, dt * 52f);
                float rpBase = Def.Tier >= UnitTier.Divine ? 1.32f : 1.12f;
                float rp = rpBase + Mathf.Sin(Time.time * 3.8f + SlotIndex) * 0.09f;
                _runeRingSr.transform.localScale = new Vector3(rp, rp, 1f);
                var rc = GameData.TierColors[Def.Tier];
                rc.a = 0.62f + Mathf.Sin(Time.time * 5.2f + SlotIndex) * 0.22f;
                _runeRingSr.color = rc;
            }

            if (_orbitMotes != null)
            {
                for (int i = 0; i < _orbitMotes.Length; i++)
                {
                    if (_orbitMotes[i] == null) continue;
                    float ang = Time.time * 2.8f + SlotIndex * 0.7f + (Mathf.PI * 2f * i / _orbitMotes.Length);
                    float ox = Mathf.Cos(ang) * 0.48f;
                    float oy = Mathf.Sin(ang) * 0.24f + 0.02f;
                    _orbitMotes[i].transform.localPosition = new Vector3(ox, oy, 0f);
                    // Orbit behind unit on top half, in front on bottom half
                    _orbitMotes[i].sortingOrder = Mathf.Sin(ang) > 0f ? 8 : 13;
                    float ms = 0.19f + Mathf.Sin(Time.time * 7f + i * 2f) * 0.05f;
                    _orbitMotes[i].transform.localScale = Vector3.one * ms;
                }
            }

            if (Def.Tier >= UnitTier.Transcendent)
            {
                _sparkleTimer -= dt;
                if (_sparkleTimer <= 0f)
                {
                    _sparkleTimer = 0.42f + Random.Range(0f, 0.25f);
                    Vector3 spPos = transform.position + new Vector3(Random.Range(-0.36f, 0.36f), Random.Range(-0.28f, 0.28f), 0f);
                    ParticleBurst.Spawn(spPos, GameData.TierColors[Def.Tier], 2, 0.9f, 0.08f);
                }
            }

            if (_sovereignBuffBadge != null && _sovereignBuffBadge.gameObject.activeSelf)
            {
                float bp = 0.28f + Mathf.Sin(Time.time * 5.2f + SlotIndex) * 0.04f;
                float by = 0.34f + Mathf.Sin(Time.time * 4.0f + SlotIndex) * 0.03f;
                _sovereignBuffBadge.transform.localPosition = new Vector3(0.32f, by, 0f);
                _sovereignBuffBadge.transform.localScale = Vector3.one * bp;
            }

            if (_cantorBuffBadge != null && _cantorBuffBadge.gameObject.activeSelf)
            {
                float cp = 0.25f + Mathf.Sin(Time.time * 5.6f + SlotIndex + 1.4f) * 0.04f;
                float cy = 0.34f + Mathf.Sin(Time.time * 4.2f + SlotIndex + 1.4f) * 0.03f;
                _cantorBuffBadge.transform.localPosition = new Vector3(-0.32f, cy, 0f);
                _cantorBuffBadge.transform.localScale = Vector3.one * cp;
                _cantorBuffBadge.transform.Rotate(0f, 0f, dt * 65f);
            }

            if (_targetMarkObj != null && _targetMarkObj.activeSelf)
            {
                float ty = 0.48f + Mathf.Sin(Time.time * 4.6f + SlotIndex) * 0.03f;
                _targetMarkObj.transform.localPosition = new Vector3(0f, ty, 0f);
            }

            if (InBossRoom)
            {
                BossRoomManager.Instance?.TickUnitCombat(this, dt);
                return;
            }
            if (InMine)
            {
                MineManager.Instance?.TickUnitCombat(this, dt);
                return;
            }

            // Signature active skill timer for Transcendent+ units
            if (Def.Tier >= UnitTier.Transcendent)
            {
                _skillCooldown -= dt;
                if (_skillCooldown <= 0f && TryCastSkill())
                {
                    _skillCooldown = GetSkillInterval();
                    return;
                }
            }

            // Secondary ultimate skill for Eternal+ (영원~신비) units!
            if (Def.Tier >= UnitTier.Eternal)
            {
                _skill2Cooldown -= dt;
                if (_skill2Cooldown <= 0f && TryCastSkill2())
                {
                    _skill2Cooldown = GetSkill2Interval();
                    return;
                }
            }

            // Super-ultimate (초필살기) exclusively for Mystic+ (신비~신성) tier!
            if (Def.Tier >= UnitTier.Mystic)
            {
                _skill3Cooldown -= dt;
                if (_skill3Cooldown <= 0f && TryCastSkill3())
                {
                    _skill3Cooldown = GetSkill3Interval();
                    return;
                }
            }

            // Absolute Divine Ultimate (신성 궁극기) exclusively for Divine (신성) tier!
            if (Def.Tier >= UnitTier.Divine)
            {
                _skill4Cooldown -= dt;
                if (_skill4Cooldown <= 0f && TryCastSkill4())
                {
                    _skill4Cooldown = GetSkill4Interval();
                    return;
                }
            }

            _cooldown -= dt;
            if (_cooldown <= 0f)
            {
                if (TryAttack())
                {
                    if (GameManager.Instance != null && GameManager.Instance.RollDoubleStrike())
                        TryAttack();
                    _cooldown = 1f / GetEffectiveFireRate();
                }
                else
                {
                    _cooldown = 0.08f;
                }
            }
        }

        public float GetSkillInterval() => UnitId switch
        {
            "dragonbane_knight" => 4.5f,
            "celestial_sniper"  => 4.8f,
            "poseidon"          => 5.0f,
            "elperto"           => 5.5f,
            "starlight_elperto" => 4.2f,
            "celestial_apollo"  => 4.0f,
            "ascended_seraphim" => 4.1f,
            "genesis_elperto"   => 3.8f,
            "celestial_sea_seraphim" => 3.9f,
            "solar_tidal_archer" => 3.7f,
            "sacred_flame_kairos" => 3.8f,
            "nirvana_elperto"   => 3.2f,
            "benevolent_seraphim" => 3.3f,
            "hymn_frost_aria"   => 3.2f,
            "annihilation_azrael" => 3.0f,
            "radiant_wave_apollo" => 3.1f,
            "origin_sword_god"  => 3.1f,
            "hellfire_kairos"   => 3.1f,
            "god_elperto"       => 2.8f,
            "archangel_seraphim" => 2.8f,
            "winter_dream_aria" => 2.8f,
            "twilight_azrael"   => 2.6f,
            "celestial_god_apollo" => 2.7f,
            "supreme_wuji_sword_god" => 2.6f,
            "crimson_ruin_kairos" => 2.6f,
            "phantom_reaper"    => 4.0f,
            "nightmare_reaper"  => 3.8f,
            "dragon_sovereign"  => 4.0f,
            "seraphim"          => 4.6f,
            "frost_saint"       => 4.4f,
            "wuji_sword_emperor" => 4.2f,
            "peerless_sword_master" => 3.8f,
            "eternal_frost_saint" => 4.0f,
            "absolute_zero_aria" => 3.8f,
            "azrael_of_the_end" => 3.4f,
            "myriad_sword_sovereign" => 3.5f,
            _                   => 5.5f,
        };

        public float GetSkill2Interval() => UnitId switch
        {
            "genesis_elperto" => 6.2f,
            "celestial_sea_seraphim" => 6.4f,
            "solar_tidal_archer" => 6.1f,
            "sacred_flame_kairos" => 6.2f,
            "absolute_zero_aria" => 6.1f,
            "azrael_of_the_end" => 5.8f,
            "myriad_sword_sovereign" => 5.9f,
            "nirvana_elperto" => 5.2f,
            "benevolent_seraphim" => 5.3f,
            "hymn_frost_aria" => 5.2f,
            "annihilation_azrael" => 5.0f,
            "radiant_wave_apollo" => 5.1f,
            "origin_sword_god"  => 5.1f,
            "hellfire_kairos"   => 5.1f,
            "god_elperto"     => 4.6f,
            "archangel_seraphim" => 4.6f,
            "winter_dream_aria" => 4.6f,
            "twilight_azrael"   => 4.5f,
            "celestial_god_apollo" => 4.5f,
            "supreme_wuji_sword_god" => 4.4f,
            "crimson_ruin_kairos" => 4.4f,
            _                 => 7.0f,
        };

        public float GetSkill4Interval() => UnitId switch
        {
            "god_elperto" => 11.5f,
            "archangel_seraphim" => 11.2f,
            "winter_dream_aria" => 11.2f,
            "twilight_azrael"   => 11.0f,
            "celestial_god_apollo" => 11.0f,
            "supreme_wuji_sword_god" => 10.8f,
            "crimson_ruin_kairos" => 10.8f,
            _             => 12.0f,
        };

        public float GetSkill4Mult() => UnitId switch
        {
            "archangel_seraphim" => 125.0f,
            "winter_dream_aria" => 128.0f,
            "twilight_azrael" => 130.0f,
            "celestial_god_apollo" => 129.0f,
            "supreme_wuji_sword_god" => 132.0f,
            "crimson_ruin_kairos" => 131.0f,
            _ => 120.0f,
        };

        public float CastSkill4OnBossRoom(Vector3 bossPos, float baseDmg, bool playVfx = true)
        {
            TriggerVisualAttack(bossPos);
            if (playVfx)
            {
                if (UnitId == "archangel_seraphim") TranscendentSkillVfx.CastSupremeSeraphim(bossPos);
                else if (UnitId == "winter_dream_aria") TranscendentSkillVfx.CastWinterDreamEternal(bossPos);
                else if (UnitId == "twilight_azrael") TranscendentSkillVfx.CastTwilightAbsoluteEnd(bossPos);
                else if (UnitId == "celestial_god_apollo") TranscendentSkillVfx.CastCelestialGodApolloGenesis(bossPos);
                else if (UnitId == "supreme_wuji_sword_god") TranscendentSkillVfx.CastSupremeWujiAbsolute(bossPos);
                else if (UnitId == "crimson_ruin_kairos") TranscendentSkillVfx.CastCrimsonKairosApocalypse(bossPos);
                else TranscendentSkillVfx.CastDivineAbsolute(bossPos);
            }
            return baseDmg * GetSkill4Mult();
        }

        public bool TryCastSkill4()
        {
            var gm = GameManager.Instance;
            if (gm.Enemies.Count == 0) return false;
            Vector3 center = BoardManager.Instance != null ? BoardManager.Instance.BoardCenter : transform.position;
            float dmg = gm.GetUnitDamage(Def, this);
            TriggerVisualAttack(center);
            RetroAudio.Instance?.PlayMythic();
            if (UnitId == "archangel_seraphim")
            {
                TranscendentSkillVfx.CastSupremeSeraphim(center);
                var archCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in archCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 125.0f, this, true, 0.998f, 7.0f);
                }
                return true;
            }
            if (UnitId == "winter_dream_aria")
            {
                TranscendentSkillVfx.CastWinterDreamEternal(center);
                var dreamCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in dreamCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 128.0f, this, true, 0.998f, 7.2f);
                }
                return true;
            }
            if (UnitId == "twilight_azrael")
            {
                TranscendentSkillVfx.CastTwilightAbsoluteEnd(center);
                var twiCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in twiCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 130.0f, this, true, 0.998f, 7.2f);
                }
                return true;
            }
            if (UnitId == "celestial_god_apollo")
            {
                TranscendentSkillVfx.CastCelestialGodApolloGenesis(center);
                var cgaCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in cgaCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 129.0f, this, true, 0.998f, 7.2f);
                }
                return true;
            }
            if (UnitId == "supreme_wuji_sword_god")
            {
                TranscendentSkillVfx.CastSupremeWujiAbsolute(center);
                var swgCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in swgCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 132.0f, this, true, 0.998f, 7.4f);
                }
                return true;
            }
            if (UnitId == "crimson_ruin_kairos")
            {
                TranscendentSkillVfx.CastCrimsonKairosApocalypse(center);
                var crk4Copy = SnapshotEnemies(gm.Enemies);
                foreach (var e in crk4Copy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 131.0f, this, true, 0.998f, 7.4f);
                }
                return true;
            }
            TranscendentSkillVfx.CastDivineAbsolute(center);

            var copy = SnapshotEnemies(gm.Enemies);
            foreach (var e in copy)
            {
                if (e == null || e.Hp <= 0f) continue;
                e.TakeDamage(dmg * 120.0f, this, true, 0.998f, 7.0f);
            }
            return true;
        }

        public float GetSkill3Interval() => UnitId switch
        {
            "nirvana_elperto" => 9.5f,
            "benevolent_seraphim" => 9.4f,
            "hymn_frost_aria" => 9.2f,
            "annihilation_azrael" => 9.0f,
            "radiant_wave_apollo" => 9.1f,
            "origin_sword_god"  => 9.0f,
            "hellfire_kairos"   => 9.0f,
            "god_elperto"     => 8.0f,
            "archangel_seraphim" => 8.0f,
            "winter_dream_aria" => 8.0f,
            "twilight_azrael"   => 7.8f,
            "celestial_god_apollo" => 7.8f,
            "supreme_wuji_sword_god" => 7.7f,
            "crimson_ruin_kairos" => 7.7f,
            _                 => 10.0f,
        };

        public float GetSkill3Mult() => UnitId switch
        {
            "god_elperto" => 65.0f,
            "archangel_seraphim" => 68.0f,
            "winter_dream_aria" => 70.0f,
            "twilight_azrael" => 72.0f,
            "celestial_god_apollo" => 71.0f,
            "supreme_wuji_sword_god" => 72.5f,
            "crimson_ruin_kairos" => 72.2f,
            "benevolent_seraphim" => 42.0f,
            "hymn_frost_aria" => 44.0f,
            "annihilation_azrael" => 45.0f,
            "radiant_wave_apollo" => 44.5f,
            "origin_sword_god" => 45.2f,
            "hellfire_kairos" => 45.5f,
            _ => 40.0f,
        };

        public float CastSkill3OnBossRoom(Vector3 bossPos, float baseDmg, bool playVfx = true)
        {
            TriggerVisualAttack(bossPos);
            if (playVfx)
            {
                if (UnitId == "god_elperto") TranscendentSkillVfx.CastGodGenesis(bossPos);
                else if (UnitId == "archangel_seraphim") TranscendentSkillVfx.CastHeavenlyLegion(bossPos);
                else if (UnitId == "winter_dream_aria") TranscendentSkillVfx.CastWinterDreamChoir(bossPos);
                else if (UnitId == "twilight_azrael") TranscendentSkillVfx.CastTwilightRequiem(bossPos);
                else if (UnitId == "celestial_god_apollo") TranscendentSkillVfx.CastCelestialGodApolloConstellation(bossPos);
                else if (UnitId == "supreme_wuji_sword_god") TranscendentSkillVfx.CastSupremeWujiHeaven(bossPos);
                else if (UnitId == "benevolent_seraphim") TranscendentSkillVfx.CastMercySanctuary(bossPos);
                else if (UnitId == "hymn_frost_aria") TranscendentSkillVfx.CastHymnAriaFinale(bossPos);
                else if (UnitId == "annihilation_azrael") TranscendentSkillVfx.CastAnnihilationFinalEnd(bossPos);
                else if (UnitId == "radiant_wave_apollo") TranscendentSkillVfx.CastRadiantApolloEclipse(bossPos);
                else if (UnitId == "origin_sword_god") TranscendentSkillVfx.CastOriginSwordNirvana(bossPos);
                else if (UnitId == "hellfire_kairos") TranscendentSkillVfx.CastHellfireKairosCataclysm(bossPos);
                else if (UnitId == "crimson_ruin_kairos") TranscendentSkillVfx.CastCrimsonKairosEclipse(bossPos);
                else TranscendentSkillVfx.CastSamsaraSeverance(bossPos);
            }
            return baseDmg * GetSkill3Mult();
        }

        public bool TryCastSkill3()
        {
            var gm = GameManager.Instance;
            if (gm.Enemies.Count == 0) return false;
            Vector3 center = BoardManager.Instance != null ? BoardManager.Instance.BoardCenter : transform.position;
            float dmg = gm.GetUnitDamage(Def, this);
            TriggerVisualAttack(center);
            RetroAudio.Instance?.PlayMythic();
            if (UnitId == "god_elperto")
            {
                TranscendentSkillVfx.CastGodGenesis(center);
                var godCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in godCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 65.0f, this, true, 0.995f, 6.0f);
                }
                return true;
            }
            if (UnitId == "archangel_seraphim")
            {
                TranscendentSkillVfx.CastHeavenlyLegion(center);
                var legionCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in legionCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 68.0f, this, true, 0.995f, 6.0f);
                }
                return true;
            }
            if (UnitId == "winter_dream_aria")
            {
                TranscendentSkillVfx.CastWinterDreamChoir(center);
                var choirCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in choirCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 70.0f, this, true, 0.995f, 6.2f);
                }
                return true;
            }
            if (UnitId == "twilight_azrael")
            {
                TranscendentSkillVfx.CastTwilightRequiem(center);
                var twiReqCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in twiReqCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 72.0f, this, true, 0.995f, 6.2f);
                }
                return true;
            }
            if (UnitId == "celestial_god_apollo")
            {
                TranscendentSkillVfx.CastCelestialGodApolloConstellation(center);
                var cgaReqCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in cgaReqCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 71.0f, this, true, 0.995f, 6.2f);
                }
                return true;
            }
            if (UnitId == "supreme_wuji_sword_god")
            {
                TranscendentSkillVfx.CastSupremeWujiHeaven(center);
                var swgHCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in swgHCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 72.5f, this, true, 0.995f, 6.4f);
                }
                return true;
            }
            if (UnitId == "benevolent_seraphim")
            {
                TranscendentSkillVfx.CastMercySanctuary(center);
                var beneCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in beneCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 42.0f, this, true, 0.99f, 5.5f);
                }
                return true;
            }
            if (UnitId == "hymn_frost_aria")
            {
                TranscendentSkillVfx.CastHymnAriaFinale(center);
                var hymnCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in hymnCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 44.0f, this, true, 0.99f, 5.8f);
                }
                return true;
            }
            if (UnitId == "annihilation_azrael")
            {
                TranscendentSkillVfx.CastAnnihilationFinalEnd(center);
                var annCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in annCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 45.0f, this, true, 0.99f, 5.8f);
                }
                return true;
            }
            if (UnitId == "radiant_wave_apollo")
            {
                TranscendentSkillVfx.CastRadiantApolloEclipse(center);
                var rapCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in rapCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 44.5f, this, true, 0.99f, 5.8f);
                }
                return true;
            }
            if (UnitId == "origin_sword_god")
            {
                TranscendentSkillVfx.CastOriginSwordNirvana(center);
                var osgCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in osgCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 45.2f, this, true, 0.99f, 5.8f);
                }
                return true;
            }
            if (UnitId == "hellfire_kairos")
            {
                TranscendentSkillVfx.CastHellfireKairosCataclysm(center);
                var hkCopy = SnapshotEnemies(gm.Enemies);
                foreach (var e in hkCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 45.5f, this, true, 0.99f, 5.8f);
                }
                return true;
            }
            if (UnitId == "crimson_ruin_kairos")
            {
                TranscendentSkillVfx.CastCrimsonKairosEclipse(center);
                var crk3Copy = SnapshotEnemies(gm.Enemies);
                foreach (var e in crk3Copy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 72.2f, this, true, 0.995f, 6.4f);
                }
                return true;
            }
            TranscendentSkillVfx.CastSamsaraSeverance(center);

            // Hits EVERY enemy on the map!
            var copy = SnapshotEnemies(gm.Enemies);
            foreach (var e in copy)
            {
                if (e == null || e.Hp <= 0f) continue;
                e.TakeDamage(dmg * 40.0f, this, true, 0.99f, 5.5f);
            }
            return true;
        }

        public float GetSkill2Mult() => UnitId switch
        {
            "god_elperto" => 36.0f,
            "archangel_seraphim" => 37.0f,
            "winter_dream_aria" => 38.0f,
            "twilight_azrael" => 39.0f,
            "celestial_god_apollo" => 38.5f,
            "supreme_wuji_sword_god" => 39.2f,
            "crimson_ruin_kairos" => 39.0f,
            "nirvana_elperto" => 24.0f,
            "benevolent_seraphim" => 25.0f,
            "hymn_frost_aria" => 26.0f,
            "annihilation_azrael" => 26.5f,
            "radiant_wave_apollo" => 26.2f,
            "origin_sword_god" => 26.4f,
            "hellfire_kairos" => 26.6f,
            "celestial_sea_seraphim" => 14.5f,
            "solar_tidal_archer" => 15.5f,
            "sacred_flame_kairos" => 16.0f,
            "absolute_zero_aria" => 15.8f,
            "azrael_of_the_end" => 16.5f,
            "myriad_sword_sovereign" => 16.8f,
            _ => 14.0f,
        };

        public float CastSkill2OnBossRoom(Vector3 bossPos, float baseDmg, bool playVfx = true)
        {
            TriggerVisualAttack(bossPos);
            if (playVfx)
            {
                if (UnitId == "god_elperto") TranscendentSkillVfx.CastVoidFinale(bossPos);
                else if (UnitId == "archangel_seraphim") TranscendentSkillVfx.CastSeraphicAscension(bossPos);
                else if (UnitId == "winter_dream_aria") TranscendentSkillVfx.CastWinterDreamBlossom(bossPos);
                else if (UnitId == "twilight_azrael") TranscendentSkillVfx.CastTwilightGuillotine(bossPos);
                else if (UnitId == "celestial_god_apollo") TranscendentSkillVfx.CastCelestialGodApolloEclipseBow(transform.position, bossPos);
                else if (UnitId == "supreme_wuji_sword_god") TranscendentSkillVfx.CastSupremeWujiEmperor(bossPos);
                else if (UnitId == "nirvana_elperto") TranscendentSkillVfx.CastVoidFinale(bossPos);
                else if (UnitId == "benevolent_seraphim") TranscendentSkillVfx.CastSeraphicBlossom(bossPos);
                else if (UnitId == "hymn_frost_aria") TranscendentSkillVfx.CastHymnAriaRequiem(bossPos);
                else if (UnitId == "annihilation_azrael") TranscendentSkillVfx.CastAnnihilationGuillotine(bossPos);
                else if (UnitId == "radiant_wave_apollo") TranscendentSkillVfx.CastRadiantApolloTidalBreak(transform.position, bossPos);
                else if (UnitId == "origin_sword_god") TranscendentSkillVfx.CastOriginSwordEmperor(bossPos);
                else if (UnitId == "celestial_sea_seraphim") TranscendentSkillVfx.CastAbyssalDragonAscension(bossPos);
                else if (UnitId == "solar_tidal_archer") TranscendentSkillVfx.CastSolarTidalCataclysm(bossPos);
                else if (UnitId == "sacred_flame_kairos") TranscendentSkillVfx.CastKairosImperialInferno(bossPos);
                else if (UnitId == "hellfire_kairos") TranscendentSkillVfx.CastHellfireKairosInferno(bossPos);
                else if (UnitId == "crimson_ruin_kairos") TranscendentSkillVfx.CastCrimsonKairosInferno(bossPos);
                else if (UnitId == "absolute_zero_aria") TranscendentSkillVfx.CastAriaAbsoluteZero(bossPos);
                else if (UnitId == "azrael_of_the_end") TranscendentSkillVfx.CastAzraelJudgement(bossPos);
                else if (UnitId == "myriad_sword_sovereign") TranscendentSkillVfx.CastMyriadSwordJudgment(bossPos);
                else TranscendentSkillVfx.CastNebulaCollapse(bossPos);
            }
            return baseDmg * GetSkill2Mult();
        }

        public bool TryCastSkill2()
        {
            var gm = GameManager.Instance;
            var targets = FindTargets(1);
            if (targets.Count == 0) return false;

            var primary = targets[0];
            Vector3 targetPos = primary.transform.position;
            float dmg = gm.GetUnitDamage(Def, this);
            TriggerVisualAttack(targetPos);
            RetroAudio.Instance?.PlayMythic();

            switch (UnitId)
            {
                case "genesis_elperto":
                    TranscendentSkillVfx.CastNebulaCollapse(targetPos);
                    primary.TakeDamage(dmg * 14.0f, this, true, 0.95f, 3.5f);
                    gm.ApplySplashDamage(targetPos, 5.0f, dmg * 14.0f, primary, this, 0.95f, 3.5f);
                    return true;
                case "celestial_sea_seraphim":
                    TranscendentSkillVfx.CastAbyssalDragonAscension(targetPos);
                    primary.TakeDamage(dmg * 14.5f, this, true, 0.95f, 3.8f);
                    gm.ApplySplashDamage(targetPos, 5.4f, dmg * 14.5f, primary, this, 0.95f, 3.8f);
                    return true;
                case "solar_tidal_archer":
                    TranscendentSkillVfx.CastSolarTidalCataclysm(targetPos);
                    primary.TakeDamage(dmg * 15.5f, this, true, 0.94f, 4.2f);
                    gm.ApplySplashDamage(targetPos, 6.4f, dmg * 15.5f, primary, this, 0.94f, 4.2f);
                    return true;
                case "sacred_flame_kairos":
                    TranscendentSkillVfx.CastKairosImperialInferno(targetPos);
                    primary.TakeDamage(dmg * 16.0f, this, true, 0.95f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 6.6f, dmg * 16.0f, primary, this, 0.95f, 4.5f);
                    return true;
                case "hellfire_kairos":
                    TranscendentSkillVfx.CastHellfireKairosInferno(targetPos);
                    primary.TakeDamage(dmg * 26.6f, this, true, 0.98f, 5.4f);
                    gm.ApplySplashDamage(targetPos, 9.6f, dmg * 26.6f, primary, this, 0.98f, 5.4f);
                    return true;
                case "crimson_ruin_kairos":
                    TranscendentSkillVfx.CastCrimsonKairosInferno(targetPos);
                    primary.TakeDamage(dmg * 39.0f, this, true, 0.99f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 11.2f, dmg * 39.0f, primary, this, 0.99f, 4.8f);
                    return true;
                case "absolute_zero_aria":
                    TranscendentSkillVfx.CastAriaAbsoluteZero(targetPos);
                    primary.TakeDamage(dmg * 15.8f, this, true, 0.96f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 6.8f, dmg * 15.8f, primary, this, 0.96f, 4.8f);
                    return true;
                case "azrael_of_the_end":
                    TranscendentSkillVfx.CastAzraelJudgement(targetPos);
                    primary.TakeDamage(dmg * 16.5f, this, true, 0.94f, 4.2f);
                    gm.ApplySplashDamage(targetPos, 6.6f, dmg * 16.5f, primary, this, 0.94f, 4.2f);
                    return true;
                case "myriad_sword_sovereign":
                    TranscendentSkillVfx.CastMyriadSwordJudgment(targetPos);
                    primary.TakeDamage(dmg * 16.8f, this, true, 0.80f, 4.4f);
                    gm.ApplySplashDamage(targetPos, 6.8f, dmg * 16.8f, primary, this, 0.80f, 4.4f);
                    return true;
                case "nirvana_elperto":
                    TranscendentSkillVfx.CastVoidFinale(targetPos);
                    primary.TakeDamage(dmg * 24.0f, this, true, 0.98f, 4.0f);
                    gm.ApplySplashDamage(targetPos, 9.0f, dmg * 24.0f, primary, this, 0.98f, 4.0f);
                    return true;
                case "benevolent_seraphim":
                    TranscendentSkillVfx.CastSeraphicBlossom(targetPos);
                    primary.TakeDamage(dmg * 25.0f, this, true, 0.98f, 4.2f);
                    gm.ApplySplashDamage(targetPos, 9.2f, dmg * 25.0f, primary, this, 0.98f, 4.2f);
                    return true;
                case "hymn_frost_aria":
                    TranscendentSkillVfx.CastHymnAriaRequiem(targetPos);
                    primary.TakeDamage(dmg * 26.0f, this, true, 0.98f, 4.4f);
                    gm.ApplySplashDamage(targetPos, 9.4f, dmg * 26.0f, primary, this, 0.98f, 4.4f);
                    return true;
                case "annihilation_azrael":
                    TranscendentSkillVfx.CastAnnihilationGuillotine(targetPos);
                    primary.TakeDamage(dmg * 26.5f, this, true, 0.98f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 9.6f, dmg * 26.5f, primary, this, 0.98f, 4.5f);
                    return true;
                case "radiant_wave_apollo":
                    TranscendentSkillVfx.CastRadiantApolloTidalBreak(transform.position, targetPos);
                    primary.TakeDamage(dmg * 26.2f, this, true, 0.98f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 9.5f, dmg * 26.2f, primary, this, 0.98f, 4.5f);
                    return true;
                case "origin_sword_god":
                    TranscendentSkillVfx.CastOriginSwordEmperor(targetPos);
                    primary.TakeDamage(dmg * 26.4f, this, true, 0.98f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 9.6f, dmg * 26.4f, primary, this, 0.98f, 4.5f);
                    return true;
                case "god_elperto":
                    TranscendentSkillVfx.CastVoidFinale(targetPos);
                    primary.TakeDamage(dmg * 36.0f, this, true, 0.99f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 10.5f, dmg * 36.0f, primary, this, 0.99f, 4.5f);
                    return true;
                case "archangel_seraphim":
                    TranscendentSkillVfx.CastSeraphicAscension(targetPos);
                    primary.TakeDamage(dmg * 37.0f, this, true, 0.99f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 10.8f, dmg * 37.0f, primary, this, 0.99f, 4.5f);
                    return true;
                case "winter_dream_aria":
                    TranscendentSkillVfx.CastWinterDreamBlossom(targetPos);
                    primary.TakeDamage(dmg * 38.0f, this, true, 0.99f, 4.6f);
                    gm.ApplySplashDamage(targetPos, 11.0f, dmg * 38.0f, primary, this, 0.99f, 4.6f);
                    return true;
                case "twilight_azrael":
                    TranscendentSkillVfx.CastTwilightGuillotine(targetPos);
                    primary.TakeDamage(dmg * 39.0f, this, true, 0.99f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 11.2f, dmg * 39.0f, primary, this, 0.99f, 4.8f);
                    return true;
                case "celestial_god_apollo":
                    TranscendentSkillVfx.CastCelestialGodApolloEclipseBow(transform.position, targetPos);
                    primary.TakeDamage(dmg * 38.5f, this, true, 0.99f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 11.0f, dmg * 38.5f, primary, this, 0.99f, 4.8f);
                    return true;
                case "supreme_wuji_sword_god":
                    TranscendentSkillVfx.CastSupremeWujiEmperor(targetPos);
                    primary.TakeDamage(dmg * 39.2f, this, true, 0.99f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 11.2f, dmg * 39.2f, primary, this, 0.99f, 4.8f);
                    return true;
                default:
                    return false;
            }
        }

        public float GetSkill1Mult() => UnitId switch
        {
            "elperto" => 4.5f,
            "dragonbane_knight" => 5.2f,
            "poseidon" => 3.8f,
            "celestial_sniper" => 6.5f,
            "starlight_elperto" => 8.0f,
            "celestial_apollo" => 9.5f,
            "genesis_elperto" => 11.0f,
            "nirvana_elperto" => 18.0f,
            "benevolent_seraphim" => 18.5f,
            "hymn_frost_aria" => 19.0f,
            "annihilation_azrael" => 19.5f,
            "radiant_wave_apollo" => 19.2f,
            "origin_sword_god" => 19.4f,
            "god_elperto" => 26.0f,
            "archangel_seraphim" => 26.5f,
            "winter_dream_aria" => 27.0f,
            "twilight_azrael" => 27.5f,
            "celestial_god_apollo" => 27.2f,
            "supreme_wuji_sword_god" => 27.8f,
            "crimson_ruin_kairos" => 27.6f,
            "phantom_reaper" => 5.8f,
            "nightmare_reaper" => 9.2f,
            "dragon_sovereign" => 9.4f,
            "seraphim" => 4.8f,
            "frost_saint" => 5.2f,
            "wuji_sword_emperor" => 5.9f,
            "peerless_sword_master" => 9.6f,
            "eternal_frost_saint" => 9.0f,
            "absolute_zero_aria" => 12.0f,
            "azrael_of_the_end" => 12.5f,
            "myriad_sword_sovereign" => 12.4f,
            "ascended_seraphim" => 8.8f,
            "celestial_sea_seraphim" => 11.5f,
            "solar_tidal_archer" => 12.0f,
            "sacred_flame_kairos" => 12.2f,
            "hellfire_kairos" => 19.3f,
            _ => 3.5f,
        };

        public float CastSkillOnBossRoom(Vector3 bossPos, float baseDmg, bool playVfx = true)
        {
            TriggerVisualAttack(bossPos);
            if (playVfx)
            {
                switch (UnitId)
                {
                    case "elperto": TranscendentSkillVfx.CastArcaneStorm(bossPos); break;
                    case "dragonbane_knight": TranscendentSkillVfx.CastDragonbaneSlash(bossPos); break;
                    case "poseidon": TranscendentSkillVfx.CastMaelstrom(bossPos); break;
                    case "celestial_sniper": TranscendentSkillVfx.CastCelestialRailgun(transform.position, bossPos); break;
                    case "starlight_elperto": TranscendentSkillVfx.CastStarlightCataclysm(bossPos); break;
                    case "celestial_apollo": TranscendentSkillVfx.CastApolloSolarJudgement(transform.position, bossPos); break;
                    case "genesis_elperto": TranscendentSkillVfx.CastGenesisCreation(bossPos); break;
                    case "nirvana_elperto": TranscendentSkillVfx.CastNirvanaRealm(bossPos); break;
                    case "benevolent_seraphim": TranscendentSkillVfx.CastBenevolentHalo(bossPos); break;
                    case "hymn_frost_aria": TranscendentSkillVfx.CastHymnAriaCrest(bossPos); break;
                    case "annihilation_azrael": TranscendentSkillVfx.CastAnnihilationHarvest(bossPos); break;
                    case "radiant_wave_apollo": TranscendentSkillVfx.CastRadiantApolloVolley(transform.position, bossPos); break;
                    case "origin_sword_god": TranscendentSkillVfx.CastOriginSwordTaiji(bossPos); break;
                    case "god_elperto": TranscendentSkillVfx.CastNirvanaRealm(bossPos); break;
                    case "archangel_seraphim": TranscendentSkillVfx.CastArchangelJudgment(bossPos); break;
                    case "winter_dream_aria": TranscendentSkillVfx.CastWinterDreamMoon(bossPos); break;
                    case "twilight_azrael": TranscendentSkillVfx.CastTwilightCrescent(bossPos); break;
                    case "celestial_god_apollo": TranscendentSkillVfx.CastCelestialGodApolloVolley(transform.position, bossPos); break;
                    case "supreme_wuji_sword_god": TranscendentSkillVfx.CastSupremeWujiDragons(bossPos); break;
                    case "phantom_reaper": TranscendentSkillVfx.CastPhantomReaperSlash(bossPos); break;
                    case "nightmare_reaper": TranscendentSkillVfx.CastNightmareReaper(bossPos); break;
                    case "dragon_sovereign": TranscendentSkillVfx.CastDragonSovereign(bossPos); break;
                    case "seraphim": TranscendentSkillVfx.CastSeraphimLight(bossPos); break;
                    case "frost_saint": TranscendentSkillVfx.CastFrostSaint(bossPos); break;
                    case "wuji_sword_emperor": TranscendentSkillVfx.CastWujiSwordStorm(bossPos); break;
                    case "peerless_sword_master": TranscendentSkillVfx.CastPeerlessSwordDominion(bossPos); break;
                    case "eternal_frost_saint": TranscendentSkillVfx.CastEternalFrostSaint(bossPos); break;
                    case "absolute_zero_aria": TranscendentSkillVfx.CastAriaSymphony(bossPos); break;
                    case "azrael_of_the_end": TranscendentSkillVfx.CastAzraelReaping(bossPos); break;
                    case "myriad_sword_sovereign": TranscendentSkillVfx.CastMyriadSwordRain(bossPos); break;
                    case "ascended_seraphim": TranscendentSkillVfx.CastAscendedSeraphim(bossPos); break;
                    case "celestial_sea_seraphim": TranscendentSkillVfx.CastCelestialSeaTrident(bossPos); break;
                    case "solar_tidal_archer": TranscendentSkillVfx.CastSolarTidalVolley(transform.position, bossPos); break;
                    case "sacred_flame_kairos": TranscendentSkillVfx.CastKairosJudgment(bossPos); break;
                    case "hellfire_kairos": TranscendentSkillVfx.CastHellfireKairosJudgment(bossPos); break;
                    case "crimson_ruin_kairos": TranscendentSkillVfx.CastCrimsonKairosSlash(bossPos); break;
                    default: TranscendentSkillVfx.CastArcaneStorm(bossPos); break;
                }
            }
            return baseDmg * GetSkill1Mult();
        }

        // Identical per-unit cadence, skills 1~4, crits, and signature VFX for Boss Room & Mine
        public void PerformArenaCombatTick(float dt, Vector3 targetPos, bool showVfx, System.Action<float, bool> applyHit)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            float baseDmg = gm.GetUnitDamage(Def, this);

            if (Def.Tier >= UnitTier.Transcendent)
            {
                _skillCooldown -= dt;
                if (_skillCooldown <= 0f)
                {
                    _skillCooldown = GetSkillInterval();
                    float s1 = CastSkillOnBossRoom(targetPos, baseDmg, showVfx);
                    if (showVfx) RetroAudio.Instance?.PlayHit();
                    applyHit(s1, true);
                    return;
                }
            }
            if (Def.Tier >= UnitTier.Eternal)
            {
                _skill2Cooldown -= dt;
                if (_skill2Cooldown <= 0f)
                {
                    _skill2Cooldown = GetSkill2Interval();
                    float s2 = CastSkill2OnBossRoom(targetPos, baseDmg, showVfx);
                    if (showVfx) RetroAudio.Instance?.PlayMythic();
                    applyHit(s2, true);
                    return;
                }
            }
            if (Def.Tier >= UnitTier.Mystic)
            {
                _skill3Cooldown -= dt;
                if (_skill3Cooldown <= 0f)
                {
                    _skill3Cooldown = GetSkill3Interval();
                    float s3 = CastSkill3OnBossRoom(targetPos, baseDmg, showVfx);
                    if (showVfx) RetroAudio.Instance?.PlayMythic();
                    applyHit(s3, true);
                    return;
                }
            }
            if (Def.Tier >= UnitTier.Divine)
            {
                _skill4Cooldown -= dt;
                if (_skill4Cooldown <= 0f)
                {
                    _skill4Cooldown = GetSkill4Interval();
                    float s4 = CastSkill4OnBossRoom(targetPos, baseDmg, showVfx);
                    if (showVfx) RetroAudio.Instance?.PlayMythic();
                    applyHit(s4, true);
                    return;
                }
            }

            _cooldown -= dt;
            if (_cooldown <= 0f)
            {
                _cooldown = 1f / GetEffectiveFireRate();
                bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                float hitDmg = baseDmg * Mathf.Max(1, Def.MultiCount);
                TriggerVisualAttack(targetPos);
                if (showVfx) PlayBasicStrikeVfx(targetPos);
                applyHit(hitDmg, crit);
                if (gm.RollDoubleStrike())
                {
                    bool echoCrit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    applyHit(hitDmg, echoCrit);
                }
            }
        }

        private void PlayBasicStrikeVfx(Vector3 targetPos)
        {
            Vector3 origin = transform.position + new Vector3(0f, 0.1f, 0f);
            switch (UnitId)
            {
                case "ascended_seraphim": TranscendentSkillVfx.CastCrossStrike(origin, targetPos); break;
                case "celestial_sea_seraphim": TranscendentSkillVfx.CastCelestialSeaStrike(origin, targetPos); break;
                case "benevolent_seraphim": TranscendentSkillVfx.CastBenevolentStrike(origin, targetPos); break;
                case "archangel_seraphim": TranscendentSkillVfx.CastArchangelStrike(origin, targetPos); break;
                case "nightmare_reaper": TranscendentSkillVfx.CastNightmareStrike(transform.position, targetPos); break;
                case "azrael_of_the_end": TranscendentSkillVfx.CastAzraelStrike(transform.position, targetPos); break;
                case "myriad_sword_sovereign": TranscendentSkillVfx.CastMyriadSwordStrike(transform.position, targetPos); break;
                case "annihilation_azrael": TranscendentSkillVfx.CastAnnihilationAzraelStrike(transform.position, targetPos); break;
                case "twilight_azrael": TranscendentSkillVfx.CastTwilightAzraelStrike(transform.position, targetPos); break;
                case "dragon_sovereign": TranscendentSkillVfx.CastDragonSovereignStrike(transform.position, targetPos); break;
                case "solar_tidal_archer": TranscendentSkillVfx.CastSolarTidalStrike(transform.position, targetPos); break;
                case "radiant_wave_apollo": TranscendentSkillVfx.CastRadiantApolloStrike(transform.position, targetPos); break;
                case "origin_sword_god": TranscendentSkillVfx.CastOriginSwordStrike(transform.position, targetPos); break;
                case "celestial_god_apollo": TranscendentSkillVfx.CastCelestialGodApolloStrike(transform.position, targetPos); break;
                case "supreme_wuji_sword_god": TranscendentSkillVfx.CastSupremeWujiStrike(transform.position, targetPos); break;
                case "sacred_flame_kairos": TranscendentSkillVfx.CastKairosStrike(transform.position, targetPos); break;
                case "hellfire_kairos":
                case "crimson_ruin_kairos": TranscendentSkillVfx.CastHellfireKairosStrike(transform.position, targetPos); break;
                case "demon_blade": TranscendentSkillVfx.CastDemonBladeStrike(transform.position, targetPos); break;
                case "emperor_blade": TranscendentSkillVfx.CastEmperorBladeStrike(transform.position, targetPos); break;
                case "wuji_sword_emperor": TranscendentSkillVfx.CastWujiSwordStrike(transform.position, targetPos); break;
                case "peerless_sword_master": TranscendentSkillVfx.CastPeerlessSwordStrike(transform.position, targetPos); break;
                default:
                    bool isTrans = Def.Tier >= UnitTier.Transcendent;
                    Vector3 hitPos = targetPos + new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(-0.35f, 0.4f), 0f);
                    BeamEffect.Spawn(origin, hitPos, Def.Color, isTrans ? 0.22f : 0.14f, isTrans ? 1.9f : 1f);
                    if (isTrans)
                    {
                        BeamEffect.Spawn(origin, hitPos, Color.white, 0.15f, 0.7f);
                        ShockwaveRing.Spawn(hitPos, Def.Color, 0.25f, 1.45f, 0.32f);
                    }
                    break;
            }
            if (Def.Tier >= UnitTier.Transcendent)
                ShockwaveRing.Spawn(transform.position, GameData.TierColors[Def.Tier], 0.2f, 0.9f, 0.22f);
            RetroAudio.Instance?.PlayHit();
        }

        public bool TryCastSkill()
        {
            var gm = GameManager.Instance;
            var targets = FindTargets(1);
            if (targets.Count == 0) return false;

            var primary = targets[0];
            Vector3 targetPos = primary.transform.position;
            float dmg = gm.GetUnitDamage(Def, this);
            TriggerVisualAttack(targetPos);
            RetroAudio.Instance?.PlayMythic();

            switch (UnitId)
            {
                case "elperto":
                    TranscendentSkillVfx.CastArcaneStorm(targetPos);
                    primary.TakeDamage(dmg * 4.5f, this, true, 0.70f, 3.5f);
                    gm.ApplySplashDamage(targetPos, 3.2f, dmg * 4.5f, primary, this, 0.70f, 3.5f);
                    return true;

                case "dragonbane_knight":
                    TranscendentSkillVfx.CastDragonbaneSlash(targetPos);
                    primary.TakeDamage(dmg * 5.2f, this, true);
                    gm.ApplySplashDamage(targetPos, 3.0f, dmg * 5.2f, primary, this, 0f, 0f);
                    return true;

                case "poseidon":
                    TranscendentSkillVfx.CastMaelstrom(targetPos);
                    primary.TakeDamage(dmg * 3.8f, this, true, 0.80f, 4.0f);
                    gm.ApplySplashDamage(targetPos, 3.6f, dmg * 3.8f, primary, this, 0.80f, 4.0f);
                    return true;

                case "celestial_sniper":
                    TranscendentSkillVfx.CastCelestialRailgun(transform.position, targetPos);
                    Vector3 from = transform.position;
                    Vector3 dir = (targetPos - from).normalized;
                    var copy = SnapshotEnemies(gm.Enemies);
                    foreach (var e in copy)
                    {
                        if (e == null || e.Hp <= 0f) continue;
                        Vector3 toE = e.transform.position - from;
                        float proj = Vector3.Dot(toE, dir);
                        if (proj < -0.5f || proj > 14f) continue;
                        float perp = Vector3.Cross(toE, dir).magnitude;
                        if (perp <= 1.15f)
                        {
                            e.TakeDamage(dmg * 6.5f, this, true);
                        }
                    }
                    return true;

                case "starlight_elperto":
                    TranscendentSkillVfx.CastStarlightCataclysm(targetPos);
                    primary.TakeDamage(dmg * 8.0f, this, true, 0.85f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 4.5f, dmg * 8.0f, primary, this, 0.85f, 4.5f);
                    return true;

                case "celestial_apollo":
                    TranscendentSkillVfx.CastApolloSolarJudgement(transform.position, targetPos);
                    primary.TakeDamage(dmg * 9.5f, this, true, 0.50f, 3.0f);
                    gm.ApplySplashDamage(targetPos, 4.8f, dmg * 9.5f, primary, this, 0.50f, 3.0f);
                    return true;

                case "genesis_elperto":
                    TranscendentSkillVfx.CastGenesisCreation(targetPos);
                    primary.TakeDamage(dmg * 11.0f, this, true, 0.90f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 6.0f, dmg * 11.0f, primary, this, 0.90f, 5.0f);
                    return true;

                case "nirvana_elperto":
                    TranscendentSkillVfx.CastNirvanaRealm(targetPos);
                    primary.TakeDamage(dmg * 18.0f, this, true, 0.95f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 7.5f, dmg * 18.0f, primary, this, 0.95f, 5.0f);
                    return true;

                case "benevolent_seraphim":
                    TranscendentSkillVfx.CastBenevolentHalo(targetPos);
                    primary.TakeDamage(dmg * 18.5f, this, true, 0.95f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 7.8f, dmg * 18.5f, primary, this, 0.95f, 5.0f);
                    return true;

                case "hymn_frost_aria":
                    TranscendentSkillVfx.CastHymnAriaCrest(targetPos);
                    primary.TakeDamage(dmg * 19.0f, this, true, 0.95f, 5.2f);
                    gm.ApplySplashDamage(targetPos, 8.0f, dmg * 19.0f, primary, this, 0.95f, 5.2f);
                    return true;

                case "annihilation_azrael":
                    TranscendentSkillVfx.CastAnnihilationHarvest(targetPos);
                    primary.TakeDamage(dmg * 19.5f, this, true, 0.95f, 5.2f);
                    gm.ApplySplashDamage(targetPos, 8.2f, dmg * 19.5f, primary, this, 0.95f, 5.2f);
                    return true;

                case "radiant_wave_apollo":
                    TranscendentSkillVfx.CastRadiantApolloVolley(transform.position, targetPos);
                    primary.TakeDamage(dmg * 19.2f, this, true, 0.95f, 5.2f);
                    gm.ApplySplashDamage(targetPos, 8.2f, dmg * 19.2f, primary, this, 0.95f, 5.2f);
                    return true;
                case "origin_sword_god":
                    TranscendentSkillVfx.CastOriginSwordTaiji(targetPos);
                    primary.TakeDamage(dmg * 19.4f, this, true, 0.95f, 5.2f);
                    gm.ApplySplashDamage(targetPos, 8.2f, dmg * 19.4f, primary, this, 0.95f, 5.2f);
                    return true;

                case "god_elperto":
                    TranscendentSkillVfx.CastNirvanaRealm(targetPos);
                    primary.TakeDamage(dmg * 26.0f, this, true, 0.96f, 5.5f);
                    gm.ApplySplashDamage(targetPos, 8.8f, dmg * 26.0f, primary, this, 0.96f, 5.5f);
                    return true;
                case "archangel_seraphim":
                    TranscendentSkillVfx.CastArchangelJudgment(targetPos);
                    primary.TakeDamage(dmg * 26.5f, this, true, 0.96f, 5.5f);
                    gm.ApplySplashDamage(targetPos, 9.0f, dmg * 26.5f, primary, this, 0.96f, 5.5f);
                    return true;
                case "winter_dream_aria":
                    TranscendentSkillVfx.CastWinterDreamMoon(targetPos);
                    primary.TakeDamage(dmg * 27.0f, this, true, 0.96f, 5.6f);
                    gm.ApplySplashDamage(targetPos, 9.2f, dmg * 27.0f, primary, this, 0.96f, 5.6f);
                    return true;
                case "twilight_azrael":
                    TranscendentSkillVfx.CastTwilightCrescent(targetPos);
                    primary.TakeDamage(dmg * 27.5f, this, true, 0.96f, 5.6f);
                    gm.ApplySplashDamage(targetPos, 9.4f, dmg * 27.5f, primary, this, 0.96f, 5.6f);
                    return true;
                case "celestial_god_apollo":
                    TranscendentSkillVfx.CastCelestialGodApolloVolley(transform.position, targetPos);
                    primary.TakeDamage(dmg * 27.2f, this, true, 0.96f, 5.6f);
                    gm.ApplySplashDamage(targetPos, 9.2f, dmg * 27.2f, primary, this, 0.96f, 5.6f);
                    return true;
                case "supreme_wuji_sword_god":
                    TranscendentSkillVfx.CastSupremeWujiDragons(targetPos);
                    primary.TakeDamage(dmg * 27.8f, this, true, 0.96f, 5.8f);
                    gm.ApplySplashDamage(targetPos, 9.4f, dmg * 27.8f, primary, this, 0.96f, 5.8f);
                    return true;

                case "phantom_reaper":
                    TranscendentSkillVfx.CastPhantomReaperSlash(targetPos);
                    primary.TakeDamage(dmg * 5.8f, this, true);
                    gm.ApplySplashDamage(targetPos, 2.8f, dmg * 5.8f, primary, this, 0f, 0f);
                    return true;

                case "nightmare_reaper":
                    TranscendentSkillVfx.CastNightmareReaper(targetPos);
                    primary.TakeDamage(dmg * 9.2f, this, true, 0.65f, 3.2f);
                    gm.ApplySplashDamage(targetPos, 4.8f, dmg * 9.2f, primary, this, 0.65f, 3.2f);
                    return true;

                case "dragon_sovereign":
                    TranscendentSkillVfx.CastDragonSovereign(targetPos);
                    primary.TakeDamage(dmg * 9.4f, this, true, 0.72f, 3.8f);
                    gm.ApplySplashDamage(targetPos, 5.0f, dmg * 9.4f, primary, this, 0.72f, 3.8f);
                    return true;

                case "seraphim":
                    TranscendentSkillVfx.CastSeraphimLight(targetPos);
                    primary.TakeDamage(dmg * 4.8f, this, true, 0.70f, 3.5f);
                    gm.ApplySplashDamage(targetPos, 3.8f, dmg * 4.8f, primary, this, 0.70f, 3.5f);
                    return true;

                case "frost_saint":
                    TranscendentSkillVfx.CastFrostSaint(targetPos);
                    primary.TakeDamage(dmg * 5.2f, this, true, 0.86f, 4.5f);
                    gm.ApplySplashDamage(targetPos, 4.4f, dmg * 5.2f, primary, this, 0.86f, 4.5f);
                    return true;
                case "wuji_sword_emperor":
                    TranscendentSkillVfx.CastWujiSwordStorm(targetPos);
                    primary.TakeDamage(dmg * 5.9f, this, true, 0.55f, 2.8f);
                    gm.ApplySplashDamage(targetPos, 4.2f, dmg * 5.9f, primary, this, 0.55f, 2.8f);
                    return true;
                case "peerless_sword_master":
                    TranscendentSkillVfx.CastPeerlessSwordDominion(targetPos);
                    primary.TakeDamage(dmg * 9.6f, this, true, 0.68f, 3.6f);
                    gm.ApplySplashDamage(targetPos, 5.2f, dmg * 9.6f, primary, this, 0.68f, 3.6f);
                    return true;

                case "eternal_frost_saint":
                    TranscendentSkillVfx.CastEternalFrostSaint(targetPos);
                    primary.TakeDamage(dmg * 9.0f, this, true, 0.90f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 5.2f, dmg * 9.0f, primary, this, 0.90f, 4.8f);
                    return true;

                case "absolute_zero_aria":
                    TranscendentSkillVfx.CastAriaSymphony(targetPos);
                    primary.TakeDamage(dmg * 12.0f, this, true, 0.92f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 6.2f, dmg * 12.0f, primary, this, 0.92f, 5.0f);
                    return true;

                case "azrael_of_the_end":
                    TranscendentSkillVfx.CastAzraelReaping(targetPos);
                    primary.TakeDamage(dmg * 12.5f, this, true, 0.88f, 4.6f);
                    gm.ApplySplashDamage(targetPos, 5.8f, dmg * 12.5f, primary, this, 0.88f, 4.6f);
                    return true;
                case "myriad_sword_sovereign":
                    TranscendentSkillVfx.CastMyriadSwordRain(targetPos);
                    primary.TakeDamage(dmg * 12.4f, this, true, 0.80f, 4.4f);
                    gm.ApplySplashDamage(targetPos, 6.2f, dmg * 12.4f, primary, this, 0.80f, 4.4f);
                    return true;

                case "ascended_seraphim":
                    TranscendentSkillVfx.CastAscendedSeraphim(targetPos);
                    primary.TakeDamage(dmg * 8.8f, this, true, 0.82f, 4.2f);
                    gm.ApplySplashDamage(targetPos, 4.6f, dmg * 8.8f, primary, this, 0.82f, 4.2f);
                    return true;

                case "celestial_sea_seraphim":
                    TranscendentSkillVfx.CastCelestialSeaTrident(targetPos);
                    primary.TakeDamage(dmg * 11.5f, this, true, 0.90f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 6.2f, dmg * 11.5f, primary, this, 0.90f, 5.0f);
                    return true;

                case "solar_tidal_archer":
                    TranscendentSkillVfx.CastSolarTidalVolley(transform.position, targetPos);
                    primary.TakeDamage(dmg * 12.0f, this, true, 0.88f, 4.8f);
                    gm.ApplySplashDamage(targetPos, 6.0f, dmg * 12.0f, primary, this, 0.88f, 4.8f);
                    return true;

                case "sacred_flame_kairos":
                    TranscendentSkillVfx.CastKairosJudgment(targetPos);
                    primary.TakeDamage(dmg * 12.2f, this, true, 0.90f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 6.2f, dmg * 12.2f, primary, this, 0.90f, 5.0f);
                    return true;

                case "hellfire_kairos":
                    TranscendentSkillVfx.CastHellfireKairosJudgment(targetPos);
                    primary.TakeDamage(dmg * 19.3f, this, true, 0.95f, 5.0f);
                    gm.ApplySplashDamage(targetPos, 7.6f, dmg * 19.3f, primary, this, 0.95f, 5.0f);
                    return true;

                case "crimson_ruin_kairos":
                    TranscendentSkillVfx.CastCrimsonKairosSlash(targetPos);
                    primary.TakeDamage(dmg * 27.6f, this, true, 0.97f, 5.4f);
                    gm.ApplySplashDamage(targetPos, 8.6f, dmg * 27.6f, primary, this, 0.97f, 5.4f);
                    return true;

                default:
                    return false;
            }
        }

        private bool TryAttack()
        {
            var gm = GameManager.Instance;
            float dmg = gm.GetUnitDamage(Def, this);

            if (Def.ProjKind == ProjectileKind.Lightning || Def.ProjKind == ProjectileKind.Tempest || Def.ProjKind == ProjectileKind.Judgment)
            {
                var targets = FindTargets(Def.MultiCount);
                if (targets.Count == 0) return false;

                foreach (var first in targets)
                {
                    if (Def.ChainCount > 0)
                    {
                        var hitIds = new HashSet<int>();
                        var curr = first;
                        Vector3 prevPos = transform.position + new Vector3(0f, 0.1f, 0f);
                        for (int c = 0; c < Def.ChainCount && curr != null; c++)
                        {
                            hitIds.Add(curr.GetInstanceID());
                            bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                            curr.TakeDamage(dmg * (c == 0 ? 1f : 0.78f), this, crit, Def.SlowAmount, Def.SlowDuration);

                            if (c == 0 && Def.SplashRadius > 0f)
                            {
                                gm.ApplySplashDamage(curr.transform.position, Def.SplashRadius, dmg * 0.5f, curr, this, Def.SlowAmount, Def.SlowDuration);
                            }

                            bool isTrans = Def.Tier >= UnitTier.Transcendent;
                            BeamEffect.Spawn(prevPos, curr.transform.position, Def.Color, isTrans ? 0.22f : 0.14f, isTrans ? 1.9f : 1f);
                            if (isTrans)
                            {
                                BeamEffect.Spawn(prevPos, curr.transform.position, Color.white, 0.15f, 0.7f);
                                if (c == 0) ShockwaveRing.Spawn(curr.transform.position, Def.Color, 0.25f, 1.45f, 0.32f);
                            }
                            prevPos = curr.transform.position;
                            curr = gm.FindClosestEnemy(curr.transform.position, 2.2f, hitIds);
                        }
                    }
                    else
                    {
                        bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                        if (UnitId == "ascended_seraphim")
                        {
                            first.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                            if (Def.SplashRadius > 0f)
                            {
                                gm.ApplySplashDamage(first.transform.position, Def.SplashRadius, dmg * 0.55f, first, this, Def.SlowAmount, Def.SlowDuration);
                            }
                            TranscendentSkillVfx.CastCrossStrike(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position);
                        }
                        else if (UnitId == "celestial_sea_seraphim")
                        {
                            first.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                            if (Def.SplashRadius > 0f)
                            {
                                gm.ApplySplashDamage(first.transform.position, Def.SplashRadius, dmg * 0.60f, first, this, Def.SlowAmount, Def.SlowDuration);
                            }
                            TranscendentSkillVfx.CastCelestialSeaStrike(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position);
                        }
                        else if (UnitId == "benevolent_seraphim")
                        {
                            first.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                            if (Def.SplashRadius > 0f)
                            {
                                gm.ApplySplashDamage(first.transform.position, Def.SplashRadius, dmg * 0.65f, first, this, Def.SlowAmount, Def.SlowDuration);
                            }
                            TranscendentSkillVfx.CastBenevolentStrike(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position);
                        }
                        else if (UnitId == "archangel_seraphim")
                        {
                            first.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                            if (Def.SplashRadius > 0f)
                            {
                                gm.ApplySplashDamage(first.transform.position, Def.SplashRadius, dmg * 0.70f, first, this, Def.SlowAmount, Def.SlowDuration);
                            }
                            TranscendentSkillVfx.CastArchangelStrike(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position);
                        }
                        else
                        {
                            first.TakeDamage(dmg, this, crit);
                            bool isTrans = Def.Tier >= UnitTier.Transcendent;
                            BeamEffect.Spawn(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position, Def.Color, isTrans ? 0.22f : 0.16f, isTrans ? 1.9f : 1f);
                            if (isTrans)
                            {
                                BeamEffect.Spawn(transform.position + new Vector3(0f, 0.1f, 0f), first.transform.position, Color.white, 0.15f, 0.7f);
                                ShockwaveRing.Spawn(first.transform.position, Def.Color, 0.25f, 1.45f, 0.32f);
                            }
                        }
                    }
                }
                _recoil = 1f;
                RetroAudio.Instance?.PlayHit();
                return true;
            }

            var projTargets = FindTargets(Def.MultiCount);
            if (projTargets.Count == 0) return false;
            Vector3 dir = projTargets[0].transform.position - transform.position;
            _lungeDir = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.up;
            _sr.flipX = dir.x < -0.05f;
            foreach (var t in projTargets)
            {
                if (UnitId == "nightmare_reaper")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.50f, t, this, 0f, 0f);
                    TranscendentSkillVfx.CastNightmareStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "azrael_of_the_end")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.60f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastAzraelStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "myriad_sword_sovereign")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.62f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastMyriadSwordStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "annihilation_azrael")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.65f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastAnnihilationAzraelStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "twilight_azrael")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.70f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastTwilightAzraelStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "dragon_sovereign")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.55f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastDragonSovereignStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "solar_tidal_archer")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.60f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastSolarTidalStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "radiant_wave_apollo")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.65f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastRadiantApolloStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "origin_sword_god")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.65f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastOriginSwordStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "celestial_god_apollo")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.72f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastCelestialGodApolloStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "supreme_wuji_sword_god")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.74f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastSupremeWujiStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "sacred_flame_kairos" || UnitId == "hellfire_kairos" || UnitId == "crimson_ruin_kairos")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.65f, t, this, Def.SlowAmount, Def.SlowDuration);
                    if (UnitId == "sacred_flame_kairos") TranscendentSkillVfx.CastKairosStrike(transform.position, t.transform.position);
                    else TranscendentSkillVfx.CastHellfireKairosStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "demon_blade")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.50f, t, this, 0f, 0f);
                    TranscendentSkillVfx.CastDemonBladeStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "emperor_blade")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.55f, t, this, 0f, 0f);
                    TranscendentSkillVfx.CastEmperorBladeStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "wuji_sword_emperor")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.60f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastWujiSwordStrike(transform.position, t.transform.position);
                    continue;
                }
                if (UnitId == "peerless_sword_master")
                {
                    bool crit = GetEffectiveCritChance() > 0f && Random.value < GetEffectiveCritChance();
                    t.TakeDamage(dmg, this, crit, Def.SlowAmount, Def.SlowDuration);
                    if (Def.SplashRadius > 0f)
                        gm.ApplySplashDamage(t.transform.position, Def.SplashRadius, dmg * 0.62f, t, this, Def.SlowAmount, Def.SlowDuration);
                    TranscendentSkillVfx.CastPeerlessSwordStrike(transform.position, t.transform.position);
                    continue;
                }
                var go = new GameObject("Projectile");
                go.transform.position = transform.position + new Vector3(0f, 0.08f, 0f);
                var proj = go.AddComponent<ProjectileActor>();
                float spd = (Def.ProjKind == ProjectileKind.Bullet || Def.ProjKind == ProjectileKind.KingShot) ? 14f : 9.5f;
                proj.Init(t, this, dmg, spd, Def.Color, Def.SplashRadius, Def.SlowAmount, Def.SlowDuration, GetEffectiveCritChance(), Def.ChainCount);
            }
            _recoil = 1f;
            if (Def.Tier >= UnitTier.Transcendent)
            {
                ShockwaveRing.Spawn(transform.position, GameData.TierColors[Def.Tier], 0.2f, 0.9f, 0.22f);
            }
            return true;
        }

        private List<EnemyActor> FindTargets(int count)
        {
            var list = new List<EnemyActor>();
            foreach (var e in GameManager.Instance.Enemies)
            {
                if (e == null || e.Hp <= 0f) continue;
                if (Vector2.Distance(transform.position, e.transform.position) <= Def.Range)
                {
                    list.Add(e);
                }
            }
            list.Sort((a, b) =>
            {
                float sa = a.Distance + (a.IsBoss ? 2.5f : 0f);
                float sb = b.Distance + (b.IsBoss ? 2.5f : 0f);
                return sb.CompareTo(sa);
            });
            if (list.Count > count) list.RemoveRange(count, list.Count - count);
            return list;
        }
    }
}
