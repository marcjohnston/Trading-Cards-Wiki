using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Collections.Generic;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Analysis
{
  public class ScannedLine
  {
    public Point LeftPoint { get; set; }
    public Point RightPoint { get; set; }
    public LineFormula LineFormula { get; set; }
    public int PointCount { get; set; }

    public override string ToString()
    {
      return $"From {LeftPoint} to {RightPoint} hit {PointCount} points.";
    }

    public static ScannedLine Detect(Point[] points)
    {
      // Scan for a single line.
      int leftStart = 0;
      int leftEnd = points.Length / 2;
      int rightStart = points.Length / 2;
      int rightEnd = points.Length;
      List<ScannedLine> scanResults = new List<ScannedLine>();
      // Get the points to work with
      int leftPointIndex = leftStart;
      int rightPointIndex = rightEnd - 1;
      SetOfPoints setOfPoints = new SetOfPoints(points);
      while (leftPointIndex < leftEnd && rightPointIndex >= rightStart)
      {
        Point leftPoint = points[leftPointIndex];
        Point rightPoint = points[rightPointIndex];

        DrawPixelRecorder drawPixelRecorder = new DrawPixelRecorder();
        BresenhamDrawLine line = new BresenhamDrawLine(drawPixelRecorder);
        line.Draw(leftPoint, rightPoint);

        int count = 0;
        foreach (Point point in drawPixelRecorder.DrawnPixels.ToArray())
        {
          if (setOfPoints.Contains(point))
            count++;
        }

        scanResults.Add(new ScannedLine
        {
          LineFormula = LineFormula.FromCoordinates(leftPoint, rightPoint),
          LeftPoint = leftPoint,
          RightPoint = rightPoint,
          PointCount = count
        });

        leftPointIndex++;
        rightPointIndex--;
      }

      return scanResults.OrderByDescending((scanResult) => scanResult.PointCount).First();
    }
  }
}
