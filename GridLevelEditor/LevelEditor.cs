using GridSystem;
using WeightedGraph;
using Raylib_cs;
using System.Numerics;
using System.Diagnostics;
using RaylibExt;
using GridRenderer;
using GGC = GridGraphConverter;
using GridLevelEditor.States;
using Wacton.Unicolour;

namespace GridLevelEditor;

public class LevelEditor
{
  enum State { Walls, Tiles }

  private bool _enabled = false;

  public bool Enabled
  {
    get => _enabled;
    set
    {
      _enabled = value;
      if (_enabled) GridRenderer.DrawLevelExtras += DrawGraph;
      else GridRenderer.DrawLevelExtras -= DrawGraph;
    }
  }

  private readonly LevelEditorData levelEditorData;

  public bool Dirty { get; set; } = false;

  public Grid Grid
  {
    get; set
    {
      field = value;
      _graph = GGC.GridGraphConverter.ConvertGridToGraph(value);
    }
  }
  private WeightedGraph<GridTile>? _graph;
  public GridRendererRaylib GridRenderer { get; private set; }
  private readonly TileRenderer _tileRenderer;
  public HoverRenderer HoverRenderer { get; private set; }

  public bool DisplayGraph { get; private set; } = false;

  public Vector2 MousePosition { get; private set; }

  private readonly Dictionary<State, LevelEditorState> _states;

  public HashSet<GridTile> SelectedTiles { get; } = [];

  public GridColorTheme ThemeMarked { get; private set; } = new()
  {
    LevelMesh = new(ColourSpace.Rgb255, 0, 0, 0, 0),
    Wall = new(ColourSpace.Rgb255, 0, 0, 0, 0),
    Tile = new(ColourSpace.Rgb255, 255, 0, 0, .4)
  };

  public LevelEditorState CurrentState
  {
    private get;
    set
    {
      field?.ExitState();
      field = value;
      field.EnterState();
    }
  }

  public LevelEditor(Grid grid, GridRendererRaylib gridRenderer, HoverRenderer hoverRenderer)
  {
    Grid = grid;
    GridRenderer = gridRenderer;
    _tileRenderer = GridRenderer.TileRenderer;
    HoverRenderer = hoverRenderer;

    levelEditorData = new(this);

    // Initialize states
    _states = new()
    {
      {State.Walls, new LevelEditorWallState(this)},
      {State.Tiles, new LevelEditorTilesState(this)}
    };

    CurrentState = _states[State.Tiles];
  }

  public void Update(Vector2 mPos)
  {
    if (!Enabled) return;

    MousePosition = mPos;

    if (HoverRenderer.HoveredTile != null) CurrentState.HandleHoveredTile();

    CurrentState.HandleMouseClicks(
      Raylib.IsMouseButtonPressed(MouseButton.Left),
      Raylib.IsMouseButtonPressed(MouseButton.Right)
    );

    CurrentState.HandleKeys();

    if (Raylib.IsKeyDown(KeyboardKey.LeftControl))
    {
      if (Raylib.IsKeyPressed(KeyboardKey.S)) levelEditorData.SaveToFile();
      if (Raylib.IsKeyPressed(KeyboardKey.L)) levelEditorData.LoadFromFile();
      if (Raylib.IsKeyPressed(KeyboardKey.N)) ClearGrid();
      if (Raylib.IsKeyPressed(KeyboardKey.W)) CurrentState = _states[State.Walls];
      if (Raylib.IsKeyPressed(KeyboardKey.T)) CurrentState = _states[State.Tiles];
    }

    if (Raylib.IsKeyPressed(KeyboardKey.Tab)) DisplayGraph = !DisplayGraph;

    if (Dirty) _graph = GGC.GridGraphConverter.ConvertGridToGraph(Grid);
  }

  private void ClearGrid()
  {
    Grid = Grid != null ?
      new(Grid.Width, Grid.Height, Grid.Levels.Length) :
      new(10, 10, 0);

    Debug.Print("Cleared");
  }

  public void DrawUI()
  {
    if (!Enabled) return;
    Raylib.DrawText("Edit mode on", 10, 0, Raylib.GetFontDefault().BaseSize * 3, Color.Black);
    Raylib.DrawText($"{CurrentState.Name}", 10, 40, Raylib.GetFontDefault().BaseSize * 3, Color.Gray);
    CurrentState.DrawUI();
  }

  public void Draw()
  {
    if (!Enabled) return;

    CurrentState.Draw();
  }

  // TODO: Separate "selection" mechanic into its own module
  public void DrawSelected(GridLevel level)
  {
    foreach (GridTile tile in SelectedTiles)
    {
      if (tile.GridLevel != level) continue;
      _tileRenderer.DrawTile(tile, ThemeMarked, alwaysDrawFloor: true);
    }
  }

  private void DrawGraph(GridLevel level) // TODO: Separate graph drawing into its own module
  {
    if (!DisplayGraph || _graph == null) return;

    List<WeightedEdge<GridTile>> edges = _graph.GetAllEdges();

    foreach (WeightedEdge<GridTile> edge in edges)
    {
      if (edge.From.Value.GridLevel == null) continue;
      if (edge.To.Value.GridLevel == null) continue;

      if (edge.From.Value.GridLevel != level
        && edge.To.Value.GridLevel != level
      )
      {
        continue;
      }

      (int x, int y, int level)[] coords = [
        (edge.From.Value.X, edge.From.Value.Y, edge.From.Value.GridLevel.LevelNum),
        (edge.To.Value.X, edge.To.Value.Y, edge.To.Value.GridLevel.LevelNum)
      ];

      GridRenderer.DrawLine(coords, Color.Blue, 3, (from, to, thickness, color) =>
      {
        Lines.DrawArrow([from, to], thickness, color, legLength: 5);
        Lines.DrawLineLabel(from, to, Color.Black, edge.Weight + "", Raylib.GetFontDefault().BaseSize);
      }, 15);
    }
  }
}
