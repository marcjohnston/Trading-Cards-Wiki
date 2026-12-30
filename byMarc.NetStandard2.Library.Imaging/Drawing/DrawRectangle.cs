using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class DrawRectangle
  {
    public IDrawPixel DrawPixelCallBack;

    public void Draw(int x1, int y1, int x2, int y2)
    {
      Rectangle.OrientLineTowardsQuadrant4(ref x1, ref y1, ref x2, ref y2);
      for (int x = x1, loopTo = x2; x <= loopTo; x++)
      {
        DrawPixelCallBack.Draw(x, y1);
        DrawPixelCallBack.Draw(x, y2);
      }

      for (int y = y1 + 1, loopTo1 = y2 - 2; y <= loopTo1; y++)
      {
        DrawPixelCallBack.Draw(x1, y);
        DrawPixelCallBack.Draw(x2, y);
      }
    }

    public void DrawRect(Primitives.Point topLeft, Primitives.Point bottomRight)
    {
      Draw(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
    }

    public void DrawRect(Primitives.Rectangle rect)
    {
      Draw(rect.Left, rect.Top, rect.Right, rect.Bottom);
    }
    public DrawRectangle(IDrawPixel drawPixelCallBack)
    {
      DrawPixelCallBack = drawPixelCallBack;
    }
  }
}