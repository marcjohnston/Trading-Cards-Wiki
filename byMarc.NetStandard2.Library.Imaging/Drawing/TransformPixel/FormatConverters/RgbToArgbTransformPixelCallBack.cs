using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class RgbToArgbTransformPixelCallBack : ITransformPixelCallBack
  {
    public readonly byte Alpha;

    public Images.IColor Transform(Images.IColor pixel)
    {
      {
        var withBlock = (RgbColor)pixel;
        return new ArgbColor(Alpha, withBlock.Red, withBlock.Green, withBlock.Blue);
      }
    }

    public RgbToArgbTransformPixelCallBack(byte alpha)
    {
      Alpha = alpha;
    }
  }
}