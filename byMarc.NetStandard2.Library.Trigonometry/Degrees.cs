using System;

namespace byMarc.NetStandard2.Library.Trigonometry
{
  public class Degrees : Angle
  {
    public readonly double Value;

    public override Degrees ToDegrees()
    {
      return this;
    }

    public override Angle HalfCircle
    {
      get
      {
        return new Degrees(180);
      }
    }

    public override Radians ToRadians()
    {
      return new Radians(Value * Math.PI / 180);
    }

    public override Angle Subtract(Angle angle2)
    {
      return new Degrees(Value - angle2.ToDegrees().Value);
    }

    public override Angle Add(Angle angle2)
    {
      return new Degrees(Value + angle2.ToDegrees().Value);
    }

    public override Angle Reference()
    {
      double newValue = Value % 360;
      if (newValue < 0)
      {
        newValue += 360;
      }

      if (newValue <= 90)
      {
        return new Degrees(newValue);
      }
      else if (newValue <= 180)
      {
        return new Degrees(180 - newValue);
      }
      else if (Value <= 270)
      {
        return new Degrees(newValue - 180);
      }
      else
      {
        return new Degrees(360 - newValue);
      }
    }

    public override Angle Abs()
    {
      return new Degrees(Math.Abs(Value));
    }

    public override Angle Mod(Angle value)
    {
      return new Degrees(Value % value.ToDegrees().Value);
    }

    public override string ToString()
    {
      return Value.ToString() + " degrees";
    }

    public Degrees(double value)
    {
      Value = value;
    }
  }
}