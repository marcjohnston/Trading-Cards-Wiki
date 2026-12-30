namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents summary details for an image.
  /// </summary>
  public class NewImageDetails
  {
    /// <summary>
    /// Returns an in-line data Url of the image.
    /// </summary>
    public string DataUrl { get; set; } = default!;

    /// <summary>
    /// Returns the ID of the image.
    /// </summary>
    public int Id { get; set; } = default!;
  }
}
