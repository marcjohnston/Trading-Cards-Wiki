using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class RgbToArgbImageFormatConverter : ImageFormatConverter<RgbColor, ArgbColor>
  {
    public readonly byte DefaultAlphaValue;

    public override Type TargetImageFormat()
    {
      return typeof(ArgbImage);
    }

    public override IColor ConvertPixel(IColor fromPixel)
    {
      {
        var withBlock = (RgbColor)fromPixel;
        return new ArgbColor(DefaultAlphaValue, withBlock.Red, withBlock.Green, withBlock.Blue);
      }
    }

    public override bool IsLossy
    {
      get
      {
        return false;
      }
    }

    public RgbToArgbImageFormatConverter(byte defaultAlphaValue = 255)
    {
      DefaultAlphaValue = defaultAlphaValue;
    }
  }
}