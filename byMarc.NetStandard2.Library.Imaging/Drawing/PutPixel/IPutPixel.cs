using byMarc.NetStandard2.Library.Imaging.Images;
using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines the interface for a service that puts pixels into an image.
  /// </summary>
  /// <remarks></remarks>
  public interface IPutPixel
  {
    void Put(int x, int y, IColor color);
    void Put(Point point, IColor color);
  }
}