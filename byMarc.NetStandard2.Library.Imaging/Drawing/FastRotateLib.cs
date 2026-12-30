using byMarc.NetStandard2.Library.Trigonometry;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public static class FastRotateLib
  {
    /// <summary>
    /// Rotates an image using the algorithm from "Tricks of the Game Programming Gurus" book.
    /// </summary>
    /// <param name="sourceRotateAround"></param>
    /// <param name="destination"></param>
    /// <param name="destinationRotateAround"></param>
    /// <param name="rotation"></param>
    /// <param name="getPixelCallBack">An object that retrieves the pixels from the source image.</param>
    /// <param name="putPixelCallBack">An object that puts the pixels into the destination image.</param>
    /// <remarks></remarks>
    public static void Rotate(Primitives.Point sourceRotateAround, Primitives.Rectangle destination, Primitives.Point destinationRotateAround, Angle rotation, IGetPixel getPixelCallBack, IPutPixel putPixelCallBack)
    {
      double rotateAngleInRadians = rotation.ToRadians().Value;
      double cosT = Math.Cos(rotateAngleInRadians);
      double sinT = Math.Sin(rotateAngleInRadians);
      for (int y = 0, loopTo = destination.Height - 1; y <= loopTo; y++)
      {
        double sourceX = (double)-destinationRotateAround.X * cosT + (double)(y - destinationRotateAround.Y) * sinT + (double)sourceRotateAround.X;
        double sourceY = (double)(y - destinationRotateAround.Y) * cosT - (double)-destinationRotateAround.X * sinT + (double)sourceRotateAround.Y;
        for (int x = 0, loopTo1 = destination.Width - 1; x <= loopTo1; x++)
        {
          putPixelCallBack.Put(x, y, getPixelCallBack.Get(Convert.ToInt32(sourceX), Convert.ToInt32(sourceY)));
          sourceX += cosT;
          sourceY -= sinT;
        }
      }
    }
  }
}