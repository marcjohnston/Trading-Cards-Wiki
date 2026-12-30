namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a genre added push notification.
  /// </summary>
  public class ManufacturerAddedEventData : IEventData 
  {
    /// <summary>
    /// Represents the connection-id of the client initiating the trigger.  This is used to prevent the same-client from getting the notification.
    /// </summary>
    public string? TriggeringConnectionId { get; set; } = default!;

    /// <summary>
    /// Returns the details of the manufacturer that was added.
    /// </summary>
    public GetManufacturerDetails Manufacturer { get; set; } = default!;
  }
}
