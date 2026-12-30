using System.Drawing.Imaging;

namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public class ArgbBitmapConverter : IBitmapConverter<ArgbColor>
  {
    public ArgbColor FromSystemByteFormat(byte[] bytes, int index)
    {
      return new ArgbColor(bytes[index + 3], bytes[index + 2], bytes[index + 1], bytes[index]);
    }

    public int BytesPerPixel()
    {
      return 4;
    }

    public void ToSystemByteFormat(ArgbColor pixel, byte[] bytes, int index)
    {
      {
        var withBlock = (Images.ArgbColor)pixel;
        bytes[index] = withBlock.Blue;
        bytes[index + 1] = withBlock.Green;
        bytes[index + 2] = withBlock.Red;
        bytes[index + 3] = withBlock.Alpha;
      }
    }

    public PixelFormat SystemPixelFormat
    {
      get
      {
        return PixelFormat.Format32bppArgb;
      }
    }
  }
}