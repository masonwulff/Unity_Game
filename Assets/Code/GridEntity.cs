using UnityEngine;
using System;
using System.Collections.Generic;
public class GridEntity
{
    private TowerController tower;
    private List<GameCell> cellsOccupied = new List<GameCell>();
    public void OccupyCell(GameCell cell)
    {
        cellsOccupied.Add(cell);
    }

    public void SetObject(TowerController towerToPlace)
    {
        tower = towerToPlace;
    }

    public void ClearOccupancy()
    {
        cellsOccupied.Clear();
    }
}