using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side users view.
  /// </summary>
  public class AccountsMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side roles view.
    /// </summary>
    /// <param name="connectionId"></param>
    public AccountsMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"users";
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
        case AccountAddedEventData userAddedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).AccountAdded(userAddedEventData.User);
            break;
        case AccountDeletedEventData userDeletedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).AccountDeleted(userDeletedEventData.EmailAddress);
          break;
        case AccountUpdatedEventData userUpdatedEventData:
          signalRMessageHub.Clients.Client(ConnectionId).AccountUpdated(userUpdatedEventData.User);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}