namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a role updated push notification.
  /// </summary>
  public class GenreUpdatedEventData : IEventData
  {
    /// <summary>
    /// Represents the connection-id of the client initiating the trigger.  This is used to prevent the same-client from getting the notification.
    /// </summary>
    public string? TriggeringConnectionId { get; set; } = default!;

    /// <summary>
    /// Returns the details of the genre that was updated.
    /// </summary>
    public GetGenreDetails Genre { get; set; } = default!;
  }
}
