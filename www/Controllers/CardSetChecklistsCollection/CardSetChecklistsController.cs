using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.Providers.Releases;
using TradingCardsWiki.Providers.Checklists;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.www.Controllers.CardSetsController
{
  /// <summary>
  /// Represents a controller for managing card-set resources.
  /// </summary>
  [Route("api/card-sets")]
  public class CardSetChecklistsController : RestController
  {
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub;
    private readonly IChecklistsProvider ChecklistsProvider;

    /// <summary>
    /// Instantiates a new card-set controller.
    /// </summary>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    /// <param name="checklistsProvider"></param>
    public CardSetChecklistsController(
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      IChecklistsProvider checklistsProvider,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      ChecklistsProvider = checklistsProvider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Updates a card checklist resource.
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="putChecklists"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutChecklist")]
    [Route("{guid}/checklists")]
    [Produces("application/json")]
    public async Task<ActionResult> PutChecklistAsync([FromRoute] string guid, [FromBody] PutChecklist[] putChecklists)
    {
      return await ProcessAsync(true, nameof(PutChecklistAsync), nameof(CardSetChecklistsController), async () =>
      {
        if (putChecklists == null || putChecklists.Any(_putChecklist => _putChecklist == null))
          return base.BadRequest("One or more checklists to put were not supplied or parsed correctly.");

        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        UpdateCardSetChecklist updateCardSetLotSet = new UpdateCardSetChecklist()
        {
          CardSetGuid = guid,
          Checklists = putChecklists.Select(_cardLot => new UpdateChecklist()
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

        await ChecklistsProvider.UpdateCardSetAsync(updateCardSetLotSet);
        return base.Ok();
      });
    }
  }
}
