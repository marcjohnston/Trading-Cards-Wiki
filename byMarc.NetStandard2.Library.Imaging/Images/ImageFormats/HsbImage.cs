using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class HsbImage : Image<HsbColor>
  {

    // Public Overrides Function BitmapConverter() As IBitmapConverter
    // Return Nothing
    // End Function

    public HsbImage(Size size) : base(size.Width, size.Height)
    {
    }
    public HsbImage(int width, int height) : base(width, height)
    {
    }
  }
}