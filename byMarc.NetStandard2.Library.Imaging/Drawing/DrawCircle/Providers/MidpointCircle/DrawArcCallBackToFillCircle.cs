using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class DrawArcCallBackToFillCircle : Drawing.IDrawPixel
  {
    private readonly int _x;
    private readonly int _y;
    private IDrawPixel _exteriorDrawPixelCallback;
    private IDrawLineSegment _interiorLineDrawCallBack;

    private void DrawLine(int x1, int x2, int y)
    {
      _exteriorDrawPixelCallback.Draw(x1, y);
      // Check to see if the points are the same.  If so, do not bother drawing both points and there is no interior.
      if (x1 != x2)
      {
        _exteriorDrawPixelCallback.Draw(x2, y);
        // Check to see if there is any interior.  If not, do not bother drawing the interior.
        if (Math.Abs(x1 - x2) > 0)
        {
          _interiorLineDrawCallBack.Draw(x2 - 1, y, x1 + 1, y);
        }
      }
    }

    public void Draw(int x, int y)
    {
      DrawLine(_x + x, _x - x, _y + y);
      DrawLine(_x + y, _x - y, _y + x);
      DrawLine(_x - x, _x + x, _y - y);
      DrawLine(_x - y, _x + y, _y - x);
    }

    public void Draw(Imaging.Primitives.Point p)
    {
      Draw(p.X, p.Y);
    }

    public bool Cancel()
    {
      return false;
    }

    public DrawArcCallBackToFillCircle(int x, int y, IDrawPixel exteriorDrawPixelCallback, IDrawLineSegment interiorLineDrawCallBack)
    {
      _x = x;
      _y = y;
      _exteriorDrawPixelCallback = exteriorDrawPixelCallback;
      _interiorLineDrawCallBack = interiorLineDrawCallBack;
    }
  }
}