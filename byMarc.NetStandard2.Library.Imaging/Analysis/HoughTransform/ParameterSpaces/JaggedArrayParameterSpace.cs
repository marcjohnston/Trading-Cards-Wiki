using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents a parameter space that uses an array of arrays (a.k.a. jagged) to store the lines in the Hough Transform.  This parameter space should be faster than a two-dimensional parameter space but it uses a lot more memory than the DictionaryParameterSpace and requires a MaxDistance parameter that needs to be computed.
  /// </summary>
  /// <remarks>
  /// </remarks>
  public class JaggedArrayParameterSpace<TAccumulatorBinType> : ParameterSpace where TAccumulatorBinType : IAccumulatorBin
  {
    private TAccumulatorBinType[][] _bins;
    public readonly int ThetaBinCount;
    public readonly int rBinCount;
    public readonly double MaxDistanceBetweenPoints;

    /// <summary>
    /// Returns a specific bin in the parameter space.
    /// </summary>
    /// <param name="theta"></param>
    /// <param name="r"></param>
    /// <returns></returns>
    public IAccumulatorBin Bin(int theta, int r)
    {
      return _bins[theta][r];
    }

    /// <summary>
    /// Adds a hough line and the point that produced the line into the parameter space.
    /// </summary>
    /// <param name="theta"></param>
    /// <param name="r"></param>
    /// <param name="point"></param>
    public override void Store(double theta, double r, Point point)
    {
      int thetaBinIndex = base.ComputeThetaBin(theta);
      int rBinIndex = base.ComputeRBin(r);
      _bins[thetaBinIndex][rBinIndex].AddPoint(theta, r, point);
    }

    /// <summary>
    /// Returns all of the bins in the accumulator.
    /// </summary>
    /// <returns></returns>
    public override IAccumulatorBin[] Bins()
    {
      var list = new List<IAccumulatorBin>();
      for (int thetaBinIndex = 0, loopTo = ThetaBinCount - 1; thetaBinIndex <= loopTo; thetaBinIndex++)
      {
        for (int rBinIndex = 0, loopTo1 = rBinCount - 1; rBinIndex <= loopTo1; rBinIndex++)
          list.Add(_bins[thetaBinIndex][rBinIndex]);
      }

      return list.ToArray();
    }
    /// <summary>
    /// </summary>
    /// <param name="thetaAccuracy">The double value that is used to round the number of digits on theta values.  Theta values range between 0 and PI.  A value of .1 would create 31 bins; a value of .01 would create 314 bins.  Value must be greater than zero.</param>
    /// <param name="rAccuracy">The number of digits to round r values to.  R values range between 0 and maxDistanceBetween points. A screen of 1024x768 has a diagonal max distance between points of 1280.  An rAccuracy of .1 would produce 12800 r bins.  Value must be greater than zero.</param>
    /// <param name="maxDistanceBetweenPoints"></param>
    /// <remarks></remarks>
    public JaggedArrayParameterSpace(double thetaAccuracy, double rAccuracy, double maxDistanceBetweenPoints) : base(thetaAccuracy, rAccuracy)
    {
      MaxDistanceBetweenPoints = maxDistanceBetweenPoints;
      ThetaBinCount = (int)(Math.PI / thetaAccuracy);
      rBinCount = (int)(maxDistanceBetweenPoints / rAccuracy);
      _bins = new TAccumulatorBinType[ThetaBinCount][];
      for (int thetaBinIndex = 0, loopTo = ThetaBinCount - 1; thetaBinIndex <= loopTo; thetaBinIndex++)
      {
        _bins[thetaBinIndex] = new TAccumulatorBinType[rBinCount];
        for (int rBinIndex = 0, loopTo1 = rBinCount - 1; rBinIndex <= loopTo1; rBinIndex++)
        {
          {
            var withBlock = _bins[thetaBinIndex][rBinIndex];
            withBlock.ThetaBin = thetaBinIndex;
            withBlock.rBin = rBinIndex;
          }
        }
      }
    }
  }
}
