#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelRandomDefense.Editor
{
    public static class PixelRandomDefenseSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string GenDir = "Assets/Generated/PreviewSprites";

        [MenuItem("Tools/PixelGeared Defense/Create Main Scene")]
        public static void CreateMainScene()
        {
            EnsureGeneratedSprites();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.0f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.backgroundColor = GameData.Hex("#111622");
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();

            // EventSystem
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();

            // Runtime root (spawns BoardManager, GameManager, HUDController, RetroAudio on Play)
            var root = new GameObject("PixelRandomDefenseRoot");
            root.AddComponent<GameBootstrap>();

            // Static Edit-mode visual preview (destroyed automatically in GameBootstrap.Awake on Play)
            BuildScenePreview();

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[PixelGeared Defense] Main scene created with visual preview at {ScenePath}.");
        }

        private static void EnsureGeneratedSprites()
        {
            Directory.CreateDirectory(GenDir);

            SaveTextureAsSprite(CreateSquareTex(), $"{GenDir}/square.png", 16f);
            SaveTextureAsSprite(CreateCircleTex(64), $"{GenDir}/circle.png", 64f);
            SaveTextureAsSprite(CreateGrassTex(), $"{GenDir}/grass_tile.png", 16f);

            // Persist procedural unit sprites for units without custom PNG in Assets/Resources/Sprites/
            foreach (var kv in GameData.Units)
            {
                string id = kv.Key;
                if (Resources.Load<Texture2D>($"Sprites/{id}") != null) continue;
                var sp = PixelSpriteGenerator.GetUnitSprite(id);
                if (sp != null && sp.texture != null)
                {
                    SaveTextureAsSprite(sp.texture, $"{GenDir}/unit_{id}.png", 12f);
                }
            }

            // Persist procedural enemy sprites for enemies without custom PNG
            string[] enemyIds = { "slime", "goblin", "skeleton", "orc", "dark_knight", "boss" };
            foreach (var id in enemyIds)
            {
                if (Resources.Load<Texture2D>($"Sprites/{id}") != null) continue;
                var sp = PixelSpriteGenerator.GetEnemySprite(id);
                if (sp != null && sp.texture != null)
                {
                    float ppu = id == "boss" ? 8f : 12f;
                    SaveTextureAsSprite(sp.texture, $"{GenDir}/enemy_{id}.png", ppu);
                }
            }

            // Save a shared Sprites/Default material so LineRenderers persist cleanly
            string matPath = $"{GenDir}/TrackLine.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(matPath) == null)
            {
                var shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
            }

            AssetDatabase.Refresh();
        }

        private static void SaveTextureAsSprite(Texture2D tex, string assetPath, float pixelsPerUnit)
        {
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(assetPath, png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = pixelsPerUnit;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
        }

        private static Sprite LoadSquare() => AssetDatabase.LoadAssetAtPath<Sprite>($"{GenDir}/square.png");
        private static Sprite LoadCircle() => AssetDatabase.LoadAssetAtPath<Sprite>($"{GenDir}/circle.png");
        private static Sprite LoadGrass() => AssetDatabase.LoadAssetAtPath<Sprite>($"{GenDir}/grass_tile.png");

        private static Sprite LoadUnitSprite(string id)
        {
            var res = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Resources/Sprites/{id}.png");
            if (res != null) return res;
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{GenDir}/unit_{id}.png") ?? LoadSquare();
        }

        private static Sprite LoadEnemySprite(string id)
        {
            var res = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Resources/Sprites/{id}.png");
            if (res != null) return res;
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{GenDir}/enemy_{id}.png") ?? LoadSquare();
        }

        private static void BuildScenePreview()
        {
            var preview = new GameObject("ScenePreview");
            var boardOffset = new Vector3(-2.15f, -0.35f, 0f);
            float cellW = BoardManager.CellW;
            float cellH = BoardManager.CellH;
            float gap = BoardManager.Gap;
            float gridW = GameData.GridCols * cellW + (GameData.GridCols - 1) * gap;
            float gridH = GameData.GridRows * cellH + (GameData.GridRows - 1) * gap;

            float padX = 0.95f;
            float padY = 0.90f;
            float left = boardOffset.x - gridW * 0.5f - padX;
            float right = boardOffset.x + gridW * 0.5f + padX;
            float bottom = boardOffset.y - gridH * 0.5f - padY;
            float top = boardOffset.y + gridH * 0.5f + padY;

            var track = new[]
            {
                new Vector3(left, top, 0f),
                new Vector3(right, top, 0f),
                new Vector3(right, bottom, 0f),
                new Vector3(left, bottom, 0f),
            };

            Sprite sq = LoadSquare();
            Sprite circle = LoadCircle();
            Sprite grass = LoadGrass();
            var lineMat = AssetDatabase.LoadAssetAtPath<Material>($"{GenDir}/TrackLine.mat");

            // 1. Grass background
            var envGroup = new GameObject("Environment");
            envGroup.transform.SetParent(preview.transform, false);
            for (int gy = -6; gy <= 6; gy++)
            {
                for (int gx = -9; gx <= 9; gx++)
                {
                    var tObj = new GameObject($"Grass_{gx}_{gy}");
                    tObj.transform.SetParent(envGroup.transform, false);
                    tObj.transform.position = boardOffset + new Vector3(gx * 1.0f, gy * 1.0f, 0f);
                    var tSr = tObj.AddComponent<SpriteRenderer>();
                    tSr.sprite = grass;
                    tSr.color = ((gx + gy) & 1) == 0 ? Color.white : new Color(0.92f, 0.96f, 0.92f);
                    tSr.sortingOrder = -20;
                }
            }

            // 2. Track curb & cobblestone path
            var curbObj = new GameObject("TrackCurb");
            curbObj.transform.SetParent(envGroup.transform, false);
            var curbLr = curbObj.AddComponent<LineRenderer>();
            curbLr.positionCount = track.Length;
            curbLr.loop = true;
            curbLr.useWorldSpace = true;
            curbLr.startWidth = 1.1f;
            curbLr.endWidth = 1.1f;
            if (lineMat != null) curbLr.sharedMaterial = lineMat;
            curbLr.startColor = GameData.Hex("#3b2f26");
            curbLr.endColor = GameData.Hex("#3b2f26");
            curbLr.sortingOrder = -12;
            curbLr.SetPositions(track);

            var trackObj = new GameObject("Track");
            trackObj.transform.SetParent(envGroup.transform, false);
            var lr = trackObj.AddComponent<LineRenderer>();
            lr.positionCount = track.Length;
            lr.loop = true;
            lr.useWorldSpace = true;
            lr.startWidth = 0.85f;
            lr.endWidth = 0.85f;
            if (lineMat != null) lr.sharedMaterial = lineMat;
            lr.startColor = GameData.Hex("#675c54");
            lr.endColor = GameData.Hex("#675c54");
            lr.sortingOrder = -10;
            lr.SetPositions(track);

            // Corner pillars
            for (int i = 0; i < track.Length; i++)
            {
                var pObj = new GameObject($"CornerTorch_{i}");
                pObj.transform.SetParent(envGroup.transform, false);
                pObj.transform.position = track[i];
                pObj.transform.localScale = new Vector3(0.4f, 0.4f, 1f);
                var pSr = pObj.AddComponent<SpriteRenderer>();
                pSr.sprite = sq;
                pSr.color = GameData.Hex("#475467");
                pSr.sortingOrder = -9;
            }

            // 3. Courtyard frame & inner panel
            var frame = new GameObject("CourtyardFrame");
            frame.transform.SetParent(envGroup.transform, false);
            frame.transform.position = boardOffset;
            frame.transform.localScale = new Vector3(gridW + 0.48f, gridH + 0.48f, 1f);
            var frameSr = frame.AddComponent<SpriteRenderer>();
            frameSr.sprite = sq;
            frameSr.color = GameData.Hex("#3d4e70");
            frameSr.sortingOrder = -6;

            var court = new GameObject("Courtyard");
            court.transform.SetParent(envGroup.transform, false);
            court.transform.position = boardOffset;
            court.transform.localScale = new Vector3(gridW + 0.28f, gridH + 0.28f, 1f);
            var courtSr = court.AddComponent<SpriteRenderer>();
            courtSr.sprite = sq;
            courtSr.color = GameData.Hex("#162032");
            courtSr.sortingOrder = -5;

            // 4. Grid slots + sample units showcasing every tier
            var slotsGroup = new GameObject("GridSlots");
            slotsGroup.transform.SetParent(preview.transform, false);

            var unitsGroup = new GameObject("SampleUnits");
            unitsGroup.transform.SetParent(preview.transform, false);

            // Map of slot index -> unit id (8 cols x 5 rows = 40 slots), showcasing ALL 18 units!
            string[] sampleUnits = new string[GameData.GridCols * GameData.GridRows];
            // Row 0: Common (4)
            sampleUnits[0] = "knight";
            sampleUnits[1] = "archer";
            sampleUnits[2] = "apprentice";
            sampleUnits[3] = "spearman";
            // Row 1: Rare (4)
            sampleUnits[8] = "pyromancer";
            sampleUnits[9] = "cryomancer";
            sampleUnits[10] = "rogue";
            sampleUnits[11] = "paladin";
            // Row 2: Epic (4)
            sampleUnits[16] = "storm_mage";
            sampleUnits[17] = "sniper";
            sampleUnits[18] = "assassin";
            sampleUnits[19] = "cannon";
            // Row 3: Legend (3)
            sampleUnits[24] = "archmage";
            sampleUnits[25] = "dragon_slayer";
            sampleUnits[26] = "inquisitor";
            // Row 4: Mythic (4)
            sampleUnits[32] = "dragon_knight";
            sampleUnits[33] = "tempest_sage";
            sampleUnits[34] = "deadeye_king";
            sampleUnits[35] = "elperto";
            sampleUnits[36] = "dragonbane_knight";
            sampleUnits[37] = "shadow_phantom";
            sampleUnits[38] = "holy_lance_inquisitor";
            sampleUnits[39] = "poseidon";

            for (int i = 0; i < sampleUnits.Length; i++)
            {
                int col = i % GameData.GridCols;
                int row = i / GameData.GridCols;
                float x = boardOffset.x - gridW * 0.5f + col * (cellW + gap) + cellW * 0.5f;
                float y = boardOffset.y + gridH * 0.5f - row * (cellH + gap) - cellH * 0.5f;
                var pos = new Vector3(x, y, 0f);

                string unitId = sampleUnits[i];
                UnitDef def = !string.IsNullOrEmpty(unitId) ? GameData.Units[unitId] : null;

                var borderObj = new GameObject($"SlotBorder_{i}");
                borderObj.transform.SetParent(slotsGroup.transform, false);
                borderObj.transform.position = pos;
                borderObj.transform.localScale = new Vector3(cellW, cellH, 1f);
                var bSr = borderObj.AddComponent<SpriteRenderer>();
                bSr.sprite = sq;
                bSr.color = i == 32 ? Color.white : (def != null ? GameData.TierColors[def.Tier] : GameData.Hex("#2e3d5c"));
                bSr.sortingOrder = -2;

                var fillObj = new GameObject($"SlotFill_{i}");
                fillObj.transform.SetParent(slotsGroup.transform, false);
                fillObj.transform.position = pos;
                fillObj.transform.localScale = new Vector3(cellW - 0.08f, cellH - 0.08f, 1f);
                var fSr = fillObj.AddComponent<SpriteRenderer>();
                fSr.sprite = sq;
                fSr.color = def != null ? GameData.TierBgColors[def.Tier] : GameData.Hex("#1d283d");
                fSr.sortingOrder = -1;

                if (def != null)
                {
                    var uObj = new GameObject($"PreviewUnit_{unitId}_{i}");
                    uObj.transform.SetParent(unitsGroup.transform, false);
                    uObj.transform.position = pos;
                    var uSr = uObj.AddComponent<SpriteRenderer>();
                    var sp = LoadUnitSprite(unitId);
                    uSr.sprite = sp;
                    uSr.sortingOrder = 10;

                    // Normalize custom high-res sprites to fit slot cleanly
                    if (sp != null && sp.bounds.size.x > 0.01f)
                    {
                        float maxDim = Mathf.Max(sp.bounds.size.x, sp.bounds.size.y);
                        float target = def.Tier >= UnitTier.Mythic ? 0.90f : 0.78f;
                        float s = target / maxDim;
                        uObj.transform.localScale = new Vector3(s, s, 1f);
                    }

                    if (def.Tier >= UnitTier.Epic)
                    {
                        var auraObj = new GameObject("Aura");
                        auraObj.transform.SetParent(uObj.transform, false);
                        auraObj.transform.localPosition = new Vector3(0f, -0.18f, 0f);
                        var auraSr = auraObj.AddComponent<SpriteRenderer>();
                        auraSr.sprite = circle;
                        var ac = GameData.TierColors[def.Tier];
                        ac.a = def.Tier >= UnitTier.Mythic ? 0.5f : 0.32f;
                        auraSr.color = ac;
                        auraSr.sortingOrder = 6;
                        float asize = def.Tier >= UnitTier.Mythic ? 1.25f : 1.05f;
                        float inv = uObj.transform.localScale.x > 0.01f ? 1f / uObj.transform.localScale.x : 1f;
                        auraObj.transform.localScale = new Vector3(asize * inv, asize * 0.65f * inv, 1f);
                    }

                    var labelObj = new GameObject("Label");
                    labelObj.transform.SetParent(uObj.transform, false);
                    float invS = uObj.transform.localScale.x > 0.01f ? 1f / uObj.transform.localScale.x : 1f;
                    labelObj.transform.localPosition = new Vector3(0f, -0.52f * invS, 0f);
                    labelObj.transform.localScale = Vector3.one * invS;
                    var tm = labelObj.AddComponent<TextMesh>();
                    tm.text = def.Name;
                    tm.fontSize = 24;
                    tm.characterSize = 0.08f;
                    tm.anchor = TextAnchor.MiddleCenter;
                    tm.alignment = TextAlignment.Center;
                    tm.color = GameData.TierColors[def.Tier];
                    labelObj.GetComponent<MeshRenderer>().sortingOrder = 12;

                    // Range ring on featured unit (dragon_knight)
                    if (i == 32)
                    {
                        var ring = new GameObject("PreviewRangeRing");
                        ring.transform.SetParent(slotsGroup.transform, false);
                        ring.transform.position = pos;
                        float d = def.Range * 2f;
                        ring.transform.localScale = new Vector3(d, d, 1f);
                        var rSr = ring.AddComponent<SpriteRenderer>();
                        rSr.sprite = circle;
                        rSr.color = new Color(0.39f, 0.9f, 1f, 0.28f);
                        rSr.sortingOrder = 2;
                    }
                }
            }

            // 5. Sample enemies marching along the track
            var enemiesGroup = new GameObject("SampleEnemies");
            enemiesGroup.transform.SetParent(preview.transform, false);
            var segLens = new float[track.Length];
            float trackLen = 0f;
            for (int i = 0; i < track.Length; i++)
            {
                segLens[i] = Vector3.Distance(track[i], track[(i + 1) % track.Length]);
                trackLen += segLens[i];
            }

            (string type, float frac, bool isBoss, float hpRatio)[] enemies =
            {
                ("slime", 0.06f, false, 1.0f),
                ("slime", 0.11f, false, 0.72f),
                ("goblin", 0.20f, false, 0.85f),
                ("skeleton", 0.34f, false, 0.6f),
                ("orc", 0.56f, false, 0.9f),
                ("dark_knight", 0.74f, false, 0.55f),
                ("boss", 0.89f, true, 0.68f),
            };

            foreach (var e in enemies)
            {
                Vector3 pos = EvalTrack(track, segLens, trackLen, e.frac * trackLen);
                var eObj = new GameObject($"PreviewEnemy_{e.type}");
                eObj.transform.SetParent(enemiesGroup.transform, false);
                eObj.transform.position = pos;
                var eSr = eObj.AddComponent<SpriteRenderer>();
                var sp = LoadEnemySprite(e.type);
                eSr.sprite = sp;
                eSr.sortingOrder = e.isBoss ? 15 : 8;

                if (sp != null && sp.bounds.size.x > 0.01f)
                {
                    float maxDim = Mathf.Max(sp.bounds.size.x, sp.bounds.size.y);
                    float target = e.isBoss ? 1.35f : 0.78f;
                    float s = target / maxDim;
                    eObj.transform.localScale = new Vector3(s, s, 1f);
                }

                float invS = eObj.transform.localScale.x > 0.01f ? 1f / eObj.transform.localScale.x : 1f;
                float barW = e.isBoss ? 1.1f : 0.7f;
                float barH = e.isBoss ? 0.14f : 0.09f;
                float yOff = e.isBoss ? 0.85f : 0.56f;

                var bgObj = new GameObject("HpBg");
                bgObj.transform.SetParent(eObj.transform, false);
                bgObj.transform.localPosition = new Vector3(0f, yOff * invS, 0f);
                bgObj.transform.localScale = new Vector3((barW + 0.06f) * invS, (barH + 0.04f) * invS, 1f);
                var bgSr = bgObj.AddComponent<SpriteRenderer>();
                bgSr.sprite = sq;
                bgSr.color = Color.black;
                bgSr.sortingOrder = 16;

                var fillObj = new GameObject("HpFill");
                fillObj.transform.SetParent(eObj.transform, false);
                float fw = barW * e.hpRatio;
                fillObj.transform.localPosition = new Vector3((-barW * 0.5f + fw * 0.5f) * invS, yOff * invS, 0f);
                fillObj.transform.localScale = new Vector3(fw * invS, barH * invS, 1f);
                var fSr = fillObj.AddComponent<SpriteRenderer>();
                fSr.sprite = sq;
                fSr.color = e.isBoss ? GameData.Hex("#ff5c8a") : GameData.Hex("#4ade80");
                fSr.sortingOrder = 17;
            }

            // 6. Static Boss Room chamber preview at x = -24
            BuildBossRoomPreview(preview.transform, sq, circle);

            // 7. Lightweight HUD preview canvas
            BuildHUDPreview(preview.transform);
        }

        private static void BuildBossRoomPreview(Transform parent, Sprite sq, Sprite circle)
        {
            var br = new GameObject("BossRoomPreview");
            br.transform.SetParent(parent, false);
            var roomCenter = BossRoomManager.RoomCenter;
            var arenaCenter = roomCenter + new Vector3(-2.1f, 0f, 0f);
            var bossPos = arenaCenter + new Vector3(0f, 0.35f, 0f);

            var bg = new GameObject("BossRoomBackdrop");
            bg.transform.SetParent(br.transform, false);
            bg.transform.position = roomCenter;
            bg.transform.localScale = new Vector3(19f, 12f, 1f);
            var bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = sq;
            bgSr.color = GameData.Hex("#130e19");
            bgSr.sortingOrder = -20;

            var outer = new GameObject("BossRoomFrame");
            outer.transform.SetParent(br.transform, false);
            outer.transform.position = arenaCenter;
            outer.transform.localScale = new Vector3(11.4f, 7.6f, 1f);
            var outerSr = outer.AddComponent<SpriteRenderer>();
            outerSr.sprite = sq;
            outerSr.color = GameData.Hex("#4c1d24");
            outerSr.sortingOrder = -12;

            var inner = new GameObject("BossRoomFloor");
            inner.transform.SetParent(br.transform, false);
            inner.transform.position = arenaCenter;
            inner.transform.localScale = new Vector3(10.6f, 6.8f, 1f);
            var innerSr = inner.AddComponent<SpriteRenderer>();
            innerSr.sprite = sq;
            innerSr.color = GameData.Hex("#18121e");
            innerSr.sortingOrder = -10;

            var rune = new GameObject("SummoningRune");
            rune.transform.SetParent(br.transform, false);
            rune.transform.position = bossPos + new Vector3(0f, -0.35f, 0f);
            rune.transform.localScale = new Vector3(5.6f, 5.6f, 1f);
            var rSr = rune.AddComponent<SpriteRenderer>();
            rSr.sprite = circle;
            rSr.color = new Color(1f, 0.36f, 0.54f, 0.38f);
            rSr.sortingOrder = -6;

            Vector3[] corners =
            {
                arenaCenter + new Vector3(-4.9f, 3.0f, 0f),
                arenaCenter + new Vector3(4.9f, 3.0f, 0f),
                arenaCenter + new Vector3(-4.9f, -3.0f, 0f),
                arenaCenter + new Vector3(4.9f, -3.0f, 0f),
            };
            for (int i = 0; i < corners.Length; i++)
            {
                var p = new GameObject($"BossPillar_{i}");
                p.transform.SetParent(br.transform, false);
                p.transform.position = corners[i];
                p.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                var pSr = p.AddComponent<SpriteRenderer>();
                pSr.sprite = sq;
                pSr.color = GameData.Hex("#3a2835");
                pSr.sortingOrder = -4;

                var f = new GameObject("Flame");
                f.transform.SetParent(p.transform, false);
                f.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                var fSr = f.AddComponent<SpriteRenderer>();
                fSr.sprite = circle;
                fSr.color = GameData.Hex("#ff6b35");
                fSr.sortingOrder = -3;
            }

            var bossObj = new GameObject("PreviewRoomBoss");
            bossObj.transform.SetParent(br.transform, false);
            bossObj.transform.position = bossPos;
            var bSr = bossObj.AddComponent<SpriteRenderer>();
            bSr.sprite = LoadEnemySprite("boss");
            bSr.sortingOrder = 10;
            bossObj.transform.localScale = Vector3.one * 2.5f;

            // Preview 8 unit slots (4 left + 4 right)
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
            for (int i = 0; i < slotOffsets.Length; i++)
            {
                Vector3 spos = arenaCenter + slotOffsets[i];
                var sb = new GameObject($"BossSlotBorder_{i}");
                sb.transform.SetParent(br.transform, false);
                sb.transform.position = spos;
                sb.transform.localScale = new Vector3(1.02f, 1.02f, 1f);
                var sbSr = sb.AddComponent<SpriteRenderer>();
                sbSr.sprite = sq;
                sbSr.color = GameData.Hex("#5a2a38");
                sbSr.sortingOrder = -2;

                var sf = new GameObject($"BossSlotFill_{i}");
                sf.transform.SetParent(br.transform, false);
                sf.transform.position = spos;
                sf.transform.localScale = new Vector3(0.92f, 0.92f, 1f);
                var sfSr = sf.AddComponent<SpriteRenderer>();
                sfSr.sprite = sq;
                sfSr.color = GameData.Hex("#211626");
                sfSr.sortingOrder = -1;
            }

            var lbl = new GameObject("BossNameLabel");
            lbl.transform.SetParent(br.transform, false);
            lbl.transform.position = bossPos + new Vector3(0f, 2.25f, 0f);
            var tm = lbl.AddComponent<TextMesh>();
            tm.text = "[보스룸] 심연의 대마왕";
            tm.fontSize = 36;
            tm.characterSize = 0.11f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = GameData.Hex("#ff5c8a");
            lbl.GetComponent<MeshRenderer>().sortingOrder = 14;
        }

        private static void BuildHUDPreview(Transform parent)
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvasObj = new GameObject("HUDPreviewCanvas");
            canvasObj.transform.SetParent(parent, false);
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            canvasObj.AddComponent<GraphicRaycaster>();

            // Top bar
            var top = MakeRect(canvasObj.transform, "TopBar", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(0, 56), GameData.Hex("#192132"));
            top.pivot = new Vector2(0.5f, 1);
            MakeLabel(top, font, "PixelGeared Defense", 20, GameData.Hex("#ffd152"), new Vector2(16, 0), new Vector2(240, 40), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));
            MakeLabel(top, font, "골드 80   |   젬 2   |   웨이브 5/20   |   25s   |   몬스터 7/40", 16, Color.white, new Vector2(260, 0), new Vector2(620, 40), TextAnchor.MiddleLeft, new Vector2(0, 0.5f));

            // Right side panel
            var side = MakeRect(canvasObj.transform, "SidePanel", new Vector2(1, 0), new Vector2(1, 1), new Vector2(-10, -8), new Vector2(310, -64), GameData.Hex("#1d263a"));
            side.pivot = new Vector2(1, 0.5f);
            MakeLabel(side, font, "유닛 소환 · 조합 · 강화", 16, GameData.Hex("#ffd152"), new Vector2(0, -18), new Vector2(280, 30), TextAnchor.MiddleCenter, new Vector2(0.5f, 1));
            MakeLabel(side, font, "▶ 플레이(Play) 버튼을 누르면\n실제 전투와 UI가 작동합니다.\n\n[미리보기 구성]\n• 8x5 보드 (40칸) + 외곽 트랙\n• 일반~신비 10등급 / 유닛 23종\n• 슬라임~보스 적 전체 6종\n• 용의 기사 사거리 링", 14, GameData.Hex("#cbd5e1"), new Vector2(0, -90), new Vector2(270, 220), TextAnchor.UpperLeft, new Vector2(0.5f, 1));
        }

        private static RectTransform MakeRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color bg)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bg;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static void MakeLabel(Transform parent, Font font, string text, int size, Color color, Vector2 pos, Vector2 box, TextAnchor anchor, Vector2 anchorPt)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorPt;
            rt.anchorMax = anchorPt;
            rt.pivot = anchorPt;
            rt.anchoredPosition = pos;
            rt.sizeDelta = box;
        }

        private static Vector3 EvalTrack(Vector3[] track, float[] segLens, float trackLen, float dist)
        {
            float d = ((dist % trackLen) + trackLen) % trackLen;
            for (int i = 0; i < track.Length; i++)
            {
                if (d <= segLens[i])
                    return Vector3.Lerp(track[i], track[(i + 1) % track.Length], d / segLens[i]);
                d -= segLens[i];
            }
            return track[0];
        }

        private static Texture2D CreateSquareTex()
        {
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var cols = new Color[256];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCircleTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - r;
                    float dy = y + 0.5f - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    tex.SetPixel(x, y, (d <= r && d >= r - 2.2f) ? Color.white : (d < r ? new Color(1, 1, 1, 0.14f) : Color.clear));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateGrassTex()
        {
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color g1 = GameData.Hex("#21382f");
            Color g2 = GameData.Hex("#274238");
            Color blade = GameData.Hex("#315446");
            Color speck = GameData.Hex("#1b2e26");
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = ((x + y) % 3 == 0) ? g2 : g1;
                    if ((x == 3 && y == 11) || (x == 11 && y == 5) || (x == 7 && y == 2)) c = blade;
                    if ((x == 4 && y == 10) || (x == 12 && y == 4)) c = speck;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
#endif
