using System;
using System.Collections.Generic;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public static partial class LINQExtensions
  {
    public static RgbColor Average(this IEnumerable<RgbColor> pixels)
    {
      long count = pixels?.Count() ?? 0;

      if (count == 0)
        throw new InvalidOperationException("Cannot compute average for a null or empty set.");
      else
      {
        long redSum = pixels.Sum((color) => (long)color.Red);
        long greenSum = pixels.Sum((color) => (long)color.Green);
        long blueSum = pixels.Sum((color) => (long)color.Blue);
        return new RgbColor(Convert.ToByte(redSum / count), Convert.ToByte(greenSum / count), Convert.ToByte(blueSum / count));
      }
    }
  }

  public struct RgbColor : IColor
  {
    public byte Red;
    public byte Green;
    public byte Blue;

    public System.Drawing.Color ToDrawingColor()
    {
      return System.Drawing.Color.FromArgb(Red, Green, Blue);
    }

    public static RgbColor Average(params RgbColor[] colors)
    {
      if (colors == null || colors.Length == 0)
        return default;
      else
      {
        long redSum = colors.Sum((color) => (long)color.Red);
        long greenSum = colors.Sum((color) => (long)color.Green);
        long blueSum = colors.Sum((color) => (long)color.Blue);
        return new RgbColor(Convert.ToByte(redSum / (long)colors.Length), Convert.ToByte(greenSum / (long)colors.Length), Convert.ToByte(blueSum / (long)colors.Length));
      }
    }

    public static RgbColor operator -(RgbColor color1, RgbColor color2)
    {
      return new RgbColor(Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Red) - Convert.ToInt32(color2.Red))), Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Green) - Convert.ToInt32(color2.Green))), Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Blue) - Convert.ToInt32(color2.Blue))));
    }

    public static bool operator ==(RgbColor color1, RgbColor color2)
    {
      return color1.Red == color2.Red && color1.Green == color2.Green && color1.Blue == color2.Blue;
    }

    public static bool operator !=(RgbColor color1, RgbColor color2)
    {
      return !(color1 == color2);
    }

    public override bool Equals(object obj)
    {
      return (obj.GetType() == GetType() && (this == (RgbColor)obj));
    }

    public override int GetHashCode()
    {
      return Red << 16 + Green << 8 + Blue;
    }

    public override string ToString()
    {
      return Red.ToString() + ", " + Green.ToString() + ", " + Blue.ToString();
    }

    public RgbColor(byte red, byte green, byte blue)
    {
      Red = red;
      Green = green;
      Blue = blue;
    }
  }
}