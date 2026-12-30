using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines an interface for an object that is capable of retrieving pixels from an image.
  /// </summary>
  /// <remarks></remarks>
  public interface IGetPixel
  {
    IColor Get(int x, int y);
    IColor Get(Imaging.Primitives.Point point);
  }
}