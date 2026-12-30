using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.CardSizesController
{
  [Route("api/card-sizes")]
  public class CardSizesController : RestController
  {
    private readonly ICardSizesProvider CardSizesProvider;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    public CardSizesController(ICardSizesProvider cardSizesProvider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      CardSizesProvider = cardSizesProvider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Returns all of the card-size resources.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSizeDetails[]>> FindAsync()
    {
      return await ProcessAnonymousAsync<GetCardSizeDetails[]>(true, false, nameof(FindAsync), nameof(CardSizesController), async () =>
      {
        return Ok(await CardSizesProvider.FindAsync());
      });
    }

    internal static GetCardSizeDetails ToGetCardSizeDetails(CardSizeDetails cardSizeDetails)
    {
      return new GetCardSizeDetails()
      {
        HeightInInches = cardSizeDetails.HeightInInches,
        Id = cardSizeDetails.Id,
        Title = cardSizeDetails.Title,
        WidthInInches = cardSizeDetails.WidthInInches
      };
    }

    /// <summary>
    /// Adds a new card-size resource.
    /// </summary>
    /// <param name="postCardSize"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "PostCardSize")]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSizeDetails>> PostAsync([FromBody] PostCardSize postCardSize)
    {
      return await ProcessAsync<GetCardSizeDetails>(true, nameof(PostAsync), nameof(CardSizesController), async () =>
      {
        if (postCardSize == null)
          return BadRequest("The card-size to post was not supplied or parsed correctly.");
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return StatusCode((int)HttpStatusCode.Forbidden);

        AddCardSize addCardSize = new AddCardSize()
        {
          HeightInInches = postCardSize.HeightInInches,
          Title = postCardSize.Title,
          OwnerUserName = currentUserName,
          WidthInInches = postCardSize.WidthInInches,
        };
        CardSizeDetails? cardSizeDetails = await CardSizesProvider.AddAsync(addCardSize);
        return Ok(ToGetCardSizeDetails(cardSizeDetails));
      });
    }

    /// <summary>
    /// Deletes a card-size resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete]
    [Authorize(Policy = "DeleteCardSize")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult> DeleteAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(Controllers.CardSizesController.CardSizesController), async () =>
      {
        CardSizeDetails cardSizeDetails = await CardSizesProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || cardSizeDetails.OwnerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        await CardSizesProvider.DeleteAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new CardSizeDeletedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Id = id
        });
        return base.Ok();
      });
    }

    /// <summary>
    /// Updates a card-size resource.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="putCardSize"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutCardSize")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSizeDetails>> PutAsync([FromRoute] int id, [FromBody] PutCardSize putCardSize)
    {
      return await ProcessAsync<GetCardSizeDetails>(true, nameof(PutAsync), nameof(CardSizesController), async () =>
      {
        if (putCardSize == null)
          return BadRequest("The card-size to put was not supplied or parsed correctly.");

        CardSizeDetails existingCardSizeDetails = await CardSizesProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || existingCardSizeDetails.OwnerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        UpdateCardSize updateCardSize = new UpdateCardSize()
        {
          HeightInInches = putCardSize.HeightInInches,
          Id = id,
          OwnerUserName = currentUserName,
          Title = putCardSize.Title,
          WidthInInches = putCardSize.WidthInInches
        };
        CardSizeDetails cardSizeDetails = await CardSizesProvider.UpdateAsync(updateCardSize);
        GetCardSizeDetails getCardSize = ToGetCardSizeDetails(cardSizeDetails);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new CardSizeUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          CardSize = getCardSize
        });

        return Ok(getCardSize);
      });
    }
  }
}