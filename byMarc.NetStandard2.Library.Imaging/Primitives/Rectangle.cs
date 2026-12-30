using byMarc.NetStandard2.Library.Trigonometry;
using System.Collections.Generic;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public struct Rectangle
  {
    public int Left { get; }
    public int Top { get; }
    public int Width { get; }
    public int Height { get; }

    private static void Swap<t>(ref t a, ref t b)
    {
      var temp = a;
      a = b;
      b = temp;
    }

    public static void OrientLineTowardsQuadrant4(ref int x1, ref int y1, ref int x2, ref int y2)
    {
      if (x1 > x2)
        Swap(ref x1, ref x2);

      if (y1 > y2)
        Swap(ref y1, ref y2);
    }

    public Rectangle AdjustSize(int left, int top, int right, int bottom) => (Rectangle)FromLTRB(Left + left, Top + top, Right + right, Bottom + bottom);

    public static Rectangle GetExtents(params Primitives.Point[] points)
    {
      int x1 = points.Select((point) => point.X).Min();
      int y1 = points.Select((point) => point.Y).Min();
      int x2 = points.Select((point) => point.X).Max();
      int y2 = points.Select((point) => point.Y).Max();
      return (Rectangle)FromLTRB(x1, y1, x2, y2);
    }

    public override string ToString() => TopLeft.ToString() + "-" + BottomRight.ToString();

    public string ToString(bool includeParenthesis) => TopLeft.ToString(includeParenthesis) + "-" + BottomRight.ToString(includeParenthesis);

    public Point[] Rotate(Angle angle, Point around = null)
    {
      // Provide a default value as the center of the rectangle, if the around point is not specified.
      if (around == null)
      {
        around = Center;
      }

      // Compute the new four corners.
      return new Point[] { TopLeft.Rotate(angle, (Point)around), TopRight.Rotate(angle, (Point)around), BottomLeft.Rotate(angle, (Point)around), BottomRight.Rotate(angle, (Point)around) };
    }

    public int X1 => Left;

    public int Y1 => Top;

    public int X2 => Right;

    public int Y2 => Bottom;

    public Point TopLeft => new Point(Left, Top);

    public Point TopRight => new Point(Right, Top);

    public Point BottomLeft => new Point(Left, Bottom);

    public Point BottomRight => new Point(Right, Bottom);

    public int Right => Left + Width - 1;

    public int Bottom => Top + Height - 1;

    public Point Center => new Point(Width / 2, Height / 2);

    public SetOfPoints EdgePoints()
    {
      var setOfPoints = new SetOfPoints();
      for (int x = Left, loopTo = Right - 1; x <= loopTo; x++)
      {
        setOfPoints.Add(new Point(x, Top));
        setOfPoints.Add(new Point(x, Bottom));
      }

      for (int y = Top, loopTo1 = Bottom - 1; y <= loopTo1; y++)
      {
        setOfPoints.Add(new Point(Left, y));
        setOfPoints.Add(new Point(Right, y));
      }

      return setOfPoints;
    }

    public bool Contains(int x, int y) => x >= Left && x <= Right && y >= Top && y <= Bottom;

    public static object FromLTRB(int left, int top, int right, int bottom) => new Rectangle(left, top, right - left + 1, bottom - top + 1);

    public static object FromLTRB(Point topLeft, Point bottomRight) => FromLTRB(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);

    public Size Size => new Size(Width, Height);

    public Rectangle(Point point, Size size)
    {
      Left = point.X;
      Top = point.Y;
      Width = size.Width;
      Height = size.Height;
    }

    public Rectangle(int left, int top, int width, int height)
    {
      Left = left;
      Top = top;
      Width = width;
      Height = height;
    }
  }
}