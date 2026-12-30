using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Analysis
{
  public class DeskewLib
  {
    /// <summary>
    /// Rescans a quadrilateral into a rectangle of a given size.
    /// </summary>
    /// <param name="quadrilateral"></param>
    /// <param name="targetSize"></param>
    /// <param name="getPixel"></param>
    /// <param name="putPixel"></param>
    public static void Process(Quadrilateral quadrilateral, Size targetSize, IGetPixel getPixel, IPutPixel putPixel)
    {
      LineSegment deskewTopLineSegment = quadrilateral.TopLineSegment();
      LineSegment deskewBottomLineSegment = quadrilateral.BottomLineSegment();
      double topLineInterval = (double)deskewTopLineSegment.Length / (double)targetSize.Width;
      double bottomLineInterval = (double)deskewBottomLineSegment.Length / (double)targetSize.Width;

      double topX = (double)deskewTopLineSegment.X1;
      double bottomX = (double)deskewBottomLineSegment.X2;
      for (int xIndex = 0; xIndex < targetSize.Width; xIndex++)
      {
        double? topY = deskewTopLineSegment.YIntercept(topX);
        double? bottomY = deskewBottomLineSegment.YIntercept(bottomX);
        LineSegment innerLineSegment = new LineSegment(topX, topY.Value, bottomX, bottomY.Value);
        double innerLineInterval = (double)innerLineSegment.Length / (double)targetSize.Height;

        double innerY = innerLineSegment.Y1;
        for (int yIndex = 0; yIndex < targetSize.Height; yIndex++)
        {
          double? innerX = innerLineSegment.XIntercept(innerY);
          innerY += innerLineInterval;
          putPixel.Put(xIndex, yIndex, getPixel.Get((int)innerX, (int)innerY));
        }
        topX += topLineInterval;
        bottomX += bottomLineInterval;
      }
    }
  }
}
