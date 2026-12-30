namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents details about the default card image.
  /// </summary>
  public class DefaultImage
  {
    /// <summary>
    /// Returns the unique identifier for the image to be used as the default for the card-set.
    /// </summary>
    public int ImageId { get; set; } = default!;

    /// <summary>
    /// True, if the card image is in a flipped orientation in relation to the card-set; false, otherwise.
    /// </summary>
    public bool FlippedOrientation { get; set; } = default!;
  }
}
