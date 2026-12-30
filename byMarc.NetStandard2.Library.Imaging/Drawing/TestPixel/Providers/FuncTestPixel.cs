using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class FuncTestPixel : ITestPixel
  {
    public Func<Point, bool> TestPixel { get; }
    public bool Test(int x, int y)
    {
      return Test(new Point(x, y));
    }

    public bool Test(Point p)
    {
      return TestPixel(p);
    }

    public FuncTestPixel(Func<Point, bool> testPixel)
    {
      TestPixel = testPixel;
    }
  }
}
