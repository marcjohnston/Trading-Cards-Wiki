using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Genres;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.GenresController
{
  [Route("api/genres")]
  public class GenresController : RestController
  {
    private readonly IGenresProvider GenresProvider;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    public GenresController(IGenresProvider provider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      GenresProvider = provider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<GetGenreDetails[]>> FindAsync()
    {
      return await ProcessAnonymousAsync<GetGenreDetails[]>(true, false, nameof(FindAsync), nameof(GenresController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new GenresMonitor(connectionId));

        GenreDetails[] genreDetails = await GenresProvider.FindAsync();
        GetGenreDetails[] getGenreDetails = genreDetails.Select(_genreDetails => ToGetGenreDetails(_genreDetails)).ToArray();
        return Ok(getGenreDetails);
      });
    }

    [HttpPost]
    [Authorize(Policy = "PostGenre")]
    [Produces("application/json")]
    public async Task<ActionResult<GetGenreDetails>> PostAsync([FromBody] PostGenre postGenre)
    {
      return await ProcessAsync<GetGenreDetails>(true, nameof(PostAsync), nameof(GenresController), async () =>
      {
        if (postGenre == null)
          return BadRequest("The genre to post was not supplied or parsed correctly.");

        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return StatusCode((int)HttpStatusCode.Forbidden);

        AddGenre addGenre = new AddGenre()
        {
          OwnerUserName = currentUserName,
          Title = postGenre.Title
        };
        GenreDetails genreDetails = await GenresProvider.AddAsync(addGenre);
        GetGenreDetails getGenreDetails = ToGetGenreDetails(genreDetails);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new GenreUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Genre = getGenreDetails
        });

        return Ok(getGenreDetails);
      });
    }

    private GetGenreDetails ToGetGenreDetails(GenreDetails genreDetails)
    {
      return new GetGenreDetails()
      {
        Id = genreDetails.Id,
        Title = genreDetails.Title
      };
    }

    [HttpDelete]
    [Authorize(Policy = "DeleteGenre")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult> DeleteAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(Controllers.GenresController.GenresController), async () =>
      {
        GenreDetails genreDetails = await GenresProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || genreDetails.OwnerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        await GenresProvider.DeleteAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new GenreDeletedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Id = id
        });
        return base.Ok();
      });
    }

    [HttpPut]
    [Authorize(Policy = "PutGenre")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetGenreDetails>> PutAsync([FromRoute] int id, [FromBody] PutGenre putGenre)
    {
      return await ProcessAsync<GetGenreDetails>(true, nameof(PutAsync), nameof(GenresController), async () =>
      {
        if (putGenre == null)
          return BadRequest("The genre to put was not supplied or parsed correctly.");

        GenreDetails genreDetails = await GenresProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || genreDetails.OwnerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        UpdateGenre updateGenre = new UpdateGenre()
        {
          Id = id,
          OwnerUserName = currentUserName,
          Title = putGenre.Title
        };
        GenreDetails updatedGenreDetails = await GenresProvider.UpdateAsync(updateGenre);
        GetGenreDetails getGenreDetails = ToGetGenreDetails(updatedGenreDetails);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new GenreUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Genre = getGenreDetails
        });

        return Ok(getGenreDetails);
      });
    }
  }
}