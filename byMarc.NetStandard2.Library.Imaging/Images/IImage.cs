
namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public interface IImage
  {
    int Width { get; }
    int Height { get; }
    // Function ToBitmap() As Bitmap
    Images.Image<targetPixelFormat> ConvertTo<targetPixelFormat>(Images.IImageFormatConverter converter) where targetPixelFormat : Images.IColor;
    // Property Pixel(point As Point) As IPixel
    // Property Pixel(x As Integer, y As Integer) As IPixel
  }
}