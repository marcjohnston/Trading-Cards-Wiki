namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents a new card-set to be added.
  /// </summary>
  public class PostCardSet
  {
    /// <summary>
    /// The release to associate the card-set to.
    /// </summary>
    public int ReleaseId { get; set; } = default!;
  }
}
