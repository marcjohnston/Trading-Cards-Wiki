namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class TestThenDrawPixel : IDrawPixel
  {
    public readonly IDrawPixel DrawPixelCallBack;
    public readonly ITestPixel TestPixelCallBack;

    public bool Cancel()
    {
      return DrawPixelCallBack.Cancel();
    }

    public void Draw(Imaging.Primitives.Point p)
    {
      Draw(p.X, p.Y);
    }

    public void Draw(int x, int y)
    {
      if (TestPixelCallBack.Test(x, y))
        DrawPixelCallBack.Draw(x, y);
    }

    public TestThenDrawPixel(ITestPixel testPixelCallBack, IDrawPixel drawPixelCallBack)
    {
      DrawPixelCallBack = drawPixelCallBack;
      TestPixelCallBack = testPixelCallBack;
    }
  }
}