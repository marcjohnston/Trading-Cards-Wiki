namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents a push notification message when a card-set is deleted.
  /// </summary>
  public class CardSetDeletedEventData : IEventData
  {
    /// <summary>
    /// The ID of the card-set that was deleted.
    /// </summary>
    public string CardSetGuid { get; set; } = default!;
  }
}
