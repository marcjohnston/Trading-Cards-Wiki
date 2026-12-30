using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers.RolesController
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side roles view.
  /// </summary>
  public class RolesMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side roles view.
    /// </summary>
    /// <param name="connectionId"></param>
    public RolesMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"roles";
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
        case RoleAddedEventData roleAddedEventData:
          if (roleAddedEventData.TriggeringConnectionId == null || roleAddedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).RoleAdded(roleAddedEventData.Role);
          break;
        case RoleDeletedEventData roleDeletedEventData:
          if (roleDeletedEventData.TriggeringConnectionId == null || roleDeletedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).RoleDeleted(roleDeletedEventData.Name);
          break;
        case RoleUpdatedEventData roleUpdatedEventData:
          if (roleUpdatedEventData.TriggeringConnectionId == null || roleUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).RoleUpdated(roleUpdatedEventData.Role);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}