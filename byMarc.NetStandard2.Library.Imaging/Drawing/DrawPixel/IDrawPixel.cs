using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines an interface for an object that can draw a pixel in an image.
  /// </summary>
  /// <remarks></remarks>
  public interface IDrawPixel
  {
    void Draw(int x, int y);
    void Draw(Point p);
    bool Cancel();
  }
}