using byMarc.NetStandard2.Library.Imaging.Images;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class ArgbDifferenceTestColor : ITestColor
  {
    public byte? InitialAlpha { get; }
    public byte? InitialRed { get; }
    public byte? InitialGreen { get; }
    public byte? InitialBlue { get; }
    public byte? AlphaTolerance { get; }
    public byte? RedTolerance { get; }
    public byte? GreenTolerance { get; }
    public byte? BlueTolerance { get; }

    private bool ComponentOutOfTolerance(byte? targetColor, byte? initialColor, byte? tolerance)
    {
      return targetColor.HasValue && initialColor.HasValue && tolerance.HasValue && Math.Abs(Convert.ToInt32(targetColor) - Convert.ToInt32(initialColor)) > tolerance;
    }

    public bool Test(IColor targetColor)
    {
      ArgbColor targetArgbColor = (ArgbColor)targetColor;
      if (ComponentOutOfTolerance(targetArgbColor.Alpha, InitialAlpha, AlphaTolerance))
        return false;

      if (ComponentOutOfTolerance(targetArgbColor.Red, InitialRed, RedTolerance))
        return false;

      if (ComponentOutOfTolerance(targetArgbColor.Green, InitialGreen, GreenTolerance))
        return false;

      if (ComponentOutOfTolerance(targetArgbColor.Blue, InitialBlue, BlueTolerance))
        return false;

      return true;
    }

    public ArgbDifferenceTestColor(ArgbColor initialPixel, ArgbColor color) : this(initialPixel, color.Alpha, color.Red, color.Green, color.Blue)
    {
    }

    public ArgbDifferenceTestColor(ArgbColor initialPixel, byte? alphaTolerance, RgbColor color) : this(initialPixel, alphaTolerance, color.Red, color.Green, color.Blue)
    {
    }

    public ArgbDifferenceTestColor(ArgbColor initialPixel, byte? alphaTolerance, byte? redTolerance, byte? greenTolerance, byte? blueTolerance) : this(initialPixel.Alpha, initialPixel.Red, initialPixel.Green, initialPixel.Blue, alphaTolerance, redTolerance, greenTolerance, blueTolerance)
    {
    }

    public ArgbDifferenceTestColor(byte? initialAlpha, byte? initialRed, byte? initialGreen, byte? initialBlue, byte? alphaTolerance, byte? redTolerance, byte? greenTolerance, byte? blueTolerance)
    {
      InitialAlpha = initialAlpha;
      InitialRed = initialRed;
      InitialGreen = initialGreen;
      InitialBlue = initialBlue;
      AlphaTolerance = alphaTolerance;
      RedTolerance = redTolerance;
      GreenTolerance = greenTolerance;
      BlueTolerance = blueTolerance;
    }
  }
}