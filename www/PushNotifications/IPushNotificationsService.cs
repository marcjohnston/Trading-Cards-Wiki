using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;

namespace TradingCardsWiki.www.PushNotifications
{
  public interface IPushNotificationsService
  {
    /// <summary>
    /// Returns details about all of the monitors currently monitoring this resource.
    /// </summary>
    /// <returns></returns>
    public Monitor[] Monitors { get; }

    //public string[] Monitor(string connectionId);

    /// <summary>
    /// Returns an array of all of the connection-ids for the active connections.
    /// </summary>
    public string[] ActiveConnections { get; }

    /// <summary>
    /// Adds a monitor to capable of sending push notifications.
    /// </summary>
    /// <param name="monitor"></param>
    /// <returns></returns>
    public bool StartMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, Monitor monitor);

    public bool StopMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId);

    public bool StopMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, Monitor monitor);

    public void EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData);

    /// <summary>
    /// Adds a new connection to the current list.
    /// </summary>
    /// <param name="connectionId"></param>
    /// <remarks>This method is called from the Signal-R service when a client connects.</remarks>
    public void Connected(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId);

    /// <summary>
    ///  Remove a connection from the list.
    /// </summary>
    /// <param name="connectionId"></param>
    /// <remarks>This method is called by the Signal-R service when a client disconnects.</remarks>
    public void Disconnected(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId);
  }
}
