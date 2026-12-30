using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public static class BestFitLineLib
  {
    public static Imaging.Primitives.ILineFormula BestFitLine(Imaging.Primitives.Point[] points)
    {
      if (points.Length < 2)
      {
        return null;
      }

      var sumOfX = default(long);
      var sumOfY = default(long);
      var sumOfXSquared = default(long);
      var sumOfXTimesY = default(long);
      foreach (Imaging.Primitives.Point point in points)
      {
        sumOfX += (long)point.X;
        sumOfXSquared += (long)(point.X * point.X);
        sumOfXTimesY += (long)(point.X * point.Y);
        sumOfY += (long)point.Y;
      }

      double xMean = sumOfX / (double)points.Length;
      double yMean = sumOfY / (double)points.Length;
      double denominator = sumOfXSquared - Math.Pow(sumOfX, 2) / points.Length;
      if (denominator == 0)
      {
        return new Primitives.VerticalLineFormula(xMean);
      }

      double slope = (sumOfXTimesY - sumOfX * yMean) / denominator;
      double yIntercept = yMean - slope * xMean;
      return new Primitives.SlopeAndYInterceptLine(slope, yIntercept);
    }
  }
}