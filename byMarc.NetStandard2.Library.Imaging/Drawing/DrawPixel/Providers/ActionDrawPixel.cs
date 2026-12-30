using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class ActionDrawPixel : IDrawPixel
  {
    public Action<Point> DrawPixel { get; }

    public void Draw(int x, int y) => Draw(new Point(x, y));

    public void Draw(Point p) => DrawPixel(p);

    public bool Cancel() => false;

    public ActionDrawPixel(Action<Point> DrawPixel)
    {
      this.DrawPixel = DrawPixel;
    }
  }
}
