using byMarc.NetStandard2.Library.Imaging.Images;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class RgbDifferenceTestColor : ITestColor
  {
    private RgbColor _initialPixel;
    public readonly byte RedTolerance;
    public readonly byte GreenTolerance;
    public readonly byte BlueTolerance;

    public bool Test(IColor p1)
    {
      {
        var withBlock = (RgbColor)p1;
        return Math.Abs(Convert.ToInt32(_initialPixel.Red) - Convert.ToInt32(withBlock.Red)) < RedTolerance && Math.Abs(Convert.ToInt32(_initialPixel.Green) - Convert.ToInt32(withBlock.Green)) < GreenTolerance && Math.Abs(Convert.ToInt32(_initialPixel.Blue) - Convert.ToInt32(withBlock.Blue)) < BlueTolerance;
      }
    }

    public RgbDifferenceTestColor(RgbColor initialPixel, ArgbColor color) : this(initialPixel, color.Red, color.Green, color.Blue)
    {
    }

    public RgbDifferenceTestColor(RgbColor initialPixel, byte redTolerance, byte greenTolerance, byte blueTolerance)
    {
      _initialPixel = initialPixel;
      RedTolerance = redTolerance;
      GreenTolerance = greenTolerance;
      BlueTolerance = blueTolerance;
    }
  }
}