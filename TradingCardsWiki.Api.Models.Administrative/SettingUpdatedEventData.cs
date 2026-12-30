namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a role updated push notification.
  /// </summary>
  public class SettingUpdatedEventData : IEventData
  {
    /// <summary>
    /// Represents the connection-id of the client initiating the trigger.  This is used to prevent the same-client from getting the notification.
    /// </summary>
    public string? TriggeringConnectionId { get; set; } = default!;
    public GetSetting Setting { get; set; } = default!;
  }
}
