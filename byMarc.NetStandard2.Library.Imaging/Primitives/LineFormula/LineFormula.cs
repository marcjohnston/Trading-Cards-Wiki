using System;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public abstract class LineFormula : ILineFormula
  {
    public abstract double? ComputeX(double y);
    public abstract double? ComputeY(double x);

    public static LineFormula FromCoordinates(Point pointA, Point pointB)
    {
      if (pointA.X == pointB.X)
      {
        return new VerticalLineFormula(pointA.X);
      }
      else if (pointA.Y == pointB.Y)
      {
        return new HorizontalLineFormula(pointA.Y);
      }
      else
      {
        double slope = (Convert.ToDouble(pointB.Y) - Convert.ToDouble(pointA.Y)) / (Convert.ToDouble(pointB.X) - Convert.ToDouble(pointA.X));
        double yIntercept = Convert.ToDouble(pointA.Y) - slope * Convert.ToDouble(pointA.X);

        return new SlopeAndYInterceptLine(slope, yIntercept);
      }
    }

    public virtual LineSegment ToLineSegment(Rectangle window)
    {
      return ToLineSegment(window.Left, window.Top, window.Right, window.Bottom);
    }

    public virtual LineSegment ToLineSegment(Point topLeftWindowPoint, Point bottomRightWindowPoint)
    {
      return ToLineSegment(topLeftWindowPoint.X, topLeftWindowPoint.Y, bottomRightWindowPoint.X, bottomRightWindowPoint.Y);
    }

    public abstract LineSegment ToLineSegment(int x1, int y1, int x2, int y2);
  }
}