namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents a linear range to be filled and branched from.
  /// </summary>
  internal struct FloodFillRange
  {
    public int StartX { get; }
    public int EndX { get; }
    public int Y { get; }

    public FloodFillRange(int startX, int endX, int y)
    {
      StartX = startX;
      EndX = endX;
      Y = y;
    }
  }
}