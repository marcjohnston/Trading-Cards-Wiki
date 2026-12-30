using byMarc.NetStandard2.Library.Trigonometry;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// <summary>
  /// Represents a single point on a 2D plane with integer precision.
  /// </summary>
  /// <remarks></remarks>
  public class Point 
  {
    /// <summary>
    /// Gets or sets the X coordinate of the point.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public int X { get; set; }

    /// <summary>
    /// Gets or sets the Y coordinate of the point.
    /// </summary>
    /// <value></value>
    /// <returns></returns>
    /// <remarks></remarks>
    public int Y { get; set; }

    public override int GetHashCode()
    {
      return X.GetHashCode(); // There is no hash code for cartesian coordinates.
    }

    public override string ToString()
    {
      return X.ToString() + "," + Y.ToString();
    }

    public string ToString(bool includeParenthesis)
    {
      if (includeParenthesis)
      {
        return "(" + X.ToString() + "," + Y.ToString() + ")";
      }
      else
      {
        return X.ToString() + "," + Y.ToString();
      }
    }

    public static bool operator ==(Point point1, Point point2)
    {
      return point1.X == point2.X && point1.Y == point2.Y;
    }

    public static bool operator !=(Point point1, Point point2)
    {
      return !(point1 == point2);
    }

    public override bool Equals(object obj)
    {
      return (obj.GetType() == GetType() && this == (Point)obj);
    }

    public Point Offset(Point offset)
    {
      return Offset(offset.X, offset.Y);
    }

    public Point Offset(int dx, int dy)
    {
      return new Point(X + dx, Y + dy);
    }

    public Point Scale(Point scale)
    {
      return Scale(scale.X, scale.Y);
    }

    public Point InvertAxis()
    {
      return new Point(Y, X);
    }

    /// <summary>
    /// Scales the point by an x and y factor.
    /// </summary>
    /// <param name="sx"></param>
    /// <param name="sy"></param>
    /// <returns></returns>
    public Point Scale(int sx, int sy)
    {
      return new Point(X * sx, Y * sy);
    }

    public Rectangle ToRectangle(int width, int height)
    {
      return new Rectangle((int)(X - width / (double)2), (int)(Y - height / (double)2), width, height);
    }

    public Point Rotate(Angle angle, Point centerPoint = null)
    {
      if (centerPoint == null)
      {
        centerPoint = new Point(0, 0);
      }

      var line = new Primitives.LineSegment(centerPoint, this);
      double length = line.Length;
      Angle originatingAngle = line.Angle4Quadrant;
      var newAngle = originatingAngle + angle;
      return centerPoint.Offset((int)(TrigonometricFormulas.Cos(newAngle) * length), (int)(TrigonometricFormulas.Sin(newAngle) * length));
    }

    public System.Drawing.Point ToSystemDrawingPoint()
    {
      return new System.Drawing.Point(X, Y);
    }

    public static bool TryParse(string s, out Point p)
    {
      if (s != null)
      {
        string[] tokens = s.Split(',');
        if (tokens.Length == 2)
        {
          if (int.TryParse(tokens[0], out int x))
          {
            if (int.TryParse(tokens[1], out int y))
            {
              p = new Point(x, y);
              return true;
            }
          }
        }
      }
      p = null;
      return false;
    }

    /// <summary>
    /// Creates a new point.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <remarks></remarks>
    public Point(int x, int y)
    {
      X = x;
      Y = y;
    }
  }
}