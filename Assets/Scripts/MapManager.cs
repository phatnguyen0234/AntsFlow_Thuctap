using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [SerializeField] private List<BlockCell> blockCells = new List<BlockCell>();
    [SerializeField] private Transform gridOrigin;
    [SerializeField] private Transform holeTarget;
    [SerializeField] private Transform[] waitingSlotPoints;
    [SerializeField] private Transform[] queueLaneRoots;
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    [SerializeField] private Transform blocksRoot;
    [SerializeField] private BlockCell blockCellPrefab;
    private GridNode[,] grid;
    [SerializeField] private int mapYOffset = 6;

    public void InitializeMap()
    {
        BuildGrid();
        AssignBlockCellsToGrid();
    
    }

    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(
            gridOrigin.position.x + x * cellSize,
            gridOrigin.position.y + y * cellSize,
            0f
        );
    }

    public GridNode WorldToGrid(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt((worldPosition.x - gridOrigin.position.x) / cellSize);
        int y = Mathf.RoundToInt((worldPosition.y - gridOrigin.position.y) / cellSize);
        if(!IsInsideGrid(x, y))
        {
            return null;
        }
        return grid[x, y];
    }

    private void SnapToGrid(Transform target, int x, int y)
    {
        if (target == null) return;
        target.position = GridToWorld(x, y);
    }

    public List<Vector3> ConvertPathToWorldPositions(List<GridNode> path)
    {
        List<Vector3> worldPath = new List<Vector3>();

        if (path == null || path.Count == 0)
            return worldPath;

        foreach (GridNode node in path)
        {
            if (node != null)
            {
                worldPath.Add(node.WorldPosition);
            }
        }

        return worldPath;
    }

    private void DebugGridOrigin()
    {
        Debug.Log("GridOrigin world = " + gridOrigin.position);

        Vector3 grid00World = GridToWorld(0, 0);
        Debug.Log("GridToWorld(0,0) = " + grid00World);

        GridNode originNode = WorldToGrid(gridOrigin.position);
        if (originNode == null)
        {
            Debug.Log("WorldToGrid(gridOrigin.position) = null");
        }
        else
        {
            Debug.Log("WorldToGrid(gridOrigin.position) = (" + originNode.X + ", " + originNode.Y + ")");
        }
    }
    private void DebugWorldToGrid()
    {
        if (waitingSlotPoints != null && waitingSlotPoints.Length > 0 && waitingSlotPoints[0] != null)
        {
            GridNode waitingNode = WorldToGrid(waitingSlotPoints[0].position);
            if (waitingNode != null)
            {
                Debug.Log("WaitingSlot_0 -> (" + waitingNode.X + ", " + waitingNode.Y + ")");
            }
            else
            {
                Debug.Log("WaitingSlot_0 -> null");
            }
        }

        if (holeTarget != null)
        {
            GridNode holeNode = WorldToGrid(holeTarget.position);
            if (holeNode != null)
            {
                Debug.Log("HoleTarget -> (" + holeNode.X + ", " + holeNode.Y + ")");
            }
            else
            {
                Debug.Log("HoleTarget -> null");
            }
        }

        if (blockCells != null && blockCells.Count > 0 && blockCells[0] != null)
        {
            GridNode blockNode = WorldToGrid(blockCells[0].transform.position);
            if (blockNode != null)
            {
                Debug.Log("BlockCell_0 -> (" + blockNode.X + ", " + blockNode.Y + ")");
            }
            else
            {
                Debug.Log("BlockCell_0 -> null");
            }
        }
    }

    private void DebugFindPath()
    {
        if (waitingSlotPoints == null || waitingSlotPoints.Length == 0 || waitingSlotPoints[0] == null)
        {
            Debug.Log("DebugFindPath: WaitingSlot_0 is missing.");
            return;
        }

        if (blockCells == null || blockCells.Count == 0 || blockCells[0] == null)
        {
            Debug.Log("DebugFindPath: BlockCell_0 is missing.");
            return;
        }

        List<GridNode> pathToBlock = FindPath(waitingSlotPoints[0].position, blockCells[0].transform.position);

        if (pathToBlock == null || pathToBlock.Count == 0)
        {
            Debug.Log("DebugFindPath: No path found from WaitingSlot_0 to BlockCell_0.");
            return;
        }

        Debug.Log("DebugFindPath: Path count = " + pathToBlock.Count);

        foreach (GridNode node in pathToBlock)
        {
            Debug.Log("Path node -> (" + node.X + ", " + node.Y + ")");
        }
    }

    public void BuildGrid()
    {
        grid = new GridNode[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPosition = GridToWorld(x, y);
                grid[x, y] = new GridNode(x, y, true, worldPosition, null);
            }
        }
    }

    public void ClearMap()
    {
        foreach (var cell in blockCells)
        {
            if (cell != null)
            {
                Destroy(cell.gameObject);
            }
        }

        blockCells.Clear();
    }

    public void BuildMap(LevelData levelData)
    {
        ClearMap();

        width = levelData.gridWidth;
        height = levelData.gridHeight;
        cellSize = levelData.cellSize;

        BuildGrid();

        foreach (var cellData in levelData.mapCells)
        {
            Vector3 worldPosition = GridToWorld(cellData.x + levelData.mapOriginGridPosition.x, cellData.y + levelData.mapOriginGridPosition.y);


            BlockCell blockCell = Instantiate(
                blockCellPrefab,
                worldPosition,
                Quaternion.identity,
                blocksRoot
            );

            blockCell.Setup(cellData.color);
            AddCell(blockCell);
        }

        AssignBlockCellsToGrid();
    }

    public bool HasAnyBlockCell()
    {
        for (int i = 0; i < blockCells.Count; i++)
        {
            BlockCell cell = blockCells[i];
            if (cell == null) continue;
            if (cell.IsTaken) continue;

            return true;
        }

        return false;
    }

    public bool HasAnyCellForColor(AntColor color)
    {
        for (int i = 0; i < blockCells.Count; i++)
        {
            BlockCell cell = blockCells[i];
            if (cell == null) continue;
            if (cell.IsTaken) continue;

            if (cell.Color == color)
            {
                return true;
            }
        }

        return false;
    }

    public void ApplyLayout(LevelData levelData)
    {
        if (holeTarget != null)
        {
            holeTarget.position = GridToWorld(levelData.holeGridPosition.x, levelData.holeGridPosition.y);
        }

        for (int i = 0; i < waitingSlotPoints.Length && i < levelData.waitingSlotGridPositions.Count; i++)
        {
            waitingSlotPoints[i].position = GridToWorld(
                levelData.waitingSlotGridPositions[i].x,
                levelData.waitingSlotGridPositions[i].y
            );
        }

        for (int i = 0; i < queueLaneRoots.Length && i < levelData.queueLaneGridPositions.Count; i++)
        {
            queueLaneRoots[i].position = GridToWorld(
                levelData.queueLaneGridPositions[i].x,
                levelData.queueLaneGridPositions[i].y
            );
        }
    }
    public List<GridNode> GetNeighbors(GridNode node)
    {
        List<GridNode> neighbors = new List<GridNode>();

        int upX = node.X;
        int upY = node.Y + 1;
        if (IsInsideGrid(upX, upY))
        {
            neighbors.Add(grid[upX, upY]);
        }

        int downX = node.X;
        int downY = node.Y - 1;
        if (IsInsideGrid(downX, downY))
        {
            neighbors.Add(grid[downX, downY]);
        }

        int leftX = node.X - 1;
        int leftY = node.Y;
        if (IsInsideGrid(leftX, leftY))
        {
            neighbors.Add(grid[leftX, leftY]);
        }

        int rightX = node.X + 1;
        int rightY = node.Y;
        if (IsInsideGrid(rightX, rightY))
        {
            neighbors.Add(grid[rightX, rightY]);
        }

        return neighbors;
    }
    public void AssignBlockCellsToGrid()
    {
        foreach (var cell in blockCells)
        {
            GridNode node = WorldToGrid(cell.transform.position);
            if (node != null)
            {
                grid[node.X, node.Y] = new GridNode(node.X, node.Y, false, node.WorldPosition, cell);
            }
        }
    }
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }
    public void AddCell(BlockCell cell)
    {
        if (cell == null) return;
        if (!blockCells.Contains(cell))
        {
            blockCells.Add(cell);
        }
    }

    public int GetDistance(GridNode a, GridNode b)
    {
        int dstX = Mathf.Abs(a.X - b.X);
        int dstY = Mathf.Abs(a.Y - b.Y);
        return (dstX + dstY) * 10;
    }

    public void RetracePath(GridNode startNode, GridNode endNode, List<GridNode> path)
    {
        GridNode currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }
        path.Add(startNode);
        path.Reverse();
    }

    public List<GridNode> FindPath(Vector3 startWorldPosition, Vector3 targetWorldPosition)
    {
        List<GridNode> path = new List<GridNode>();

        GridNode startNode = WorldToGrid(startWorldPosition);
        GridNode targetNode = WorldToGrid(targetWorldPosition);

        if (startNode == null || targetNode == null)
            return path;

        List<GridNode> openSet = new List<GridNode>();
        HashSet<GridNode> closedSet = new HashSet<GridNode>();

        startNode.SetGCost(0);
        startNode.SetHCost(GetDistance(startNode, targetNode));
        startNode.SetParent(null);

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            GridNode currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].Fcost < currentNode.Fcost ||
                    (openSet[i].Fcost == currentNode.Fcost && openSet[i].HCost < currentNode.HCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode, path);
                return path;
            }

            foreach (GridNode neighbor in GetNeighbors(currentNode))
            {
                if (neighbor == null || closedSet.Contains(neighbor))
                    continue;

                if (!neighbor.Walkable && neighbor != targetNode)
                    continue;

                int newMovementCostToNeighbor = currentNode.GCost + GetDistance(currentNode, neighbor);

                if (newMovementCostToNeighbor < neighbor.GCost || !openSet.Contains(neighbor))
                {
                    neighbor.SetGCost(newMovementCostToNeighbor);
                    neighbor.SetHCost(GetDistance(neighbor, targetNode));
                    neighbor.SetParent(currentNode);

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }
            }
        }

        return path;
    }
    public BlockCell ReserveNearestAvailableCell(AntColor color, Vector3 position)
    {
        BlockCell nearestCell = null;
        float nearestDistance = float.MaxValue;

        foreach (var cell in blockCells)
        {
            if (cell.CanBeTakenByColor(color))
            {
                float distance = Vector3.Distance(position, cell.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestCell = cell;
                }
            }
        }
        if (nearestCell != null)
        {
            nearestCell.Reserve();
            Debug.Log($"Reserved nearest available cell: {nearestCell.name} for color {color}");
        }
       // Debug.Log($"Reserved nearest available cell: {nearestCell.name} for color {color}");
        return nearestCell;
    }

    public List<BlockCell> GetAvailableCellsByColor(AntColor color)
    {
        List<BlockCell> result = new List<BlockCell>();

        foreach (var cell in blockCells)
        {
            if (cell == null) continue;

            if (cell.CanBeTakenByColor(color))
            {
                result.Add(cell);
            }
        }

        return result;
    }

    public List<BlockCell> ReserveCellsForSwarm(AntColor color, Vector3 origin, int count)
    {
        List<BlockCell> availableCells = GetAvailableCellsByColor(color);

        availableCells.Sort((a, b) =>
        {
            float distanceA = Vector3.Distance(origin, a.transform.position);
            float distanceB = Vector3.Distance(origin, b.transform.position);
            return distanceA.CompareTo(distanceB);
        });

        List<BlockCell> reservedCells = new List<BlockCell>();

        for (int i = 0; i < availableCells.Count && i < count; i++)
        {
            availableCells[i].Reserve();
            reservedCells.Add(availableCells[i]);
            Debug.Log("Reserve: " + availableCells[i].name);
        }

        return reservedCells;
    }

    public void ClearBlockCellNode(BlockCell cell)
    {
        if (cell == null) return;

        GridNode node = WorldToGrid(cell.transform.position);
        if (node == null) return;

        node.SetWalkable(true);
        node.SetBlockCell(null);

        Debug.Log($"Cleared node ({node.X}, {node.Y}) from {cell.name}");
    }

    public bool HasRemainingBlock()
    {
        foreach (var cell in blockCells)
        {
            if (cell.IsTaken) continue;
            return true;
        }
        return false;
    }
}
