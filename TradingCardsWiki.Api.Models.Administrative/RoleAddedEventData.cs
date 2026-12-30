namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a role added push notification.
  /// </summary>
  public class RoleAddedEventData : IEventData 
  {
    /// <summary>
    /// Represents the connection-id of the client initiating the trigger.  This is used to prevent the same-client from getting the notification.
    /// </summary>
    public string? TriggeringConnectionId { get; set; } = default!;
    public GetRole Role { get; set; } = default!;
  }
}
