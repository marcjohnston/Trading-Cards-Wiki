namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the new site-status mode.
  /// </summary>
  public class PutStatus
  {
    /// <summary>
    /// The new site-status.
    /// </summary>
    public int Mode { get; set; } = default!;
  }
}
