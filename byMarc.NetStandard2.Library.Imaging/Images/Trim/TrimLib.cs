using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using System.Runtime.CompilerServices;

namespace byMarc.NetStandard2.Library.Imaging
{
  public static class TrimLib
  {
    /// <summary>
    /// Returns a rectangle that bounds an object.  The bounded object will touch all four edges of the rectangle boundaries.
    /// </summary>
    /// <param name="pixelText">A pixel test object that returns true if the pixel being tested should be trimmed; false if the pixel should not be trimmed.</param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static Rectangle? Trim(Rectangle rectangle, ITestPixel pixelText, bool eager = false)
    {
      // Perform minimal trimming.
      int x1 = rectangle.X1;
      int y1 = rectangle.Y1;
      int x2 = rectangle.X2;
      int y2 = rectangle.Y2;
      while (y1 <= y2)
      {
        for (int x = x1, loopTo = x2; x <= loopTo; x++)
        {
          if (!pixelText.Test(x, y1))
          {
            break;
          }
        }

        y1 += 1;
      }

      if (y1 > y2)
        return null;

      while (y2 > y1)
      {
        for (int x = x1, loopTo1 = x2; x <= loopTo1; x++)
        {
          if (!pixelText.Test(x, y2))
            break;
        }

        y2 -= 1;
      }

      if (y2 == 0)
        return null;

      while (x1 <= x2)
      {
        for (int y = y1, loopTo2 = y2; y <= loopTo2; y++)
        {
          if (!pixelText.Test(x1, y))
            break;
        }

        x1 += 1;
      }

      if (x1 > x2)
        return null;

      while (x2 > x1)
      {
        for (int y = y1, loopTo3 = y2; y <= loopTo3; y++)
        {
          if (!pixelText.Test(x2, y))
            break;
        }

        x2 -= 1;
      }

      if (x2 == 0)
        return null;

      if (eager)
      {
        // Perform maximal trimming.
        bool topDone = false;
        bool bottomDone = false;
        bool leftDone = false;
        bool rightDone = false;
        while (!topDone || !bottomDone || !rightDone || !leftDone)
        {
          int topCount = 0;
          int bottomCount = 0;
          int leftCount = 0;
          int rightCount = 0;
          if (!topDone)
          {
            for (int x = x1, loopTo4 = x2; x <= loopTo4; x++)
            {
              if (pixelText.Test(x, y1))
                topCount += 1;
            }

            if (topCount == 0)
              topDone = true;
          }

          if (!bottomDone)
          {
            for (int x = x1, loopTo5 = x2; x <= loopTo5; x++)
            {
              if (pixelText.Test(x, y2))
                bottomCount += 1;
            }

            if (bottomCount == 0)
              bottomDone = true;
          }

          if (!leftDone)
          {
            for (int y = y1, loopTo6 = y2; y <= loopTo6; y++)
            {
              if (pixelText.Test(x1, y))
                leftCount += 1;
            }

            if (leftCount == 0)
              leftDone = true;
          }

          if (!rightDone)
          {
            for (int y = y1, loopTo7 = y2; y <= loopTo7; y++)
            {
              if (pixelText.Test(x2, y))
                rightCount += 1;
            }

            if (rightCount == 0)
              rightDone = true;
          }

          if (!topDone && topCount > bottomCount && topCount > rightCount && topCount > leftCount)
          {
            y1 += 1;
            if (y1 > y2)
              return null;
          }
          else if (!bottomDone && bottomCount > rightCount && bottomCount > leftCount)
          {
            y2 -= 1;
            if (y2 < y1)
              return null;
          }
          else if (!rightDone && rightCount > leftCount)
          {
            x2 -= 1;
            if (x2 < x1)
              return null;
          }
          else if (!leftDone)
          {
            x1 += 1;
            if (x1 > x2)
              return null;
          }
        }
      }

      return (Rectangle?)Rectangle.FromLTRB(x1, y1, x2, y2);
    }

