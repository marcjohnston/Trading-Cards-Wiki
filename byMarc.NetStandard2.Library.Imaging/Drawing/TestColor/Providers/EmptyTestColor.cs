using byMarc.NetStandard2.Library.Imaging.Images;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class EmptyTestColor : ITestColor
  {
    public bool Test(IColor color)
    {
      return color == null;
    }
  }
}