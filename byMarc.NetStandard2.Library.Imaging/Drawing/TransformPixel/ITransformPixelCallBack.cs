using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines an interface for an object that can transform a pixel.
  /// </summary>
  /// <remarks></remarks>
  public interface ITransformPixelCallBack
  {
    IColor Transform(IColor pixel);
  }
}