    public static Quadrilateral Trim(Quadrilateral quadrilateral, ITestPixel isBorderPixelTester)
    {
      Point topLeftIntersection = quadrilateral.TopLeft;
      Point topRightIntersection = quadrilateral.TopRight;
      Point bottomLeftIntersection = quadrilateral.BottomLeft;
      Point bottomRightIntersection = quadrilateral.BottomRight;

      // Determine the size of the final image.
      Size preTrimSize = quadrilateral.MaximalRectangle();
      int preTrimWidth = preTrimSize.Width;
      int preTrimHeight = preTrimSize.Height;

      int trimMax = preTrimWidth < preTrimHeight ? (int)(preTrimWidth * 0.1) : (int)(preTrimHeight * 0.1);
      DrawPixelRecorder topLineTrimDrawPixelRecorder = new DrawPixelRecorder();
      DrawPixelRecorder bottomLineTrimDrawPixelRecorder = new DrawPixelRecorder();
      DrawPixelRecorder leftLineTrimDrawPixelRecorder = new DrawPixelRecorder();
      DrawPixelRecorder rightLineTrimDrawPixelRecorder = new DrawPixelRecorder();
      BresenhamDrawLine topTrimLine = new BresenhamDrawLine(new TestThenDrawPixel(isBorderPixelTester, topLineTrimDrawPixelRecorder));
      BresenhamDrawLine bottomTrimLine = new BresenhamDrawLine(new TestThenDrawPixel(isBorderPixelTester, bottomLineTrimDrawPixelRecorder));
      BresenhamDrawLine leftTrimLine = new BresenhamDrawLine(new TestThenDrawPixel(isBorderPixelTester, leftLineTrimDrawPixelRecorder));
      BresenhamDrawLine rightTrimLine = new BresenhamDrawLine(new TestThenDrawPixel(isBorderPixelTester, rightLineTrimDrawPixelRecorder));
      for (int index = 0; index < trimMax; index++)
      {
        // Reset the drawn pixels for each loop.
        topLineTrimDrawPixelRecorder.Clear();
        bottomLineTrimDrawPixelRecorder.Clear();
        leftLineTrimDrawPixelRecorder.Clear();
        rightLineTrimDrawPixelRecorder.Clear();

        // Draw the lines and record the pixels that need to be trimmed.
        topTrimLine.Draw(quadrilateral.TopLeft, quadrilateral.TopRight);
        bottomTrimLine.Draw(quadrilateral.BottomLeft, quadrilateral.BottomRight);
        leftTrimLine.Draw(quadrilateral.TopLeft, quadrilateral.BottomLeft);
        rightTrimLine.Draw(quadrilateral.TopRight, quadrilateral.BottomRight);

        // Determine if line must be trimmed because there are non-intersection points found.
        bool topLineTrim = (topLineTrimDrawPixelRecorder.DrawnPixels.ToSetOfPoints().Difference(new SetOfPoints(quadrilateral.TopLeft, quadrilateral.TopRight)).Count > 0);
        bool bottomLineTrim = (bottomLineTrimDrawPixelRecorder.DrawnPixels.ToSetOfPoints().Difference(new SetOfPoints(quadrilateral.BottomLeft, quadrilateral.BottomRight)).Count > 0);
        bool leftLineTrim = (leftLineTrimDrawPixelRecorder.DrawnPixels.ToSetOfPoints().Difference(new SetOfPoints(quadrilateral.TopLeft, quadrilateral.BottomLeft)).Count > 0);
        bool rightLineTrim = (rightLineTrimDrawPixelRecorder.DrawnPixels.ToSetOfPoints().Difference(new SetOfPoints(quadrilateral.TopRight, quadrilateral.BottomRight)).Count > 0);

        // Determine if the intersection points need to be trimmed.
        bool topLeftPixelNeedsTrim = (topLineTrimDrawPixelRecorder.DrawnPixels.Contains(quadrilateral.TopLeft));
        bool topRightPixelNeedsTrim = (topLineTrimDrawPixelRecorder.DrawnPixels.Contains(quadrilateral.TopRight));
        bool bottomLeftPixelNeedsTrim = (topLineTrimDrawPixelRecorder.DrawnPixels.Contains(quadrilateral.BottomLeft));
        bool bottomRightPixelNeedsTrim = (topLineTrimDrawPixelRecorder.DrawnPixels.Contains(quadrilateral.BottomRight));

        // Check to see if the top-left pixel needs trimming.
        if (topLeftPixelNeedsTrim && !topLineTrim && !leftLineTrim)
        {
          // It does.  Check to see if the top-right pixel needs trimming.  If so, trim the top.
          if (topRightPixelNeedsTrim)
            topLineTrim = true;
          else if (bottomLeftPixelNeedsTrim)
            leftLineTrim = true;
          else
          {
            // Check to see if the top line has been trimmed more than the left line.
            if (quadrilateral.TopLeft.Y - topLeftIntersection.Y > quadrilateral.TopLeft.X - topLeftIntersection.X)
              // It has, trim the left side.
              leftLineTrim = true;
            else
              // It has not, trim the top.
              topLineTrim = true;
          }
        }

        if (topRightPixelNeedsTrim && !topLineTrim && !rightLineTrim)
        {
          // It does.  Check to see if the top-right pixel needs trimming.  If so, trim the top.
          if (topLeftPixelNeedsTrim)
            topLineTrim = true;
          else if (bottomRightPixelNeedsTrim)
            rightLineTrim = true;
          else
          {
            // Check to see if the top line has been trimmed more than the left line.
            if (quadrilateral.TopRight.Y - topRightIntersection.Y > topRightIntersection.X - quadrilateral.TopRight.X)
              // It has, trim the right side.
              rightLineTrim = true;
            else
              // It has not, trim the top.
              topLineTrim = true;
          }
        }

        // Check to see if the top-left pixel needs trimming.
        if (bottomLeftPixelNeedsTrim && !bottomLineTrim && !leftLineTrim)
        {
          // It does.  Check to see if the bottom-right pixel needs trimming.  If so, trim the bottom.
          if (bottomRightPixelNeedsTrim)
            bottomLineTrim = true;
          else if (topLeftPixelNeedsTrim)
            leftLineTrim = true;
          else
          {
            // Check to see if the bottom line has been trimmed more than the left line.
            if (bottomLeftIntersection.Y - quadrilateral.BottomLeft.Y > quadrilateral.BottomRight.X - bottomLeftIntersection.X)
              // It has, trim the left side.
              leftLineTrim = true;
            else
              // It has not, trim the bottom.
              bottomLineTrim = true;
          }
        }

        if (bottomRightPixelNeedsTrim && !bottomLineTrim && !rightLineTrim)
        {
          // It does.  Check to see if the bottom-right pixel needs trimming.  If so, trim the bottom.
          if (bottomLeftPixelNeedsTrim)
            bottomLineTrim = true;
          else if (topRightPixelNeedsTrim)
            rightLineTrim = true;
          else
          {
            // Check to see if the top line has been trimmed more than the left line.
            if (bottomLeftIntersection.Y - quadrilateral.BottomLeft.Y > bottomRightIntersection.X - quadrilateral.BottomRight.X)
              // It has, trim the right side.
              rightLineTrim = true;
            else
              // It has not, trim the bottom.
              bottomLineTrim = true;
          }
        }

        if (topLineTrim)
        {
          quadrilateral.TopLeft = quadrilateral.TopLeft.Offset(0, 1);
          quadrilateral.TopRight = quadrilateral.TopRight.Offset(0, 1);
        }
        if (bottomLineTrim)
        {
          quadrilateral.BottomLeft = quadrilateral.BottomLeft.Offset(0, -1);
          quadrilateral.BottomRight = quadrilateral.BottomRight.Offset(0, -1);
        }
        if (leftLineTrim)
        {
          quadrilateral.TopLeft = quadrilateral.TopLeft.Offset(1, 0);
          quadrilateral.BottomLeft = quadrilateral.BottomLeft.Offset(1, 0);
        }
        if (rightLineTrim)
        {
          quadrilateral.TopRight = quadrilateral.TopRight.Offset(-1, 0);
          quadrilateral.BottomRight = quadrilateral.BottomRight.Offset(-1, 0);
        }

        // If there were no lines trimmed, end the trimming.
        if (!topLineTrim && !bottomLineTrim & !leftLineTrim & !rightLineTrim)
          break;
      }
      return quadrilateral;
    }
  }
}