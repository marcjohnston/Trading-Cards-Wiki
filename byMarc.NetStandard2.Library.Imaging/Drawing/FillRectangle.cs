using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class FillRectangle
  {
    public IDrawPixel ExteriorPixelCallback;
    public IDrawPixel InteriorDrawPixelCallBack;

    public void FillRect(int x1, int y1, int x2, int y2)
    {
      var drawRectangle = new DrawRectangle(ExteriorPixelCallback);
      drawRectangle.Draw(x1, y1, x2, y2);
      Rectangle.OrientLineTowardsQuadrant4(ref x1, ref y1, ref x2, ref y2);
      if (x2 - x1 > 0 && y2 - y1 > 0)
      {
        for (int x = x1 + 1, loopTo = x2 - 1; x <= loopTo; x++)
        {
          for (int y = y1 + 1, loopTo1 = y2 - 1; y <= loopTo1; y++)
            InteriorDrawPixelCallBack.Draw(x, y);
        }
      }
    }

    public void FillRect(Imaging.Primitives.Point point1, Imaging.Primitives.Point point2)
    {
      FillRect(point1.X, point1.Y, point2.X, point2.Y);
    }

    public void FillRect(Imaging.Primitives.Rectangle rectangle)
    {
      FillRect(rectangle.Left, rectangle.Top, rectangle.Right, rectangle.Bottom);
    }

    public FillRectangle(IDrawPixel exteriorPixelCallback, IDrawPixel interiorDrawPixelCallBack = null)
    {
      ExteriorPixelCallback = exteriorPixelCallback;
      if (interiorDrawPixelCallBack == null)
      {
        interiorDrawPixelCallBack = exteriorPixelCallback;
      }

      InteriorDrawPixelCallBack = interiorDrawPixelCallBack;
    }
  }
}