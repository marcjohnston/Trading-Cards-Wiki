namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the properties needed to update an image with the bitmap data.
  /// </summary>
  public class PutImage
  {
    /// <summary>
    /// Sets the filename associated to the image.
    /// </summary>
    public string Filename { get; set; } = default!;

    /// <summary>
    /// Identifies the unique identifier of the bitmap data associated to the image.
    /// </summary>
    public int Id { get; set; } = default!;
  }
}
