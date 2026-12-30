using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents a generic IDrawLineSegment where derived objects only need to implement one method.
  /// </summary>
  /// <remarks></remarks>
  public abstract class DrawLineSegment : IDrawLineSegment
  {
    public virtual void Draw(Point point1, Point point2)
    {
      Draw(point1.X, point1.Y, point2.X, point2.Y);
    }

    public virtual void Draw(LineSegment line)
    {
      Draw(Convert.ToInt32(line.X1), Convert.ToInt32(line.Y1), Convert.ToInt32(line.X2), Convert.ToInt32(line.Y2));
    }

    public abstract void Draw(int x1, int y1, int x2, int y2);

    /// <summary>
    /// Draws an 'X' inside a rectangle by using the x and y coordinates (x1, y1) for the top-left corner and the x and y coordinates (x2, y2) to construct the rectangle.
    /// </summary>
    /// <param name="x1"></param>
    /// <param name="y1"></param>
    /// <param name="x2"></param>
    /// <param name="y2"></param>
    /// <remarks></remarks>
    public virtual void DrawX(int x1, int y1, int x2, int y2)
    {
      Draw(x1, y1, x2, y2);
      Draw(x1, y2, x2, y1);
    }

    /// <summary>
    /// Draws an 'X' inside a rectangle by using the top-left and bottom-right coordinates to construct the rectangle.
    /// </summary>
    /// <param name="topLeft"></param>
    /// <param name="bottomRight"></param>
    /// <remarks></remarks>
    public virtual void DrawX(Point topLeft, Point bottomRight)
    {
      DrawX(topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
    }

    /// <summary>
    /// Draws an 'X' inside a rectangle by drawing a line from the top-left to the bottom-right and the bottom-left to the top-right corners of the rectangle.
    /// </summary>
    /// <param name="rectangle"></param>
    /// <remarks></remarks>
    public virtual void DrawX(Rectangle rectangle)
    {
      DrawX(rectangle.TopLeft, rectangle.BottomRight);
    }
  }
}