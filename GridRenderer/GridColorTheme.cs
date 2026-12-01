using Wacton.Unicolour;
namespace GridRenderer;

public class GridColorTheme
{
  public Unicolour LevelMesh { get; set; } = new(ColourSpace.Rgb255, 210, 210, 210);
  public Unicolour Wall { get; set; } = new(ColourSpace.Rgb255, 0, 0, 0);
  public Unicolour Tile { get; set; } = new(ColourSpace.Rgb255, 200, 200, 200);
  public Unicolour Text { get; set; } = new(ColourSpace.Rgb255, 0, 0, 0);
}
