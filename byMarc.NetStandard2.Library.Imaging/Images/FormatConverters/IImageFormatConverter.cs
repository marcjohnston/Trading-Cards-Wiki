using System;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public interface IImageFormatConverter
  {
    IColor ConvertPixel(Images.IColor fromPixel);

    bool IsLossy { get; }

    Type TargetImageFormat();
  }
}