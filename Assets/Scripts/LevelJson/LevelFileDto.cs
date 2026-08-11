using System;
using System.Collections.Generic;

[Serializable]
public class LevelFileDto
{
    public int schemaVersion;
    public string levelId;
    public int order;

    public LevelGridDto grid;
    public LevelMapDto map;
    public LevelLayoutDto layout;
    public LevelQueueDto queue;
}

[Serializable]
public class LevelGridDto
{
    public int width;
    public int height;
    public float cellSize;
}

[Serializable]
public class GridPositionDto
{
    public int x;
    public int y;
}

[Serializable]
public class LevelMapDto
{
    public GridPositionDto origin;
    public List<string> rowsTopToBottom;
}

[Serializable]
public class LevelLayoutDto
{
    public GridPositionDto hole;
    public List<GridPositionDto> waitingSlots;
}

[Serializable]
public class LevelQueueDto
{
    public int visibleCardsPerLane;
    public bool onlyFrontCardClickable;
    public List<QueueLaneDto> lanes;
}

[Serializable]
public class QueueLaneDto
{
    public int id;
    public GridPositionDto position;
    public List<QueueCardDto> cards;
}

[Serializable]
public class QueueCardDto
{
    public string color;
    public int antCount;
}