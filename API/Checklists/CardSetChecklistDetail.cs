namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents a brief summary of a card-set.
  /// </summary>
  public class CardSetChecklistDetail
  {
    /// <summary>
    /// Returns the number of actual cards in the release.  Does not represent the number of cards released by the manufacturer.
    /// </summary>
    public CardChecklistDetail[] CardChecklists { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the card-set.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns all of the card-set lots associated to the card-set.
    /// </summary>
    public ChecklistDetail[]? Checklists {get; set; } = default!;
  }
}
