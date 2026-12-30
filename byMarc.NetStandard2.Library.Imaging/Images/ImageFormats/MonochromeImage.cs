using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class MonochromeImage : Image<MonochromeColor>
  {

    // Public Overrides Function BitmapConverter() As IBitmapConverter
    // Return New MonochromeBitmapConverter
    // End Function
    public MonochromeImage(Size size) : base(size.Width, size.Height)
    {
    }
    public MonochromeImage(int width, int height) : base(width, height)
    {
    }
  }
}