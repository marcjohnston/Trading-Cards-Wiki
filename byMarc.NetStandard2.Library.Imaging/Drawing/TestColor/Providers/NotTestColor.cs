namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class NotTestColor : ITestColor
  {
    public readonly ITestColor TestColorCallBack;

    public bool Test(Images.IColor color)
    {
      return !TestColorCallBack.Test(color);
    }

    public NotTestColor(ITestColor testColorCallBack)
    {
      TestColorCallBack = testColorCallBack;
    }
  }
}