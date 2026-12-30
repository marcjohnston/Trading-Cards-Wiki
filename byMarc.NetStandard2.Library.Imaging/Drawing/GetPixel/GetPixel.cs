using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class GetPixel<p> : IGetPixel where p : IColor
  {
    public readonly Image<p> Image;
    private Primitives.Rectangle _rectangle;

    public virtual IColor Get(int x, int y)
    {
      if (_rectangle.Contains(x, y))
      {
        return Image.Pixel[y][x];
      }
      else
      {
        return null;
      }
    }

    public virtual IColor Get(Primitives.Point point)
    {
      return Get(point.X, point.Y);
    }

    public GetPixel(Image<p> image)
    {
      Image = image;
      _rectangle = image.Rectangle;
    }
  }
}