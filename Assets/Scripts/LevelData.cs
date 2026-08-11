using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Import Metadata")]
    public string levelId;
    public int levelOrder;
    public int gridWidth;
    public int gridHeight;
    public float cellSize;
    public Vector2Int holeGridPosition;
    public Vector2Int mapOriginGridPosition;
    public List<Vector2Int> waitingSlotGridPositions = new List<Vector2Int>();
    public List<Vector2Int> queueLaneGridPositions = new List<Vector2Int>();
    public List<QueueCardData> queueCards = new List<QueueCardData>();
    public List<MapCellData> mapCells = new List<MapCellData>();

    [TextArea(10, 30)]
    public string mapPattern;

    [ContextMenu("Generate Map Cells From Pattern")]
    public void GenerateMapCellsFromPattern()
    {
        mapCells.Clear();

        if (string.IsNullOrWhiteSpace(mapPattern))
            return;

        string[] rawLines = mapPattern.Split('\n');
        List<string> lines = new List<string>();

        foreach (string rawLine in rawLines)
        {
            string line = rawLine.Trim();
            if (!string.IsNullOrEmpty(line))
            {
                lines.Add(line);
            }
        }

        int lineCount = lines.Count;

        for (int row = 0; row < lineCount; row++)
        {
            string line = lines[row];

            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];
                if (!MapColorTokenUtility.TryGetColorFromToken(c, out AntColor color))
                {
                    continue;
                }

                int y = lineCount - 1 - row;

                mapCells.Add(new MapCellData
                {
                    x = x,
                    y = y,
                    color = color
                });
            }
        }
        Debug.Log(name + " generated mapCells count: " + mapCells.Count);
    }

    [ContextMenu("Validate Queue And Map Color Counts")]
    public void ValidateQueueAndMapColorCounts()
    {
        Dictionary<AntColor, int> queueCounts =
            new Dictionary<AntColor, int>();

        Dictionary<AntColor, int> mapCounts =
            new Dictionary<AntColor, int>();

        foreach (AntColor color in System.Enum.GetValues(typeof(AntColor)))
        {
            queueCounts[color] = 0;
            mapCounts[color] = 0;
        }

        foreach (QueueCardData card in queueCards)
        {
            if (card == null)
            {
                continue;
            }

            queueCounts[card.color] += card.antCount;
        }

        foreach (MapCellData cell in mapCells)
        {
            if (cell == null)
            {
                continue;
            }

            mapCounts[cell.color]++;
        }

        foreach (AntColor color in System.Enum.GetValues(typeof(AntColor)))
        {
            Debug.Log(
                $"{color}: Queue={queueCounts[color]}, " +
                $"Map={mapCounts[color]}, " +
                $"Match={queueCounts[color] == mapCounts[color]}"
            );
        }
    }
}