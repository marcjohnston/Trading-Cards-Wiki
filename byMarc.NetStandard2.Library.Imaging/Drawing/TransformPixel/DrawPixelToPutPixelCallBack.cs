namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Converts a DrawPixelCallBack object into a PutPixelCallBack object.  The DrawPixelCallBack object does not receive the pixel that was sent through the PutPixel method.
  /// </summary>
  /// <remarks></remarks>
  public class DrawPixelToPutPixelCallBack : IPutPixel
  {
    public readonly IDrawPixel DrawPixelCallBack;

    public void Put(Primitives.Point point, Images.IColor pixel)
    {
      Put(point.X, point.Y, pixel);
    }

    public void Put(int x, int y, Images.IColor pixel)
    {
      DrawPixelCallBack.Draw(x, y);
    }

    public DrawPixelToPutPixelCallBack(IDrawPixel drawPixelCallBack)
    {
      DrawPixelCallBack = drawPixelCallBack;
    }
  }
}