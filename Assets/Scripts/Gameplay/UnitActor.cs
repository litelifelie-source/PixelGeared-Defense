using System.Collections.Generic;
using UnityEngine;

namespace PixelRandomDefense
{
    public class UnitActor : MonoBehaviour
    {
        public string UnitId { get; private set; }
        public UnitDef Def { get; private set; }
        public int SlotIndex { get; set; }
        public int Kills { get; set; }
        public bool InBossRoom { get; private set; }
        public bool IsSellLocked { get; set; }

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

        public float GetEffectiveFireRate() => Def.FireRate * (1f + GetGearFireRatePct());
        public float GetEffectiveCritChance() => Mathf.Clamp01(Def.CritChance + GetGearCritBonus());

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

        public void Init(string unitId, int slotIndex)
        {
            UnitId = unitId;
            Def = GameData.Units[unitId];
            SlotIndex = slotIndex;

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
            _label.text = Def.Name;
            _label.fontSize = 24;
            _label.characterSize = 0.068f;
            _label.anchor = TextAnchor.MiddleCenter;
            _label.alignment = TextAlignment.Center;
            _label.color = GameData.TierColors[Def.Tier];
            var mr = labelObj.GetComponent<MeshRenderer>();
            mr.sortingOrder = 12;

            _baseLocalPos = transform.position;
        }

        public void SetSlotPosition(Vector3 worldPos, int slotIndex)
        {
            InBossRoom = false;
            SlotIndex = slotIndex;
            _baseLocalPos = worldPos;
            transform.position = worldPos;
        }

        public void SetBossRoomPosition(Vector3 worldPos)
        {
            InBossRoom = true;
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

            if (InBossRoom) return; // BossRoomManager handles attacks against the room boss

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
            "nirvana_elperto"   => 3.2f,
            "benevolent_seraphim" => 3.3f,
            "god_elperto"       => 2.8f,
            "archangel_seraphim" => 2.8f,
            "phantom_reaper"    => 4.0f,
            "seraphim"          => 4.6f,
            _                   => 5.5f,
        };

        public float GetSkill2Interval() => UnitId switch
        {
            "genesis_elperto" => 6.2f,
            "celestial_sea_seraphim" => 6.4f,
            "nirvana_elperto" => 5.2f,
            "benevolent_seraphim" => 5.3f,
            "god_elperto"     => 4.6f,
            "archangel_seraphim" => 4.6f,
            _                 => 7.0f,
        };

        public float GetSkill4Interval() => UnitId switch
        {
            "god_elperto" => 11.5f,
            "archangel_seraphim" => 11.2f,
            _             => 12.0f,
        };

        public float CastSkill4OnBossRoom(Vector3 bossPos, float baseDmg)
        {
            TriggerVisualAttack(bossPos);
            if (UnitId == "archangel_seraphim")
            {
                TranscendentSkillVfx.CastSupremeSeraphim(bossPos);
                return baseDmg * 125.0f;
            }
            TranscendentSkillVfx.CastDivineAbsolute(bossPos);
            return baseDmg * 120.0f;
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
                var archCopy = gm.Enemies.ToArray();
                foreach (var e in archCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 125.0f, this, true, 0.998f, 7.0f);
                }
                return true;
            }
            TranscendentSkillVfx.CastDivineAbsolute(center);

