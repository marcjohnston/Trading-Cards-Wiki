using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.Providers.Releases;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.SiteStatus;
using TradingCardsWiki.Providers.Checklists;
using TradingCardsWiki.Api.Models;
using Microsoft.AspNetCore.Http;

namespace TradingCardsWiki.www.Controllers.ReleasesController
{
  /// <summary>
  /// Represents a controller for managing release resources.
  /// </summary>
  [Route("api/releases")]
  public class ReleasesController : RestController
  {
    private readonly IReleasesProvider ReleasesProvider;
    private readonly IChecklistsProvider ChecklistsProvider;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHubContext;

    /// <summary>
    /// Instantiates a new releases controller.
    /// </summary>
    /// <param name="releasesProvider"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="checklistsProvider"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="profilingProvider"></param>
    public ReleasesController(IReleasesProvider releasesProvider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      ISiteStatusSetting siteStatusProvider,
      IChecklistsProvider checklistsProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      ReleasesProvider = releasesProvider;
      ChecklistsProvider = checklistsProvider;
      SignalRMessageHubContext = signalRMessageHub;
    }

    /// <summary>
    /// Returns all of the release resources.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<GetReleaseSummary[]>> FindAsync()
    {
      return await ProcessAnonymousAsync<GetReleaseSummary[]>(true, false, nameof(FindAsync), nameof(ReleasesController), async () =>
      {
        // Get the collection from the API provider.
        ReleaseSummary[] releaseSummaries = await ReleasesProvider.FindAsync();

        // Get the connection ID from the request headers.
        return Ok(releaseSummaries.Select(_releaseSummary => ToGetReleaseSummary(_releaseSummary)).ToArray());
      });
    }

    private GetReleaseSummary ToGetReleaseSummary(ReleaseSummary releaseSummary)
    {
      return new GetReleaseSummary
      {
        CardSetCount = releaseSummary.CardSetCount,
        CardCount = releaseSummary.CardCount, 
        Comments = releaseSummary.Comments,
        Day = releaseSummary.Day,
        Id = releaseSummary.Id,
        ImageCount = releaseSummary.ImageCount,
        Manufacturer = releaseSummary.Manufacturer == null ? null : ManufacturersController.ManufacturersController.ToGetManufacturerDetails(releaseSummary.Manufacturer),
        Month = releaseSummary.Month,
        Title = releaseSummary.Title,
        Year = releaseSummary.Year
      };
    }

    /// <summary>
    /// Adds a new release resource.
    /// </summary>
    /// <param name="postRelease"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "PostRelease")]
    [Produces("application/json")]
    public async Task<ActionResult<GetReleaseSummary>> PostAsync([FromBody] PostRelease postRelease)
    {
      return await ProcessAsync<GetReleaseSummary>(true, nameof(PostAsync), nameof(ReleasesController), async () =>
      {
        if (postRelease == null)
          return BadRequest("The release to post was not supplied or parsed correctly.");

        // Provide default values for nullable fields as needed.
        if (postRelease.Comments == null)
          postRelease.Comments = "";
        if (postRelease.Title == null)
          postRelease.Title = "";
 
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return StatusCode((int)HttpStatusCode.Forbidden);

        // Post the release.
        AddRelease addRelease = new AddRelease
        {
          Comments = postRelease.Comments,
          Day = postRelease.Day,
          ManufacturerId = postRelease.ManufacturerId,
          Month = postRelease.Month,
          OwnerUserName = currentUserName,
          Title = postRelease.Title,
          Year = postRelease.Year
        };
        ReleaseSummary releaseSummary = await ReleasesProvider.AddAsync(addRelease);
        return Ok(ToGetReleaseSummary(releaseSummary));
      });
    }

