using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.Providers.Settings;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.Settings;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.SettingsController
{
  /// <summary>
  /// Represents the REST compliant controller for settings.
  /// </summary>
  [Route("api/settings")]
  public class SettingsController : RestController
  {
    private readonly ISettingsService SettingsService;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    /// <summary>
    /// Instantiates the settings controller using dependency injection.
    /// </summary>
    /// <param name="settingsProvider"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    public SettingsController(ISettingsService settingsProvider,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider, 
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      SettingsService = settingsProvider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Returns all of the stored settings and their values.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "GetSettings")]
    [Produces("application/json")]
    public async Task<ActionResult<GetSetting[]>> FindAsync()
    {
      return await ProcessAsync(false, nameof(FindAsync), nameof(SettingsController), async () =>
      {
        string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, false);
        if (siteDownMessage != null)
          return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);

        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new SettingsMonitor(connectionId));

        return Ok(await SettingsService.FindAsync());
      });
    }

    /// <summary>
    /// Returns the site status setting.
    /// </summary>
    /// <returns></returns>
    //[HttpGet]
    //[AllowAnonymous]
    //[Route("site-status")]
    //[Produces("application/json")]
    //public async Task<ActionResult<SiteStatusSettingEnum>> SiteStatusAsync()
    //{
    //  return await ProcessAnonymousAsync<SiteStatusSettingEnum>(false, false, nameof(SiteStatusAsync), nameof(SettingsController), async () =>
    //  {
    //    // Determine which client is making the request.
    //    string? connectionId = SignalRHelpers.GetConnectionId(Request);

    //    // Check to see if there is a valid connection Id.
    //    if (connectionId != null)
    //      PushNotificationsService.StartMonitoring(SignalRMessageHub, new SettingsMonitor(connectionId));

    //    return Ok(await SiteStatusProvider.ValueAsync());
    //  });
    //}

    /// <summary>
    /// Returns a single setting.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "GetSetting")]
    [Route("{name}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetSetting>> GetAsync(string name)
    {
      return await ProcessAsync<GetSetting>(false, nameof(GetAsync), nameof(SettingsController), async () =>
      {
        string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, false);
        if (siteDownMessage != null)
          return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);

        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new SettingsMonitor(connectionId));

        return Ok(await SettingsService.GetAsync(name));
      });
    }

    /// <summary>
    /// Sets the value of a setting.  If the setting doesn't exist, it is created.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="putSetting"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutSetting")]
    [Route("{name}")]
    [Produces("application/json")]
    public async Task<ActionResult<GetSetting>> PutAsync([FromRoute] string name, [FromBody] PutSetting putSetting)
    {
      return await ProcessAsync<GetSetting>(true, nameof(PutAsync), nameof(SettingsController), async () =>
      {
        if (putSetting == null)
          return BadRequest("The setting to put was not supplied or parse correctly.");

        // Fix non-nullable compatibility.
        if (putSetting.ShortDescription == null)
          putSetting.ShortDescription = "";
        if (putSetting.LongDescription == null)
          putSetting.LongDescription = "";

        UpdateSetting updateSetting = new UpdateSetting()
        {
          BinaryValue = putSetting.BinaryValue,
          BitValue = putSetting.BitValue,
          DataType = (TradingCardsWiki.Providers.Settings.SettingDataTypeEnum)putSetting.DataType,
          DateTimeValue = putSetting.DateTimeValue,
          FloatValue = putSetting.FloatValue,
          IntValue = putSetting.IntValue,
          LongDescription = putSetting.LongDescription,
          Name = name,
          ShortDescription = putSetting.ShortDescription,
          StringValue = putSetting.StringValue
        };
        SettingDetails settingDetails = await SettingsService.SetAsync(updateSetting);
        GetSetting getSettingDetails = new GetSetting()
        {
          BinaryValue = settingDetails.BinaryValue,
          BitValue = settingDetails.BitValue,
          DataType = (TradingCardsWiki.Api.Models.SettingDataTypeEnum)settingDetails.DataType,
          DateTimeValue = settingDetails.DateTimeValue,
          FloatValue = settingDetails.FloatValue,
          IntValue = settingDetails.IntValue,
          LongDescription = settingDetails.LongDescription,
          Name = settingDetails.Name,
          ShortDescription = settingDetails.ShortDescription,
          StringValue = settingDetails.StringValue
        };
        PushNotificationsService.EventTriggered(SignalRMessageHub, new SettingUpdatedEventData
        {
          TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
          Setting = getSettingDetails
        });

        return Ok(getSettingDetails);
      });
    }
  }
}