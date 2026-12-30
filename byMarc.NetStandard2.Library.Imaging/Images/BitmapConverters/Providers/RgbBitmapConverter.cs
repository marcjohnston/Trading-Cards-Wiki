using System.Drawing.Imaging;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class RgbBitmapConverter : IBitmapConverter<RgbColor>
  {
    public RgbColor FromSystemByteFormat(byte[] bytes, int index)
    {
      return new RgbColor(bytes[index + 2], bytes[index + 1], bytes[index]);
    }

    public int BytesPerPixel()
    {
      return 3;
    }

    public void ToSystemByteFormat(RgbColor pixel, byte[] bytes, int index)
    {
      {
        var withBlock = (Images.RgbColor)pixel;
        bytes[index] = withBlock.Blue;
        bytes[index + 1] = withBlock.Green;
        bytes[index + 2] = withBlock.Red;
      }
    }

    public PixelFormat SystemPixelFormat
    {
      get
      {
        return PixelFormat.Format24bppRgb;
      }
    }
  }
}