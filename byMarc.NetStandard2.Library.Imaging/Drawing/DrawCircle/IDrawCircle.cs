namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines an interface for objects that can draw a circle.
  /// </summary>
  /// <remarks></remarks>
  public interface IDrawCircle
  {
    void DrawCircle(int x, int y, int radius);
    void DrawCircle(Primitives.Point point, int radius);
  }
}