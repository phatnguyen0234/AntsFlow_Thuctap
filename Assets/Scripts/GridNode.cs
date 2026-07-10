using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridNode 
{
    private int x;
    private int y;
    private bool walkable;
    private Vector3 worldPosition;
    private BlockCell blockCell;
    private int gCost;
    private int hCost;
    private GridNode parent;
    public GridNode(int x, int y, bool walkable, Vector3 worldPosition, BlockCell blockCell)
    {
        this.x = x;
        this.y = y;
        this.walkable = walkable;
        this.worldPosition = worldPosition;
        this.blockCell = blockCell;
    }
    
    public int X { get { return x; } }
    public int Y { get { return y; } }
    public bool Walkable { get { return walkable; } }
    public Vector3 WorldPosition { get { return worldPosition; } }
    public BlockCell BlockCell { get { return blockCell; } }
    public int Fcost => gCost + hCost;
    public int GCost => gCost;
    public int HCost => hCost;
    public GridNode Parent => parent;

    public void SetGCost(int cost)
    {
        gCost = cost;
    }

    public void SetHCost(int cost)
    {
        hCost = cost;
    }

    public void SetParent(GridNode node)
    {
        parent = node;
    }

    public void SetWalkable(bool value)
    {
        walkable = value;
    }

    public void SetBlockCell(BlockCell cell)
    {
        blockCell = cell;
    }
}
