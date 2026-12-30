namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public interface ISetOfPoints
  {
    int Count { get; }
    bool Add(Point point);
    void AddRange(Point[] points);

    /// <summary>
    /// Returns true, if the point specified by x, y exists in the set; false, otherwise.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    bool Contains(int x, int y);

    /// <summary>
    /// Returns true, if the specified point exists in the set; false, otherwise.
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    bool Contains(Point point);

    /// <summary>
    /// Removes the specified point from the set.
    /// </summary>
    /// <param name="point"></param>
    void Remove(Point point);

    /// <summary>
    /// Removes the point specified by x, y from the set.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    void Remove(int x, int y);

    /// <summary>
    /// Removes all points from the set.
    /// </summary>
    void Clear();

    Point[] ToArray();
    SetOfPoints ToSetOfPoints();
  }
}
