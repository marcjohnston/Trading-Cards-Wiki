using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class HsbToMonochromeImageFormatConverter : ImageFormatConverter<HsbColor, MonochromeColor>
  {
    public readonly float Tolerance;

    public override IColor ConvertPixel(Images.IColor fromPixel)
    {
      {
        var withBlock = (Images.HsbColor)fromPixel;
        return new MonochromeColor(withBlock.Brightness > Tolerance);
      }
    }

    public override bool IsLossy
    {
      get
      {
        return true;
      }
    }

    public override Type TargetImageFormat()
    {
      return typeof(MonochromeImage);
    }

    public HsbToMonochromeImageFormatConverter(float tolerance)
    {
      Tolerance = tolerance;
    }
  }
}