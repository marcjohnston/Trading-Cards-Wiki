using System;

namespace byMarc.NetStandard2.Library.Trigonometry
{
  public static class TrigonometricFormulas
  {
    /// <summary>
    /// Returns the hypotenuse of a right-angled triangle whose legs are x and y. Hypot is a mathematical function defined to calculate the length of the hypotenuse of a right-angle triangle. It was designed to avoid errors arising due to limited-precision calculations performed on computers. 
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public static double Hypot(double x, double y)
    {
      x = Math.Abs(x);
      y = Math.Abs(y);
      double t = Math.Min(x, y);
      x = Math.Max(x, y);
      t = t / x;
      return x * Math.Sqrt(1 + t * t);
    }

    /// <summary>
    /// Returns the versed sine of an angle.
    /// </summary>
    /// <param name="X"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static double Versine(Angle x)
    {
      return 1 - Cos(x);
    }

    /// <summary>
    /// Returns the versed cosine of an angle.
    /// </summary>
    /// <param name="X"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static double Coversine(Angle x)
    {
      return 1 - Sin(x);
    }

    /// <summary>
    /// Returns the haversed sine of an angle.
    /// </summary>
    /// <param name="X"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static double Haversine(Angle x)
    {
      return Versine(x) / 2;
    }

    /// <summary>
    /// Returns the exterior secant of an angle.
    /// </summary>
    /// <param name="x"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static double Exsecant(Angle x)
    {
      return Sec(x) - 1;
    }

    /// <summary>
    /// Returns the exterior cosecant of an angle.
    /// </summary>
    /// <param name="x"></param>
    /// <returns></returns>
    /// <remarks></remarks>
    public static double Excosecant(Angle x)
    {
      return Csc(x) - 1;
    }

    public static double Sin(Angle x)
    {
      return Math.Sin(x.ToRadians().Value);
    }

    public static double Cos(Angle x)
    {
      return Math.Cos(x.ToRadians().Value);
    }

    public static double Asin(double x)
    {
      return Math.Asin(x);
    }

    public static double Sinh(Angle x)
    {
      return Math.Sinh(x.ToRadians().Value);
    }

    public static double Acos(double x)
    {
      return Math.Acos(x);
    }

    public static double Cosh(Angle x)
    {
      return Math.Cosh(x.ToRadians().Value);
    }

    public static double Asinh(double x)
    {
      return Math.Log(x + Math.Sqrt(x * x + 1));
    }

    public static double Acosh(double x)
    {
      return Math.Log(x + Math.Sqrt(x * x - 1));
    }

    public static double Tan(Angle x)
    {
      return Math.Tan(x.ToRadians().Value);
    }

    public static double Ctan(Angle x)
    {
      return 1 / Tan(x);
    }

    public static double Atan(double x)
    {
      return Math.Atan(x);
    }

    public static double Tanh(Angle x)
    {
      return Math.Tanh(x.ToRadians().Value);
    }

    public static double Acot(double x)
    {
      return 1 / Acot(x);
    }

    public static double Coth(Angle x)
    {
      return Cosh(x) / Sinh(x);
    }

    public static double Atanh(double x)
    {
      return Math.Log((1 + x) / (1 - x)) / 2;
    }

    public static double Acoth(double x)
    {
      return Math.Log((x + 1) / (x - 1)) / 2;
    }

    public static double Sec(Angle x)
    {
      return 1 / Cos(x);
    }

    public static double Csc(Angle x)
    {
      return 1 / Sin(x);
    }

    public static double Asec(double x)
    {
      return 1 / Acos(x);
    }

    public static double Sech(Angle x)
    {
      return 1 / Cosh(x);
    }

    public static double Acsc(double x)
    {
      return 1 / Asin(x);
    }

    public static double Csch(Angle x)
    {
      return 1 / Sinh(x);
    }

    public static double Asech(double x)
    {
      return Math.Log(Math.Sqrt(1 / (x * x) - 1) + 1 / x);
    }

    public static double Acsch(double x)
    {
      return Math.Log(Math.Sqrt(1 + 1 / (x * x)) + 1 / x);
    }
  }
}