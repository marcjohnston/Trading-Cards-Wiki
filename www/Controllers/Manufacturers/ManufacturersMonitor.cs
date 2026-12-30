using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side manufacturers view.
  /// </summary>
  public class ManufacturersMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side manufacturers view.
    /// </summary>
    /// <param name="connectionId"></param>
    public ManufacturersMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"manufacturers";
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
        case ManufacturerAddedEventData manufacturerAddedEventData:
          if (manufacturerAddedEventData.TriggeringConnectionId == null || manufacturerAddedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).ManufacturerAdded(manufacturerAddedEventData.Manufacturer);
          break;
        case ManufacturerDeletedEventData manufacturerDeletedEventData:
          if (manufacturerDeletedEventData.TriggeringConnectionId == null || manufacturerDeletedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).ManufacturerDeleted(manufacturerDeletedEventData.Id);
          break;
        case ManufacturerUpdatedEventData manufacturerUpdatedEventData:
          if (manufacturerUpdatedEventData.TriggeringConnectionId == null || manufacturerUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).ManufacturerUpdated(manufacturerUpdatedEventData.Manufacturer);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}