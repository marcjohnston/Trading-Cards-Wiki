using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawPixelCallBack object that sets each component of a pixel to a specific color.  Each component can either be specified or omitted.  Omitted components are not changed.
  /// </summary>
  /// <remarks></remarks>
  public class ArgbDrawPixel : IDrawPixel
  {
    public ArgbImage Image;
    public byte? Alpha;
    public byte? Red;
    public byte? Green;
    public byte? Blue;

    public void Draw(int x, int y)
    {
      ArgbColor pixel = Image.Pixel[y][x];
      if (Alpha.HasValue)
        pixel.Alpha = Alpha.Value;
      if (Red.HasValue)
        pixel.Red = Red.Value;
      if (Green.HasValue)
        pixel.Green = Green.Value;
      if (Blue.HasValue)
        pixel.Blue = Blue.Value;
      Image.Pixel[y][x] = pixel;
    }

    public void Draw(Imaging.Primitives.Point p)
    {
      Draw(p.X, p.Y);
    }

    public bool Cancel()
    {
      return false;
    }

    public ArgbDrawPixel(ArgbImage image, byte? alpha = default(byte?), byte? red = default(byte?), byte? green = default(byte?), byte? blue = default(byte?))
    {
      Image = image;
      Alpha = alpha;
      Red = red;
      Green = green;
      Blue = blue;
    }
  }
}