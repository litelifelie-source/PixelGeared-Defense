using UnityEngine;

namespace PixelRandomDefense
{
    public class BoardManager : MonoBehaviour
    {
        public static BoardManager Instance { get; private set; }

        public const float CellW = 1.05f;
        public const float CellH = 1.05f;
        public const float Gap = 0.08f;

        private Vector3[] _track;
        private float[] _segLens;
        private float _trackLen;
        private SpriteRenderer[] _slotRenderers;
        private SpriteRenderer[] _slotBorders;
        private SpriteRenderer _rangeRing;
        private Vector3 _boardOffset = new(-2.15f, -0.35f, 0f);

        private void Awake()
        {
            Instance = this;
            BuildEnvironment();
        }

        public Vector3 BoardCenter => _boardOffset;

        private void BuildEnvironment()
        {
            float gridW = GameData.GridCols * CellW + (GameData.GridCols - 1) * Gap;
            float gridH = GameData.GridRows * CellH + (GameData.GridRows - 1) * Gap;

            float padX = 0.95f;
            float padY = 0.90f;
            float left = _boardOffset.x - gridW * 0.5f - padX;
            float right = _boardOffset.x + gridW * 0.5f + padX;
            float bottom = _boardOffset.y - gridH * 0.5f - padY;
            float top = _boardOffset.y + gridH * 0.5f + padY;

            _track = new[]
            {
                new Vector3(left, top, 0f),
                new Vector3(right, top, 0f),
                new Vector3(right, bottom, 0f),
                new Vector3(left, bottom, 0f),
            };
            _segLens = new float[_track.Length];
            _trackLen = 0f;
            for (int i = 0; i < _track.Length; i++)
            {
                _segLens[i] = Vector3.Distance(_track[i], _track[(i + 1) % _track.Length]);
                _trackLen += _segLens[i];
            }

            // Procedural pixel grass tile background
            var grassSprite = BuildGrassTileSprite();
            for (int gy = -6; gy <= 6; gy++)
            {
                for (int gx = -9; gx <= 9; gx++)
                {
                    var tObj = new GameObject("GrassTile");
                    tObj.transform.SetParent(transform, false);
                    tObj.transform.position = _boardOffset + new Vector3(gx * 1.0f, gy * 1.0f, 0f);
                    var tSr = tObj.AddComponent<SpriteRenderer>();
                    tSr.sprite = grassSprite;
                    tSr.color = ((gx + gy) & 1) == 0 ? Color.white : new Color(0.92f, 0.96f, 0.92f);
                    tSr.sortingOrder = -20;
                }
            }

            // Outer dirt curb under track
            var curbObj = new GameObject("TrackCurb");
            curbObj.transform.SetParent(transform, false);
            var curbLr = curbObj.AddComponent<LineRenderer>();
            curbLr.positionCount = _track.Length;
            curbLr.loop = true;
            curbLr.useWorldSpace = true;
            curbLr.startWidth = 1.1f;
            curbLr.endWidth = 1.1f;
            curbLr.material = new Material(Shader.Find("Sprites/Default"));
            curbLr.startColor = GameData.Hex("#3b2f26");
            curbLr.endColor = GameData.Hex("#3b2f26");
            curbLr.sortingOrder = -12;
            curbLr.SetPositions(_track);

            // Track cobblestone path line
            var trackObj = new GameObject("Track");
            trackObj.transform.SetParent(transform, false);
            var lr = trackObj.AddComponent<LineRenderer>();
            lr.positionCount = _track.Length;
            lr.loop = true;
            lr.useWorldSpace = true;
            lr.startWidth = 0.85f;
            lr.endWidth = 0.85f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = GameData.Hex("#675c54");
            lr.endColor = GameData.Hex("#675c54");
            lr.sortingOrder = -10;
            lr.SetPositions(_track);

            // Corner pillars on the track corners
            foreach (var corner in _track)
            {
                var pObj = new GameObject("CornerTorch");
                pObj.transform.SetParent(transform, false);
                pObj.transform.position = corner;
                pObj.transform.localScale = new Vector3(0.4f, 0.4f, 1f);
                var pSr = pObj.AddComponent<SpriteRenderer>();
                pSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                pSr.color = GameData.Hex("#475467");
                pSr.sortingOrder = -9;
            }

            // Inner courtyard frame & panel
            var frame = new GameObject("CourtyardFrame");
            frame.transform.SetParent(transform, false);
            frame.transform.position = _boardOffset;
            frame.transform.localScale = new Vector3(gridW + 0.48f, gridH + 0.48f, 1f);
            var frameSr = frame.AddComponent<SpriteRenderer>();
            frameSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            frameSr.color = GameData.Hex("#3d4e70");
            frameSr.sortingOrder = -6;

            var court = new GameObject("Courtyard");
            court.transform.SetParent(transform, false);
            court.transform.position = _boardOffset;
            court.transform.localScale = new Vector3(gridW + 0.28f, gridH + 0.28f, 1f);
            var courtSr = court.AddComponent<SpriteRenderer>();
            courtSr.sprite = PixelSpriteGenerator.GetSquareSprite();
            courtSr.color = GameData.Hex("#162032");
            courtSr.sortingOrder = -5;

            // Grid slots
            int total = GameData.GridCols * GameData.GridRows;
            _slotRenderers = new SpriteRenderer[total];
            _slotBorders = new SpriteRenderer[total];
            for (int i = 0; i < total; i++)
            {
                Vector3 pos = GetSlotWorldPos(i);

                var borderObj = new GameObject($"SlotBorder_{i}");
                borderObj.transform.SetParent(transform, false);
                borderObj.transform.position = pos;
                borderObj.transform.localScale = new Vector3(CellW, CellH, 1f);
                var bSr = borderObj.AddComponent<SpriteRenderer>();
                bSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                bSr.color = GameData.Hex("#2e3d5c");
                bSr.sortingOrder = -2;
                _slotBorders[i] = bSr;

                var fillObj = new GameObject($"SlotFill_{i}");
                fillObj.transform.SetParent(transform, false);
                fillObj.transform.position = pos;
                fillObj.transform.localScale = new Vector3(CellW - 0.08f, CellH - 0.08f, 1f);
                var fSr = fillObj.AddComponent<SpriteRenderer>();
                fSr.sprite = PixelSpriteGenerator.GetSquareSprite();
                fSr.color = GameData.Hex("#1d283d");
                fSr.sortingOrder = -1;
                _slotRenderers[i] = fSr;
            }

            // Range ring
            var rangeObj = new GameObject("RangeRing");
            rangeObj.transform.SetParent(transform, false);
            _rangeRing = rangeObj.AddComponent<SpriteRenderer>();
            _rangeRing.sprite = PixelSpriteGenerator.GetCircleSprite();
            _rangeRing.color = new Color(0.39f, 0.9f, 1f, 0.55f);
            _rangeRing.sortingOrder = 2;
            rangeObj.SetActive(false);
        }

