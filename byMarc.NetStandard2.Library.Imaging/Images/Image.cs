using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Linq;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  /// <summary>
  /// Represents an image that has a defined set of pixels.
  /// </summary>
  /// <remarks></remarks>
  public abstract class Image<p> : IImage where p : IColor
  {
    public int Height { get; }
    public int Width { get; }
    public p[][] Pixel; // Y-first, then x.  The Pixel property type must be a structure (value type) to keep performance.  The IPixel interface acts as a class and is slow, so it cannot be the defined type; but it can act as a restriction to the generic type.

    public Size Size
    {
      get
      {
        return new Size(Width, Height);
      }
    }

    public p[] Pixels => Pixel.SelectMany((points) => points).ToArray();

    public Rectangle Rectangle
    {
      get
      {
        return new Rectangle(0, 0, Width, Height);
      }
    }

    public virtual IImage Clone()
    {
      var imageType = GetType();
      Image<p> copy = (Image<p>)Activator.CreateInstance(imageType, new object[] { Width, Height });
      for (int y = 0, loopTo = Height - 1; y <= loopTo; y++)
        copy.Pixel[y] = (p[])Pixel[y].Clone();
      return copy;
    }

    public Image<targetPixelFormat> ConvertTo<targetPixelFormat>(IImageFormatConverter converter) where targetPixelFormat : IColor
    {
      Image<targetPixelFormat> newImage = (Image<targetPixelFormat>)Activator.CreateInstance(converter.TargetImageFormat(), new object[] { Width, Height });
      for (int x = 0, loopTo = Width - 1; x <= loopTo; x++)
      {
        for (int y = 0, loopTo1 = Height - 1; y <= loopTo1; y++)
          newImage.Pixel[y][x] = (targetPixelFormat)converter.ConvertPixel(Pixel[y][x]);
      }

      return newImage;
    }

    public Image(int width, int height)
    {
      Width = width;
      Height = height;
      Pixel = new p[height][];
      for (int y = 0, loopTo = height - 1; y <= loopTo; y++)
        Pixel[y] = new p[width];
    }

    public Image(int width, int height, p[][] pixels)
    {
      Width = width;
      Height = height;
      Pixel = pixels;
    }
  }
}