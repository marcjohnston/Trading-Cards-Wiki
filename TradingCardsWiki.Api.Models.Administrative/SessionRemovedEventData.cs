namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data required for a connection removed push notification.
  /// </summary>
  public class SessionRemovedEventData : IEventData
  {
    public string ConnectionId { get; set; } = default!;
  }
}
