
namespace byMarc.NetStandard2.Library.Imaging.Images
{
  public struct HsbColor : IColor
  {
    public float Hue;
    public float Saturation;
    public float Brightness;

    public HsbColor(float hue, float saturation, float brightness)
    {
      Hue = hue;
      Saturation = saturation;
      Brightness = brightness;
    }
  }
}