    /// <summary>
    /// Returns a release resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Route("{id:int}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetReleaseDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetReleaseDetails>> GetAsync(int id)
    {
      return await ProcessAnonymousAsync<GetReleaseDetails>(true, false, nameof(GetAsync), nameof(ReleasesController), async () =>
      {
        string? currentUserName = GetOwnerName(User);

        try
        {
          ReleaseDetails releaseDetails = await ReleasesProvider.GetAsync(id);

          GetReleaseDetails getReleaseDetails = new GetReleaseDetails()
          {
            CardSets = releaseDetails.CardSets.Select(_cardSet => ToGetCardSetReleaseDetail(_cardSet)).ToArray(),
            Comments = releaseDetails.Comments,
            Day = releaseDetails.Day,
            Id = releaseDetails.Id,
            Manufacturer = releaseDetails.Manufacturer == null ? null : new GetManufacturerDetails()
            {
              Id = releaseDetails.Manufacturer.Id,
              Name = releaseDetails.Manufacturer.Name
            },
            Month = releaseDetails.Month,
            OwnerUserName = releaseDetails.OwnerUserName,
            Title = releaseDetails.Title,
            Year = releaseDetails.Year
          };
          return Ok(getReleaseDetails);
        }
        catch (NotFoundException)
        {
          return NotFound();
        }
      });
    }

    /// <summary>
    /// Returns a release resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "PutChecklist")]
    [Route("{id:int}/checklists")]
    [Produces("application/json")]
    public async Task<ActionResult<GetCardSetChecklist[]>> GetChecklistAsync(int id)
    {
      return await ProcessAnonymousAsync<GetCardSetChecklist[]>(true, false, nameof(GetChecklistAsync), nameof(ReleasesController), async () =>
      {
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return StatusCode((int)HttpStatusCode.Forbidden);

        CardSetChecklistDetail[] cardSetChecklists = await ChecklistsProvider.GetReleaseAsync(id, currentUserName);
        GetCardSetChecklist[] getCardSetChecklistDetails = cardSetChecklists.Select(_cardSetChecklist => new GetCardSetChecklist()
        {
          CardChecklists = _cardSetChecklist.CardChecklists?.Select(_cardChecklist => new GetCardChecklist()
          {
            Checklists = _cardChecklist.Checklists.Select(_checklist => ToGetChecklist(_checklist)).ToArray(),
            Guid = _cardChecklist.Guid,
            Value = _cardChecklist.Value,
            ValueAsOf = _cardChecklist.ValueAsOf
          }).ToArray(),
          Checklists = _cardSetChecklist.Checklists?.Select(_checklist => ToGetChecklist(_checklist)).ToArray(),
          Id = _cardSetChecklist.Id
        }).ToArray();
        return Ok(getCardSetChecklistDetails);
      });
    }

