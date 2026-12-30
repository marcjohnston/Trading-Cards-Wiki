using byMarc.NetStandard2.Library.Imaging.Drawing;

namespace byMarc.NetStandard2.Library.Imaging
{
  public class AndTestColor
  {
    public class AndTestColorCallBack : ITestColor
    {
      public readonly ITestColor TestColorCallBack1;
      public readonly ITestColor TestColorCallBack2;

      public bool Test(Images.IColor color)
      {
        return TestColorCallBack1.Test(color) && TestColorCallBack2.Test(color);
      }

      public AndTestColorCallBack(ITestColor testColorCallBack1, ITestColor testColorCallBack2)
      {
        TestColorCallBack1 = testColorCallBack1;
        TestColorCallBack2 = testColorCallBack2;
      }
    }
  }
}