
using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents the interface that a class or structure must implement to act as an accumulator bin.
  /// </summary>
  /// <remarks></remarks>
  public interface IAccumulatorBin
  {
    void AddPoint(double theta, double r, Point point);

    int Count { get; }
    int ThetaBin { get; set; }
    int rBin { get; set; }
  }
}