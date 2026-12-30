using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.MonitorsController
{
  [Authorize]
  [Route("api/monitors")]
  public class MonitorsController : RestController
  {
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub;

    public MonitorsController(IPushNotificationsService pushNotificationsService,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      PushNotificationsService = pushNotificationsService;
      SignalRMessageHub = signalRMessageHub;
    }

    /// <summary>
    /// Returns the details of all monitors.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "GetMonitors")]
    [Produces("application/json")]
    public async Task<ActionResult<GetMonitorDetails[]>> GetMonitorsAsync()
    {
      return await ProcessAsync<GetMonitorDetails[]>(false, nameof(GetMonitorsAsync), nameof(MonitorsController), async () =>
      {
        return await Task.Run(() =>
        {
          // Determine which client is making the request.
          string? connectionId = SignalRHelpers.GetConnectionId(Request);

          // Start a monitor for monitoring the monitors.
          if (connectionId != null)
            PushNotificationsService.StartMonitoring(SignalRMessageHub, new MonitorsMonitor(connectionId));

          // Now return all of the monitor details.
          GetMonitorDetails[] getMonitorDetails = PushNotificationsService.Monitors.Select(_monitor => _monitor.ToGetMonitor()).ToArray();
          return Ok(getMonitorDetails);
        });
      });
    }
  }
}
