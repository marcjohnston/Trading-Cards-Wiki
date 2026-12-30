namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents the additional properties of an image.
  /// </summary>
  public class ImageSummary
  {
    /// <summary>
    /// Returns the unique identifier of the image.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the filename for the image.
    /// </summary>
    public string Filename { get; set; } = default!;
  }
}
