using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents an accumulator that uses a two-dimensional array to store the lines in the Hough Transform.  This is the most basic implementation and often referenced in articles.  Two-dimensional arrays are slow in .Net.
  /// </summary>
  /// <typeparam name="accumulatorBinType"></typeparam>
  public class TwoDimensionalArrayParameterSpace<accumulatorBinType> : ParameterSpace where accumulatorBinType : IAccumulatorBin
  {
    private accumulatorBinType[,] _bins;
    public readonly int ThetaBinCount;
    public readonly int RBinCount;
    public readonly double MaxDistanceBetweenPoints;

    public IAccumulatorBin Bin(int theta, int r)
    {
      return _bins[theta, r];
    }

    public override void Store(double theta, double r, Point point)
    {
      int thetaBinIndex = base.ComputeThetaBin(theta);
      int rBinIndex = (int)((double)base.ComputeRBin(r) + RBinCount / (double)2);

      // Static scale As Double = MaxDistanceBetweenPoints * 2
      // Static offset As Double = RBinCount / 2
      // Dim thetaBinIndex As Integer = theta / Math.PI * ThetaBinCount - 1
      // Dim rBinIndex As Integer = r / scale * RBinCount + offset - 1

      _bins[thetaBinIndex, rBinIndex].AddPoint(theta, r, point);
    }

    public override IAccumulatorBin[] Bins()
    {
      var list = new List<IAccumulatorBin>();
      for (int thetaBinIndex = 0, loopTo = ThetaBinCount - 1; thetaBinIndex <= loopTo; thetaBinIndex++)
      {
        for (int rBinIndex = 0, loopTo1 = RBinCount - 1; rBinIndex <= loopTo1; rBinIndex++)
          list.Add(_bins[thetaBinIndex, rBinIndex]);
      }

      return list.ToArray();
    }

    public TwoDimensionalArrayParameterSpace(double thetaAccuracy, double rAccuracy, double maxDistanceBetweenPoints) : base(thetaAccuracy, rAccuracy)
    {
      MaxDistanceBetweenPoints = maxDistanceBetweenPoints;
      ThetaBinCount = (int)(Math.PI / thetaAccuracy);
      RBinCount = (int)(maxDistanceBetweenPoints / rAccuracy);
      _bins = new accumulatorBinType[ThetaBinCount + 1, RBinCount + 1];
      for (int thetaBinIndex = 0, loopTo = ThetaBinCount - 1; thetaBinIndex <= loopTo; thetaBinIndex++)
      {
        for (int rBinIndex = 0, loopTo1 = RBinCount - 1; rBinIndex <= loopTo1; rBinIndex++)
        {
          {
            var withBlock = _bins[thetaBinIndex, rBinIndex];
            withBlock.ThetaBin = thetaBinIndex;
            withBlock.rBin = rBinIndex;
          }
        }
      }
    }
  }
}
