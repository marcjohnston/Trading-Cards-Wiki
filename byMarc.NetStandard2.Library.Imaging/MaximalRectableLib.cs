using System.Collections.Generic;

namespace byMarc.NetStandard2.Library.Imaging
{
  /// <summary>
  /// The Maximal Rectangle Problem
  /// By David Vandevoorde, April 01, 1998
  /// Dr. Dobb's Journal
  /// </summary>
  /// <remarks></remarks>
  public static class MaximalRectangleLib
  {
    private static void Update_Cache(int x, int height, int[] cache, Drawing.ITestPixel testPixel)
    {
      for (int y = 0, loopTo = height - 1; y <= loopTo; y++)
      {
        if (testPixel.Test(x, y))
        {
          cache[y] += 1;
        }
        else
        {
          cache[y] = 0;
        }
      }
    }

    private static int Area(Primitives.Point topLeft, Primitives.Point bottomRight)
    {
      if (topLeft.X > bottomRight.X || topLeft.Y > bottomRight.Y)
        return 0;
      else
        return (bottomRight.X - topLeft.X + 1) * (bottomRight.Y - topLeft.Y + 1);
    }

    public static Primitives.Rectangle MaximalRectangle(Primitives.Size size, Drawing.ITestPixel testPixel)
    {
      return MaximalRectangleLib.MaximalRectangle(size.Width, size.Height, testPixel);
    }

    public static Primitives.Rectangle MaximalRectangle(int width, int height, Drawing.ITestPixel testPixel)
    {
      var stack = new Stack<Primitives.Point>();

      // Variables to keep track of the best rectangle so far: 
      var bestTopLeft = new Primitives.Point(0, 0);
      var bestBottomRight = new Primitives.Point(-1, -1);

      // The cache starts with all zeros: 
      var cache = new int[height + 1]; // c[0 .. M-1] = 0 // One extra element (closes all rectangles)
      for (int x = width - 1; x >= 0; x += -1)
      {
        Update_Cache(x, height, cache, testPixel);
        int widestOpenedRectangle = 0; // Width of widest opened rectangle 
        for (int y = 0, loopTo = height; y <= loopTo; y++)
        {
          if (cache[y] > widestOpenedRectangle) // Opening new rectangle(s)? 
          {
            stack.Push(new Imaging.Primitives.Point(y, widestOpenedRectangle));
            widestOpenedRectangle = cache[y];
          }

          if (cache[y] < widestOpenedRectangle) // Closing rectangle(s)? 
          {
            int w0;
            int y0;
            do
            {
              var poppedValue = stack.Pop();
              y0 = poppedValue.X;
              w0 = poppedValue.Y;
              if (widestOpenedRectangle * (y - y0) > Area(bestTopLeft, bestBottomRight))
              {
                bestTopLeft = new Primitives.Point(x, y0);
                bestBottomRight = new Primitives.Point(x + widestOpenedRectangle - 1, y - 1);
              }

              widestOpenedRectangle = w0;
            }
            while (cache[y] < widestOpenedRectangle);
            widestOpenedRectangle = cache[y];
            if (widestOpenedRectangle != 0) // Popped an active "opening"? 
            {
              stack.Push(new Primitives.Point(y0, w0));
            }
          }
        }
      }

      return (Primitives.Rectangle)Primitives.Rectangle.FromLTRB(bestTopLeft, bestBottomRight);
    }
  }
}