
namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public class VerticalLineFormula : Primitives.LineFormula
  {
    public double X;

    public override double? ComputeX(double y)
    {
      return X;
    }

    public override double? ComputeY(double x)
    {
      return default(double?);
    }

    public override Primitives.LineSegment ToLineSegment(int x1, int y1, int x2, int y2)
    {
      return new Primitives.LineSegment(X, y1, X, y2);
    }

    public VerticalLineFormula(double x)
    {
      X = x;
    }
  }
}