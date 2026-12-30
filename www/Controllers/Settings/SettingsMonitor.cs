using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers.SettingsController
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side settings view.
  /// </summary>
  public class SettingsMonitor : Monitor
  {
    /// <summary>
    /// Creates a new server-side monitor for a client-side settings view.
    /// </summary>
    /// <param name="connectionId"></param>
    public SettingsMonitor(string connectionId) : base(connectionId)
    {
    }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"settings";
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
        case SettingAddedEventData settingAddedEventData:
          if (settingAddedEventData.TriggeringConnectionId == null || settingAddedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).SettingAdded(settingAddedEventData.Setting);
          break;
        case SettingDeletedEventData settingDeletedEventData:
          if (settingDeletedEventData.TriggeringConnectionId == null || settingDeletedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).SettingDeleted(settingDeletedEventData.Name);
          break;
        case SettingUpdatedEventData settingUpdatedEventData:
          if (settingUpdatedEventData.TriggeringConnectionId == null || settingUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).SettingUpdated(settingUpdatedEventData.Setting);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}