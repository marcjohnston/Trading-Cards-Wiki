namespace byMarc.NetStandard2.Library.Imaging.Primitives
{
  /// Represents the direction a line is pointing in 2D cartesian space.  A line can point into any of the 4 quadrants.  Aliases are provided for quadrant numbers.  Straight lines can also be detected.  Negative enumeration values represent straight lines and positive enumeration values represent non-straight lines.  Straight line enumeration values use bit fields for possible boolean math.  Quadrant enumeration values are equivalent to the quadrant number.  Boolean math is not possible for quadrant enumeraiton values.  The None enumeration is also provide if the points are identical.
  /// </summary>
  /// <remarks></remarks>
  public enum LineDirectionEnum
  {
    /// <summary>
    /// Indicates that the line is points straight up.  The x coordinates of the points are the same and the y coordinate of the start point is less than the y coordinate of the end point.
    /// </summary>
    /// <remarks></remarks>
    VerticalUp = -1,

    /// <summary>
    /// Indicates that the line is points straight down.  The x coordinates of the points are the same and the y coordinate of the start point is greater than the y coordinate of the end point.
    /// </summary>
    /// <remarks></remarks>
    VerticalDown = -2,

    /// <summary>
    /// Indicates that the line is points straight to the right.  The y coordinates of the points are the same and the x coordinate of the start point is less than the x coordinate of the end point.
    /// </summary>
    /// <remarks></remarks>
    HorizontalRight = -4,

    /// <summary>
    /// Indicates that the line is points straight to the left.  The y coordinates of the points are the same and the x coordinate of the start point is less than the x coordinate of the end point.
    /// </summary>
    /// <remarks></remarks>
    HorizontalLeft = -8,

    /// <summary>
    /// Indicates that both points are identical.
    /// </summary>
    /// <remarks></remarks>
    None = 0,

    /// <summary>
    /// Indicates that the line is points into quadrant I (top-right).  The x coordinate of the start point is less than the x coordinate of the end point and the y coordinate of the start point is less than the y coordinate or the end point.
    /// </summary>
    /// <remarks></remarks>
    FirstQuadrant = 1,

    /// <summary>
    /// Indicates that the line is points into quadrant II (top-left).  The x coordinate of the start point is greater than the x coordinate of the end point and the y coordinate of the start point is less than the y coordinate or the end point.
    /// </summary>
    /// <remarks></remarks>
    SecondQuadrant = 2,

    /// <summary>
    /// Indicates that the line is points into quadrant one (bottom-left).  The x coordinate of the start point is greater than the x coordinate of the end point and the y coordinate of the start point is greater than the y coordinate or the end point.
    /// </summary>
    /// <remarks></remarks>
    ThirdQuadrant = 3,

    /// <summary>
    /// Indicates that the line is points into quadrant one (bottom-right).  The x coordinate of the start point is less than the x coordinate of the end point and the y coordinate of the start point is greater than the y coordinate or the end point.
    /// </summary>
    /// <remarks></remarks>
    FourthQuadrant = 4,

    /// <summary>
    /// An alias for quadrant 1.
    /// </summary>
    /// <remarks></remarks>
    TopRightQuadrant = FirstQuadrant,

    /// <summary>
    /// An alias for quadrant 2.
    /// </summary>
    /// <remarks></remarks>
    TopLeftQuadrant = SecondQuadrant,

    /// <summary>
    /// An alias for quadrant 3.
    /// </summary>
    /// <remarks></remarks>
    BottomLeftQuadrant = ThirdQuadrant,

    /// <summary>
    /// An alias for quadrant 4.
    /// </summary>
    /// <remarks></remarks>
    BottomRightQuadrant = FourthQuadrant,

    /// <summary>
    /// An alias for quadrant 1.
    /// </summary>
    /// <remarks></remarks>
    I = FirstQuadrant,

    /// <summary>
    /// An alias for quadrant 2.
    /// </summary>
    /// <remarks></remarks>
    II = SecondQuadrant,

    /// <summary>
    /// An alias for quadrant 3.
    /// </summary>
    /// <remarks></remarks>
    III = ThirdQuadrant,

    /// <summary>
    /// An alias for quadrant 4.
    /// </summary>
    /// <remarks></remarks>
    IV = FourthQuadrant
  }
}