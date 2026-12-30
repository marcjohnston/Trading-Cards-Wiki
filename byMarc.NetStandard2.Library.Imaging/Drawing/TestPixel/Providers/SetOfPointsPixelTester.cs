using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Tests a pixel by checking its' presense in a SetOfPoint.
  /// </summary>
  public class SetOfPointsPixelTester : ITestPixel
  {
    public ISetOfPoints TestRepository { get; }
    public bool TrueForPassWhenContainsFalseForPassWhenNotContains { get; }

    public bool Test(int x, int y)
    {
      bool found = TestRepository.Contains(x, y);
      if (TrueForPassWhenContainsFalseForPassWhenNotContains)
        return found;
      else
        return !found;
    }

    public bool Test(Point p)
    {
      return Test(p.X, p.Y);
    }

    public SetOfPointsPixelTester(ISetOfPoints testRepository, bool trueForPassWhenContainsFalseForPassWhenNotContains = true)
    {
      TestRepository = testRepository;
      TrueForPassWhenContainsFalseForPassWhenNotContains = trueForPassWhenContainsFalseForPassWhenNotContains;
    }
  }
}
