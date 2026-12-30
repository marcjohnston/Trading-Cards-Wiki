using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Analysis
{
  public static class Shapes
  {
    /// <summary>
    /// 
    /// </summary>
    /// <param name="rectangle"></param>
    /// <param name="borderTest"></param>
    /// <param name="maximumCount"></param>
    /// <returns></returns>
    public static SetOfPoints[] ExtractShapes(Rectangle rectangle, ITestPixel borderTest, int maximumCount = 500)
    {
      // Get the set of points bordering the edge of the image.
      SetOfPoints edgePoints = rectangle.EdgePoints();
      GridOfPoints borderPixels = new GridOfPoints(rectangle.Size); // Needs to be a fast GridOfPoints.
      SetOfPoints objectEdgePixels = new SetOfPoints();
      TestPixelRecorder testPixelRecorder = new TestPixelRecorder(borderTest, borderPixels, objectEdgePixels);
      QueueLinearFloodFill borderFloodFiller = new QueueLinearFloodFill(rectangle.Size, testPixelRecorder, null);
      foreach (Point point in edgePoints)
      {
        // Ensure the pixel has not been processed already and is in the border color tolerance.
        if (borderTest.Test(point) && !testPixelRecorder.Tested(point))
          borderFloodFiller.FloodFill(point.X, point.Y);
      }

      // Pull out the objects now.
      List<SetOfPoints> shapes = new List<SetOfPoints>();
      foreach (Point point in objectEdgePixels)
      {
        // Create a callback to store the points into the shape and make the pixel transparent.
        SetOfPoints shape = new SetOfPoints();
        IDrawPixel shapeDrawPixelRecorder = new DrawPixelCoupler(new DrawPixelRecorder(shape), new DrawPixelRecorder(borderPixels));
        ITestPixel pixelNotProcessedYet = new SetOfPointsPixelTester(borderPixels, false); // Need to use a fast GridOfPoints.
        QueueLinearFloodFill objectFloodFiller = new QueueLinearFloodFill(rectangle.Size, pixelNotProcessedYet, shapeDrawPixelRecorder);

        // The point object represents a floodfilled pixel that failed the test and belongs to an shape.
        // We need to perform a flood fill from each border failed pixel, accepting all continuous points, inserting each pixel into a SetOfPoints, while
        // ensuring we do not retest the same pixel.
        if (pixelNotProcessedYet.Test(point))
        {
          objectFloodFiller.FloodFill(point.X, point.Y);
          shapes.Add(shape);

          // Stop, if we have reached the maximum number of shapes.
          if (shapes.Count >= maximumCount)
            break;
        }
      }
      return shapes.ToArray();
    }
  }
}