        public Vector3 GetSlotWorldPos(int idx)
        {
            int col = idx % GameData.GridCols;
            int row = idx / GameData.GridCols;
            float gridW = GameData.GridCols * CellW + (GameData.GridCols - 1) * Gap;
            float gridH = GameData.GridRows * CellH + (GameData.GridRows - 1) * Gap;
            float x = _boardOffset.x - gridW * 0.5f + col * (CellW + Gap) + CellW * 0.5f;
            float y = _boardOffset.y + gridH * 0.5f - row * (CellH + Gap) - CellH * 0.5f;
            return new Vector3(x, y, 0f);
        }

        public int GetSlotAtWorldPos(Vector3 worldPos)
        {
            int total = GameData.GridCols * GameData.GridRows;
            for (int i = 0; i < total; i++)
            {
                Vector3 c = GetSlotWorldPos(i);
                if (Mathf.Abs(worldPos.x - c.x) <= CellW * 0.5f &&
                    Mathf.Abs(worldPos.y - c.y) <= CellH * 0.5f)
                {
                    return i;
                }
            }
            return -1;
        }

        public Vector3 PositionOnTrack(float dist)
        {
            float d = ((dist % _trackLen) + _trackLen) % _trackLen;
            for (int i = 0; i < _track.Length; i++)
            {
                if (d <= _segLens[i])
                {
                    Vector3 a = _track[i];
                    Vector3 b = _track[(i + 1) % _track.Length];
                    return Vector3.Lerp(a, b, d / _segLens[i]);
                }
                d -= _segLens[i];
            }
            return _track[0];
        }

