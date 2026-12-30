using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class RgbImage : Image<RgbColor>
  {
    public RgbImage(Size size) : base(size.Width, size.Height)
    {
    }
    public RgbImage(int width, int height) : base(width, height)
    {
    }
  }
}