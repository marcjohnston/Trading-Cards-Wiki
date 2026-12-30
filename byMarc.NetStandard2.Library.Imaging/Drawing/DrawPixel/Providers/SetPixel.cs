using byMarc.NetStandard2.Library.Imaging.Images;
using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawPixelCallBack object that sets every pixel to any given pixel.
  /// </summary>
  /// <typeparam name="TColor"></typeparam>
  /// <remarks></remarks>
  public class SetPixel<TColor> : IDrawPixel where TColor : IColor
  {
    public readonly Image<TColor> Image;
    public readonly TColor Pixel;
    private Rectangle _rectangle;

    public void Draw(int x, int y)
    {
      if (_rectangle.Contains(x, y))
      {
        Image.Pixel[y][x] = Pixel;
      }
    }

    public void Draw(Point p)
    {
      Draw(p.X, p.Y);
    }

    public bool Cancel()
    {
      return false;
    }

    public SetPixel(Image<TColor> image, TColor pixel)
    {
      Image = image;
      Pixel = pixel;
      _rectangle = image.Rectangle;
    }
  }
}