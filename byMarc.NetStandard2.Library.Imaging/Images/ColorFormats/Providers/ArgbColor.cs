using System;
using System.Collections.Generic;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public static partial class LINQExtensions
  {
    public static ArgbColor Average(this IEnumerable<ArgbColor> pixels)
    {
      long count = pixels?.Count() ?? 0;

      if (count == 0)
        throw new InvalidOperationException("Cannot compute average for a null or empty set.");
      else
      {
        long alphaSum = pixels.Sum((color) => (long)color.Alpha);
        long redSum = pixels.Sum((color) => (long)color.Red);
        long greenSum = pixels.Sum((color) => (long)color.Green);
        long blueSum = pixels.Sum((color) => (long)color.Blue);
        return new ArgbColor(Convert.ToByte(alphaSum / count), Convert.ToByte(redSum / count), Convert.ToByte(greenSum / count), Convert.ToByte(blueSum / count));
      }
    }
  }

  public struct ArgbColor : IColor
  {
    public byte Alpha { get; set; }
    public byte Red { get; set; }
    public byte Green { get; set; }
    public byte Blue { get; set; }

    public System.Drawing.Color ToDrawingColor()
    {
      return System.Drawing.Color.FromArgb(Alpha, Red, Green, Blue);
    }

    public static ArgbColor operator -(ArgbColor color1, ArgbColor color2)
    {
      return new ArgbColor(Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Alpha) - Convert.ToInt32(color2.Alpha))), Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Red) - Convert.ToInt32(color2.Red))), Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Green) - Convert.ToInt32(color2.Green))), Convert.ToByte(Math.Abs(Convert.ToInt32(color1.Blue) - Convert.ToInt32(color2.Blue))));
    }

    public static bool operator ==(ArgbColor color1, ArgbColor color2)
    {
      return color1.Alpha == color2.Alpha && color1.Red == color2.Red && color1.Green == color2.Green && color1.Blue == color2.Blue;
    }

    public static bool operator !=(ArgbColor color1, ArgbColor color2)
    {
      return !(color1 == color2);
    }

    public override bool Equals(object obj)
    {
      return (obj.GetType() == GetType() && this == (ArgbColor)obj);
    }

    public override int GetHashCode()
    {
      return Alpha << 24 + Red << 16 + Green << 8 + Blue;
    }

    public override string ToString()
    {
      return Alpha.ToString() + ", " + Red.ToString() + ", " + Green.ToString() + ", " + Blue.ToString();
    }

    public ArgbColor(byte alpha, byte red, byte green, byte blue)
    {
      Alpha = alpha;
      Red = red;
      Green = green;
      Blue = blue;
    }
  }
}