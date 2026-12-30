namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawPixelCallBack object that uses an ITestPixelCallBack object.  The ITestPixelCallBack object is essentially converted to an IDrawPixelCallBack.  The return value from the TestPixel method is ignored.
  /// </summary>
  /// <remarks></remarks>
  public class TestToDrawPixelCallBack : IDrawPixel
  {
    public ITestPixel PixelTest;

    public void Draw(int x, int y)
    {
      PixelTest.Test(x, y);
    }

    public void Draw(Imaging.Primitives.Point p)
    {
      Draw(p.X, p.Y);
    }

    public bool Cancel()
    {
      return false;
    }

    public TestToDrawPixelCallBack(ITestPixel pixelTest)
    {
      PixelTest = pixelTest;
    }
  }
}