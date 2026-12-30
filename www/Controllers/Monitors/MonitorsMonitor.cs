using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side monitors view.
  /// </summary>
  public class MonitorsMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side monitors view.
    /// </summary>
    /// <param name="connectionId"></param>
    public MonitorsMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"monitors";
    }

    /// <summary>
    /// Inspects events that are triggered and sends push notifications as needed to the client-side.
    /// </summary>
    /// <param name="signalRMessageHub"></param>
    /// <param name="eventData"></param>
    /// <returns></returns>
    public override bool EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData)
    {
      switch (eventData)
      {
        case MonitorAddedEventData monitorAddedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).MonitorAdded(monitorAddedEventData.Monitor);
          break;
        case MonitorRemovedEventData monitorRemovedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).MonitorRemoved(monitorRemovedEventData.ConnectionId);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}