using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents an accumulator bin that tracks all of the points that belong to the accumulator.
  /// </summary>
  public struct InventoryAccumulatorBin : IAccumulatorBin, IComparable<InventoryAccumulatorBin>
  {
    private List<Point> _points;

    public Point[] Points
    {
      get
      {
        if (_points == null)
        {
          return null;
        }
        else
        {
          return _points.ToArray();
        }
      }
    }

    public HoughLine Line
    {
      get
      {
        return new HoughLine(ThetaBin, rBin);
      }
    }

    public int Count
    {
      get
      {
        if (_points == null)
        {
          return 0;
        }
        else
        {
          return _points.Count;
        }
      }
    }

    public void AddPoint(double theta, double r, Point point)
    {
      if (_points == null)
      {
        _points = new List<Point>();
      }

      _points.Add(point);
    }

    public int CompareTo(InventoryAccumulatorBin other)
    {
      return Count.CompareTo(other.Count);
    }

    public int rBin { get; set; }
    public int ThetaBin { get; set; }
  }
}
