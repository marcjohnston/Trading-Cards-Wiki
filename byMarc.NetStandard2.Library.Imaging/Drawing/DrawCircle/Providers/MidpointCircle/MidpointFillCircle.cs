using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawCircleCallBack object that can draw filled-in circles using the Midpoint algorithm.
  /// </summary>
  /// <remarks></remarks>
  public class MidpointFillCircle : IDrawCircle
  {
    public IDrawPixel DrawPixel { get; }
    public IDrawLineSegment DrawLine { get; }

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
        DrawLine.Draw(eastNorthEast, westNorthWest.Offset(-1, 0));
        Point northNorthEast = point.Offset(arcPoint.InvertAxis().Scale(-1, -1));
        Point northNorthWest = point.Offset(arcPoint.InvertAxis().Scale(1, -1));
        DrawPixel.Draw(northNorthEast);
        DrawPixel.Draw(northNorthWest);
        DrawLine.Draw(northNorthEast, northNorthWest.Offset(-1, 0));
        if (arcPoint.Y != 0)
        {
          Point westSouthWest = point.Offset(arcPoint.Scale(-1, 1));
          Point eastSouthEast = point.Offset(arcPoint.Scale(1, 1));
          DrawPixel.Draw(westSouthWest);
          DrawPixel.Draw(eastSouthEast);
          DrawLine.Draw(westSouthWest, eastSouthEast.Offset(-1, 0));
        }
        if (arcPoint.X != 0)
        {
          Point southSouthWest = point.Offset(arcPoint.InvertAxis().Scale(-1, 1));
          Point southSouthEast = point.Offset(arcPoint.InvertAxis().Scale(1, 1));
          DrawPixel.Draw(southSouthWest);
          DrawPixel.Draw(southSouthEast);
          DrawLine.Draw(southSouthWest, southSouthEast.Offset(-1, 0));
        }
      });
      MidpointDrawCircle.Draw45DegreeArc(radius, actionDrawPixel);
    }

    public MidpointFillCircle(IDrawPixel drawPixel) : this(drawPixel, new BresenhamDrawLine(drawPixel))
    {
    }

    public MidpointFillCircle(IDrawPixel drawPixel, IDrawLineSegment interiorDrawLine)
    {
      DrawPixel = drawPixel;
      DrawLine = interiorDrawLine;
    }
  }
}