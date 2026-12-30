using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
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
  public class CardSetController : RestController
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
    public CardSetController(ICardSetsProvider cardSetsProvider,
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
    /// Returns an entire card-set.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Route("{guid}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSetDetails>> GetAsync([FromRoute] string guid)
    {
      return await ProcessAnonymousAsync<GetCardSetDetails>(true, false, nameof(GetAsync), nameof(CardSetController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new CardSetMonitor(connectionId, guid));

        CardSetDetails cardSetDetails = await CardSetsProvider.GetDetailsAsync(guid);
        return Ok(ToGetCardSetDetails(cardSetDetails));
      });
    }

    private GetCardSetDetails ToGetCardSetDetails(CardSetDetails cardSetDetails)
    {
      return new GetCardSetDetails()
      {
        AutoNumber = cardSetDetails.AutoNumber,
        AutoNumberFormat = cardSetDetails.AutoNumberFormat,
        Cards = cardSetDetails.Cards.Select(_card => ToGetCard(_card)).ToArray(),
        DefaultCardIndex = cardSetDetails.DefaultCardIndex,
        EdgeColor = cardSetDetails.EdgeColor,
        Numbering = cardSetDetails.Numbering,
        NumberOfBackFrames = cardSetDetails.NumberOfBackFrames,
        NumberOfCards = cardSetDetails.NumberOfCards,
        NumberOfFrontFrames = cardSetDetails.NumberOfFrontFrames,
        OrphanedImages = cardSetDetails.OrphanedImages.Select(_image => ToGetImageDetails(_image)).ToArray(),
        ReleaseId = cardSetDetails.ReleaseId,
        ReleaseOwnerUserName = cardSetDetails.ReleaseOwnerUserName,
        ReleasePrimaryGenreTitle = cardSetDetails.ReleasePrimaryGenreTitle,
        ReleaseTitle = cardSetDetails.ReleaseTitle,
        ReleaseYear = cardSetDetails.ReleaseYear,
        Size = cardSetDetails.Size == null ? null : CardSizesController.CardSizesController.ToGetCardSizeDetails(cardSetDetails.Size),
        SortOrder = (Api.Models.SortOrderEnum)cardSetDetails.SortOrder,
        ThicknessInPoints = cardSetDetails.ThicknessInPoints,
        Title = cardSetDetails.Title
      };
    }

    private GetCardDetails ToGetCard(CardDetails cardDetails)
    {
      return new GetCardDetails()
      {
        BackFace = ToGetCardFace(cardDetails.BackFace),
        FlippedOrientation = cardDetails.FlippedOrientation,
        FrontFace = ToGetCardFace(cardDetails.FrontFace),
        Guid = cardDetails.Guid.ToString(),
        Notes = cardDetails.Notes,
        Number = cardDetails.Number,
        Title = cardDetails.Title,
        TitleIsFrontCaption = cardDetails.TitleIsFrontCaption
      };
    }

    private GetCardFace ToGetCardFace(CardFaceDetails cardFaceDetails)
    {
      return new GetCardFace()
      {
        Caption = cardFaceDetails.Caption,
        DefaultFrameIndex = cardFaceDetails.DefaultFrameIndex,
        Id = cardFaceDetails.Id,
        Images = cardFaceDetails.Images.Select(_image => ToGetImageDetails(_image)).ToArray()
      };
    }

    internal GetImage ToGetImageDetails(ImageSummary imageDetails)
    {
      return new GetImage()
      {
        Filename = imageDetails.Filename,
        Id = imageDetails.Id
      };
    }

    /// <summary>
    /// Deletes a card-set resource.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    [HttpDelete]
    [Authorize(Policy = "DeleteCardSet")]
    [Route("{guid}")]
    [Produces("application/json")]
    public async Task<ActionResult> DeleteAsync([FromRoute] string guid)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(CardSetController), async () =>
      {
        CardSetSummary cardSetSummary = await CardSetsProvider.GetSummaryAsync(guid);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || cardSetSummary.OwnerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        await CardSetsProvider.DeleteAsync(guid);

        PushNotificationsService.EventTriggered(SignalRMessageHub, new CardSetDeletedEventData()
        {
          CardSetGuid = guid
        });

        return base.Ok();
      });
    }

    /// <summary>
    /// Updates a card-set resource.
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="putCardSet"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    [HttpPut]
    [Authorize(Policy = "PutCardSet")]
    [Route("{guid}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSetDetails>> PutAsync([FromRoute] string guid, [FromBody] PutCardSet putCardSet)
    {
      return await ProcessAsync< GetCardSetDetails>(true, nameof(PutAsync), nameof(CardSetController), async () =>
      {
        if (putCardSet == null)
          return BadRequest("The card-set to put was not supplied or parse correctly.");

        // Apply default values for non-nullability compatability.
        if (putCardSet.AutoNumberFormat == null)
          putCardSet.AutoNumberFormat = "";
        if (putCardSet.Numbering == null)
          putCardSet.Numbering = "";
        if (putCardSet.EdgeColor == null)
          putCardSet.EdgeColor = "";
        if (putCardSet.Title == null)
          putCardSet.Title = "";
        if (putCardSet.Cards == null)
          putCardSet.Cards = new PutCard[] {};
        if (putCardSet.OrphanedImages == null) 
          putCardSet.OrphanedImages = new PutImage[] {};
        foreach (PutCard putCard in putCardSet.Cards)
        {
          if (putCard.Notes == null)
            putCard.Notes = "";
          if (putCard.Number == null)
            putCard.Number = "";
          if (putCard.Title == null)
            putCard.Title = "";
          if (putCard.FrontFace == null || putCard.BackFace == null)
            return BadRequest();
          if (putCard.BackFace.Caption == null)
            putCard.BackFace.Caption = "";
          if (putCard.FrontFace.Caption == null)
            putCard.FrontFace.Caption = "";
          foreach (PutImage? putImage in putCard.BackFace.Images)
          {
            if (putImage != null && putImage.Filename == null)
              putImage.Filename = "";
          }
          foreach (PutImage? putImage in putCard.FrontFace.Images)
          {
            if (putImage != null && putImage.Filename == null)
              putImage.Filename = "";
          }
        }

        if (putCardSet.Title == "")
          return BadRequest();

        string ownerUserName = await CardSetsProvider.GetOwnerUserNameAsync(guid);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || ownerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        UpdateCardSet updateCardSet = new UpdateCardSet()
        {
          AutoNumber = putCardSet.AutoNumber,
          AutoNumberFormat = putCardSet.AutoNumberFormat,
          Cards = putCardSet.Cards.Select(_card => new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = _card.BackFace.Caption,
              DefaultFrameIndex = _card.BackFace.DefaultFrameIndex,
              Images = _card.BackFace.Images.Select(_image => _image == null ? null : new UpdateImage()
              {
                Filename = _image.Filename,
                Id = _image.Id
              }).ToArray(),
            },
            FlippedOrientation = _card.FlippedOrientation,
            FrontFace = new UpdateCardFace()
            {
              Caption = _card.FrontFace.Caption,
              DefaultFrameIndex = _card.FrontFace.DefaultFrameIndex,
              Images = _card.FrontFace.Images.Select(_image => _image == null ? null : new UpdateImage()
              {
                Filename = _image.Filename,
                Id = _image.Id
              }).ToArray(),
            },
            Guid = _card.Guid,
            Notes = _card.Notes,
            Number = _card.Number,
            Title = _card.Title,
            TitleIsFrontCaption = _card.TitleIsFrontCaption
          }).ToArray(),
          CardSizeId = putCardSet.CardSizeId,
          DefaultCardIndex = putCardSet.DefaultCardIndex,
          EdgeColor = putCardSet.EdgeColor,
          Guid = guid,
          Numbering = putCardSet.Numbering,
          NumberOfBackFrames = putCardSet.NumberOfBackFrames,
          NumberOfCards = putCardSet.NumberOfCards,
          NumberOfFrontFrames = putCardSet.NumberOfFrontFrames,
          OrphanedImages = putCardSet.OrphanedImages.Select(_image => new UpdateImage()
            {
              Filename = _image.Filename,
              Id = _image.Id
            }).ToArray(),
          SortOrder = (Providers.CardSets.SortOrderEnum)putCardSet.SortOrder,
          ThicknessInPoints = putCardSet.ThicknessInPoints,
          Title = putCardSet.Title
        };
        CardSetDetails cardSetDetails = await CardSetsProvider.UpdateAsync(updateCardSet);
        GetCardSetDetails getCardSetDetails = ToGetCardSetDetails(cardSetDetails);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new CardSetUpdatedEventData()
        {
          CardSet = getCardSetDetails,
          CardSetGuid = guid
        });
        return Ok(getCardSetDetails);
      });
    }
  }
}
