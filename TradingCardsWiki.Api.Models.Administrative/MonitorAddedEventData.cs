namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details of a monitor added event.
  /// </summary>
  public class MonitorAddedEventData : IEventData
  {
    /// <summary>
    /// Represents the details of the monitor that was added.
    /// </summary>
    public GetMonitorDetails Monitor { get; set; } = default!;
  }
}
