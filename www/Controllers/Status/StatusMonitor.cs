using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side settings view.
  /// </summary>
  public class StatusMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side settings view.
    /// </summary>
    /// <param name="connectionId"></param>
    public StatusMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"status";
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
        case StatusUpdatedEventData statusUpdatedEventData:
          if (statusUpdatedEventData.TriggeringConnectionId == null || statusUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).StatusUpdated(statusUpdatedEventData.Mode);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}