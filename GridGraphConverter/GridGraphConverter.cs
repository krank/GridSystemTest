using WeightedGraph;
using GridSystem;
using System.Diagnostics;
namespace GridGraphConverter;

public class GridGraphConverter
{
  public static WeightedGraph<GridTile> ConvertGridToGraph(Grid grid)
  {
    WeightedGraph<GridTile> graph = new();

    // Add all vertices
    foreach (GridLevel level in grid.Levels)
    {
      for (int y = 0; y < grid.Height; y++)
      {
        for (int x = 0; x < grid.Width; x++)
        {
          // Wrap each grid tile in a vertex
          graph.Vertices.Add(new(level.Get(x, y)));
        }
      }
    }

    // Go through all tiles, add edges where appropriate

    int floorSize = grid.Width * grid.Height;
    int index = 0;

    foreach (GridLevel level in grid.Levels)
    {
      for (int y = 0; y < grid.Height; y++)
      {
        for (int x = 0; x < grid.Width; x++)
        {
          Vertex<GridTile> thisVertex = graph.Vertices[index];
          GridTile tile = thisVertex.Value;

          // Go through all potential neighbors (8 directions)
          foreach ((int x, int y) offset in GridLevel.NeighborOffsets)
          {
            // Make sure there's no blocking walls in either (any) direction
            if (level.IsBlockedInDirection(tile, offset)) continue;

            // Find the target vertex
            int targetIndex = index + offset.x + offset.y * grid.Width;

            Vertex<GridTile> targetVertex = graph.Vertices[targetIndex];

            // TODO: Extract cost calculation to its own module
            int cost = offset.x == 0 || offset.y == 0 ? level.CostStraight : level.CostDiagonal;
            // TODO: We should be able to make this both ways at the same time, to save some iterations
            graph.AddEdge(thisVertex, targetVertex, cost);
          }

          // Check for floor
          if (!tile.HasFloor && tile.GridLevel.LevelNum > 0)
          {
            int targetIndex = index - floorSize; // straight below
            Vertex<GridTile> vertexBelow = graph.Vertices[targetIndex];
            // Down-edge
            graph.AddEdge(thisVertex, vertexBelow, vertexBelow.Value.GridLevel.CostDownTo);
            // Up-edge
            graph.AddEdge(vertexBelow, thisVertex, thisVertex.Value.GridLevel.CostUpTo);
          }

          index++;
        }
      }
    }

    return graph;
  }
}
