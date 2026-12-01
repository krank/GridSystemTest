using System.Numerics;

namespace CoordinateTransformers;

public class OffsetTransform : ICoordinateTransform
{
  public Vector2 Offset { get; set; }

  public Vector2 Apply(Vector2 original)
  {
    return original += Offset;
  }

  public Vector2 Reverse(Vector2 original)
  {
    return original -= Offset;
  }
}
