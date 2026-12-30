namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents eager trim options for the deskew process.
  /// </summary>
  public class EagerTrimOptions
  {
    /// <summary>
    /// Specify the maximum percentage allow for eager trim.
    /// </summary>
    public int MaximumPercentage { get; set; } = default!;
  }
}
