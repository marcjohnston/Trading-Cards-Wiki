using System;

namespace byMarc.NetStandard2.Library.DataUrl
{
  public static class DataUrl
  {
    public static string ConvertTo(byte[] bytes)
    {
      return $"data:image/jpeg;base64,{Convert.ToBase64String(bytes)}";
    }

    public static byte[] ConvertFrom(string dataUrl)
    {
      if (dataUrl == null)
        return null;
      int commaPos = dataUrl.IndexOf(',');
      if (commaPos < 0)
        return null;
      string header = dataUrl.Substring(0, commaPos);
      string[] headerTokens = header.Split(':');
      if (headerTokens.Length < 2 || headerTokens[0] != "data")
        return null;
      string[] dataTokens = headerTokens[1].Split(';');
      if (dataTokens.Length < 2 || dataTokens[1] != "base64")
        return null;
      string[] imageTokens = dataTokens[0].Split('/');
      if (imageTokens.Length < 2 || imageTokens[0] != "image")
        return null;
      string base64Data = dataUrl.Substring(commaPos + 1);
      return Convert.FromBase64String(base64Data);
    }
  }
}
