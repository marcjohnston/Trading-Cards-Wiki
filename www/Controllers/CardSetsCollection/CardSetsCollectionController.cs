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

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a controller for managing card-set resources.
  /// </summary>
  [Route("api/card-sets")]
  public class CardSetsCollectionController : RestController
  {
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub;
    private readonly ICardSetsProvider CardSetsProvider; // This is a scope service that is consumed by the CardSetService.
    private readonly IChecklistsProvider ChecklistsProvider;
    private readonly IImagesProvider ImagesProvider;
    private readonly IReleasesProvider ReleasesProvider;

    /// <summary>
    /// Instantiates a new card-set controller.
    /// </summary>
    /// <param name="releasesProvider"></param>
    /// <param name="cardSetsProvider"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    /// <param name="imagesProvider"></param>
    /// <param name="checklistsProvider"></param>
    public CardSetsCollectionController(ICardSetsProvider cardSetsProvider,
      IReleasesProvider releasesProvider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      IImagesProvider imagesProvider,
      IChecklistsProvider checklistsProvider,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      ReleasesProvider = releasesProvider;
      CardSetsProvider = cardSetsProvider;
      ChecklistsProvider = checklistsProvider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
      ImagesProvider = imagesProvider;
    }

    /// <summary>
    /// Returns summaries for all of the card-sets.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSetSummary[]>> FindAsync()
    {
      return await ProcessAnonymousAsync<GetCardSetSummary[]>(true, false, nameof(FindAsync), nameof(CardSetsCollectionController), async () =>
      {
        CardSetSummary[] cardSetSummaries = await CardSetsProvider.FindAsync();
        GetCardSetSummary[] getCardSetSummaries = cardSetSummaries.Select(_cardSetSummary => ToGetCardSetSummary(_cardSetSummary)).ToArray();
        return Ok(getCardSetSummaries);
      });
    }

    private GetCardSetSummary ToGetCardSetSummary(CardSetSummary cardSetSummary)
    {
      return new GetCardSetSummary()
      {
        CardSize = cardSetSummary.CardSize == null ? null : CardSizesController.CardSizesController.ToGetCardSizeDetails(cardSetSummary.CardSize),
        Id = cardSetSummary.Id,
        Numbering = cardSetSummary.Numbering,
        NumberOfCards = cardSetSummary.NumberOfCards,
        Title = cardSetSummary.Title
      };
    }

    /// <summary>
    /// Creates a new and empty cardset attached to an existing release.
    /// </summary>
    /// <param name="postCardSet"></param>
    /// <returns>The ID of the card-set.  The ID is needed to post images into the card-set.</returns>
    [HttpPost]
    [Authorize(Policy = "PostCardSet")]
    [Produces("application/json")]
    public async Task<ActionResult<string>> PostAsync([FromBody] PostCardSet postCardSet)
    {
      return await ProcessAsync<string>(true, nameof(PostAsync), nameof(CardSetsCollectionController), async () =>
      {
        if (postCardSet == null)
          return BadRequest("The new card-set was not supplied or parse correctly.");

        string? ownerUserName = await ReleasesProvider.GetOwnerUserNameAsync(postCardSet.ReleaseId);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || ownerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        AddCardSet addCardSet = new AddCardSet()
        {
          ReleaseId = postCardSet.ReleaseId
        };
        string guid = await CardSetsProvider.AddAsync(addCardSet);
        return Ok(guid);
      });
    }
  }
}
