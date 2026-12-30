namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public interface ILineFormula
  {
    double? ComputeX(double y);
    double? ComputeY(double x);
    LineSegment ToLineSegment(Point topLeftWindowPoint, Point bottomRightWindowPoint);
    LineSegment ToLineSegment(int x1, int y1, int x2, int y2);
    LineSegment ToLineSegment(Rectangle window);
  }
}