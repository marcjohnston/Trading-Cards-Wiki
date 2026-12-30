using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public abstract class ImageFormatConverter<fromPixelType, toPixelType> : IImageFormatConverter
    where fromPixelType : IColor
    where toPixelType : IColor
  {
    public abstract IColor ConvertPixel(Images.IColor fromPixel);

    public abstract bool IsLossy { get; }

    public abstract Type TargetImageFormat();
  }
}