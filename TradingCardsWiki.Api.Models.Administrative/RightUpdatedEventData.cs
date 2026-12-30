namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a user deleted push notification.
  /// </summary>
  public class RightUpdatedEventData : IEventData
  {
    public GetRight Right { get; set; } = default!;
  }
}
