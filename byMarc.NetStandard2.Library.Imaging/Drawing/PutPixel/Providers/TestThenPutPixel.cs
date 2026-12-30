using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class TestThenPutPixel : IPutPixel
  {
    public ITestColor TestColorCallBack { get; }
    public IPutPixel PutPixelCallBack { get; }

    public void Put(Primitives.Point point, IColor pixel)
    {
      Put(point.X, point.Y, pixel);
    }

    public void Put(int x, int y, IColor pixel)
    {
      if (TestColorCallBack.Test(pixel))
        PutPixelCallBack.Put(x, y, pixel);
    }

    public TestThenPutPixel(ITestColor testColor, IPutPixel putPixel)
    {
      TestColorCallBack = testColor;
      PutPixelCallBack = putPixel;
    }
  }
}