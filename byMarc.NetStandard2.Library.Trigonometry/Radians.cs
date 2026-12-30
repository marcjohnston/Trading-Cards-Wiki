using System;

namespace byMarc.NetStandard2.Library.Trigonometry
{
  public class Radians : Angle
  {
    public readonly double Value;

    public override Degrees ToDegrees()
    {
      return new Degrees(Value * 180 / Math.PI);
    }

    public override Angle Reference()
    {
      double newValue = Value % (2 * Math.PI);
      if (newValue < 0)
      {
        newValue += 2 * Math.PI;
      }

      if (newValue <= Math.PI / 2)
      {
        return new Degrees(newValue);
      }
      else if (newValue <= Math.PI)
      {
        return new Degrees(Math.PI - newValue);
      }
      else if (Value <= Math.PI * 3 / 2)
      {
        return new Degrees(newValue - Math.PI);
      }
      else
      {
        return new Degrees(2 * Math.PI - newValue);
      }
    }

    public override Angle HalfCircle
    {
      get
      {
        return new Radians(Math.PI);
      }
    }

    public override Radians ToRadians()
    {
      return this;
    }

    public override Angle Subtract(Angle angle2)
    {
      return new Radians(Value - angle2.ToRadians().Value);
    }

    public override Angle Add(Angle angle2)
    {
      return new Radians(Value + angle2.ToRadians().Value);
    }

    public override Angle Mod(Angle value)
    {
      return new Radians(Value % value.ToRadians().Value);
    }

    public override Angle Abs()
    {
      return new Radians(Math.Abs(Value));
    }

    public override string ToString()
    {
      return Value.ToString() + " radians";
    }

    public Radians(double value)
    {
      Value = value;
    }
  }
}