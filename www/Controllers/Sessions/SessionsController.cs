using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.SessionsController
{
  [Authorize]
  [Route("api/sessions")]
  public class SessionsController : RestController
  {
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub;

    public SessionsController(IPushNotificationsService connectionsService,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      PushNotificationsService = connectionsService;
      SignalRMessageHub = signalRMessageHub;
    }

    [HttpGet]
    [Authorize(Policy = "GetSessions")]
    [Produces("application/json")]
    public async Task<ActionResult<string[]>> GetSessionsAsync()
    {
      return await ProcessAsync<string[]>(false, nameof(GetSessionsAsync), nameof(SessionsController), async () =>
      {
        return await Task.Run(() =>
        {
          // Determine which client is making the request.
          string? connectionId = SignalRHelpers.GetConnectionId(Request);

          // Start a monitor for monitoring the active-connections.
          if (connectionId != null)
            PushNotificationsService.StartMonitoring(SignalRMessageHub, new SessionsMonitor(connectionId));

          return Ok(PushNotificationsService.ActiveConnections);
        });
      });
    }
  }
}
