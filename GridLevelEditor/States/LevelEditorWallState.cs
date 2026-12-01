using System.Numerics;
using GridSystem;
using Raylib_cs;

namespace GridLevelEditor.States;
public class LevelEditorWallState(LevelEditor levelEditor) : LevelEditorState(levelEditor, "Wall edit")
{
  private Vector2[]? _hoveredTileCorners = null;

  Direction _localDirection;

  public override void Draw() { }

  public override void DrawUI() { }

  public void DrawHoveredWalls(GridLevel level)
  {
    GridTile? hoveredTile = _levelEditor.HoverRenderer.HoveredTile;

    if (hoveredTile == null) return;
    if (hoveredTile.GridLevel != level) return;

    bool[] walls = new bool[4];
    walls[(int)_localDirection] = true;
    if (_hoveredTileCorners != null)
    {
      // TODO: Get rid of specifying color as raylib format
      _levelEditor.GridRenderer.TileRenderer.DrawWalls(walls, _hoveredTileCorners, Color.Blue);
    }
  }

  public override void EnterState()
  {
    _levelEditor.GridRenderer.DrawLevelExtras += DrawHoveredWalls;
  }

  public override void ExitState()
  {
    _levelEditor.GridRenderer.DrawLevelExtras -= DrawHoveredWalls;
  }

  public override void HandleHoveredTile()
  {
    GridTile? hoveredTile = _levelEditor.HoverRenderer.HoveredTile;
    if (hoveredTile == null || hoveredTile.GridLevel == null) return;
    _hoveredTileCorners = _levelEditor.GridRenderer.LayoutSettings.GetTileCorners(hoveredTile);

    _hoveredTileCorners = _levelEditor.GridRenderer.ApplyTransformers(_hoveredTileCorners, hoveredTile.GridLevel.LevelNum);

    if (_hoveredTileCorners != null)
    {
      // Get raw (untransformed) center-coords
      Vector2 centerPxCoords = _levelEditor.GridRenderer.LayoutSettings.GetTileCenterPxCoords(
          (hoveredTile.X, hoveredTile.Y, 0)
        );
      // Untransform mouse position to get it into the same frame of reference
      Vector2 mPos = _levelEditor.GridRenderer.ReverseTransformers(_levelEditor.MousePosition, hoveredTile.GridLevel.LevelNum);

      _localDirection = _levelEditor.GridRenderer.GetLocalTileDirectionOfScreenPoint(
        centerPxCoords,
        mPos
      );
    }
  }

  public override void HandleKeys()
  {

  }

  public override void HandleMouseClicks(bool left, bool right)
  {
    GridTile? hoveredTile = _levelEditor.HoverRenderer.HoveredTile;
    if (hoveredTile == null) return;

    if (left)
    {
      hoveredTile?.Blocking[(int)_localDirection] = !hoveredTile.Blocking[(int)_localDirection];
      _levelEditor.Dirty = true;
    }
  }
}
