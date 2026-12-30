using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  /// <summary>
  /// Represents a parameter space that uses dictionaries to store the lines in the Hough Transform.  This parameter space won't be as fast as a the jagged array parameter space but used a lot less memory.
  /// </summary>
  /// <typeparam name="accumulatorBinType"></typeparam>
  public class DictionaryParameterSpace<accumulatorBinType> : ParameterSpace where accumulatorBinType : IAccumulatorBin
  {
    private readonly DualDictionary<int, int, BoxedAccumulatorBin<accumulatorBinType>> _accumulator = new DualDictionary<int, int, BoxedAccumulatorBin<accumulatorBinType>>();

    public override void Store(double theta, double r, Point point)
    {
      int thetaBinIndex = base.ComputeThetaBin(theta);
      int rBinIndex = base.ComputeRBin(r);
      if (!_accumulator.TryGetValue(thetaBinIndex, rBinIndex, out BoxedAccumulatorBin<accumulatorBinType> boxedBin))
      {
        boxedBin = Activator.CreateInstance<BoxedAccumulatorBin<accumulatorBinType>>();
        boxedBin.Bin.rBin = rBinIndex;
        boxedBin.Bin.ThetaBin = thetaBinIndex;
        _accumulator.Add(thetaBinIndex, rBinIndex, boxedBin);
      }

      boxedBin.Bin.AddPoint(theta, r, point);
    }

    public override IAccumulatorBin[] Bins()
    {
      var returnBins = new List<IAccumulatorBin>();
      foreach (BoxedAccumulatorBin<accumulatorBinType> boxedBin in _accumulator.Values())
        returnBins.Add(boxedBin.Bin);
      return returnBins.ToArray();
    }

    public DictionaryParameterSpace(double thetaAccuracy, double rAccuracy) : base(thetaAccuracy, rAccuracy)
    {
    }
  }
}
