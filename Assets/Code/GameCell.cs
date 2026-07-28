using UnityEngine;

public class GameCell
{
    public static GameCell Instance;
    private GridEntity occupant = new GridEntity();
    private GameGrid.CellContent content = GameGrid.CellContent.Empty;

    public bool IsOccupied()
    {
        return content != GameGrid.CellContent.Empty;
    }
    public void UpdateContent(GameGrid.CellContent type)
    {
        content = type;
    }

    public GameGrid.CellContent GetContent()
    {
        return content;
    }
    public void SetEntity(TowerController tower)
    {
        occupant.SetObject(tower);
    }
}