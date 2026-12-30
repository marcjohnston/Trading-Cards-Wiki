using byMarc.NetStandard2.Library.Imaging.Images;
using System;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents an IDrawPixelCallBack object that adds or subtracts component colors from an Argb32Bit image.
  /// </summary>
  /// <remarks></remarks>
  public class Argb32BitDiffDrawPixelCallBack : IDrawPixel
  {
    public ArgbImage Image;
    public int Alpha;
    public int Red;
    public int Green;
    public int Blue;

    private byte AddValues(int value1, int value2)
    {
      int value = value1 + value2;
      if (value < 0)
      {
        return 0;
      }
      else if (value > 255)
      {
        return 255;
      }
      else
      {
        return Convert.ToByte(value);
      }
    }

    public void Draw(int x, int y)
    {
      if (x >= 0 && x < Image.Width && y >= 0 && y < Image.Height)
      {
        {
          var withBlock = Image.Pixel[y][x];
          withBlock.Alpha = AddValues(withBlock.Alpha, Alpha);
          withBlock.Red = AddValues(withBlock.Red, Red);
          withBlock.Green = AddValues(withBlock.Green, Green);
          withBlock.Blue = AddValues(withBlock.Blue, Blue);
        }
      }
    }

    public void Draw(Imaging.Primitives.Point p)
    {
      this.Draw(p.X, p.Y);
    }

    public bool Cancel()
    {
      return false;
    }

    public Argb32BitDiffDrawPixelCallBack(IImage image, int alpha, int red, int green, int blue)
    {
      Image = (ArgbImage)image;
      Alpha = alpha;
      Red = red;
      Green = green;
      Blue = blue;
    }
  }
}