namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a user added push notification.
  /// </summary>
  public class AccountAddedEventData : IEventData 
  {
    public GetAccount User { get; set; } = default!;
  }
}
