namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public struct AlphaColor : IColor
  {
    public bool Transparent; // = False

    public AlphaColor(bool transparent)
    {
      Transparent = transparent;
    }
  }
}