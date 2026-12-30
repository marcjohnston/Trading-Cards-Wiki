using TradingCardsWiki.Providers.CardSizes;

namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents the summary of a card-set.  Typically provided as a list or array.
  /// </summary>
  public class CardSetSummary
  {
    /// <summary>
    /// Returns the size of the card.
    /// </summary>
    public CardSizeDetails? CardSize { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the card-set.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the numbering used by the card-set.  This numbering is typically in the format of the {first card}-{last-card}, if the number
    /// following a numeric sequence.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// Returns the number of cards that the manufacturer released in the set.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// Returns the username of the owner.  The card-set owner is the owner of the release.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
