using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis
{
  public class LRTBPoints
  {
    public Point[] TopPoints { get; set; }
    public Point[] BottomPoints { get; set; }
    public Point[] LeftPoints { get; set; }
    public Point[] RightPoints { get; set; }

    public static LRTBPoints DetectEdges(Size size, SetOfPoints shape)
    {
      int?[] topYExtent = new int?[size.Width];
      int?[] bottomYExtent = new int?[size.Width];
      int?[] leftXExtent = new int?[size.Height];
      int?[] rightXExtent = new int?[size.Height];
      foreach (Point point in shape)
      {
        if (!topYExtent[point.X].HasValue || point.Y < topYExtent[point.X])
          topYExtent[point.X] = point.Y;
        if (!bottomYExtent[point.X].HasValue || point.Y > bottomYExtent[point.X])
          bottomYExtent[point.X] = point.Y;
        if (!leftXExtent[point.Y].HasValue || point.X < leftXExtent[point.Y])
          leftXExtent[point.Y] = point.X;
        if (!rightXExtent[point.Y].HasValue || point.X > rightXExtent[point.Y])
          rightXExtent[point.Y] = point.X;
      }

      List<Point> topPointList = new List<Point>();
      List<Point> bottomPointList = new List<Point>();
      List<Point> leftPointList = new List<Point>();
      List<Point> rightPointList = new List<Point>();
      for (int x = 0; x < size.Width; x++)
      {
        if (topYExtent[x].HasValue)
          topPointList.Add(new Point(x, topYExtent[x].Value));
        if (bottomYExtent[x].HasValue)
          bottomPointList.Add(new Point(x, bottomYExtent[x].Value));
      }
      for (int y = 0; y < size.Height; y++)
      {
        if (leftXExtent[y].HasValue)
          leftPointList.Add(new Point(leftXExtent[y].Value, y));
        if (rightXExtent[y].HasValue)
          rightPointList.Add(new Point(rightXExtent[y].Value, y));
      }
      return new LRTBPoints()
      {
        TopPoints = topPointList.ToArray(),
        BottomPoints = bottomPointList.ToArray(),
        LeftPoints = leftPointList.ToArray(),
        RightPoints = rightPointList.ToArray()
      };
    }
  }
}
