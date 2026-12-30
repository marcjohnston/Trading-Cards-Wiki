
using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class ArgbTestColor : ITestColor
  {
    public readonly byte? AlphaMin;
    public readonly byte? AlphaMax;
    public readonly byte? RedMin;
    public readonly byte? RedMax;
    public readonly byte? GreenMin;
    public readonly byte? GreenMax;
    public readonly byte? BlueMin;
    public readonly byte? BlueMax;

    public bool Test(IColor color)
    {
      {
        var withBlock = (ArgbColor)color;
        if (AlphaMin.HasValue && withBlock.Alpha < AlphaMin)
        {
          return false;
        }

        if (AlphaMax.HasValue && withBlock.Alpha > AlphaMax)
        {
          return false;
        }

        if (RedMin.HasValue && withBlock.Red < RedMin)
        {
          return false;
        }

        if (RedMax.HasValue && withBlock.Red > RedMax)
        {
          return false;
        }

        if (GreenMin.HasValue && withBlock.Green < GreenMin)
        {
          return false;
        }

        if (GreenMax.HasValue && withBlock.Green > GreenMax)
        {
          return false;
        }

        if (BlueMin.HasValue && withBlock.Blue < BlueMin)
        {
          return false;
        }

        if (BlueMax.HasValue && withBlock.Blue > BlueMax)
        {
          return false;
        }

        return true;
      }
    }

    public ArgbTestColor(byte? alphaMin, byte? alphaMax, byte? redMin, byte? redMax, byte? greenMin, byte? greenMax, byte? blueMin, byte? blueMax)
    {
      AlphaMin = alphaMin;
      AlphaMax = alphaMax;
      RedMin = redMin;
      RedMax = redMax;
      GreenMin = greenMin;
      GreenMax = greenMax;
      BlueMin = blueMin;
      BlueMax = blueMax;
    }
  }
}