using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// <summary>
  /// Represents a set of points that supports basic set operators.
  /// </summary>
  /// <remarks>
  /// This is a heavy-weight object for performance.  A reference to each point is stored twice to facilitate fast enumeration and O(1) lookup.
  /// </remarks>
  public class SetOfPoints : ISetOfPoints, IEnumerable<Point>
  {
    private readonly Dictionary<int, HashSet<int>> _dictionaryOfPoints = new Dictionary<int, HashSet<int>>();
    private readonly List<Point> _pointList = new List<Point>();

    public void Clear()
    {
      _dictionaryOfPoints.Clear();
      _pointList.Clear();
    }

    public Point CenterOfMass()
    {
      if (_pointList.Count == 0)
        return default;

      long xSum = _pointList.Sum((point) => (long)point.X);
      long ySum = _pointList.Sum((point) => (long)point.Y);

      return new Point((int)((double)xSum / (double)_pointList.Count), (int)((double)ySum / (double)_pointList.Count));
    }

    /// <summary>
    /// Adds a point to the set and returns true, if the point was added; otherwise, false is returned when the point already existed.
    /// </summary>
    /// <param name="point"></param>
    public bool Add(Point point)
    {
      if (!_dictionaryOfPoints.TryGetValue(point.X, out HashSet<int> hashSet))
      {
        hashSet = new HashSet<int>();
        _dictionaryOfPoints.Add(point.X, hashSet);
      }

      // Add the point to the hashset.  If it gets added, add the point to the dictionary.
      if (hashSet.Add(point.Y))
      {
        _pointList.Add(point);
        return true;
      }
      else
        return false;
    }

    public void AddRange(Point[] points)
    {
      foreach (Point point in points)
        Add(point);
    }

    public int Count
    {
      get
      {
        return _pointList.Count;
      }
    }

    public void Remove(Point point)
    {
      Remove(point.X, point.Y);
    }

    public void Remove(int x, int y)
    {
      if (_dictionaryOfPoints.TryGetValue(x, out HashSet<int> hashSet))
      {
        if (hashSet.Remove(y))
        {
          if (hashSet.Count == 0)
            _dictionaryOfPoints.Remove(x);
          else
            _dictionaryOfPoints[x].Remove(y);
        }
      }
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
      if (_dictionaryOfPoints.TryGetValue(x, out HashSet<int> hashSet))
        return hashSet.Contains(y);
      else
        return false;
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

    public SetOfPoints Difference(SetOfPoints setOfPoints)
    {
      var resultSetOfPoints = new SetOfPoints();
      if (setOfPoints.Count > Count)
      {
        foreach (Point point in this)
        {
          if (!setOfPoints.Contains(point))
            resultSetOfPoints.Add(point);
        }
      }
      else
      {
        resultSetOfPoints.AddRange(ToArray());
        foreach (Point point in setOfPoints)
        {
          if (resultSetOfPoints.Contains(point))
            resultSetOfPoints.Remove(point);
        }
      }

      return resultSetOfPoints;
    }

    public SetOfPoints Union(SetOfPoints setOfPoints)
    {
      var resultSetOfPoints = new SetOfPoints();
      if (setOfPoints.Count > Count)
      {
        resultSetOfPoints.AddRange(setOfPoints.ToArray());
        foreach (Point point in this)
        {
          if (!resultSetOfPoints.Contains(point))
            resultSetOfPoints.Add(point);
        }
      }
      else
      {
        resultSetOfPoints.AddRange(ToArray());
        foreach (Point point in setOfPoints)
        {
          if (!resultSetOfPoints.Contains(point))
            resultSetOfPoints.Add(point);
        }
      }

      return resultSetOfPoints;
    }

    public SetOfPoints Intersection(SetOfPoints setOfPoints)
    {
      var resultSetOfPoints = new SetOfPoints();
      SetOfPoints scanSetOfPoints = (SetOfPoints)(setOfPoints.Count > Count ? this : setOfPoints);
      foreach (Point Point in scanSetOfPoints)
      {
        if (Contains(Point))
          resultSetOfPoints.Add(Point);
      }

      return resultSetOfPoints;
    }

    public Rectangle Extents()
    {
      int minX = _pointList.Min((point) => point.X);
      int maxX = _pointList.Max((point) => point.X);
      int minY = _pointList.Min((point) => point.Y);
      int maxY = _pointList.Max((point) => point.Y);
      return (Rectangle)Rectangle.FromLTRB(minX, minY, maxX, maxY);
    }

    public Point[] ToArray()
    {
      return _pointList.ToArray();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
      return _pointList.GetEnumerator();
    }

    public IEnumerator<Point> GetEnumerator()
    {
      return _pointList.GetEnumerator();
    }

    public SetOfPoints ToSetOfPoints()
    {
      return this;
    }

    public SetOfPoints()
    {
    }

    public SetOfPoints(params Point[] points)
    {
      AddRange(points);
    }
  }
}