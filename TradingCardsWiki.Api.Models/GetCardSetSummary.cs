namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the summary of a card-set.  Typically provided as a list or array.
  /// </summary>
  public class GetCardSetSummary
  {
    /// <summary>
    /// Represents the size of the card.
    /// </summary>
    public GetCardSizeDetails? CardSize { get; set; } = default!;

    /// <summary>
    /// The unique identifier for the card-set.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// The numbering used by the card-set.  This numbering is typically in the format of the {first card}-{last-card}, if the number
    /// following a numeric sequence.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// The number of cards that the manufacturer released in the set.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// The title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
