namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents a mapping between a parallel card and the corresponding base/template card.
  /// </summary>
  public class GetParallelCardMap
  {
    /// <summary>
    /// Returns the unique identifier of the base/template card that the parallel card matches.
    /// </summary>
    public string TemplateCardGuid { get; set; } = default!;

    /// <summary>
    /// Returns the unique idenfifier of the parallel card.
    /// </summary>
    public string ParallelCardGuid { get; set; } = default!;
  }
}
