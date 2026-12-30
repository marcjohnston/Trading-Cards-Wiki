using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// A PutPixel call back that creates multiple copies of an image by writing (putting pixel) to one or more images.
  /// </summary>
  /// <remarks></remarks>
  public class PutPixelCoupler : IPutPixel
  {
    public IPutPixel[] PutPixel { get; }

    public void Put(Primitives.Point point, IColor color)
    {
      Put(point.X, point.Y, color);
    }

    public void Put(int x, int y, IColor color)
    {
      foreach (IPutPixel putPixelCallBack in PutPixel)
        putPixelCallBack.Put(x, y, color);
    }

    public PutPixelCoupler(params IPutPixel[] putPixel)
    {
      PutPixel = putPixel;
    }
  }
}