using System.Drawing.Imaging;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public interface IBitmapConverter<FromPixelType> where FromPixelType : IColor
  {
    int BytesPerPixel();
    FromPixelType FromSystemByteFormat(byte[] bytes, int index);
    void ToSystemByteFormat(FromPixelType pixel, byte[] bytes, int index);
    PixelFormat SystemPixelFormat { get; }
  }
}