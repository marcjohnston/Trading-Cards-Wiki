namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a user updated push notification.
  /// </summary>
  public class AccountUpdatedEventData : IEventData
  {
    public GetAccount User { get; set; } = default!;
  }
}
