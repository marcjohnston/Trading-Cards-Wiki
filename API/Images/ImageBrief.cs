namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents a brief summary of an image.
  /// </summary>
  public class ImageBrief
  {
    /// <summary>
    /// Returns the unique identifier for the image.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the card-set the image is associated to.
    /// </summary>
    public string CardSetGuid { get; set; } = default!;
  }
}
