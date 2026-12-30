namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public struct MonochromeColor : IColor
  {
    public bool White;

    public override string ToString()
    {
      return White.ToString();
    }

    public MonochromeColor(bool white)
    {
      White = white;
    }
  }
}