        public void RefreshSlots(UnitActor[] units, int selectedIdx, int hoverIdx, UnitActor draggedUnit)
        {
            // Preview 3x3 buff zone for aura buffer units
            int sovPreviewCenter = -1;
            int buffStyle = 0; // 1=Sov, 2=Kairos, 3=Cantor, 4=FrostSaint, 5=EternalFrostSaint, 6=AbsoluteZeroAria, 7=HymnFrostAria, 8=WinterDreamAria
            if (draggedUnit != null && hoverIdx >= 0)
            {
                if (draggedUnit.UnitId == "crimson_ruin_kairos") { sovPreviewCenter = hoverIdx; buffStyle = 10; }
                else if (draggedUnit.UnitId == "hellfire_kairos") { sovPreviewCenter = hoverIdx; buffStyle = 9; }
                else if (draggedUnit.UnitId == "sacred_flame_kairos") { sovPreviewCenter = hoverIdx; buffStyle = 2; }
                else if (draggedUnit.UnitId == "dragon_sovereign") { sovPreviewCenter = hoverIdx; buffStyle = 1; }
                else if (draggedUnit.UnitId == "winter_dream_aria") { sovPreviewCenter = hoverIdx; buffStyle = 8; }
                else if (draggedUnit.UnitId == "hymn_frost_aria") { sovPreviewCenter = hoverIdx; buffStyle = 7; }
                else if (draggedUnit.UnitId == "absolute_zero_aria") { sovPreviewCenter = hoverIdx; buffStyle = 6; }
                else if (draggedUnit.UnitId == "eternal_frost_saint") { sovPreviewCenter = hoverIdx; buffStyle = 5; }
                else if (draggedUnit.UnitId == "frost_saint") { sovPreviewCenter = hoverIdx; buffStyle = 4; }
                else if (draggedUnit.UnitId == "silver_cantor") { sovPreviewCenter = hoverIdx; buffStyle = 3; }
            }
            else if (selectedIdx >= 0 && units[selectedIdx] != null)
            {
                string sid = units[selectedIdx].UnitId;
                if (sid == "crimson_ruin_kairos") { sovPreviewCenter = selectedIdx; buffStyle = 10; }
                else if (sid == "hellfire_kairos") { sovPreviewCenter = selectedIdx; buffStyle = 9; }
                else if (sid == "sacred_flame_kairos") { sovPreviewCenter = selectedIdx; buffStyle = 2; }
                else if (sid == "dragon_sovereign") { sovPreviewCenter = selectedIdx; buffStyle = 1; }
                else if (sid == "winter_dream_aria") { sovPreviewCenter = selectedIdx; buffStyle = 8; }
                else if (sid == "hymn_frost_aria") { sovPreviewCenter = selectedIdx; buffStyle = 7; }
                else if (sid == "absolute_zero_aria") { sovPreviewCenter = selectedIdx; buffStyle = 6; }
                else if (sid == "eternal_frost_saint") { sovPreviewCenter = selectedIdx; buffStyle = 5; }
                else if (sid == "frost_saint") { sovPreviewCenter = selectedIdx; buffStyle = 4; }
                else if (sid == "silver_cantor") { sovPreviewCenter = selectedIdx; buffStyle = 3; }
            }

            int sc = sovPreviewCenter >= 0 ? sovPreviewCenter % GameData.GridCols : -99;
            int sr = sovPreviewCenter >= 0 ? sovPreviewCenter / GameData.GridCols : -99;

            for (int i = 0; i < _slotRenderers.Length; i++)
            {
                var u = units[i];
                if (u != null)
                {
                    _slotRenderers[i].color = GameData.TierBgColors[u.Def.Tier];
                    _slotBorders[i].color = GameData.TierColors[u.Def.Tier];
                }
                else
                {
                    _slotRenderers[i].color = GameData.Hex("#1d283d");
                    _slotBorders[i].color = GameData.Hex("#2e3d5c");
                }

                // Highlight 3x3 aura buff zone (adjacent 8 slots)
                if (sovPreviewCenter >= 0 && i != sovPreviewCenter)
                {
                    int ic = i % GameData.GridCols;
                    int ir = i / GameData.GridCols;
                    if (Mathf.Abs(ic - sc) <= 1 && Mathf.Abs(ir - sr) <= 1)
                    {
                        _slotBorders[i].color = buffStyle == 10 ? GameData.Hex("#ef4444")
                            : (buffStyle == 9 ? GameData.Hex("#ff6b4a")
                            : (buffStyle == 8 ? GameData.Hex("#fff7b2")
                            : (buffStyle == 7 ? GameData.Hex("#f0abfc")
                            : (buffStyle == 6 ? GameData.Hex("#ffffff")
                            : (buffStyle == 5 ? GameData.Hex("#f0f9ff")
                            : (buffStyle == 4 ? GameData.Hex("#bae6fd")
                            : (buffStyle == 3 ? GameData.Hex("#7dd3fc")
                            : (buffStyle == 2 ? GameData.Hex("#fde047") : GameData.Hex("#fbbf24")))))))));
                        if (u == null)
                            _slotRenderers[i].color = buffStyle == 10 ? GameData.Hex("#451414")
                                : (buffStyle == 9 ? GameData.Hex("#3f1a14")
                                : (buffStyle == 8 ? GameData.Hex("#2d2e5c")
                                : (buffStyle == 7 ? GameData.Hex("#2f214f")
                                : (buffStyle == 6 ? GameData.Hex("#1f5578")
                                : (buffStyle == 5 ? GameData.Hex("#1d4b66")
                                : (buffStyle == 4 ? GameData.Hex("#193c52")
                                : (buffStyle == 3 ? GameData.Hex("#163245")
                                : (buffStyle == 2 ? GameData.Hex("#473114") : GameData.Hex("#3a2d18")))))))));
                    }
                }

                if (draggedUnit != null && u != null && u != draggedUnit && u.UnitId == draggedUnit.UnitId &&
                    u.Def.Tier < UnitTier.Legend)
                {
                    _slotBorders[i].color = GameData.Hex("#7bf5c4");
                }

                if (i == selectedIdx) _slotBorders[i].color = Color.white;
                else if (i == hoverIdx && draggedUnit != null) _slotBorders[i].color = GameData.Hex("#ffd152");
            }

            if (selectedIdx >= 0 && units[selectedIdx] != null)
            {
                var u = units[selectedIdx];
                _rangeRing.gameObject.SetActive(true);
                _rangeRing.transform.position = GetSlotWorldPos(selectedIdx);
                float d = u.Def.Range * 2f;
                _rangeRing.transform.localScale = new Vector3(d, d, 1f);
            }
            else
            {
                _rangeRing.gameObject.SetActive(false);
            }
        }

        private static Sprite BuildGrassTileSprite()
        {
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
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
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
