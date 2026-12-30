using byMarc.NetStandard2.Library.Imaging.Primitives;

namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Records the pixels that were drawn into a SetOfPoints repository.
  /// </summary>
  /// <remarks></remarks>
  public class DrawPixelRecorder : IDrawPixel
  {
    public ISetOfPoints DrawnPixels { get; }

    public void Draw(int x, int y)
    {
      Draw(new Point(x, y));
    }

    public void Draw(Point p)
    {
      DrawnPixels.Add(p);
    }

    public bool Cancel()
    {
      return false;
    }

    /// <summary>
    /// Resets the recorder with no pixels recorded.
    /// </summary>
    public void Clear()
    {
      DrawnPixels.Clear();
    }

    public DrawPixelRecorder() : this(new SetOfPoints())
    {
    }

    public DrawPixelRecorder(ISetOfPoints drawnPixelsRepository)
    {
      DrawnPixels = drawnPixelsRepository;
    }
  }
}