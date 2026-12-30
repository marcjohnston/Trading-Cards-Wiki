using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class DrawCross : IDrawPixel
  {
    public IDrawPixel DrawPixel { get; }
    public int Length { get; }
    public bool Cancel()
    {
      return false;
    }

    public void Draw(int x, int y)
    {
      BresenhamDrawLine drawLine = new BresenhamDrawLine(DrawPixel);
      drawLine.Draw(x - Length, y, x + Length, y);
      drawLine.Draw(x, y - Length, x, y + Length);
    }

    public void Draw(Point p)
    {
      Draw(p.X, p.Y);
    }

    public DrawCross(IDrawPixel drawPixel, int length)
    {
      DrawPixel = drawPixel;
      Length = length;
    }
  }
}
