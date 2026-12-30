using Microsoft.AspNetCore.SignalR;
using System;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;

namespace TradingCardsWiki.www.PushNotifications
{
  /// <summary>
  /// Represents a basic resource monitor.
  /// </summary>
  public abstract class Monitor
  {
    /// <summary>
    /// Returns the signal-r connection ID for the client.
    /// </summary>
    public string ConnectionId { get; }

    /// <summary>
    /// Returns the date and time when the monitor was started.
    /// </summary>
    public DateTime Started { get; } = DateTime.UtcNow;

    /// <summary>
    /// Processes a triggered event.
    /// </summary>
    /// <param name="signalRMessageHub">The transient scope signal-r message hub.  Notifications will be sent as needed.</param>
    public abstract bool EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData);

    /// <summary>
    /// Returns a GetMonitor model representing the resource monitor.
    /// </summary>
    /// <returns></returns>
    public GetMonitorDetails ToGetMonitor() => new GetMonitorDetails()
    {
      ConnectionId = ConnectionId,
      Started = Started,
      Description = ToString() ?? ""
    };

    /// <summary>
    /// Creates a new server-side monitor.
    /// </summary>
    /// <param name="connectionId"></param>
    public Monitor(string connectionId)
    {
      ConnectionId = connectionId;
    }
  }
}
