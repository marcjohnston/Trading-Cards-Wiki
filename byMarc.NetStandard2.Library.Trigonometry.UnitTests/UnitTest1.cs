using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace byMarc.NetStandard2.Library.Trigonometry
{
  [TestClass]
  public class UnitTests
  {
    [TestMethod]
    public void TestMethod1()
    {
      Angle angle = new Degrees(90);
      Assert.AreEqual(90, angle.ToRadians().ToDegrees().Value);
    }
  }
}
