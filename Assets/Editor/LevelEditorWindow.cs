using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelEditorWindow : EditorWindow
{
    private LevelData currentLevel;
    private List<LevelData> levels = new List<LevelData>();
    private Vector2 leftScroll;
    private Vector2 rightScroll;
    private LevelCatalog levelDatabase;
    private int selectedLevelIndex = -1;
    private char[,] localMap;
    private Vector2Int holePos;
    private List<Vector2Int> waitingSlots = new List<Vector2Int>();
    private List<Vector2Int> queueSlots = new List<Vector2Int>();
    private List<QueueCardData> localQueueCards = new List<QueueCardData>();
    private Vector2Int mapOriginPos;
    private int mapWidthInput;
    private int mapHeightInput;
    private Vector2 mapPreviewScroll;
    private float previewCellSize = 22f;
    [SerializeField]
    private Texture2D sourceMapImage;

    [SerializeField]
    private MapImportPalette importPalette;

    [SerializeField]
    private ColorMatchMode matchMode =
        ColorMatchMode.Exact;

    [SerializeField, Range(0f, 1f)]
    private float colorTolerance = 0.05f;

    [SerializeField, Range(0, 255)]
    private int alphaCutoff = 10;

    private ImageToMapConversionResult
        lastConversionResult;

    private enum EditMode
    {
        PaintMap,
        EditHole,
        EditWaitingSlot,
        EditQueueLane
    }

    private enum BrushType
    {
        Empty,
        Red,
        White,
        Pink,
        Blue,
        Yellow,
        Green,
        Purple,

        Cyan,
        DarkBlue,
        Orange,
        Brown,
        Gray,
        Black,
        Beige
    }

    private EditMode currentMode = EditMode.PaintMap;
    private BrushType currentBrush = BrushType.Red;

    private int selectedWaitingIndex = 0;
    private int selectedQueueIndex = 0;
    [MenuItem("Tools/Ants Flow/Level Editor")]
    public static void OpenWindow()
    {
        LevelEditorWindow window = GetWindow<LevelEditorWindow>("Level Editor");
        window.minSize = new Vector2(900, 600);
    }

    private void OnEnable()
    {
        LoadLevelDatabase();
        RefreshLevelList();

        if (importPalette == null)
        {
            importPalette =
                AssetDatabase.LoadAssetAtPath<MapImportPalette>(
                    "Assets/Data/DefaultMapImportPalette.asset"
                );
        }

        if (currentLevel == null && levels.Count > 0)
        {
            selectedLevelIndex = 0;
            currentLevel = levels[0];
            LoadFromLevelData();
        }
    }

    private void OnGUI()
    {
        DrawToolbar();
        DrawBody();
    }

    private void DrawQueueCardsPanel()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Queue Cards", EditorStyles.boldLabel);

        for (int i = 0; i < localQueueCards.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField("Card " + i, EditorStyles.boldLabel);
            localQueueCards[i].color = (AntColor)EditorGUILayout.EnumPopup("Color", localQueueCards[i].color);
            localQueueCards[i].antCount = EditorGUILayout.IntField("Ant Count", localQueueCards[i].antCount);
            localQueueCards[i].laneIndex = EditorGUILayout.IntField("Lane Index", localQueueCards[i].laneIndex);

            if (GUILayout.Button("Remove Card"))
            {
                localQueueCards.RemoveAt(i);
                break;
            }

            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("Add Card"))
        {
            localQueueCards.Add(new QueueCardData());
        }
    }

    private void DrawEditToolsPanel()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Edit Tools", EditorStyles.boldLabel);

        currentMode = (EditMode)EditorGUILayout.EnumPopup("Mode", currentMode);

        if (currentMode == EditMode.PaintMap)
        {
            currentBrush = (BrushType)EditorGUILayout.EnumPopup("Brush", currentBrush);
        }

        if (currentMode == EditMode.EditWaitingSlot && waitingSlots.Count > 0)
        {
            selectedWaitingIndex = EditorGUILayout.IntSlider(
                "Waiting Index",
                selectedWaitingIndex,
                0,
                waitingSlots.Count - 1
            );
        }

        if (currentMode == EditMode.EditQueueLane && queueSlots.Count > 0)
        {
            selectedQueueIndex = EditorGUILayout.IntSlider(
                "Queue Index",
                selectedQueueIndex,
                0,
                queueSlots.Count - 1
            );
        }
    }

    private void LoadLevelDatabase()
    {
        levelDatabase = AssetDatabase.LoadAssetAtPath<LevelCatalog>(
            "Assets/Data/LevelDatabase.asset"
        );

        if (levelDatabase == null)
        {
            Debug.LogWarning("Level Editor: Khong tim thay LevelDatabase.asset o Assets/Data/LevelDatabase.asset");
        }
    }
    private void RefreshLevelList()
    {
        levels.Clear();

        if (levelDatabase == null)
        {
            return;
        }

        foreach (LevelData level in levelDatabase.levels)
        {
            if (level != null)
            {
                levels.Add(level);
            }
        }
    }

    private void LoadFromLevelData()
    {
        if (currentLevel == null)
        {
            localMap = null;
            waitingSlots.Clear();
            queueSlots.Clear();
            return;
        }

        LoadMapFromPattern();

        if (localMap != null)
        {
            mapWidthInput = localMap.GetLength(0);
            mapHeightInput = localMap.GetLength(1);
        }
        mapOriginPos = currentLevel.mapOriginGridPosition;
        holePos = currentLevel.holeGridPosition;

        waitingSlots.Clear();
        waitingSlots.AddRange(currentLevel.waitingSlotGridPositions);

        queueSlots.Clear();
        queueSlots.AddRange(currentLevel.queueLaneGridPositions);

        localQueueCards.Clear();
        for (int i = 0; i < currentLevel.queueCards.Count; i++)
        {
            QueueCardData source = currentLevel.queueCards[i];

            QueueCardData copy = new QueueCardData();
            copy.color = source.color;
            copy.antCount = source.antCount;
            copy.laneIndex = source.laneIndex;

            localQueueCards.Add(copy);
        }
    }

    private void DrawMapSizePanel()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Map Size", EditorStyles.boldLabel);

        mapWidthInput = EditorGUILayout.IntField("Width", mapWidthInput);
        mapHeightInput = EditorGUILayout.IntField("Height", mapHeightInput);

        if (GUILayout.Button("Resize Map"))
        {
            ResizeLocalMap(mapWidthInput, mapHeightInput);
        }
    }

    private void ResizeLocalMap(int newWidth, int newHeight)
    {
        if (newWidth <= 0 || newHeight <= 0)
        {
            return;
        }

        char[,] newMap = new char[newWidth, newHeight];

        for (int x = 0; x < newWidth; x++)
        {
            for (int y = 0; y < newHeight; y++)
            {
                newMap[x, y] = '.';
            }
        }

        if (localMap != null)
        {
            int oldWidth = localMap.GetLength(0);
            int oldHeight = localMap.GetLength(1);

            int copyWidth = Mathf.Min(oldWidth, newWidth);
            int copyHeight = Mathf.Min(oldHeight, newHeight);

            for (int x = 0; x < copyWidth; x++)
            {
                for (int y = 0; y < copyHeight; y++)
                {
                    newMap[x, y] = localMap[x, y];
                }
            }
        }

        localMap = newMap;
        Repaint();
    }

    private void DrawImageImportPanel()
    {
        EditorGUILayout.Space();

        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.LabelField(
            "40x40 Image Import",
            EditorStyles.boldLabel
        );

        sourceMapImage =
            (Texture2D)EditorGUILayout.ObjectField(
                "Source PNG",
                sourceMapImage,
                typeof(Texture2D),
                false
            );

        importPalette =
            (MapImportPalette)EditorGUILayout.ObjectField(
                "Import Palette",
                importPalette,
                typeof(MapImportPalette),
                false
            );

        matchMode =
            (ColorMatchMode)EditorGUILayout.EnumPopup(
                "Match Mode",
                matchMode
            );

        if (matchMode == ColorMatchMode.Nearest)
        {
            colorTolerance = EditorGUILayout.Slider(
                "Color Tolerance",
                colorTolerance,
                0f,
                0.3f
            );
        }

        alphaCutoff = EditorGUILayout.IntSlider(
            "Alpha Cutoff",
            alphaCutoff,
            0,
            255
        );

        DrawSourceImageInformation();

        bool canImport =
            sourceMapImage != null &&
            importPalette != null;

        EditorGUI.BeginDisabledGroup(!canImport);

        if (GUILayout.Button(
            "Import To Preview",
            GUILayout.Height(30)))
        {
            ImportImageToLocalMap();
        }

        EditorGUI.EndDisabledGroup();

        DrawLastConversionStatistics();

        EditorGUILayout.EndVertical();
    }

    private void DrawSourceImageInformation()
    {
        if (sourceMapImage == null)
        {
            EditorGUILayout.HelpBox(
                "Hãy chọn một PNG data-map 40x40.",
                MessageType.Info
            );

            return;
        }

        EditorGUILayout.LabelField(
            "Image Size",
            $"{sourceMapImage.width} x " +
            $"{sourceMapImage.height}"
        );

        if (sourceMapImage.width !=
                ImageToMapConverter.RequiredWidth ||
            sourceMapImage.height !=
                ImageToMapConverter.RequiredHeight)
        {
            EditorGUILayout.HelpBox(
                $"Ảnh phải có kích thước " +
                $"{ImageToMapConverter.RequiredWidth}x" +
                $"{ImageToMapConverter.RequiredHeight}.",
                MessageType.Error
            );
        }

        if (!sourceMapImage.isReadable)
        {
            EditorGUILayout.HelpBox(
                "Texture chưa bật Read/Write Enabled.",
                MessageType.Error
            );
        }
    }

    private void ImportImageToLocalMap()
    {
        bool converted =
            ImageToMapConverter.TryConvert(
                sourceMapImage,
                importPalette,
                matchMode,
                colorTolerance,
                (byte)Mathf.Clamp(
                    alphaCutoff,
                    0,
                    255
                ),
                out ImageToMapConversionResult result,
                out string errorMessage
            );

        if (!converted)
        {
            lastConversionResult = null;

            EditorUtility.DisplayDialog(
                "Image Import Failed",
                errorMessage,
                "OK"
            );

            Debug.LogError(
                $"Image import failed: {errorMessage}"
            );

            return;
        }

        lastConversionResult = result;
        localMap = result.map;

        mapWidthInput = result.width;
        mapHeightInput = result.height;

        mapPreviewScroll = Vector2.zero;

        Debug.Log(
            $"Imported image: " +
            $"{result.width}x{result.height}\n" +
            $"Colored cells: " +
            $"{result.coloredCellCount}\n" +
            $"Empty cells: " +
            $"{result.emptyCellCount}\n" +
            $"Unknown pixels: " +
            $"{result.unknownPixelCount}"
        );

        LogUnknownPixels(result);
        Repaint();
    }

    private void LogUnknownPixels(
    ImageToMapConversionResult result)
    {
        if (result == null ||
            !result.HasUnknownPixels)
        {
            return;
        }

        const int maximumLoggedPixels = 20;

        int logCount = Mathf.Min(
            result.unknownPixels.Count,
            maximumLoggedPixels
        );

        for (int i = 0; i < logCount; i++)
        {
            UnknownMapPixel unknown =
                result.unknownPixels[i];

            Debug.LogWarning(
                $"Unknown pixel {unknown}"
            );
        }

        if (result.unknownPixels.Count >
            maximumLoggedPixels)
        {
            Debug.LogWarning(
                $"Còn " +
                $"{result.unknownPixels.Count - maximumLoggedPixels} " +
                "pixel Unknown khác chưa được log."
            );
        }
    }

    private void DrawLastConversionStatistics()
    {
        if (lastConversionResult == null)
        {
            return;
        }

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Last Import",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(
            "Map Size",
            $"{lastConversionResult.width}x" +
            $"{lastConversionResult.height}"
        );

        EditorGUILayout.LabelField(
            "Colored Cells",
            lastConversionResult
                .coloredCellCount
                .ToString()
        );

        EditorGUILayout.LabelField(
            "Empty Cells",
            lastConversionResult
                .emptyCellCount
                .ToString()
        );

        EditorGUILayout.LabelField(
            "Unknown Pixels",
            lastConversionResult
                .unknownPixelCount
                .ToString()
        );

        int processedCells =
            lastConversionResult.coloredCellCount +
            lastConversionResult.emptyCellCount +
            lastConversionResult.unknownPixelCount;

        EditorGUILayout.LabelField(
            "Processed",
            $"{processedCells}/" +
            $"{lastConversionResult.TotalCellCount}"
        );
    }
    private void LoadMapFromPattern()
    {
        if (string.IsNullOrWhiteSpace(currentLevel.mapPattern))
        {
            localMap = new char[1, 1];
            localMap[0, 0] = '.';
            return;
        }

        string[] rawLines = currentLevel.mapPattern.Split('\n');
        List<string> lines = new List<string>();

        foreach (string rawLine in rawLines)
        {
            string line = rawLine.Trim();
            if (!string.IsNullOrEmpty(line))
            {
                lines.Add(line);
            }
        }

        int patternHeight = lines.Count;
        int patternWidth = 0;

        foreach (string line in lines)
        {
            if (line.Length > patternWidth)
            {
                patternWidth = line.Length;
            }
        }

        localMap = new char[patternWidth, patternHeight];

        for (int x = 0; x < patternWidth; x++)
        {
            for (int y = 0; y < patternHeight; y++)
            {
                localMap[x, y] = '.';
            }
        }

        for (int row = 0; row < patternHeight; row++)
        {
            string line = lines[row];
            int y = patternHeight - 1 - row;

            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];

                if (MapColorTokenUtility.TryGetColorFromToken(c, out AntColor color))
                {
                    localMap[x, y] = MapColorTokenUtility.GetTokenFromColor(color);
                }
                else
                {
                    localMap[x, y] = '.';
                }
            }
        }
    }


 

    private int CountUnknownPixels()
    {
        if (localMap == null)
        {
            return 0;
        }

        int count = 0;
        int width = localMap.GetLength(0);
        int height = localMap.GetLength(1);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (localMap[x, y] ==
                    ImageToMapConverter.UnknownToken)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        if (GUILayout.Button("Load", EditorStyles.toolbarButton))
        {
            Debug.Log("Load clicked");
        }

        if (GUILayout.Button("Apply", EditorStyles.toolbarButton))
        {
            Debug.Log("Apply clicked");
            ApplyToLevelData();
        }

        if (GUILayout.Button("Generate", EditorStyles.toolbarButton))
        {
            if (currentLevel != null)
            {
                currentLevel.GenerateMapCellsFromPattern();
                EditorUtility.SetDirty(currentLevel);
                AssetDatabase.SaveAssets();
            }
        }

        if (GUILayout.Button("Validate", EditorStyles.toolbarButton))
        {
            Debug.Log("Validate clicked");
        }

        if (GUILayout.Button("New Level", EditorStyles.toolbarButton))
        {
            Debug.Log("New Level clicked");
        }

        GUILayout.FlexibleSpace();

        EditorGUILayout.EndHorizontal();
    }

    private void DrawBody()
    {
        EditorGUILayout.BeginHorizontal();

        DrawLevelListPanel();
        DrawInspectorPanel();

        EditorGUILayout.EndHorizontal();
    }

    private void ApplyToLevelData()
    {
        if (!ValidateMapBeforeApply())
        {
            return;
        }

        Undo.RecordObject(
            currentLevel,
            "Apply Level Data"
        );

        string newMapPattern =
            BuildPatternFromLocalMap();

        if (string.IsNullOrWhiteSpace(newMapPattern))
        {
            EditorUtility.DisplayDialog(
                "Cannot Apply",
                "Không thể tạo mapPattern từ localMap.",
                "OK"
            );

            return;
        }

        currentLevel.mapPattern = newMapPattern;

        currentLevel.holeGridPosition = holePos;
        currentLevel.mapOriginGridPosition = mapOriginPos;

        currentLevel.waitingSlotGridPositions =
            new List<Vector2Int>(waitingSlots);

        currentLevel.queueLaneGridPositions =
            new List<Vector2Int>(queueSlots);

        CopyQueueCardsToCurrentLevel();

        // mapPattern vừa tạo → mapCells
        currentLevel.GenerateMapCellsFromPattern();

        EditorUtility.SetDirty(currentLevel);
        AssetDatabase.SaveAssets();

        Debug.Log(
            $"{currentLevel.name} applied successfully.\n" +
            $"Pattern size: " +
            $"{localMap.GetLength(0)}x" +
            $"{localMap.GetLength(1)}\n" +
            $"Map cells: {currentLevel.mapCells.Count}",
            currentLevel
        );
    }

    private void CopyQueueCardsToCurrentLevel()
    {
        currentLevel.queueCards =
            new List<QueueCardData>();

        for (int i = 0;
             i < localQueueCards.Count;
             i++)
        {
            QueueCardData source =
                localQueueCards[i];

            if (source == null)
            {
                continue;
            }

            QueueCardData copy =
                new QueueCardData
                {
                    color = source.color,
                    antCount = source.antCount,
                    laneIndex = source.laneIndex
                };

            currentLevel.queueCards.Add(copy);
        }
    }

    private string BuildPatternFromLocalMap()
    {
        if (localMap == null)
        {
            return string.Empty;
        }

        int width = localMap.GetLength(0);
        int height = localMap.GetLength(1);

        List<string> lines = new List<string>();

        for (int y = height - 1; y >= 0; y--)
        {
            char[] rowChars = new char[width];

            for (int x = 0; x < width; x++)
            {
                char c = localMap[x, y];

                if (MapColorTokenUtility.TryGetColorFromToken(c, out AntColor color))
                {
                    rowChars[x] = MapColorTokenUtility.GetTokenFromColor(color);
                }
                else
                {
                    rowChars[x] = '.';
                }
            }

            lines.Add(new string(rowChars));
        }

        return string.Join("\n", lines);
    }

    private void DrawLevelListPanel()
    {
        EditorGUILayout.BeginVertical(GUILayout.Width(250));

        EditorGUILayout.LabelField("Levels", EditorStyles.boldLabel);

        leftScroll = EditorGUILayout.BeginScrollView(leftScroll);

        for (int i = 0; i < levels.Count; i++)
        {
            LevelData level = levels[i];
            bool isSelected = currentLevel == level;

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.alignment = TextAnchor.MiddleLeft;

            if (isSelected)
            {
                Color oldColor = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.3f, 0.6f, 1f);
                if (GUILayout.Button(level.name, buttonStyle, GUILayout.Height(28)))
                {
                    selectedLevelIndex = i;
                    currentLevel = levels[i];
                    LoadFromLevelData();
                }
                GUI.backgroundColor = oldColor;
            }
            else
            {
                if (GUILayout.Button(level.name, buttonStyle, GUILayout.Height(28)))
                {
                    selectedLevelIndex = i;
                    currentLevel = levels[i];
                    LoadFromLevelData();
                }
            }
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();
    }

    private void DrawInspectorPanel()
    {
        EditorGUILayout.BeginVertical();

        rightScroll = EditorGUILayout.BeginScrollView(rightScroll);

        EditorGUILayout.LabelField("Current Level", EditorStyles.boldLabel);

        LevelData newLevel = (LevelData)EditorGUILayout.ObjectField(
            "Level Data",
            currentLevel,
            typeof(LevelData),
            false
        );

        if (newLevel != currentLevel)
        {
            currentLevel = newLevel;
            LoadFromLevelData();
        }
        EditorGUILayout.LabelField("Map Preview", EditorStyles.boldLabel);
        DrawImageImportPanel();
        DrawMapSizePanel();
        DrawMapGrid();

        if (currentLevel == null)
        {
            EditorGUILayout.HelpBox("Select a LevelData from the list or object field.", MessageType.Info);
        }
        else
        {
            EditorGUILayout.LabelField("Selected Level", currentLevel.name, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Grid Width", currentLevel.gridWidth.ToString());
            EditorGUILayout.LabelField("Grid Height", currentLevel.gridHeight.ToString());
            EditorGUILayout.LabelField("Cell Size", currentLevel.cellSize.ToString());
            EditorGUILayout.LabelField("Map Origin", currentLevel.mapOriginGridPosition.ToString());
            EditorGUILayout.LabelField("Hole", currentLevel.holeGridPosition.ToString());

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Editor Cache", EditorStyles.boldLabel);

            if (localMap != null)
            {
                EditorGUILayout.LabelField("Local Map Width", localMap.GetLength(0).ToString());
                EditorGUILayout.LabelField("Local Map Height", localMap.GetLength(1).ToString());
            }

            EditorGUILayout.LabelField("Hole Cache", holePos.ToString());
            EditorGUILayout.LabelField("Waiting Cache Count", waitingSlots.Count.ToString());
            EditorGUILayout.LabelField("Queue Cache Count", queueSlots.Count.ToString());
            DrawEditToolsPanel();
            DrawLayoutPanel();
            DrawQueueCardsPanel();
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

    }

    private void DrawMapGrid()
    {
        if (localMap == null)
        {
            EditorGUILayout.HelpBox(
                "Chưa có map để preview. " +
                "Hãy chọn PNG và bấm Import To Preview.",
                MessageType.Info
            );

            return;
        }

        int width = localMap.GetLength(0);
        int height = localMap.GetLength(1);

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField(
            $"Map Preview: {width}x{height}",
            EditorStyles.boldLabel
        );

        GUILayout.FlexibleSpace();

        EditorGUILayout.LabelField(
            $"Cells: {width * height}",
            GUILayout.Width(90)
        );

        EditorGUILayout.EndHorizontal();

        previewCellSize = EditorGUILayout.Slider(
            "Cell Size",
            previewCellSize,
            14f,
            32f
        );

        int unknownCount = CountUnknownPixels();

        if (unknownCount > 0)
        {
            EditorGUILayout.HelpBox(
                $"Map còn {unknownCount} pixel Unknown. " +
                "Hãy sửa các ô màu magenta có dấu ?.",
                MessageType.Warning
            );
        }

        float contentWidth =
            width * (previewCellSize + 2f) + 20f;

        float contentHeight =
            height * (previewCellSize + 2f) + 20f;

        mapPreviewScroll = EditorGUILayout.BeginScrollView(
            mapPreviewScroll,
            true,
            true,
            GUILayout.Height(Mathf.Min(contentHeight + 20f, 600f))
        );

        EditorGUILayout.BeginVertical(
            GUILayout.Width(contentWidth)
        );

        for (int y = height - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < width; x++)
            {
                char token = localMap[x, y];
                Color backgroundColor = GetCellColor(token);
                string label = GetCellLabel(x, y);

                GUIStyle cellStyle =
                    CreateMapCellStyle(backgroundColor);

                Color previousBackgroundColor =
                    GUI.backgroundColor;

                GUI.backgroundColor = backgroundColor;

                if (GUILayout.Button(
                    label,
                    cellStyle,
                    GUILayout.Width(previewCellSize),
                    GUILayout.Height(previewCellSize)))
                {
                    HandleGridClick(x, y);
                }

                GUI.backgroundColor =
                    previousBackgroundColor;
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndScrollView();
    }

    private bool ValidateMapBeforeApply()
    {
        if (currentLevel == null)
        {
            EditorUtility.DisplayDialog(
                "Cannot Apply",
                "Hãy chọn một LevelData trước.",
                "OK"
            );

            return false;
        }

        if (localMap == null)
        {
            EditorUtility.DisplayDialog(
                "Cannot Apply",
                "Chưa có dữ liệu map để lưu.",
                "OK"
            );

            return false;
        }

        int unknownCount = CountUnknownPixels();

        if (unknownCount > 0)
        {
            EditorUtility.DisplayDialog(
                "Cannot Apply",
                $"Map còn {unknownCount} pixel Unknown.\n\n" +
                "Hãy sửa các ô magenta có dấu ? trước khi Apply.",
                "OK"
            );

            return false;
        }

        return true;
    }

    private GUIStyle CreateMapCellStyle(
    Color backgroundColor)
    {
        GUIStyle style = new GUIStyle(GUI.skin.button);

        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = previewCellSize >= 20f ? 10 : 8;
        style.fontStyle = FontStyle.Bold;
        style.padding = new RectOffset(0, 0, 0, 0);
        style.margin = new RectOffset(1, 1, 1, 1);

        Color textColor =
            GetContrastingTextColor(backgroundColor);

        style.normal.textColor = textColor;
        style.hover.textColor = textColor;
        style.active.textColor = textColor;
        style.focused.textColor = textColor;

        return style;
    }

    private string GetCellLabel(int x, int y)
    {
        Vector2Int worldGridPosition =
            new Vector2Int(x, y) + mapOriginPos;

        if (worldGridPosition == holePos)
        {
            return "H";
        }

        for (int i = 0; i < waitingSlots.Count; i++)
        {
            if (waitingSlots[i] == worldGridPosition)
            {
                return "W" + i;
            }
        }

        for (int i = 0; i < queueSlots.Count; i++)
        {
            if (queueSlots[i] == worldGridPosition)
            {
                return "Q" + i;
            }
        }

        char token = localMap[x, y];

        if (token == ImageToMapConverter.EmptyToken)
        {
            return string.Empty;
        }

        return token.ToString();
    }

    private Color GetContrastingTextColor(Color backgroundColor)
    {
        float luminance =
            backgroundColor.r * 0.299f +
            backgroundColor.g * 0.587f +
            backgroundColor.b * 0.114f;

        return luminance > 0.6f
            ? Color.black
            : Color.white;
    }

    private void HandleGridClick(int x, int y)
    {
        Vector2Int worldGridPosition =
            new Vector2Int(x, y) + mapOriginPos;

        switch (currentMode)
        {
            case EditMode.PaintMap:
                localMap[x, y] = BrushToToken(currentBrush);
                break;

            case EditMode.EditHole:
                holePos = worldGridPosition;
                break;

            case EditMode.EditWaitingSlot:
                if (selectedWaitingIndex >= 0 &&
                    selectedWaitingIndex < waitingSlots.Count)
                {
                    waitingSlots[selectedWaitingIndex] =
                        worldGridPosition;
                }

                break;

            case EditMode.EditQueueLane:
                if (selectedQueueIndex >= 0 &&
                    selectedQueueIndex < queueSlots.Count)
                {
                    queueSlots[selectedQueueIndex] =
                        worldGridPosition;
                }

                break;
        }

        Repaint();
    }

    private char BrushToToken(BrushType brush)
    {
        switch (brush)
        {
            case BrushType.Red:
                return 'R';

            case BrushType.White:
                return 'W';

            case BrushType.Pink:
                return 'P';

            case BrushType.Blue:
                return 'B';

            case BrushType.Yellow:
                return 'Y';

            case BrushType.Green:
                return 'G';

            case BrushType.Purple:
                return 'U';

            case BrushType.Cyan:
                return 'C';

            case BrushType.DarkBlue:
                return 'D';

            case BrushType.Orange:
                return 'O';

            case BrushType.Brown:
                return 'N';

            case BrushType.Gray:
                return 'A';

            case BrushType.Black:
                return 'K';

            case BrushType.Beige:
                return 'E';

            case BrushType.Empty:
            default:
                return '.';
        }
    }

    private void DrawLayoutPanel()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Layout Edit", EditorStyles.boldLabel);

        mapOriginPos = EditorGUILayout.Vector2IntField("Map Origin", mapOriginPos);
        holePos = EditorGUILayout.Vector2IntField("Hole", holePos);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Waiting Slots", EditorStyles.boldLabel);
        for (int i = 0; i < waitingSlots.Count; i++)
        {
            waitingSlots[i] = EditorGUILayout.Vector2IntField("Slot " + i, waitingSlots[i]);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Queue Lanes", EditorStyles.boldLabel);
        for (int i = 0; i < queueSlots.Count; i++)
        {
            queueSlots[i] = EditorGUILayout.Vector2IntField("Lane " + i, queueSlots[i]);
        }
    }

    private Color GetCellColor(char token)
    {
        if (token == ImageToMapConverter.UnknownToken)
        {
            return new Color32(255, 0, 255, 255);
        }

        if (token == ImageToMapConverter.EmptyToken)
        {
            return new Color32(45, 45, 45, 255);
        }

        if (MapColorTokenUtility.TryGetColorFromToken(
            token,
            out AntColor color))
        {
            return MapColorTokenUtility.GetDisplayColor(color);
        }

        return new Color32(255, 0, 255, 255);
    }
}
