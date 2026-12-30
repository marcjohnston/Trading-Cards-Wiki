using byMarc.NetStandard2.Library.Imaging.Primitives;
using System;
using System.Drawing.Imaging;
using Bitmap = System.Drawing.Bitmap;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class ArgbImage : Image<ArgbColor>
  {
    public new ArgbImage Clone()
    {
      return (ArgbImage)base.Clone();
    }

    public static ArgbImage FromBitmap(Bitmap image)
    {
      var bd = image.LockBits(new System.Drawing.Rectangle(0, 0, image.Width - 1, image.Height - 1), ImageLockMode.ReadOnly, image.PixelFormat);
      // Get the address of the first line.
      var ptr = bd.Scan0;

      // Declare an array to hold the bytes of the bitmap.
      // This code is specific to a bitmap with 24 bits per pixels.
      // Only a positive (top-bottom) stride is supported at this time.
      int bytes = Math.Abs(bd.Stride) * image.Height;
      var rgbValues = new byte[bytes];
      // Copy the RGB values into the array.
      System.Runtime.InteropServices.Marshal.Copy(ptr, rgbValues, 0, bytes);

      // Set every third value to 255. A 24bpp image will look red.
      int scanIndex = 0;

      // Create the image, depending on what type of format the image was stored as.
      // Dim targetType As Type = BitmapToPixelFormat(bd.PixelFormat)
      ArgbImage c = (ArgbImage)Activator.CreateInstance(typeof(ArgbImage), new object[] { bd.Width + 1, bd.Height + 1 });
      if (bd.PixelFormat == PixelFormat.Format1bppIndexed)
      {
        int y = 0;
        int byteIndex = scanIndex;
        int x = 0;
        while (y < image.Height)
        {
          int andValue = 128;
          int shiftPlaces = 7;
          while (x < image.Width && andValue > 0)
          {
            int value = (rgbValues[byteIndex] & andValue) >> shiftPlaces;
            IColor pixel = new MonochromeColor(value == 1);
            c.Pixel[y][x] = (ArgbColor)pixel;
            x += 1;
            andValue >>= 1;
            shiftPlaces -= 1;
          }

          byteIndex += 1;
          if (x >= image.Width)
          {
            x = 0;
            y += 1;
            scanIndex += bd.Stride;
            byteIndex = scanIndex;
          }
        }

        image.UnlockBits(bd);
      }
      else if (bd.PixelFormat == PixelFormat.Format24bppRgb)
      {
        for (int y = 0, loopTo2 = image.Height - 1; y <= loopTo2; y++)
        {
          int byteIndex = scanIndex;
          for (int x = 0, loopTo3 = image.Width - 1; x <= loopTo3; x++)
          {
            c.Pixel[y][x] = new ArgbColor(255, rgbValues[byteIndex + 2], rgbValues[byteIndex + 1], rgbValues[byteIndex]);
            byteIndex += 3;
          }

          scanIndex += bd.Stride;
        }

        image.UnlockBits(bd);
      }
      else if (bd.PixelFormat == PixelFormat.Format32bppArgb)
      {
        for (int y = 0, loopTo = image.Height - 1; y <= loopTo; y++)
        {
          int byteIndex = scanIndex;
          for (int x = 0, loopTo1 = image.Width - 1; x <= loopTo1; x++)
          {
            c.Pixel[y][x] = new ArgbColor(rgbValues[byteIndex + 3], rgbValues[byteIndex + 2], rgbValues[byteIndex + 1], rgbValues[byteIndex]);
            byteIndex += 4;
          }

          scanIndex += bd.Stride;
        }

        image.UnlockBits(bd);
      }

      return c;
    }

    public Bitmap ToBitmap()
    {
      // With BitmapConverter()
      // Create the new bitmap.
      var newImage = new Bitmap(base.Width, base.Height, SystemPixelFormat);
      var newBd = newImage.LockBits(new System.Drawing.Rectangle(0, 0, Width, Height), ImageLockMode.ReadWrite, newImage.PixelFormat);
      var newPtr = newBd.Scan0;
      int newBytes = Math.Abs(newBd.Stride) * newBd.Height;
      var newrgbValues = new byte[newBytes];
      int newScanIndex = 0;

      for (int y = 0, loopTo = newBd.Height - 1; y <= loopTo; y++)
      {
        int pixelIndex = newScanIndex;
        for (int x = 0, loopTo1 = newBd.Width - 1; x <= loopTo1; x++)
        {
          this.ToSystemByteFormat(Pixel[y][x], newrgbValues, pixelIndex);
          pixelIndex += BytesPerPixel();
        }

        newScanIndex += newBd.Stride;
      }

      // Copy the RGB values back to the bitmap
      System.Runtime.InteropServices.Marshal.Copy(newrgbValues, 0, newPtr, newBytes);
      newImage.UnlockBits(newBd);
      return newImage;
    }

    public void ToSystemByteFormat(IColor pixel, byte[] bytes, int index)
    {
      {
        var argbPixel = (ArgbColor)pixel;
        bytes[index] = argbPixel.Blue;
        bytes[index + 1] = argbPixel.Green;
        bytes[index + 2] = argbPixel.Red;
        bytes[index + 3] = argbPixel.Alpha;
      }
    }

    public PixelFormat SystemPixelFormat
    {
      get
      {
        return PixelFormat.Format32bppArgb;
      }
    }

    public static ArgbColor FromSystemByteFormat(byte[] bytes, int index)
    {
      return new ArgbColor(bytes[index + 3], bytes[index + 2], bytes[index + 1], bytes[index]);
    }

    public int BytesPerPixel()
    {
      return 4;
    }

    public ArgbImage(Size size) : base(size.Width, size.Height)
    {
    }

    public ArgbImage(int width, int height) : base(width, height)
    {
    }

    public ArgbImage(int width, int height, ArgbColor[][] pixels) : base(width, height, pixels)
    {
    }
  }
}