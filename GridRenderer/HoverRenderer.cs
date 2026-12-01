using System.Numerics;
using GridSystem;
using Wacton.Unicolour;

namespace GridRenderer;

// TODO: Make master "RendererSubsystem" class? Constructor, gridrenderer-reference, enable/disable?
public class HoverRenderer
{
  private readonly GridRendererRaylib _gridRenderer;

  public HoverRenderer(GridRendererRaylib gridRenderer)
  {
    _gridRenderer = gridRenderer;
    _gridRenderer.DrawLevelExtras += Draw;
  }

  public bool Enabled { get; set; } = true;

  public GridTile? HoveredTile { get; private set; }

  public GridColorTheme ThemeHovered { get; private set; } = new()
  {
    LevelMesh = new(ColourSpace.Rgb255, 0, 0),
    Wall = new(ColourSpace.Rgb255, 0, 0),
    Tile = new(ColourSpace.Rgb255, 0, 0, 255, .2)
  };

  public void Update(Vector2 mousePosition)
  {
    if (!Enabled) return;
    HoveredTile = _gridRenderer.GetTileFromScreenPoint(mousePosition);
  }

  public void Draw(GridLevel level)
  {
    if (!Enabled
      || HoveredTile == null
      || HoveredTile.GridLevel != level) return;

    _gridRenderer.TileRenderer.DrawTile(HoveredTile, ThemeHovered, alwaysDrawFloor: true);
  }
}
