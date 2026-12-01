using Raylib_cs;
using Wacton.Unicolour;

namespace GridRenderer;

public class ColorConverter
{
  public static Color ToRaylibColor(Unicolour unicolour)
  {
    Color c = new(
      Math.Clamp(unicolour.Rgb.Byte255.R, 0, 255),
      Math.Clamp(unicolour.Rgb.Byte255.G, 0, 255),
      Math.Clamp(unicolour.Rgb.Byte255.B, 0, 255),
      Math.Clamp(unicolour.Alpha.A255, 0, 255)
    );
    return c;
  }

  public static Unicolour ToUnicolour(Color color)
  {
    return new(ColourSpace.Rgb255, (
      Convert.ToDouble(color.R),
      Convert.ToDouble(color.G),
      Convert.ToDouble(color.B),
      Convert.ToDouble(color.A) / 255
    ));
  }
}
