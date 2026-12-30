using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Manufacturers;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.ManufacturersController
{
  /// <summary>
  /// Represents a controller for managing manufacturer resources.
  /// </summary>
  [Route("api/manufacturers")]
  public class ManufacturersController : RestController
  {
    private readonly IManufacturersProvider ManufacturersProvider;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    /// <summary>
    /// Instantiates a new manufacturers controller.
    /// </summary>
    /// <param name="provider"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    public ManufacturersController(IManufacturersProvider provider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      ManufacturersProvider = provider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Returns all manufacturer resources.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<GetManufacturerDetails[]>> FindAsync()
    {
      return await ProcessAnonymousAsync<GetManufacturerDetails[]>(true, false, nameof(FindAsync), nameof(ManufacturersController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new ManufacturersMonitor(connectionId));

        ManufacturerDetails[] manufacturerDetails = await ManufacturersProvider.FindAsync();
        GetManufacturerDetails[] getManufacturerDetails = manufacturerDetails.Select(_manufacturerDetails => new GetManufacturerDetails()
        {
          Name = _manufacturerDetails.Name,
          Id = _manufacturerDetails.Id
        }).ToArray();
        return Ok(getManufacturerDetails);
      });
    }

    /// <summary>
    /// Add a new manufacturer resource.
    /// </summary>
    /// <param name="postManufacturer"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "PostManufacturer")]
    [Produces("application/json")]
    public async Task<ActionResult<GetManufacturerDetails>> PostAsync([FromBody] PostManufacturer postManufacturer)
    {
      return await ProcessAsync<GetManufacturerDetails>(true, nameof(PostAsync), nameof(ManufacturersController), async () =>
      {
        if (postManufacturer == null)
          return BadRequest("The manufacturer to post was not supplied or parse correctly.");

        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null)
          return StatusCode((int)HttpStatusCode.Forbidden);

        AddManufacturer addManufacturer = new AddManufacturer()
        {
          Name = postManufacturer.Name,
          OwnerUserName = currentUserName
        };
        ManufacturerDetails manufacturerDetails = await ManufacturersProvider.AddAsync(addManufacturer);
        GetManufacturerDetails getManufacturerDetails = ToGetManufacturerDetails(manufacturerDetails);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ManufacturerUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Manufacturer = getManufacturerDetails
        });

        return Ok(getManufacturerDetails);
      });
    }

    internal static GetManufacturerDetails ToGetManufacturerDetails(ManufacturerDetails manufacturerDetails)
    {
      return new GetManufacturerDetails()
      {
        Id = manufacturerDetails.Id,
        Name = manufacturerDetails.Name
      };
    }

    /// <summary>
    /// Deletes a manufacturer resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete]
    [Authorize(Policy = "DeleteManufacturer")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult> DeleteAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(Controllers.ManufacturersController.ManufacturersController), async () =>
      {
        ManufacturerDetails manufacturerDetails = await ManufacturersProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || manufacturerDetails.OwnerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        await ManufacturersProvider.DeleteAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ManufacturerDeletedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Id = id
        });
        return base.Ok();
      });
    }

    /// <summary>
    /// Updates a manufacturer resource.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="putManufacturer"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutManufacturer")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetManufacturerDetails>> PutAsync([FromRoute] int id, [FromBody] PutManufacturer putManufacturer)
    {
      return await ProcessAsync<GetManufacturerDetails>(true, nameof(PutAsync), nameof(ManufacturersController), async () =>
      {
        if (putManufacturer == null)
          return BadRequest("The manufacturer to put was not supplied or parse correctly.");

        ManufacturerDetails manufacturerDetails = await ManufacturersProvider.GetAsync(id);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || manufacturerDetails.OwnerUserName != currentUserName)
          return StatusCode((int)HttpStatusCode.Forbidden);

        UpdateManufacturer updateManufacturer = new UpdateManufacturer()
        {
          Id = id,
          Name = putManufacturer.Name,
          OwnerUserName = currentUserName
        };
        ManufacturerDetails getManufacturer = await ManufacturersProvider.UpdateAsync(updateManufacturer);
        GetManufacturerDetails getManufacturerDetails = ToGetManufacturerDetails(getManufacturer);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ManufacturerUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Manufacturer = getManufacturerDetails
        });

        return Ok(getManufacturerDetails);
      });
    }
  }
}