using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawCircleCallBack object that uses the Midpoint algorithm to draw circles.
  /// </summary>
  /// <remarks></remarks>
  public class MidpointDrawCircle : IDrawCircle
  {
    public IDrawPixel DrawPixel { get; }

    /// <summary>
    /// Draws a 45-degree arc using the midpoint circle algorithm.
    /// </summary>
    /// <param name="radius"></param>
    public static void Draw45DegreeArc(int radius, IDrawPixel drawPixel)
    {
      int tX = radius;
      int tY = 0;
      int xChange = 1 - (radius << 1);
      int yChange = 0;
      int radiusError = 0;
      while (tX >= tY)
      {
        drawPixel.Draw(tX, tY);
        tY += 1;
        radiusError += yChange;
        yChange += 2;
        if ((radiusError << 1) + xChange > 0)
        {
          tX -= 1;
          radiusError += xChange;
          xChange += 2;
        }
      }
    }

    public void DrawCircle(int x, int y, int radius)
    {
      DrawCircle(new Point(x, y), radius);
    }

    public void DrawCircle(Point point, int radius)
    {
      IDrawPixel actionDrawPixel = new ActionDrawPixel((arcPoint) =>
      {
        Point eastNorthEast = point.Offset(arcPoint.Scale(-1, -1));
        Point westNorthWest = point.Offset(arcPoint.Scale(1, -1));
        DrawPixel.Draw(eastNorthEast);
        DrawPixel.Draw(westNorthWest);
        Point northNorthEast = point.Offset(arcPoint.InvertAxis().Scale(-1, -1));
        Point northNorthWest = point.Offset(arcPoint.InvertAxis().Scale(1, -1));
        DrawPixel.Draw(northNorthEast);
        DrawPixel.Draw(northNorthWest);
        if (arcPoint.Y != 0)
        {
          Point westSouthWest = point.Offset(arcPoint.Scale(-1, 1));
          Point eastSouthEast = point.Offset(arcPoint.Scale(1, 1));
          DrawPixel.Draw(westSouthWest);
          DrawPixel.Draw(eastSouthEast);
        }
        if (arcPoint.X != 0)
        {
          Point southSouthWest = point.Offset(arcPoint.InvertAxis().Scale(-1, 1));
          Point southSouthEast = point.Offset(arcPoint.InvertAxis().Scale(1, 1));
          DrawPixel.Draw(southSouthWest);
          DrawPixel.Draw(southSouthEast);
        }
      });
      Draw45DegreeArc(radius, actionDrawPixel);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Constructor is declared as friend because the module automatically creates an instance.
    /// </remarks>
    public MidpointDrawCircle(IDrawPixel drawPixel)
    {
      DrawPixel = drawPixel;
    }
  }
}