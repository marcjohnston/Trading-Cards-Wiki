using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents the interface a line drawing service needs to implement.
  /// </summary>
  /// <remarks></remarks>
  public interface IDrawLineSegment
  {
    void Draw(int x1, int y1, int x2, int y2);
    void Draw(Point point1, Point point2);
    void Draw(LineSegment line);
  }
}