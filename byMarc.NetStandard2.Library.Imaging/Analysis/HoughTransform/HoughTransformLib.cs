using System;
using System.Diagnostics;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using Microsoft.VisualBasic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  public static class HoughTransformLib
  {
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameterSpace">A parameterSpace that stores all of the accumulator bins.</param>
    /// <param name="points">The points to analyze.</param>
    /// <remarks></remarks>
    public static void HoughTransform(ParameterSpace parameterSpace, Point[] points)
    {
      Debug.Assert(parameterSpace != null);
      int thetaCount = (int)(Math.PI / parameterSpace.ThetaAccuracy);
      double ts = Math.PI * parameterSpace.ThetaAccuracy;  // The domain for theta is 0 to 3.14159 or 180 degrees
      foreach (Point point in points)
      {
        double theta = 0;
        for (int t = 0, loopTo = thetaCount - 1; t <= loopTo; t++)  // We traverse the widest dimension to maximize the number of angles to process.
        {
          theta += ts; // The domain of theta is 0 to pi at intervals equivalent to the widest part of the image.  Theta represents radians.
          double r = (double)point.X * Math.Cos(theta) + (double)point.Y * Math.Sin(theta); // The domain for r is -hypoteneuse to +hypoteneuse
          parameterSpace.Store(theta, r, point);
        }
      }
    }
  }
}