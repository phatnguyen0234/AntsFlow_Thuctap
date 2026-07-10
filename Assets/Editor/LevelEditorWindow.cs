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
        Purple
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


    private bool IsMapToken(char c)
    {
        switch (c)
        {
            case 'R': 
                return true;

            case 'W': 
                return true;

            case 'P': 
                return true;

            case 'B': 
                return true;

            case 'Y': 
                return true;

            case 'G': 
                return true;

            case 'U': // Purple
                return true;

            default:
                return false;
        }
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
        if (currentLevel == null)
        {
            return;
        }

        currentLevel.mapPattern = BuildPatternFromLocalMap();
        currentLevel.holeGridPosition = holePos;
        currentLevel.mapOriginGridPosition = mapOriginPos;

        currentLevel.waitingSlotGridPositions = new List<Vector2Int>(waitingSlots);
        currentLevel.queueLaneGridPositions = new List<Vector2Int>(queueSlots);

        currentLevel.queueCards = new List<QueueCardData>();

        for (int i = 0; i < localQueueCards.Count; i++)
        {
            QueueCardData source = localQueueCards[i];

            QueueCardData copy = new QueueCardData();
            copy.color = source.color;
            copy.antCount = source.antCount;
            copy.laneIndex = source.laneIndex;

            currentLevel.queueCards.Add(copy);
        }

        EditorUtility.SetDirty(currentLevel);
        AssetDatabase.SaveAssets();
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
            EditorGUILayout.HelpBox("Local map is null.", MessageType.Info);
            return;
        }

        int width = localMap.GetLength(0);
        int height = localMap.GetLength(1);
        float cellSize = 24f;

        for (int y = height - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < width; x++)
            {
                char cell = localMap[x, y];

                GUIStyle cellStyle = new GUIStyle(GUI.skin.button);
                cellStyle.normal.textColor = Color.white;
                cellStyle.alignment = TextAnchor.MiddleCenter;

                Color oldColor = GUI.backgroundColor;
                GUI.backgroundColor = GetCellColor(cell);

                string label = GetCellLabel(x, y);

                if (GUILayout.Button(label, cellStyle, GUILayout.Width(28), GUILayout.Height(28)))
                {
                    HandleGridClick(x, y);
                }

                GUI.backgroundColor = oldColor;
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    private string GetCellLabel(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y) + mapOriginPos;

        if (pos == holePos)
            return "H";

        for (int i = 0; i < waitingSlots.Count; i++)
        {
            if (waitingSlots[i] == pos)
                return "W" + i;
        }

        for (int i = 0; i < queueSlots.Count; i++)
        {
            if (queueSlots[i] == pos)
                return "Q" + i;
        }

        return localMap[x, y] == '.' ? "" : localMap[x, y].ToString();
    }

    private void HandleGridClick(int x, int y)
    {
        switch (currentMode)
        {
            case EditMode.PaintMap:
                localMap[x, y] = BrushToToken(currentBrush);
                break;

            case EditMode.EditHole:
                holePos = new Vector2Int(x, y);
                break;

            case EditMode.EditWaitingSlot:
                if (selectedWaitingIndex >= 0 && selectedWaitingIndex < waitingSlots.Count)
                {
                    waitingSlots[selectedWaitingIndex] = new Vector2Int(x, y);
                }
                break;

            case EditMode.EditQueueLane:
                if (selectedQueueIndex >= 0 && selectedQueueIndex < queueSlots.Count)
                {
                    queueSlots[selectedQueueIndex] = new Vector2Int(x, y);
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

    private Color GetCellColor(char c)
    {
        if (MapColorTokenUtility.TryGetColorFromToken(c, out AntColor color))
        {
            return MapColorTokenUtility.GetDisplayColor(color);
        }

        return new UnityEngine.Color(0.2f, 0.2f, 0.2f);
    }
}