    /// <summary>
    /// Deletes a release resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete]
    [Authorize(Policy = "DeleteRelease")]
    [Route("{id:int}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)] // Delete successful.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // Release does not exist.
    [ProducesResponseType(StatusCodes.Status409Conflict)] // Release has card-sets still associated.
    public async Task<ActionResult> DeleteAsync(int id)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(Controllers.ReleasesController.ReleasesController), async () =>
      {
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return base.StatusCode((int)HttpStatusCode.Forbidden);
        string? ownerUserName = await ReleasesProvider.GetOwnerUserNameAsync(id);
        if (ownerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        try
        {
          await ReleasesProvider.DeleteAsync(id);

        // signalr notifications
        //Releases.Get.Release releaseToDelete = new Releases.Get.Release { Id = id };
        //List<Releases.Get.Release> releaseList = new List<Releases.Get.Release> { releaseToDelete };

          return base.Ok();
        }
        catch (ReleaseNotEmptyException)
        {
          return Conflict("Cannot delete release.  All card-sets must be deleted first.");
        }
      });
    }

    private static GetCardSetReleaseDetail ToGetCardSetReleaseDetail(CardSetReleaseDetail cardSetChecklist)
    {
      return new GetCardSetReleaseDetail()
      {
        Cards = cardSetChecklist.Cards.Select(_card => ToGetCardReleaseDetail(_card)).ToArray(),
        CardSize = cardSetChecklist.CardSize == null ? null : CardSizesController.CardSizesController.ToGetCardSizeDetails(cardSetChecklist.CardSize),
        DefaultImage = cardSetChecklist.DefaultImage == null ? null : new GetDefaultImage()
        {
          ImageId = cardSetChecklist.DefaultImage.ImageId,
          FlippedOrientation = cardSetChecklist.DefaultImage.FlippedOrientation
        },
        Guid = cardSetChecklist.Guid,
        ImageCount = cardSetChecklist.ImageCount,
        Numbering = cardSetChecklist.Numbering,
        NumberOfCards = cardSetChecklist.NumberOfCards,
        ParallelOf = cardSetChecklist.ParallelOf == null ? null : new GetParallelCardSet()
        {
          Map = cardSetChecklist.ParallelOf.Map.Select(_map => new GetParallelCardMap()
          {
            ParallelCardGuid = _map.ParallelCardGuid,
            TemplateCardGuid = _map.TemplateCardGuid
          }).ToArray(),
          TemplateCardSetId = cardSetChecklist.ParallelOf.TemplateCardSetId
        },
        Title = cardSetChecklist.Title
      };
    }

    private static GetChecklist ToGetChecklist(ChecklistDetail checklistDetail)
    {
      return new GetChecklist()
      {
        AskValue = checklistDetail.AskValue,
        Cost = checklistDetail.Cost,
        Grade = checklistDetail.Grade,
        LotName = checklistDetail.LotName,
        PurchaseDate = checklistDetail.PurchaseDate,
        Quantity = checklistDetail.Quantity
      };
    }

    private static GetCardReleaseDetail ToGetCardReleaseDetail(CardReleaseDetail cardSummary)
    {
      return new GetCardReleaseDetail()
      {
        Guid = cardSummary.Guid,
        Number = cardSummary.Number,
        Title = cardSummary.Title,
        Value = cardSummary.Value,
        ValueAsOf = cardSummary.ValueAsOf
      };
    }

    /// <summary>
    /// Updates a release resource.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="putRelease"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutRelease")]
    [Route("{id:int}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetReleaseDetails>> PutAsync([FromRoute] int id, [FromBody] PutRelease putRelease)
    {
      return await ProcessAsync<GetReleaseDetails>(true, nameof(PutAsync), nameof(ReleasesController), async () =>
      {
        if (putRelease == null)
          return BadRequest("The release to put was not supplied or parse correctly.");

        string? ownerUserName = await ReleasesProvider.GetOwnerUserNameAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || ownerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        UpdateRelease updateRelease = new UpdateRelease
        {
          Id = id,
          Comments = putRelease.Comments,
          Day = putRelease.Day,
          ManufacturerId = putRelease.ManufacturerId,
          Month = putRelease.Month,
          OwnerUserName = currentUserName,
          Title = putRelease.Title,
          Year = putRelease.Year
        };
        ReleaseDetails updatedReleaseDetails = await ReleasesProvider.UpdateAsync(updateRelease);
        GetReleaseDetails getReleaseDetails = new GetReleaseDetails
        {
          Id = updatedReleaseDetails.Id,
          CardSets = updatedReleaseDetails.CardSets?.Select(_cardSetBrief => ToGetCardSetReleaseDetail(_cardSetBrief)).ToArray(),
          Comments = updatedReleaseDetails.Comments,
          Day = updatedReleaseDetails.Day,
          Manufacturer = updatedReleaseDetails.Manufacturer == null ? null : ManufacturersController.ManufacturersController.ToGetManufacturerDetails(updatedReleaseDetails.Manufacturer),
          Month = updatedReleaseDetails.Month,
          OwnerUserName = updatedReleaseDetails.OwnerUserName,
          Title = updatedReleaseDetails.Title,
          Year = updatedReleaseDetails.Year
        };
        return Ok(getReleaseDetails);
      });
    }
  }
}
