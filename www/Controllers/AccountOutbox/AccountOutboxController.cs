using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.DbContext;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.MailServices;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// 
  /// </summary>
  [Route("api/accounts")]
  public class AccountOutboxController : RestController
  {
    private readonly IConfiguration Configuration;
    private readonly UserManager<ApplicationUser> UserManager;
    private readonly RoleManager<ApplicationRole> RoleManager;
    private readonly SignInManager<ApplicationUser> SignInManager;
    private readonly IMailService MailService;
    private readonly IPushNotificationsService PushNotificationsService;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.

    /// <summary>
    /// Creates a new instance of the controller.
    /// </summary>
    /// <param name="config"></param>
    /// <param name="userManager"></param>
    /// <param name="roleManager"></param>
    /// <param name="signInManager"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="pushNotificationsService"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="mailService"></param>
    public AccountOutboxController(IConfiguration config, 
      UserManager<ApplicationUser> userManager,
      RoleManager<ApplicationRole> roleManager,
      SignInManager<ApplicationUser> signInManager,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      IPushNotificationsService pushNotificationsService,
      IMailService mailService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      Configuration = config;
      UserManager = userManager;
      RoleManager = roleManager;
      SignInManager = signInManager;
      MailService = mailService;
      PushNotificationsService = pushNotificationsService;
      SignalRMessageHub = signalRMessageHub;
    }

    [HttpPost]
    [Route("{emailAddress}/outbox")]
    [Authorize(Policy = "PostAccountEmail")]
    [Produces("application/json")]
    public async Task<ActionResult> PostAccountEmailAsync([FromRoute] string emailAddress, [FromBody] PostAccountEmail postAccountEmail)
    {
      return await ProcessAsync(true, nameof(PostAccountEmailAsync), nameof(AccountOutboxController), async () =>
      {
        MailMessage mailMessage = new MailMessage()
        {
          To = emailAddress,
          Subject = "Test Email",
          Body = "This email was sent as a test from TradingCards.wiki",
          Attachments = null
        };
        await MailService.SendEmailAsync(mailMessage);
        return Ok();
      });
    }
  }
}
