using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the return response for the GetMonitoringAudits.
  /// </summary>
  public class GetMonitorDetails
  {
    /// <summary>
    /// Represents the signal-r connection-id associated to the monitor.
    /// </summary>
    public string ConnectionId { get; set; } = default!;

    /// <summary>
    /// Represents the date and time that the monitor was started.
    /// </summary>
    public DateTime Started { get; set; } = default!;

    /// <summary>
    /// Represents a description of the resource being monitored.
    /// </summary>
    public string Description { get; set; } = default!;
  }
}
