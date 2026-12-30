using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Implements the QueueLinear flood fill algorithm.
  /// </summary>
  public class QueueLinearFloodFill : IFloodFill
  {
    public int ImageWidth { get; }
    public int ImageHeight { get; }
    public ITestPixel TestPixel { get; }
    public IDrawPixel DrawPixel { get; }

    /// <summary>
    /// Finds the furthermost left and right boundaries of the fill area
    /// on a given y coordinate, starting from a given x coordinate, filling as it goes.
    /// Adds the resulting horizontal range to the queue of floodfill ranges,
    /// to be processed in the main loop.
    /// </summary>
    /// <param name="x">The x coordinate to start from.</param>
    /// <param name="y">The y coordinate to check at.</param>
    private FloodFillRange LinearFill(bool[] pixelsChecked, int x, int y)
    {
      // ***Find Left Edge of Color Area
      int lFillLoc = x;
      // the location to check/fill on the left
      // the byte index of the current location
      int pxIdx = ImageWidth * y + x;
      while (true)
      {
        // **fill with the color
        if (!pixelsChecked[pxIdx])
          DrawPixel?.Draw(lFillLoc, y);
        // **indicate that this pixel has already been checked and filled
        pixelsChecked[pxIdx] = true;
        // **de-increment
        lFillLoc -= 1;
        // de-increment counter
        pxIdx -= 1;
        // **exit loop if we're at edge of bitmap or color area
        if (lFillLoc <= 0 || pixelsChecked[pxIdx] || !TestPixel.Test(lFillLoc, y))
          break;
      }

      lFillLoc += 1;

      // ***Find Right Edge of Color Area
      int rFillLoc = x;
      // the location to check/fill on the left
      pxIdx = ImageWidth * y + x;
      while (true)
      {
        // **fill with the color
        if (!pixelsChecked[pxIdx])
          DrawPixel?.Draw(rFillLoc, y);
        // **indicate that this pixel has already been checked and filled
        pixelsChecked[pxIdx] = true;
        // **increment
        rFillLoc += 1;
        // increment counter
        pxIdx += 1;
        // increment byte index
        // **exit loop if we're at edge of bitmap or color area
        if (rFillLoc >= ImageWidth || pixelsChecked[pxIdx] || !TestPixel.Test(rFillLoc, y))
          break;
      }

      rFillLoc -= 1;
      return new FloodFillRange(lFillLoc, rFillLoc, y);
    }

    public QueueLinearFloodFill(Size size, ITestPixel testPixel, IDrawPixel drawPixel) : this(size.Width, size.Height, testPixel, drawPixel)
    {
    }

    public QueueLinearFloodFill(int imageWidth, int imageHeight, ITestPixel testPixel, IDrawPixel drawPixel)
    {
      ImageWidth = imageWidth;
      ImageHeight = imageHeight;
      TestPixel = testPixel;
      DrawPixel = drawPixel;
    }

    /// <summary>
    /// Fills the specified point on the bitmap with the currently selected fill color.
    /// </summary>
    /// <param name="imageWidth">The width of the image to perform the flood fill on.</param>
    /// <param name="imageHeight">The height of the image to perform the flood fill on.</param>
    /// <param name="x">The starting x coordinate to begin the flood fill from.</param>
    /// <param name="y">The starting y coordinate to begin the flood fill from.</param>
    /// <param name="testPixelCallBack">The object to perform the pixel testing.  This object must implement the IPixelTest interface and will only be provided the location of the pixel to test.  It is responsibility for knowing the source color, which is usually the color of the starting pixel, and the retrieving the color of the pixel it is testing.</param>
    /// <param name="drawPixelCallBack">An object to receive notifications of which pixels are filled by the flood fill operation.  The object will only receive the coordinates of the pixel to be filled once.  It is the responsibility of the object to perform any desired action, which is usually to change the pixel to a specific color.</param>
    /// <remarks></remarks>
    public void FloodFill(int x, int y)
    {
      var ranges = new Queue<FloodFillRange>();
      var pixelsChecked = new bool[ImageWidth * ImageHeight];

      // ***Do first call to floodfill.
      ranges.Enqueue(LinearFill(pixelsChecked, x, y));

      // ***Call floodfill routine while floodfill ranges still exist on the queue
      while (ranges.Count > 0)
      {
        // **Get Next Range Off the Queue
        var range = ranges.Dequeue();

        // **Check Above and Below Each Pixel in the Floodfill Range
        int downPxIdx = ImageWidth * (range.Y + 1) + range.StartX;
        // CoordsToPixelIndex(lFillLoc,y+1);
        int upPxIdx = ImageWidth * (range.Y - 1) + range.StartX;
        // CoordsToPixelIndex(lFillLoc, y - 1);
        int upY = range.Y - 1;
        // so we can pass the y coord by ref
        int downY = range.Y + 1;
        for (int i = range.StartX, loopTo = range.EndX; i <= loopTo; i++)
        {
          // *Start Fill Upwards
          // if we're not above the top of the bitmap and the pixel above this one is within the color tolerance
          if (range.Y > 0 && !pixelsChecked[upPxIdx] && TestPixel.Test(i, upY))
            ranges.Enqueue(LinearFill(pixelsChecked, i, upY));

          // *Start Fill Downwards
          // if we're not below the bottom of the bitmap and the pixel below this one is within the color tolerance
          if (range.Y < ImageHeight - 1 && !pixelsChecked[downPxIdx] && TestPixel.Test(i, downY))
            ranges.Enqueue(LinearFill(pixelsChecked, i, downY));

          downPxIdx += 1;
          upPxIdx += 1;
        }
      }
    }
  }
}