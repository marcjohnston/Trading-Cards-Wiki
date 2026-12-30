using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Links multiple IDrawPixel services together.
  /// </summary>
  public class DrawPixelCoupler : IDrawPixel
  {
    public IDrawPixel[] DrawPixel { get; }

    public bool Cancel()
    {
      return false;
    }

    public void Draw(int x, int y)
    {
      foreach (IDrawPixel drawPixel in DrawPixel)
        drawPixel.Draw(x, y);
    }

    public void Draw(Point p)
    {
      Draw(p.X, p.Y);
    }

    public DrawPixelCoupler(params IDrawPixel[] drawPixel)
    {
      DrawPixel = drawPixel;
    }
  }
}
