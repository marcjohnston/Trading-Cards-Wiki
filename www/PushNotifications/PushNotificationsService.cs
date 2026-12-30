using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;

namespace TradingCardsWiki.www.PushNotifications
{
  /// <summary>
  /// Represents a singleton that maintains the state of active signal-R connections.
  /// </summary>
  /// <remarks>
  /// A lock is needed for the Monitor, Connected and Disconnected so that the Monitor is able to get a quick 
  /// </remarks>
  public class PushNotificationsService : IPushNotificationsService
  {
    /// <summary>
    /// Represents all of the clients that are monitoring changes to the active connections.  The Key is the connection ID and is used
    /// to quickly remove the monitor, when the connection drops.  The values are objects that will send events back to each client 
    /// as needed.
    /// </summary>
    private readonly ConcurrentDictionary<string, Monitor> MonitorsDictionary = new ConcurrentDictionary<string, Monitor>();
    private readonly ConcurrentDictionary<string, bool> ActiveConnectionsDictionary = new ConcurrentDictionary<string, bool>();

    public string[] ActiveConnections => ActiveConnectionsDictionary.Keys.ToArray();

    /// <summary>
    /// Returns all of the currently registered monitors.
    /// </summary>
    /// <returns></returns>
    public Monitor[] Monitors => MonitorsDictionary.Values.ToArray();

    /// <summary>
    /// Adds a monitor to capable of sending push notifications.
    /// </summary>
    /// <param name="signalRMessageHub"></param>
    /// <param name="monitor"></param>
    /// <returns></returns>
    public bool StartMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, Monitor monitor)
    {
      // Only one monitor is allowed per client.  Remove any existing monitors.
      StopMonitoring(signalRMessageHub, monitor.ConnectionId);

      // Add the new monitor to the active monitoring.
      if (MonitorsDictionary.TryAdd(monitor.ConnectionId, monitor))
      {
        // Send an event that a new monitor was added.
        EventTriggered(signalRMessageHub, new MonitorAddedEventData()
        {
          Monitor = monitor.ToGetMonitor()
        });
        return true;
      }
      else
        return false;
    }

    /// <summary>
    /// Removes any monitoring associated to a specific connection-id.
    /// </summary>
    /// <param name="connectionId"></param>
    /// <returns>Returns true, if a monitor was found and removed; false, otherwise.</returns>
    public bool StopMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId)
    {
      if (MonitorsDictionary.TryGetValue(connectionId, out Monitor? existingMonitor))
      {
        StopMonitoring(signalRMessageHub, existingMonitor);
        return true;
      }
      else
        return false;
    }

    /// <summary>
    /// Removes a monitor from active monitoring.
    /// </summary>
    /// <param name="monitor"></param>
    /// <returns>Returns true, if the monitor was removed; false, otherwise.</returns>
    public bool StopMonitoring(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, Monitor monitor)
    {
      if (MonitorsDictionary.TryRemove(monitor.ConnectionId, out _))
      {
        // Send an event that a monitor was removed.
        EventTriggered(signalRMessageHub, new MonitorRemovedEventData()
        {
          ConnectionId = monitor.ConnectionId
        });

        return true;
      }
      else
        return false;
    }

    public void EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData) {
      // Keep a list of the monitors that need to be deleted.
      List<Monitor> monitorsToDelete = new List<Monitor>();

      // Loop through all of the current monitors.
      foreach (Monitor monitor in MonitorsDictionary.Values)
      {
        // Allow the monitor to generate push-notification messages as it sees fit.
        bool deleteMonitor = monitor.EventTriggered(signalRMessageHub, eventData);

        // Check to see if the monitor needs to be deleted.
        if (deleteMonitor)
          monitorsToDelete.Add(monitor);
      }

      // Now loop through the monitors to be deleted and remove them from the dictionary.
      foreach (Monitor monitor in monitorsToDelete)
        StopMonitoring(signalRMessageHub, monitor);
    }

    /// <summary>
    /// Adds a new signal-r connection to the actively tracked active connections.
    /// </summary>
    /// <param name="signalRMessageHub">
    /// The signal-r message hub.  This is passed in because this object is a singleton and the signal-r message hub is transient.
    /// </param>
    public void Connected(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId)
    {
      // Now add the connection to the active tracked list.  This is done after the notifications went out because the client isn't
      // supposed to get an event that the same client was added.
      ActiveConnectionsDictionary.TryAdd(connectionId, true);

      EventTriggered(signalRMessageHub, new SessionAddedEventData()
      {
        ConnectionId = connectionId
      });
    }

    /// <summary>
    /// Removes a connection ID from the actively tracked connection.  The connection that was disconnected is 
    /// removed from the listeners first, then the disconnect event is sent to the other listeners.
    /// </summary>
    /// <param name="signalRMessageHub">
    /// The signal-r message hub.  This is passed in because this object is a singleton and the signal-r message hub is transient.
    /// </param>
    public void Disconnected(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, string connectionId)
    {
      // Remove any monitoring that the connection may be holding.
      StopMonitoring(signalRMessageHub, connectionId);

      // Remove the connection from the active-connections.
      ActiveConnectionsDictionary.TryRemove(connectionId, out _);

      // Send an event that the connection was removed.
      EventTriggered(signalRMessageHub, new SessionRemovedEventData()
      {
        ConnectionId = connectionId
      });

    }
  }
}
