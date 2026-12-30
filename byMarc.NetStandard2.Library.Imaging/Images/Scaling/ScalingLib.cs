using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;

namespace byMarc.NetStandard2.Library.Imaging
{
  public static class NearestNeighborResizeLib
  {
    public static void ScaleRectangle(Size sourceRectangle, Size targetRectangle, IGetPixel getPixelCallBack, IPutPixel putPixelCallBack)
    {
      for (int y = 0, loopTo = targetRectangle.Height - 1; y <= loopTo; y++)
      {
        for (int x = 0, loopTo1 = targetRectangle.Width - 1; x <= loopTo1; x++)
        {
          int sourceX = (int)(Convert.ToDouble(x) / (Convert.ToDouble(targetRectangle.Width) - 1) * Convert.ToDouble(sourceRectangle.Width));
          int sourceY = (int)(Convert.ToDouble(y) / (Convert.ToDouble(targetRectangle.Height) - 1) * Convert.ToDouble(sourceRectangle.Height));
          var pixelColor = getPixelCallBack.Get(sourceX, sourceY);
          putPixelCallBack.Put(x, y, pixelColor);
        }
      }
    }
  }
}