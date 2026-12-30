namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a user deleted push notification.
  /// </summary>
  public class AccountDeletedEventData : IEventData
  {
    public string EmailAddress { get; set; } = default!;
  }
}
