namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public class HorizontalLineFormula : LineFormula
  {
    public double Y;

    public override double? ComputeX(double y)
    {
      return default;
    }

    public override double? ComputeY(double x)
    {
      return Y;
    }

    public HorizontalLineFormula(double y)
    {
      Y = y;
    }

    public override LineSegment ToLineSegment(int x1, int y1, int x2, int y2)
    {
      return new LineSegment(x1, Y, x2, Y);
    }
  }
}