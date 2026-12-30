using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class MonochromeToHsbImageFormatConverter : ImageFormatConverter<MonochromeColor, HsbColor>
  {
    public override Type TargetImageFormat()
    {
      return typeof(HsbImage);
    }

    public override IColor ConvertPixel(IColor fromPixel)
    {
      return null;
    }

    public override bool IsLossy
    {
      get
      {
        return false;
      }
    }
  }
}