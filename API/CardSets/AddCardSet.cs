namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents a new card-set to be added.
  /// </summary>
  public class AddCardSet
  {
    /// <summary>
    /// Specify the release the card-set belongs with.
    /// </summary>
    public int ReleaseId { get; set; } = default!;
  }
}
