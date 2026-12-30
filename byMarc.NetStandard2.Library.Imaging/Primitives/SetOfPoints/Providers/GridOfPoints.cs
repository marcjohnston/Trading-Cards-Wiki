using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// <summary>
  /// Represents a set of points that supports basic set operators.
  /// </summary>
  /// <remarks>
  /// This is a lighter weight implementation of the SetOfPoints using a one-dimensional array for super fast volumes of lookups.
  /// </remarks>
  public class GridOfPoints : ISetOfPoints
  {
    private readonly bool[] _points;
    public int Width { get; }
    public int Height { get; }

    private int Index(int x, int y) => y * Width + x;
    private int Index(Point point) => Index(point.X, point.Y);

    public void Clear()
    {
      for (int index = 0; index < Index(Width, Height); index++)
        _points[index] = false;
    }

    /// <summary>
    /// Adds a point to the set and returns true, if the point was added; otherwise, false is returned when the point already existed.
    /// </summary>
    /// <param name="point"></param>
    public bool Add(Point point)
    {
      int index = Index(point);
      if (index > _points.Length)
        throw new ArgumentException("The x value must be less than the defined width.");

      if (_points[index])
        return false;
      else
      {
        _points[index] = true;
        return true;
      }
    }

    public void AddRange(Point[] points)
    {
      foreach (Point point in points)
        Add(point);
    }

    /// <summary>
    /// Returns the number of points in the set.  This property is slow.
    /// </summary>
    public int Count
    {
      get
      {
        return ToArray().Length;
      }
    }

    public void Remove(Point point)
    {
      Remove(point.X, point.Y);
    }

    public void Remove(int x, int y)
    {
      int index = Index(x, y);

      if (_points[index])
        _points[index] = false;
      else
        throw new Exception("Cannot remove point.  Does not exist in dictionary.");
    }

    /// <summary>
    /// Returns true, if a point of the specified x, y coordinates exists in the set; false, otherwise;
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public bool Contains(int x, int y)
    {
      int index = Index(x, y);
      return (_points[index]);
    }

    /// <summary>
    /// Returns true, if the specified point exists in the set; false, otherwise;
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    public bool Contains(Point point)
    {
      return Contains(point.X, point.Y);
    }

    public Point[] ToArray()
    {
      List<Point> list = new List<Point>();
      for (int index = 0; index < Index(Width, Height); index++)
      {
        if (_points[index])
          list.Add(new Point(index % Width, index / Width));
      }
      return list.ToArray();
    }

    public SetOfPoints ToSetOfPoints()
    {
      return new SetOfPoints(ToArray());
    }

    public GridOfPoints(Size size) : this(size.Width, size.Height)
    {
    }

    public GridOfPoints(int width, int height)
    {
      Width = width;
      Height = height;
      _points = new bool[Index(Width, Height)];
    }

    public GridOfPoints(int width, int height, params Point[] points) : this(width, height)
    {
      AddRange(points);
    }
  }
}