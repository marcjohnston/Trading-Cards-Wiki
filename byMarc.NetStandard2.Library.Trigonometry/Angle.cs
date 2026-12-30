namespace byMarc.NetStandard2.Library.Trigonometry
{
  /// <summary>
  /// Represents the interface for an angle.
  /// </summary>
  public abstract class Angle
  {
    public abstract Degrees ToDegrees();
    public abstract Radians ToRadians();

    public abstract Angle HalfCircle { get; }

    public abstract Angle Subtract(Angle angle2);
    public abstract Angle Add(Angle angle2);

    public static Angle operator -(Angle angle1, Angle angle2)
    {
      return angle1.Subtract(angle2);
    }

    public static Angle operator +(Angle angle1, Angle angle2)
    {
      return angle1.Add(angle2);
    }

    public static bool operator >(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value > angle2.ToRadians().Value;
    }

    public static bool operator <(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value < angle2.ToRadians().Value;
    }

    public static bool operator >=(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value >= angle2.ToRadians().Value;
    }

    public static bool operator <=(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value <= angle2.ToRadians().Value;
    }

    public static bool operator ==(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value == angle2.ToRadians().Value;
    }

    public static bool operator !=(Angle angle1, Angle angle2)
    {
      return angle1.ToRadians().Value != angle2.ToRadians().Value;
    }

    public override bool Equals(object obj)
    {
      return (obj.GetType() == GetType() && this == (Angle)obj);
    }

    public override int GetHashCode()
    {
      return ToDegrees().GetHashCode();
    }

    public abstract Angle Abs();
    public abstract Angle Mod(Angle value);
    /// <summary>
    /// Returns the angle in the range of 0 to 180 degrees.
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    public abstract Angle Reference();

    public static Angle FindSmallest(params Angle[] angles)
    {
      Angle smallestAngle = null;
      double smallestRadians = 0;

      foreach (Angle angle in angles)
      {
        double radians = angle.ToRadians().Value;
        if (smallestAngle == null || radians < smallestRadians)
        {
          smallestRadians = radians;
          smallestAngle = angle;
        }
      }
      return smallestAngle;
    }

    public static Angle FindLargest(params Angle[] angles)
    {
      Angle largestAngle = null;
      double largestRadians = 0;

      foreach (Angle angle in angles)
      {
        double radians = angle.ToRadians().Value;
        if (largestAngle == null || radians > largestRadians)
        {
          largestRadians = radians;
          largestAngle = angle;
        }
      }
      return largestAngle;
    }
  }
}