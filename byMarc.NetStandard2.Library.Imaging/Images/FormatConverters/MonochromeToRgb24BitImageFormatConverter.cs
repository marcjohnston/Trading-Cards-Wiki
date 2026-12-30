using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class MonochromeToRgb24BitImageFormatConverter : ImageFormatConverter<MonochromeColor, RgbColor>
  {
    public readonly RgbColor WhiteColor;
    public readonly RgbColor BlackColor;

    public override IColor ConvertPixel(IColor fromPixel)
    {
      {
        var withBlock = (MonochromeColor)fromPixel;
        if (withBlock.White)
        {
          return WhiteColor;
        }
        else
        {
          return BlackColor;
        }
      }
    }

    public override bool IsLossy
    {
      get
      {
        return false;
      }
    }

    public override Type TargetImageFormat()
    {
      return typeof(RgbImage);
    }

    public MonochromeToRgb24BitImageFormatConverter() : this(new RgbColor(255, 255, 255), new RgbColor(0, 0, 0))
    {
    }

    public MonochromeToRgb24BitImageFormatConverter(RgbColor whiteColor, RgbColor blackColor)
    {
      WhiteColor = whiteColor;
      BlackColor = blackColor;
    }
  }
}