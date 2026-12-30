using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public interface ITransformImage
  {
    IImage Transform(IImage image);
  }
}