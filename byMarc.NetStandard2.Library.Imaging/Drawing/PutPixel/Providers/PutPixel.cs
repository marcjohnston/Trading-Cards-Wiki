using byMarc.NetStandard2.Library.Imaging.Images;
using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class PutPixel<TColor> : IPutPixel where TColor : IColor
  {
    public Image<TColor> Image { get; }
    private Rectangle _rectangle;

    public virtual void Put(Point point, IColor color)
    {
      Put(point.X, point.Y, color);
    }

    public virtual void Put(int x, int y, IColor color)
    {
      if (_rectangle.Contains(x, y))
      {
        if (color == null)
          Image.Pixel[y][x] = default;
        else
          Image.Pixel[y][x] = (TColor)color;
      }
    }

    public PutPixel(Image<TColor> image)
    {
      Image = image;
      _rectangle = image.Rectangle;
    }
  }
}