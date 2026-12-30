using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class ArgbToRgbImageFormatConverter : ImageFormatConverter<ArgbColor, RgbColor>
  {
    public override IColor ConvertPixel(Images.IColor fromPixel)
    {
      {
        var withBlock = (ArgbColor)fromPixel;
        return new RgbColor(withBlock.Red, withBlock.Green, withBlock.Blue);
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
      return typeof(RgbImage);
    }
  }
}