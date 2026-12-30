using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Diagnostics;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  public abstract class ParameterSpace
  {
    public abstract void Store(double theta, double r, Point point);
    public abstract IAccumulatorBin[] Bins();
    /// <summary>
    /// 
    /// </summary>
    /// <param name="theta"></param>
    /// <returns></returns>
    /// <remarks>The return value will be between 0 and 2*PI.
    /// </remarks>
    public int ComputeThetaBin(double theta)
    {
      return (int)(theta / ThetaAccuracy);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="r"></param>
    /// <returns></returns>
    /// <remarks>The return value will be between -(max distance between two points) and +(max distance between two points)</remarks>
    public int ComputeRBin(double r)
    {
      return (int)(r / rAccuracy);
    }

    public double ComputeR(int bin)
    {
      return rAccuracy * bin;
    }

    public double ComputeTheta(int bin)
    {
      return ThetaAccuracy * bin;
    }

    public readonly double ThetaAccuracy;
    public readonly double rAccuracy;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="thetaAccuracy">A rounding factor for theta.  Must be greater than 0.</param>
    /// <param name="rAccuracy">A rounding factor for r.  Must be greater than 0.</param>
    /// <remarks></remarks>
    public ParameterSpace(double thetaAccuracy, double rAccuracy)
    {
      Debug.Assert(thetaAccuracy > 0);
      Debug.Assert(rAccuracy > 0);
      ThetaAccuracy = thetaAccuracy;
      this.rAccuracy = rAccuracy;
    }
  }
}