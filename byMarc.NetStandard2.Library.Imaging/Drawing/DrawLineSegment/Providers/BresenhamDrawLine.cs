using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class BresenhamDrawLine : DrawLineSegment
  {
    public IDrawPixel DrawPixel;

    private static void Swap<t>(ref t a, ref t b)
    {
      var temp = a;
      a = b;
      b = temp;
    }

    public override void Draw(int x1, int y1, int x2, int y2)
    {
      bool steep = Math.Abs(y2 - y1) > Math.Abs(x2 - x1);
      if (steep)
      {
        // Swap the x and y coordinates so that we only have to loop on the x coordinates.  We will call the callback routine with backwards parameters to compensate.
        Swap<int>(ref x1, ref y1);
        Swap<int>(ref x2, ref y2);
      }

      if (x1 > x2)
      {
        // Swap the start and end points so that we can loop in the +1 direction.
        Swap<int>(ref x1, ref x2);
        Swap<int>(ref y1, ref y2);
      }

      int deltaX = x2 - x1;
      int deltaY = Math.Abs(y2 - y1);
      int err = (int)(deltaX / (double)2);
      int yStep;
      int y = y1;
      if (y1 < y2)
        yStep = 1;
      else
        yStep = -1;

      for (int x = x1, loopTo = x2; x <= loopTo; x++)
      {
        if (steep)
          DrawPixel.Draw(y, x);
        else
          DrawPixel.Draw(x, y);

        if (DrawPixel.Cancel())
          break;

        err -= deltaY;
        if (err < 0)
        {
          y += yStep;
          err += deltaX;
        }
      }
    }

    public static void DrawQuadrilateral(Quadrilateral quadrilateral, IDrawPixel drawPixel)
    {
      var drawLine = new BresenhamDrawLine(drawPixel);
      drawLine.Draw(quadrilateral.TopLineSegment());
      drawLine.Draw(quadrilateral.LeftLineSegment());
      drawLine.Draw(quadrilateral.BottomLineSegment());
      drawLine.Draw(quadrilateral.RightLineSegment());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Constructor is declared as friend because the module automatically creates an instance.
    /// </remarks>
    public BresenhamDrawLine(IDrawPixel drawPixel)
    {
      DrawPixel = drawPixel;
    }
  }
}