using System.Collections.Generic;
using UnityEngine;

public class LevelDefinition
{
    public string levelId;
    public int order;

    public int gridWidth;
    public int gridHeight;
    public float cellSize;

    public Vector2Int mapOrigin;
    public Vector2Int hole;

    public List<Vector2Int> waitingSlots =
        new List<Vector2Int>();

    public List<Vector2Int> lanePositions =
        new List<Vector2Int>();

    public List<MapCellData> mapCells =
        new List<MapCellData>();

    public List<QueueCardData> queueCards =
        new List<QueueCardData>();

    public string mapPattern;
}