namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  public struct Quadrilateral
  {
    public Point TopLeft { get; set; }
    public Point TopRight { get; set; }
    public Point BottomLeft { get; set; }
    public Point BottomRight { get; set; }

    public LineSegment TopLineSegment() => new LineSegment(TopLeft, TopRight);

    public LineSegment BottomLineSegment() => new LineSegment(BottomRight, BottomLeft);

    public LineSegment LeftLineSegment() => new LineSegment(BottomLeft, TopLeft);

    public LineSegment RightLineSegment() => new LineSegment(TopRight, BottomRight);

    /// <summary>
    /// Returns the size of the largest rectangle that can be formed inside of the quadrilateral.
    /// </summary>
    /// <returns></returns>
    public Size MaximalRectangle()
    {
      double topLength = TopLineSegment().Length;
      double bottomLength = BottomLineSegment().Length;
      double leftLength = LeftLineSegment().Length;
      double rightLength = RightLineSegment().Length;
      int newWidth = (int)(topLength < bottomLength ? topLength : bottomLength);
      int newHeight = (int)(leftLength < rightLength ? leftLength : rightLength);
      return new Size(newWidth, newHeight);
    }

    public Quadrilateral(Point topLeft, Point topRight, Point bottomLeft, Point bottomRight)
    {
      TopLeft = topLeft;
      TopRight = topRight;
      BottomLeft = bottomLeft;
      BottomRight = bottomRight;
    }

    public Quadrilateral(LineSegment topLineSegment, LineSegment bottomLineSegment, LineSegment leftLineSegment, LineSegment rightLineSegment) : 
      this(topLineSegment.Intersection(leftLineSegment), topLineSegment.Intersection(rightLineSegment), bottomLineSegment.Intersection(leftLineSegment), bottomLineSegment.Intersection(rightLineSegment))
    {
    }
  }
}