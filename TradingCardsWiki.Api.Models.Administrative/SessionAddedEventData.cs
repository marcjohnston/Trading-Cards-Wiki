namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data required for a connection added push notification.
  /// </summary>
  public class SessionAddedEventData : IEventData
  {
    public string ConnectionId { get; set; } = default!;
  }
}
