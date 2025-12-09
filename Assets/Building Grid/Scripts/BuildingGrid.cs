using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BuildingGrid : MonoBehaviour
{
    [SerializeField] private int width;
    [SerializeField] private int height;

    [SerializeField] private BuildingSystem system;

    private BrickGridCell[,] grid;

    private void Awake()
    {
        system = FindAnyObjectByType<BuildingSystem>();
    }

    private void Start()
    {
        grid = new BrickGridCell[width, height];

        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                grid[x, y] = new();
            }
        }
    }

    public void SetBrick(Building brick, List<Vector3> allBrickPositions)
    {
        foreach (var p in allBrickPositions)
        {
            (int x, int y) = WorldToGridPosition(p);
            grid[x, y].SetBrick(brick);
        }
    }

    public bool CanPlaceBrick(List<Vector3> allBrickPositions)
    {
        foreach (var p in allBrickPositions)
        {
            (int x, int y) = WorldToGridPosition(p);

            if (x < 0 || x >= width || y < 0 || y >= height) return false;
            if (!grid[x, y].IsEmpty()) return false;
        }

        return true;
    }

    private (int x, int y) WorldToGridPosition(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition - transform.position).x / BuildingSystem.CellSize);
        int y = Mathf.FloorToInt((worldPosition - transform.position).z / BuildingSystem.CellSize);
        return (x, y);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        if (BuildingSystem.CellSize <= 0 || width <= 0 || height <= 0) return;
        Vector3 origin = transform.position;

        for (int x = 0; x <= width; x++)
        {
            Vector3 startPos = origin + new Vector3(x * BuildingSystem.CellSize, 0.01f, 0);
            Vector3 endPos = origin + new Vector3(x * BuildingSystem.CellSize, 0.01f, height * BuildingSystem.CellSize);
            Gizmos.DrawLine(startPos, endPos);
        }
        for (int y = 0; y <= height; y++)
        {
            Vector3 startPos = origin + new Vector3(0, 0.01f, y * BuildingSystem.CellSize);
            Vector3 endPos = origin + new Vector3(width * BuildingSystem.CellSize, 0.01f, y * BuildingSystem.CellSize);
            Gizmos.DrawLine(startPos, endPos);
        }
    }

    private void OnMouseEnter()
    {
        system.grid = this;
    }
}

public class BrickGridCell
{
    private Building brick;

    public void SetBrick(Building brick)
    {
        this.brick = brick;
    }

    public bool IsEmpty()
    {
        return brick == null;
    }
}
