namespace byMarc.NetStandard2.Library.Imaging.Drawing
{
  /// <summary>
  /// Represents the interface a flood fill service needs to implement.
  /// </summary>
  public interface IFloodFill
  {
    /// <summary>
    /// Flood fill from a specific point.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    void FloodFill(int x, int y);
  }
}
