using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.Providers.Settings;
using TradingCardsWiki.www.Controllers.SettingsController;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.Settings;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.StatusController
{
  /// <summary>
  /// Represents the REST compliant controller for settings.
  /// </summary>
  [Route("api/status")]
  public class StatusController : RestController
  {
    private readonly ISettingsService SettingsService;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    /// <summary>
    /// Instantiates the settings controller using dependency injection.
    /// </summary>
    /// <param name="settingsService"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="siteStatusSetting"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="pushNotificationsService"></param>
    public StatusController(ISettingsService settingsService,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusSetting, 
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusSetting, loggingProvider, profilingProvider)
    {
      SettingsService = settingsService;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Returns the site status setting.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<SiteStatusEnum>> GetAsync()
    {
      return await ProcessAnonymousAsync<SiteStatusEnum>(false, false, nameof(GetAsync), nameof(SettingsController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new StatusMonitor(connectionId));

        return Ok(await SiteStatusProvider.ValueAsync());
      });
    }

    /// <summary>
    /// Sets the value of a setting.  If the setting doesn't exist, it is created.
    /// </summary>
    /// <param name="putStatus"></param>
    /// <returns></returns>
    [HttpPut]
    [Authorize(Policy = "PutStatus")]
    [Produces("application/json")]
    public async Task<ActionResult> PutAsync([FromBody] PutStatus putStatus)
    {
      return await ProcessAsync(true, nameof(PutAsync), nameof(StatusController), async () =>
      {
        if (putStatus == null)
          return BadRequest("The status to put was not supplied or parse correctly.");
        else
        {
          UpdateSetting updateSetting = new UpdateSetting()
          {
            BinaryValue = null,
            BitValue = null,
            DataType = TradingCardsWiki.Providers.Settings.SettingDataTypeEnum.Integer,
            DateTimeValue = null,
            FloatValue = null,
            IntValue = (int)putStatus.Mode,
            LongDescription = "A value of 0 to restrict the site to only administrators; a value of 1 for publicly open and 2 for read-only.",
            Name = "SiteStatus",
            NewName = "SiteStatus",
            ShortDescription = "Whether the site is public, read-only or administration-only.",
            StringValue = null
          };
          SettingDetails settingDetails = await SettingsService.SetAsync(updateSetting);
          PushNotificationsService.EventTriggered(SignalRMessageHub, new StatusUpdatedEventData
          {
            TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
            Mode = (SiteStatusEnum)putStatus.Mode
          });

          return Ok();
        }
      });
    }
  }
}