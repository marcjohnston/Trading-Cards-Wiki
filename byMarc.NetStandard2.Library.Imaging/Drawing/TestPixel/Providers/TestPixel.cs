namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents a class that implements the ITestPixelCallBack interface.  It provides an override to the TestPixel(p as point) overload.
  /// </summary>
  /// <remarks></remarks>
  public class TestPixel : ITestPixel
  {
    public readonly IGetPixel GetPixelCallBack;
    public readonly ITestColor TestColorCallBack;

    public bool Test(Imaging.Primitives.Point p)
    {
      return this.Test(p.X, p.Y);
    }

    public bool Test(int x, int y)
    {
      return TestColorCallBack.Test(GetPixelCallBack.Get(x, y));
    }

    public TestPixel(IGetPixel getPixelCallBack, ITestColor testColorCallBack)
    {
      GetPixelCallBack = getPixelCallBack;
      TestColorCallBack = testColorCallBack;
    }
  }
}