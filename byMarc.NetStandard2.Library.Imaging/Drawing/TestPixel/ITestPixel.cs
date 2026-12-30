
namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Defines an interface for an object that can test a pixel and return a true or false answer.
  /// </summary>
  /// <remarks></remarks>
  public interface ITestPixel
  {
    /// Returns a true or false value based on the result of the testing of a specific operation.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    bool Test(int x, int y);
    bool Test(Primitives.Point p);
  }
}