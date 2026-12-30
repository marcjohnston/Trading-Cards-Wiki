using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers.CardSizesController
{
  public class CardSizesMonitor : Monitor
  {
    public CardSizesMonitor(string connectionId) : base(connectionId)
    {
    }

    public override string ToString()
    {
      return $"card-sizes";
    }

    public override bool EventTriggered(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub, IEventData eventData)
    {
      switch (eventData)
      {
        case CardSizeAddedEventData cardSizeAddedEventData:
          if (cardSizeAddedEventData.TriggeringConnectionId == null || cardSizeAddedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).CardSizeAdded(cardSizeAddedEventData.CardSize);
          break;
        case CardSizeDeletedEventData cardSizeDeletedEventData:
          if (cardSizeDeletedEventData.TriggeringConnectionId == null || cardSizeDeletedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).CardSizeDeleted(cardSizeDeletedEventData.Id);
          break;
        case CardSizeUpdatedEventData cardSizeUpdatedEventData:
          if (cardSizeUpdatedEventData.TriggeringConnectionId == null || cardSizeUpdatedEventData.TriggeringConnectionId != ConnectionId)
            signalRMessageHub.Clients.Client(ConnectionId).CardSizeUpdated(cardSizeUpdatedEventData.CardSize);
          break;
      }

      // We do not need to delete the monitor.  Return false.
      return false;
    }
  }
}