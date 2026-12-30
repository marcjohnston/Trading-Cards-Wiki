namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the characteristics of a parallel card-set.
  /// </summary>
  public class GetParallelCardSet
  {
    /// <summary>
    /// Returns the unique identifier of the cardset that the parallel cardset is based on.
    /// </summary>
    public int TemplateCardSetId { get; set; } = default!;

    /// <summary>
    /// Returns a mapping for each card in the parallel cardset to the corresponding base/template card.
    /// </summary>
    public GetParallelCardMap[] Map { get; set; } = default!;
  }

}
