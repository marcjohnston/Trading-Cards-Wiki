
namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public struct Size
  {
    public int Width { get; set; }
    public int Height { get; set; }

    public static bool operator ==(Size size1, Size size2)
    {
      return size1.Width == size2.Width && size2.Height == size2.Height;
    }

    public static bool operator !=(Size size1, Size size2)
    {
      return !(size1 == size2);
    }

    public override bool Equals(object obj)
    {
      return (obj.GetType() == GetType() && (this == (Size)obj));
    }

    public override int GetHashCode()
    {
      return Width.GetHashCode();
    }

    public System.Drawing.Size ToSystemSize()
    {
      return new System.Drawing.Size(Width, Height);
    }

    public static Size FromSystemSize(System.Drawing.Size size)
    {
      return new Size(size.Width, size.Height);
    }

    public Size(int width, int height)
    {
      Width = width;
      Height = height;
    }
  }
}