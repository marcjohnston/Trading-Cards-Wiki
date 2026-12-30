namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the event data needed for a genre added push notification.
  /// </summary>
  public class GenreAddedEventData : IEventData 
  {
    /// <summary>
    /// Represents the connection-id of the client initiating the trigger.  This is used to prevent the same-client from getting the notification.
    /// </summary>
    public string? TriggeringConnectionId { get; set; } = default!;

    /// <summary>
    /// Returns the details of the genre that was added.
    /// </summary>
    public GetGenreDetails Genre { get; set; } = default!;
  }
}
