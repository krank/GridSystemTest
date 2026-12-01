using GridSystem;
using Raylib_cs;

namespace GridLevelEditor.States;

public class LevelEditorTilesState(LevelEditor levelEditor) : LevelEditorState(levelEditor, "Tile edit")
{
  public override void Draw() { }

  public override void DrawUI() { }

  public override void EnterState()
  {
    _levelEditor.GridRenderer.DrawLevelExtras += _levelEditor.DrawSelected;
  }

  public override void ExitState()
  {
    _levelEditor.GridRenderer.DrawLevelExtras -= _levelEditor.DrawSelected;
  }

  public override void HandleHoveredTile() { }

  public override void HandleKeys()
  {
    if (Raylib.IsKeyPressed(KeyboardKey.F))
    {
      foreach (GridTile tile in _levelEditor.SelectedTiles) tile.HasFloor = !tile.HasFloor;
      _levelEditor.SelectedTiles.Clear();
      _levelEditor.Dirty = true;
    }
    if (Raylib.IsKeyPressed(KeyboardKey.D))
    {
      _levelEditor.SelectedTiles.Clear();
    }
  }

  public override void HandleMouseClicks(bool left, bool right)
  {
    GridTile? hoveredTile = _levelEditor.HoverRenderer.HoveredTile;
    if (left && hoveredTile != null)
    {
      if (_levelEditor.SelectedTiles.Contains(hoveredTile))
      {
        _levelEditor.SelectedTiles.Remove(hoveredTile);
      }
      else
      {
        _levelEditor.SelectedTiles.Add(hoveredTile);
      }
    }
  }
}
