using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Checklists;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a controller for managing card lot resources.
  /// </summary>
  public class CardChecklistsCollectionController : RestController
  {
    private readonly IChecklistsProvider CardLotsProvider;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    /// <summary>
    /// Instantiates a new user card controller.
    /// </summary>
    /// <param name="cardLotsProvider"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    public CardChecklistsCollectionController(IChecklistsProvider cardLotsProvider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      CardLotsProvider = cardLotsProvider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Updates a card resource.
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="putChecklists"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutChecklist")]
    [Route("api/cards/{guid}/checklists")]
    [Produces("application/json")]
    public async Task<ActionResult> PutChecklistAsync([FromRoute] string guid, [FromBody] PutChecklist[] putChecklists)
    {
      return await ProcessAsync(true, nameof(PutChecklistAsync), nameof(CardChecklistsCollectionController), async () =>
      {
        if (putChecklists == null || putChecklists.Any(_putChecklist => _putChecklist == null))
          return base.BadRequest("One or more checklists to put were not supplied or parsed correctly.");

        // Fix nullable compatability
        foreach (PutChecklist putChecklist in putChecklists)
        {
          if (putChecklist.LotName == null)
            putChecklist.LotName = "";
        }

        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        UpdateCardChecklist updateCardChecklist = new UpdateCardChecklist()
        {
          CardGuid = guid,
          OnHand = putChecklists.Select(_cardLot => new UpdateChecklist()
          {
            AskValue = _cardLot.AskValue,
            Cost = _cardLot.Cost,
            Grade = _cardLot.Grade,
            LotName = _cardLot.LotName,
            Notes = _cardLot.Notes,
            PurchaseDate = _cardLot.PurchaseDate,
            Quantity = _cardLot.Quantity,
          }).ToArray(),
          UserName = currentUserName
        };

        await CardLotsProvider.UpdateCardAsync(updateCardChecklist);
        return base.Ok();
      });
    }
  }
}