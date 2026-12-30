using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.Rights;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.RightsController
{
  [Route("api/rights")]
  public class RightsController : RestController
  {
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.
    private readonly IPushNotificationsService PushNotificationsService;

    public RightsController(IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      PushNotificationsService = pushNotificationsService;
      SignalRMessageHub = signalRMessageHub;
    }

    [Authorize(Policy = "GetRights")]
    [HttpGet]
    [Produces("application/json")]
    public Task<ActionResult<GetRight[]>> GetRights()
    {
      return ProcessAsync<GetRight[]>(false, nameof(GetRights), nameof(RightsController), async () =>
      {
        return await Task.Run(() =>
        {
          // Determine which client is making the request.
          string? connectionId = SignalRHelpers.GetConnectionId(Request);

          // Check to see if there is a valid connection Id.
          if (connectionId != null)
            PushNotificationsService.StartMonitoring(SignalRMessageHub, new RightsMonitor(connectionId));

          // We need to convert the IdentityUsers into GetUsers without using client projection.
          GetRight[] rights = RightsModule.GetAllRights();

          return Ok(rights);
        });
      });
    }
  }
}
