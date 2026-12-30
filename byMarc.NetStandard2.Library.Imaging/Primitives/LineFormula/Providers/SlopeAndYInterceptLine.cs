using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// <summary>
  /// Represents a formula for a line using a slope and y-intercept.  Cannot represent horizontal (yIntercept=undefined) or vertical lines (slope=0).
  /// </summary>
  /// <remarks></remarks>
  public class SlopeAndYInterceptLine : Primitives.LineFormula
  {
    private double _slope;

    public double Slope
    {
      get
      {
        return _slope;
      }

      set
      {
        if (value == 0)
        {
          throw new Exception("Invalid slope value (slope=0).");
        }

        _slope = value;
      }
    }

    public double YIntercept;

    public override double? ComputeY(double x)
    {
      return Slope * x + YIntercept;
    }

    public override double? ComputeX(double y)
    {
      return (y - YIntercept) / Slope;
    }

    public override Primitives.LineSegment ToLineSegment(int x1, int y1, int x2, int y2)
    {
      var cornerPoints = new List<Primitives.Point>();
      if (Math.Abs(Slope) >= 1)
      {
        // The line is either corner to corner or more vertical than horizontal ... we want the top and bottom window edges
        var intercept = ComputeX(y1);
        if (intercept.HasValue)
        {
          if (intercept.Value <= x1)
          {
            cornerPoints.Add(new Primitives.Point(x1, y1));
          }
          else if (intercept.Value >= x2)
          {
            cornerPoints.Add(new Primitives.Point(x2, y1));
          }
          else
          {
            cornerPoints.Add(new Primitives.Point(Convert.ToInt32(intercept.Value), y1));
          }
        }

        intercept = ComputeX(y2);
        if (intercept.HasValue)
        {
          if (intercept <= x1 == true)
          {
            cornerPoints.Add(new Primitives.Point(x1, y2));
          }
          else if (intercept.Value >= x2)
          {
            cornerPoints.Add(new Primitives.Point(x2, y2));
          }
          else
          {
            cornerPoints.Add(new Primitives.Point(Convert.ToInt32(intercept.Value), y2));
          }
        }
      }
      else
      {
        var intercept = ComputeY(x1);
        if (intercept.HasValue)
        {
          if (intercept.Value <= y1)
          {
            cornerPoints.Add(new Primitives.Point(x1, y1));
          }
          else if (intercept.Value >= y2)
          {
            cornerPoints.Add(new Primitives.Point(x1, y2));
          }
          else
          {
            cornerPoints.Add(new Primitives.Point(x1, Convert.ToInt32(intercept.Value)));
          }
        }

        intercept = ComputeY(x2);
        if (intercept.HasValue)
        {
          if (intercept.Value <= y1)
          {
            cornerPoints.Add(new Primitives.Point(x2, y1));
          }
          else if (intercept.Value >= y2)
          {
            cornerPoints.Add(new Primitives.Point(x2, y2));
          }
          else
          {
            cornerPoints.Add(new Primitives.Point(x2, Convert.ToInt32(intercept.Value)));
          }
        }
      }

      return new Primitives.LineSegment(cornerPoints[0], cornerPoints[1]);
    }

    public SlopeAndYInterceptLine(double slope, double yIntercept)
    {
      Slope = slope;
      YIntercept = yIntercept;
    }
  }
}