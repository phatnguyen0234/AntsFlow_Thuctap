using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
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
                    x = x + mapOriginGridPosition.x,
                    y = y + mapOriginGridPosition.y,
                    color = color
                });
            }
        }
        Debug.Log(name + " generated mapCells count: " + mapCells.Count);
    }

    [ContextMenu("Validate Queue And Map Color Counts")]
    public void ValidateQueueAndMapColorCounts()
    {
        int queueRed = 0;
        int queueWhite = 0;
        int queuePink = 0;

        int mapRed = 0;
        int mapWhite = 0;
        int mapPink = 0;

        foreach (var card in queueCards)
        {
            if (card == null) continue;

            switch (card.color)
            {
                case AntColor.Red:
                    queueRed += card.antCount;
                    break;

                case AntColor.White:
                    queueWhite += card.antCount;
                    break;

                case AntColor.Pink:
                    queuePink += card.antCount;
                    break;
            }
        }

        foreach (var cell in mapCells)
        {
            if (cell == null) continue;

            switch (cell.color)
            {
                case AntColor.Red:
                    mapRed++;
                    break;

                case AntColor.White:
                    mapWhite++;
                    break;

                case AntColor.Pink:
                    mapPink++;
                    break;
            }
        }

        Debug.Log("=== Queue Counts ===");
        Debug.Log("Red: " + queueRed);
        Debug.Log("White: " + queueWhite);
        Debug.Log("Pink: " + queuePink);

        Debug.Log("=== Map Counts ===");
        Debug.Log("Red: " + mapRed);
        Debug.Log("White: " + mapWhite);
        Debug.Log("Pink: " + mapPink);

        Debug.Log("=== Compare ===");
        Debug.Log("Red Match: " + (queueRed == mapRed));
        Debug.Log("White Match: " + (queueWhite == mapWhite));
        Debug.Log("Pink Match: " + (queuePink == mapPink));

        Debug.Log("Queue Total: " + (queueRed + queueWhite + queuePink));
        Debug.Log("Map Total: " + (mapRed + mapWhite + mapPink));
    }
}