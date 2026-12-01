using System.Numerics;
using Raylib_cs;
using Wacton.Unicolour;

namespace GridRenderer;

public class LevelMeshRenderer(GridRendererRaylib gridRenderer)
{
  private readonly GridRendererRaylib _gridRenderer = gridRenderer;

  private readonly List<Vector2[]> _cacheBackgroundSpacingCorners = [];

  public void Recalculate()
  {
    // TODO: Add level awareness; different caches for each level

    // Get the corners of the bottom floor, and apply transformers
    Vector2[] corners = _gridRenderer.ApplyTransformers(_gridRenderer.GetCorners(0), 0);
    _cacheBackgroundSpacingCorners.Clear();

    // Offsets between tiles in screen-space;
    //  V: when gridspace Y moves 1, how much does screenspace move
    //  H: same but for X
    Vector2 tileOffsetV = _gridRenderer.Transformer.Apply(new Vector2(0, _gridRenderer.LayoutSettings.GridTileSize));
    Vector2 tileOffsetH = _gridRenderer.Transformer.Apply(new Vector2(_gridRenderer.LayoutSettings.GridTileSize, 0));

    Vector2 spacingOffsetV = _gridRenderer.Transformer.Apply(new Vector2(0, _gridRenderer.LayoutSettings.GridSpacingPx));
    Vector2 spacingOffsetH = _gridRenderer.Transformer.Apply(new Vector2(_gridRenderer.LayoutSettings.GridSpacingPx, 0));

    // Create corners for initial vertical & horizontal bar
    Vector2[] verticalBarCorners = [
      corners[0], corners[1],
      corners[1] + spacingOffsetV / 2, // Outer borders are half-thickness
      corners[0] + spacingOffsetV / 2
    ];

    Vector2[] horizontalBarCorners = [
      corners[3],
      corners[0],
      corners[0] + spacingOffsetH / 2,
      corners[3] + spacingOffsetH / 2,
    ];

    CalculateBars(verticalBarCorners, _gridRenderer.Grid.Height, tileOffsetV, spacingOffsetV);
    CalculateBars(horizontalBarCorners, _gridRenderer.Grid.Width, tileOffsetH, spacingOffsetH);
  }

  private void CalculateBars(Vector2[] corners, int numberOfTiles, Vector2 tileOffsetV, Vector2 spacingOffsetV)
  {
    // First bar; add before loop because bars = numberOfTiles + 1
    _cacheBackgroundSpacingCorners.Add([.. corners.Reverse()]);

    // Move the first two corners one half-spacing "up"/back
    // Because the rest of the bars are full-size
    for (int i = 0; i < 2; i++) corners[i] -= spacingOffsetV / 2;

    for (int y = 0; y < numberOfTiles; y++)
    {
      // Move all corners one step forward
      for (int i = 0; i < 4; i++) corners[i] += tileOffsetV + spacingOffsetV;

      // Decrease the distance between corners for the last line
      // Because the last bar needs to be half-size
      if (y == _gridRenderer.Grid.Height - 1)
      {
        for (int i = 2; i < 4; i++) corners[i] -= spacingOffsetV / 2;
      }

      _cacheBackgroundSpacingCorners.Add([.. corners.Reverse()]);
    }
  }

  public void Draw(Unicolour color, int levelNum)
  {
    color = ColorUtil.AdjustBrightness(color, 1 + 1 + _gridRenderer.FloorColorLevelDifference * levelNum);
    List<Vector2[]> localCornerGroups = [.. _cacheBackgroundSpacingCorners];

    // Apply the right level offset to all corners of the local corner groups
    for (int i = 0; i < localCornerGroups.Count; i++)
    {
      localCornerGroups[i] = _gridRenderer.LevelOffsetTransformer.Apply(localCornerGroups[i], levelNum);
    }

    // Draw all corner groups
    foreach (Vector2[] crn in localCornerGroups)
    {
      Raylib.DrawTriangleFan(crn, crn.Length, ColorConverter.ToRaylibColor(color));
    }
  }

}
