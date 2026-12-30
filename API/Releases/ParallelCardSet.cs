namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents the characteristics of a parallel card-set.
  /// </summary>
  public class ParallelCardSet
  {
    /// <summary>
    /// Returns the unique identifier of the cardset that the parallel cardset is based on.
    /// </summary>
    public int TemplateCardSetId { get; set; } = default!;

    /// <summary>
    /// Returns a mapping for each card in the parallel cardset to the corresponding base/template card.
    /// </summary>
    public ParallelCardMap[] Map { get; set; } = default!;
  }

}
