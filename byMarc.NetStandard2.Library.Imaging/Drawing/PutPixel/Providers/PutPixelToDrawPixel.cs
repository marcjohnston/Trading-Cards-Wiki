using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class PutPixelToDrawPixel : IDrawPixel
  {
    public IGetPixel GetPixel { get; }
    public IPutPixel PutPixel { get; }

    public bool Cancel()
    {
      return false;
    }

    public void Draw(Point p)
    {
      Draw(p.X, p.Y);
    }

    public void Draw(int x, int y)
    {
      var pixel = GetPixel.Get(x, y);
      PutPixel.Put(x, y, pixel);
    }

    public PutPixelToDrawPixel(IGetPixel getPixelCallBack, IPutPixel putPixelCallBack)
    {
      GetPixel = getPixelCallBack;
      PutPixel = putPixelCallBack;
    }
  }
}