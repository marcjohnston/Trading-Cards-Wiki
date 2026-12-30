using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{ 
  public class GenresMonitor : Monitor
  {
    public GenresMonitor(string connectionId) : base(connectionId)
    {
    }

    public override string ToString()
    {
      return $"genres";
    }

    public override bool EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData)
    {
      switch (eventData)
      {
        case GenreAddedEventData genreAddedEventData:
          if (genreAddedEventData.TriggeringConnectionId == null || genreAddedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).GenreAdded(genreAddedEventData.Genre);
          break;
        case GenreDeletedEventData genreDeletedEventData:
          if (genreDeletedEventData.TriggeringConnectionId == null || genreDeletedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).GenreDeleted(genreDeletedEventData.Id);
          break;
        case GenreUpdatedEventData genreUpdatedEventData:
          if (genreUpdatedEventData.TriggeringConnectionId == null || genreUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).GenreUpdated(genreUpdatedEventData.Genre);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}