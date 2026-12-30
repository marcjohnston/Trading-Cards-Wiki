using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using TradingCardsWiki.www.Controllers;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Hubs
{
  /// <summary>
  /// Represents the server side of the signal-r connection.  This message hub uses the ConnectionsService singleton to 
  /// actively track the connections.  This class is transient and cannot store state data.
  /// </summary>
  public class SignalRMessageHub : Hub<ISignalRMessageHub>
  {
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHubContext;

    public SignalRMessageHub(IPushNotificationsService pushNotificationsService,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub)
    {
      PushNotificationsService = pushNotificationsService;
      SignalRMessageHubContext = signalRMessageHub;
    }

    /// <summary>
    /// Returns the ID of the current connection.
    /// </summary>
    public string ConnectionId => Context.ConnectionId;

    /// <summary>
    /// This method is fired when new connections are made.
    /// </summary>
    /// <returns></returns>
    public override Task OnConnectedAsync()
    {
      PushNotificationsService.Connected(SignalRMessageHubContext, ConnectionId);
      return base.OnConnectedAsync();
    }

    /// <summary>
    /// This method is fired when connections are closed.
    /// </summary>
    /// <param name="exception"></param>
    /// <returns></returns>
    public override Task OnDisconnectedAsync(Exception exception)
    {
      PushNotificationsService.Disconnected(SignalRMessageHubContext, ConnectionId);
      return base.OnDisconnectedAsync(exception);
    }
  }
}