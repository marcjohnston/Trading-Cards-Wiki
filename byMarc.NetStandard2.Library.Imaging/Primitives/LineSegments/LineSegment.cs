using byMarc.NetStandard2.Library.Trigonometry;
using System;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// <summary>
  /// Represents a single line on a 2D grid.
  /// </summary>
  /// <remarks></remarks>
  public struct LineSegment
  {
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }

    /// <summary>
    /// Returns the angle of the line, in radians.  The angle will be in the range of -pi / 2 (-90 degrees) to pi / 2 (90 degrees).
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public Radians Angle
    {
      get
      {
        // Compute the angle.
        if (X1 == X2)
        {
          if (Y1 < Y2)
            return new Radians(Math.PI / 2);
          else
            return new Radians(-Math.PI / 2);
        }
        else
          return new Radians(Math.Atan((double)Slope));
      }
    }

    /// <summary>
    /// Returns an angle, in radians r, in the domain of 0 to 2 * pi (0 to 360 degrees).  The angle represents the line
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public Radians Angle4Quadrant
    {
      get
      {
        var tempAngle = Angle;

        // All computations up to this point are in the domain of -pi / 2 to pi / 2 (-90/90 degrees).
        // If the line really points into the top-left or bottom-left quadrants, we need to flip the angle 180 degrees.
        if (X1 > X2)
          tempAngle = new Radians(tempAngle.Value + Math.PI);

        // At this point, the angle now represents all four quadrants, but the domain is -pi / 2 to 3 * pi / 2.
        if (tempAngle.Value < 0)
          tempAngle = new Radians(2 * Math.PI + tempAngle.Value);

        return tempAngle;
      }
    }

    /// <summary>
    /// Gets or sets the end of the line.
    /// </summary>
    /// <remarks></remarks>
    public Point EndPoint
    {
      get
      {
        return new Point(Convert.ToInt32(X2), Convert.ToInt32(Y2));
      }
    }

    /// <summary>
    /// Returns whether or not the line is a horizontal line.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public bool IsHorizontal
    {
      get
      {
        return Y1 == Y2;
      }
    }

    /// <summary>
    /// Returns whether or not the line is a vertical line.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public bool IsVertical
    {
      get
      {
        return X1 == X2;
      }
    }

    /// <summary>
    /// Returns the length of the line.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public double Length
    {
      get
      {
        return Math.Sqrt(Math.Pow(Math.Abs(X2 - X1), 2) + Math.Pow(Math.Abs(Y2 - Y1), 2));
      }
    }

    /// <summary>
    /// Returns the slope of the line (Rise/Run).  Vertical lines return nothing.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public double? Slope
    {
      get
      {
        if (X2 == X1)
          return null;
        else
          return (Y2 - Y1) / (X2 - X1);
      }
    }

    /// <summary>
    /// Gets or sets the start of the line.
    /// </summary>
    /// <remarks></remarks>
    public Point StartPoint
    {
      get
      {
        return new Point(Convert.ToInt32(X1), Convert.ToInt32(Y1));
      }
    }

    /// <summary>
    /// Returns a string that represents the details of the line.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public override string ToString()
    {
      return StartPoint.ToString() + " to " + EndPoint.ToString();
    }
    public LineSegment Translate(double xOffset, double yOffset)
    {
      return Translate(xOffset, yOffset, xOffset, yOffset);
    }

    public LineSegment Translate(double x1Offset, double y1Offset, double x2Offset, double y2Offset)
    {
      return new LineSegment(X1 + x1Offset, Y1 + y1Offset, X2 + x2Offset, Y2 + y2Offset);
    }

    public double DistanceToPoint(double x, double y)
    {
      return Math.Abs((x - X1) * (Y2 - Y1) - (y - Y1) * (X2 - X1)) / Length;
    }

    /// <summary>
    /// Returns the direction of a line in 2D cartesian space.  Remember that the Windows screen is not in the 2D cartesian space, the vertical (y) axis is inverted.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public LineDirectionEnum Direction()
    {
      if (X1 == X2)
      {
        // Line is vertical.
        if (Y1 == Y2)
          return LineDirectionEnum.None;
        else if (Y1 > Y2)
          return LineDirectionEnum.VerticalDown;
        else
          return LineDirectionEnum.VerticalUp;
      }
      else if (X1 > X2)
      {
        // Line points to quadrants two or three.  Now determine which.
        if (Y1 == Y2)
          return LineDirectionEnum.HorizontalLeft;
        else if (Y1 > Y2)
          return LineDirectionEnum.ThirdQuadrant;
        else
          return LineDirectionEnum.SecondQuadrant;
      }
      else
      {
        // Line points to quadrants one or four.  Now determine which.
        if (Y1 == Y2)
          return LineDirectionEnum.HorizontalRight;
        else if (Y1 > Y2)
          return LineDirectionEnum.FourthQuadrant;
        else
          return LineDirectionEnum.FirstQuadrant;
      }
    }

    /// <summary>
    /// Returns the point where the line crosses the x-axis.  A specific x, other than the x-axis, can be specified.  If the x-axis is specified, the value for b in the formula y=mx+b is returned.
    /// </summary>
    /// <param name="x"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public double? YIntercept(double x)
    {
      var slope = Slope;
      if (slope.HasValue)
      {
        var b = Y1 - slope * X1;
        return slope * x + b;
      }
      else
        return null;
    }

    public double? YIntercept()
    {
      var slope = Slope;
      if (slope.HasValue)
        return Y1 - slope * X1;
      else
        return null;
    }

    public double? XIntercept()
    {
      var slope = Slope;
      if (slope.HasValue)
      {
        if (slope == 0 == true)
          return null;
        else
        {
          var b = Y1 - slope * X1;
          return -b / slope;
        }
      }
      else
        return X1;
    }

    public double? XIntercept(double y)
    {
      var slope = Slope;
      if (slope.HasValue)
      {
        if (slope == 0 == true)
          return null;
        else
        {
          var b = Y1 - slope * X1;
          return (y - b) / slope;
        }
      }
      else
        return X1;
    }

    public Point Intersection(LineSegment line)
    {
      return Intersection(this, line);
    }

    public static LineSegment FindShortest(params LineSegment[] lines)
    {
      return lines.OrderBy((line) => line.Length).First();
    }

    public static LineSegment FindLongest(params LineSegment[] lines)
    {
      return lines.OrderByDescending((line) => line.Length).First();
    }

    public static Point Intersection(LineSegment line1, LineSegment line2)
    {
      double slope1;
      double slope2;
      double line1B;
      double line2B;
      double x;
      double y;

      // Check to see if line 1 is a vertical line.
      if (line1.IsVertical)
      {
        // Check to see if line 2 is also a vertical line.
        if (line2.IsVertical)
        {
          // Unless they are the same line, there is no intersection.
          return null;
        }
        else
        {
          // Get Slope2 and YInt2 
          slope2 = (double)line2.Slope;
          line2B = slope2 * line1.X1 - (slope2 * line2.X1 - line2.Y1);

          // Calculate X and Y 
          return new Primitives.Point(Convert.ToInt32(line1.X1), Convert.ToInt32(line2B));
        }
      }

      // Compute the slope of line 1.
      slope1 = (double)line1.Slope;

      // Check to see if line2 is vertical.
      if (line2.IsVertical)
      {
        // Calculate X and Y 
        return new Primitives.Point(Convert.ToInt32(line2.X1), (int)(slope1 * line2.X1 - (slope1 * line1.X1 - line1.Y1)));
      }
      else
        slope2 = (double)line2.Slope;

      // Get the Y intercepts 
      line1B = -(slope1 * line1.X1 - line1.Y1);
      line2B = -(slope2 * line2.X1 - line2.Y1);

      // -B = M * X -Y 

      // Check if the lines cross 
      if (slope1 == slope2 && line1B != line2B) // The lines are parallel and don't cross 
        return null;
      else if (Math.Round(slope1, 2) == Math.Round(slope2, 2) && line1B == line2B) // It is the same line and they cross at every point on that line 
      {
        return new Point(Convert.ToInt32(line1.X1), Convert.ToInt32(line1.Y1));
      }
      else // The lines cross somewhere 
      {
        if (slope1 == 0) // Line one is horizontal 
        {
          x = (line1.Y1 - line2B) / slope2;
          y = line1.Y1;
        }
        else if (slope2 == 0) // Line two is horizontal 
        {
          x = (line2.Y1 - line1B) / slope1;
          y = line2.Y1;
        }
        else
        {
          y = (line1B * (slope2 / slope1) - line2B) / (slope2 / slope1 - 1);
          x = (y - line1B) / slope1;
        }

        return new Point(Convert.ToInt32(x), Convert.ToInt32(y));
      }
    }

    public ILineFormula ToFormula()
    {
      if (IsVertical)
        return new VerticalLineFormula(X1);
      else if (IsHorizontal)
        return new HorizontalLineFormula(Y1);
      else
        return new SlopeAndYInterceptLine(Slope.Value, YIntercept(0).Value);
    }

    /// <summary>
    /// Creates a new line.
    /// </summary>
    /// <param name="startPoint"></param>
    /// <param name="endPoint"></param>
    /// <remarks></remarks>
    public LineSegment(Point startPoint, Point endPoint) : this((double)startPoint.X, (double)startPoint.Y, (double)endPoint.X, (double)endPoint.Y)
    {
    }

    public LineSegment(double x1, double y1, double x2, double y2)
    {
      X1 = x1;
      Y1 = y1;
      X2 = x2;
      Y2 = y2;
    }
  }
}