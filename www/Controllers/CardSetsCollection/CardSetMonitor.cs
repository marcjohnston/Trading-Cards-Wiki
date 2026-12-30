using Microsoft.AspNetCore.SignalR;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.Controllers.ImagesController;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a server-side monitor that pushed notifications for a client-side card-set view.
  /// </summary>
  public class CardSetMonitor : Monitor
  {
    /// <summary>
    /// The ID of the card-set that the client-side is viewing.
    /// </summary>
    public string CardSetGuid { get; }

    /// <summary>
    /// Returns a description of the resource being monitored.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
      return $"card-set: {CardSetGuid}";
    }

    /// <summary>
    /// Creates a new server-side monitor for a client-side card-set view.
    /// </summary>
    /// <param name="connectionId"></param>
    /// <param name="cardSetGuid"></param>
    public CardSetMonitor(string connectionId, string cardSetGuid) : base(connectionId)
    {
      CardSetGuid = cardSetGuid;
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
        case ImageUpdatedEventData imageUpdatedEventData:
          // An image was updated.  Check to see if it belongs to the card-set we are monitoring.
          if (imageUpdatedEventData.CardSetGuid == CardSetGuid)
            signalRMessageHub.Clients.Client(ConnectionId).ImageUpdated(imageUpdatedEventData.ImageId);
          return false;
        case CardSetUpdatedEventData cardSetUpdatedEventData:
          // A card-set was updated.  Check to see if it is the card-set we are monitoring.
          if (cardSetUpdatedEventData.CardSetGuid == CardSetGuid)
            signalRMessageHub.Clients.Client(ConnectionId).CardSetUpdated(cardSetUpdatedEventData.CardSet);
          return false;
        case CardSetDeletedEventData cardSetDeletedEventData:
          // A card-set was deleted.  Check to see if it was the card-set we are monitoring.
          if (cardSetDeletedEventData.CardSetGuid == CardSetGuid)
            signalRMessageHub.Clients.Client(ConnectionId).CardSetDeleted(cardSetDeletedEventData.CardSetGuid);

          // This monitor needs to be deleted.  Return true.
          return true;
      }

      // None of the events qualified.  Return false so that the monitor isn't deleted.
      return false;
    }
  }
}
