using Wacton.Unicolour;

namespace GridRenderer;

public class ColorUtil
{
  public static Unicolour AdjustBrightness(Unicolour color, float mult)
  {
    Unicolour c = new(
      ColourSpace.Rgb255,
      Math.Clamp(color.Rgb.Byte255.R * mult, 0, 255),
      Math.Clamp(color.Rgb.Byte255.G * mult, 0, 255),
      Math.Clamp(color.Rgb.Byte255.B * mult, 0, 255),
      color.Alpha.A
    );
    return c;
  }
}