            var copy = gm.Enemies.ToArray();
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
            "god_elperto"     => 8.0f,
            "archangel_seraphim" => 8.0f,
            _                 => 10.0f,
        };

        public float CastSkill3OnBossRoom(Vector3 bossPos, float baseDmg)
        {
            TriggerVisualAttack(bossPos);
            if (UnitId == "god_elperto")
            {
                TranscendentSkillVfx.CastGodGenesis(bossPos);
                return baseDmg * 65.0f;
            }
            if (UnitId == "archangel_seraphim")
            {
                TranscendentSkillVfx.CastHeavenlyLegion(bossPos);
                return baseDmg * 68.0f;
            }
            if (UnitId == "benevolent_seraphim")
            {
                TranscendentSkillVfx.CastMercySanctuary(bossPos);
                return baseDmg * 42.0f;
            }
            TranscendentSkillVfx.CastSamsaraSeverance(bossPos);
            return baseDmg * 40.0f;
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
                var godCopy = gm.Enemies.ToArray();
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
                var legionCopy = gm.Enemies.ToArray();
                foreach (var e in legionCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 68.0f, this, true, 0.995f, 6.0f);
                }
                return true;
            }
            if (UnitId == "benevolent_seraphim")
            {
                TranscendentSkillVfx.CastMercySanctuary(center);
                var beneCopy = gm.Enemies.ToArray();
                foreach (var e in beneCopy)
                {
                    if (e == null || e.Hp <= 0f) continue;
                    e.TakeDamage(dmg * 42.0f, this, true, 0.99f, 5.5f);
                }
                return true;
            }
            TranscendentSkillVfx.CastSamsaraSeverance(center);

            // Hits EVERY enemy on the map!
            var copy = gm.Enemies.ToArray();
            foreach (var e in copy)
            {
                if (e == null || e.Hp <= 0f) continue;
                e.TakeDamage(dmg * 40.0f, this, true, 0.99f, 5.5f);
            }
            return true;
        }

        public float CastSkill2OnBossRoom(Vector3 bossPos, float baseDmg)
        {
            TriggerVisualAttack(bossPos);
            if (UnitId == "god_elperto")
            {
                TranscendentSkillVfx.CastVoidFinale(bossPos);
                return baseDmg * 36.0f;
            }
            if (UnitId == "archangel_seraphim")
            {
                TranscendentSkillVfx.CastSeraphicAscension(bossPos);
                return baseDmg * 37.0f;
            }
            if (UnitId == "nirvana_elperto")
            {
                TranscendentSkillVfx.CastVoidFinale(bossPos);
                return baseDmg * 24.0f;
            }
            if (UnitId == "benevolent_seraphim")
            {
                TranscendentSkillVfx.CastSeraphicBlossom(bossPos);
                return baseDmg * 25.0f;
            }
            if (UnitId == "celestial_sea_seraphim")
            {
                TranscendentSkillVfx.CastAbyssalDragonAscension(bossPos);
                return baseDmg * 14.5f;
            }
            TranscendentSkillVfx.CastNebulaCollapse(bossPos);
            return baseDmg * 14.0f;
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
                default:
                    return false;
            }
        }

        public float CastSkillOnBossRoom(Vector3 bossPos, float baseDmg)
        {
            TriggerVisualAttack(bossPos);
            switch (UnitId)
            {
                case "elperto":
                    TranscendentSkillVfx.CastArcaneStorm(bossPos);
                    return baseDmg * 4.5f;
                case "dragonbane_knight":
                    TranscendentSkillVfx.CastDragonbaneSlash(bossPos);
                    return baseDmg * 5.2f;
                case "poseidon":
                    TranscendentSkillVfx.CastMaelstrom(bossPos);
                    return baseDmg * 3.8f;
                case "celestial_sniper":
                    TranscendentSkillVfx.CastCelestialRailgun(transform.position, bossPos);
                    return baseDmg * 6.5f;
                case "starlight_elperto":
                    TranscendentSkillVfx.CastStarlightCataclysm(bossPos);
                    return baseDmg * 8.0f;
                case "celestial_apollo":
                    TranscendentSkillVfx.CastApolloSolarJudgement(transform.position, bossPos);
                    return baseDmg * 9.5f;
                case "genesis_elperto":
                    TranscendentSkillVfx.CastGenesisCreation(bossPos);
                    return baseDmg * 11.0f;
                case "nirvana_elperto":
                    TranscendentSkillVfx.CastNirvanaRealm(bossPos);
                    return baseDmg * 18.0f;
                case "benevolent_seraphim":
                    TranscendentSkillVfx.CastBenevolentHalo(bossPos);
                    return baseDmg * 18.5f;
                case "god_elperto":
                    TranscendentSkillVfx.CastNirvanaRealm(bossPos);
                    return baseDmg * 26.0f;
                case "archangel_seraphim":
                    TranscendentSkillVfx.CastArchangelJudgment(bossPos);
                    return baseDmg * 26.5f;
                case "phantom_reaper":
                    TranscendentSkillVfx.CastPhantomReaperSlash(bossPos);
                    return baseDmg * 5.8f;
                case "seraphim":
                    TranscendentSkillVfx.CastSeraphimLight(bossPos);
                    return baseDmg * 4.8f;
                case "ascended_seraphim":
                    TranscendentSkillVfx.CastAscendedSeraphim(bossPos);
                    return baseDmg * 8.8f;
                case "celestial_sea_seraphim":
                    TranscendentSkillVfx.CastCelestialSeaTrident(bossPos);
                    return baseDmg * 11.5f;
                default:
                    TranscendentSkillVfx.CastArcaneStorm(bossPos);
                    return baseDmg * 3.5f;
            }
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
                    var copy = gm.Enemies.ToArray();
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

                case "phantom_reaper":
                    TranscendentSkillVfx.CastPhantomReaperSlash(targetPos);
                    primary.TakeDamage(dmg * 5.8f, this, true);
                    gm.ApplySplashDamage(targetPos, 2.8f, dmg * 5.8f, primary, this, 0f, 0f);
                    return true;

                case "seraphim":
                    TranscendentSkillVfx.CastSeraphimLight(targetPos);
                    primary.TakeDamage(dmg * 4.8f, this, true, 0.70f, 3.5f);
                    gm.ApplySplashDamage(targetPos, 3.8f, dmg * 4.8f, primary, this, 0.70f, 3.5f);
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
