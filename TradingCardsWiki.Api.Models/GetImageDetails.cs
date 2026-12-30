namespace TradingCardsWiki.Api.Models
{
  public class GetImageDetails
  {
    /// <summary>
    /// Represents the image data.
    /// </summary>
    public string DataUrl { get; set; } = default!;

    /// <summary>
    /// Represents the content type of the image.
    /// </summary>
    public string ContentType { get; set; } = default!;

    /// <summary>
    /// Represents the filename for the image.
    /// </summary>
    public string Filename { get; set; } = default!;

    /// <summary>
    /// Represents the text detected in the image using OCR.
    /// </summary>
    public string? Text { get; set; } = default!;
  }
}
