using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side connections view.
  /// </summary>
  public class SessionsMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side connections view.
    /// </summary>
    /// <param name="connectionId"></param>
    public SessionsMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"connections";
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
        case SessionAddedEventData connectionAddedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).SessionAdded(connectionAddedEventData.ConnectionId);
          break;
        case SessionRemovedEventData connectionRemovedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).SessionRemoved(connectionRemovedEventData.ConnectionId);
          break;
      }

      // We do not need to delete this monitor.  Return false.
      return false;
    }
  }
}
