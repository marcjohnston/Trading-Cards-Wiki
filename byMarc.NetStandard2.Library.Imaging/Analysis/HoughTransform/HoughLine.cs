using System;

namespace byMarc.NetStandard2.Library.Imaging.Analysis.HoughTransform
{
  public class HoughLine : Imaging.Primitives.LineFormula
  {
    public override double? ComputeX(double y)
    {
      double cos = Math.Cos(Theta);
      if (cos == 0)
      {
        return default(double?); // Vertical line
      }

      return (R - y * Math.Sin(Theta)) / cos;
    }

    public override double? ComputeY(double x)
    {
      double sin = Math.Sin(Theta);
      if (sin == 0)
      {
        return default(double?); // Horizontal line
      }

      return (R - x * Math.Cos(Theta)) / sin;
    }

    public double Theta;
    public double R;

    public HoughLine(double theta, double r)
    {
      Theta = theta;
      R = r;
    }

    public override Imaging.Primitives.LineSegment ToLineSegment(int x1, int y1, int x2, int y2)
    {
      throw new NotImplementedException();
    }
  }
}