
using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class TestPixelToPutPixelCallBack<TColor> : PutPixel<TColor> where TColor : IColor
  {
    public ITestPixel TestPixel { get; }

    public override void Put(int x, int y, IColor pixel)
    {
      TestPixel.Test(x, y);
      base.Put(x, y, pixel);
    }

    public TestPixelToPutPixelCallBack(Image<TColor> image, ITestPixel testPixelCallBack) : base(image)
    {
      TestPixel = testPixelCallBack;
    }
  }
}