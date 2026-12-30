using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents an accumulator bin that only records the number of points in the bin.
  /// </summary>
  public struct CountOnlyAccumulatorBin : IAccumulatorBin, IComparable<InventoryAccumulatorBin>
  {
    private int _count;

    public int Count
    {
      get
      {
        return _count;
      }
    }

    public void AddPoint(double theta, double r, Point point)
    {
      _count += 1;
    }

    public int CompareTo(InventoryAccumulatorBin other)
    {
      return Count.CompareTo(other.Count);
    }

    public int rBin { get; set; }
    public int ThetaBin { get; set; }
  }
}
