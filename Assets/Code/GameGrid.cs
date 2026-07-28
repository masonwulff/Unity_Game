using UnityEngine;
using System;
public class GameGrid : MonoBehaviour
{
    public static GameGrid Instance;

    public enum CellContent
    {
        Empty,
        Tower,
        Path,
        MapObject,
    }

    private void Awake()
    {
        Instance = this;
    }

    public int height = 1;
    public int width = 1;
    
    private GameCell[,] cells;
    private void Start()
    {
        cells = new GameCell[width, height];
    }

    public GameCell GetGameCell(int x, int y)
    {
        return cells[x, y];
    }
    
    public GameCell PosToCell(Vector2 pos, float worldLength, float worldHeight)
    {
        float cellSize = worldLength / width;
        
        int cellX = (int)Math.Floor(pos.x / cellSize);
        int cellY = (int)Math.Floor(pos.y / cellSize);

        return cells[cellX, cellY];
    }

    public Vector2 PosToIndices(Vector2 pos, float worldLength, float worldHeight)
    {
        float cellSize = worldLength * worldHeight / (width * height);
        
        int cellX = (int)Math.Ceiling(pos.x / cellSize);
        int cellY = (int)Math.Ceiling(pos.y / cellSize);

        return new Vector2(cellX, cellY);
    }

    public bool CanPlaceTower(Vector2 pos, float worldLength, float worldHeight, int cellWidth)
    {
        var targetPosition = PosToIndices(pos, worldLength, worldHeight);
        for (int x = (int)targetPosition.x; x < (int)targetPosition.x + cellWidth; x++)
        {
            for (int y = (int)targetPosition.y; y < (int)targetPosition.y + cellWidth; y++)
            {
                if (x >= width || y >= height || GetGameCell(x, y).IsOccupied())
                {
                    return false;
                }
            }
        }
        return true;
    }

    public bool PlaceTower(Vector2 pos, TowerController tower, float worldLength, float worldHeight)
    {
        int cellWidth = tower.cellWidth;
        if (CanPlaceTower(pos, worldLength, worldHeight, cellWidth))
        {
            var targetPosition = PosToIndices(pos, worldLength, worldHeight);
            for (int x = (int)targetPosition.x; x < (int)targetPosition.x + cellWidth; x++)
            {
                for (int y = (int)targetPosition.y; y < (int)targetPosition.y + cellWidth; y++)
                {
                    GetGameCell(x, y).UpdateContent(CellContent.Tower);
                    GetGameCell(x, y).SetEntity(tower);
                }
            }
            return true;
        } else
        {
            return false;
        }
    }


}