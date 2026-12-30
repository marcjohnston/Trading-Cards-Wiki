using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  public class TestPixelRecorder : ITestPixel
  {
    public ISetOfPoints PixelsPassed { get; }
    public ISetOfPoints PixelsFailed { get; }
    public ITestPixel TestPixel { get; }

    public bool Test(int x, int y)
    {
      return Test(new Point(x, y));
    }

    /// <summary>
    /// Returns true, if the specified pixel was tested; false, otherwise.
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    public bool Tested(Point p) => PixelsPassed.Contains(p) || PixelsFailed.Contains(p);

    public bool Test(Point p)
    {
      if (TestPixel.Test(p.X, p.Y))
      {
        PixelsPassed.Add(p);
        return true;
      }
      else
      {
        PixelsFailed.Add(p);
        return false;
      }
    }

    public TestPixelRecorder(ITestPixel testPixel) : this(testPixel, new SetOfPoints(), new SetOfPoints())
    {
    }

    public TestPixelRecorder(ITestPixel testPixel, ISetOfPoints pixelsPassedRepository, ISetOfPoints pixelsFailedRepository)
    {
      TestPixel = testPixel;
      PixelsPassed = pixelsPassedRepository;
      PixelsFailed = pixelsFailedRepository;
    }
  }
}