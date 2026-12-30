using System;
using System.Drawing.Imaging;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class MonochromeBitmapConverter : IBitmapConverter<MonochromeColor>
  {
    public MonochromeColor FromSystemByteFormat(byte[] bytes, int index)
    {
      return new MonochromeColor(Convert.ToBoolean(bytes[index]));
    }

    public int BytesPerPixel()
    {
      return -8;
    }

    public PixelFormat SystemPixelFormat
    {
      get
      {
        return PixelFormat.Format1bppIndexed;
      }
    }

    public void ToSystemByteFormat(MonochromeColor pixel, byte[] bytes, int index)
    {
    }
  }
}