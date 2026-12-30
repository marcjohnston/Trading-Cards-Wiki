using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
  public class AccountRightsCollectionController : RestController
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
    public AccountRightsCollectionController(IConfiguration config, 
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

    [HttpGet]
    [Authorize(Policy = "GetAccountRights")]
    [Route("{emailAddress}/rights")]
    [Produces("application/json")]
    public async Task<ActionResult<string[]>> GetAccountRightsAsync([FromRoute] string emailAddress)
    {
      return await ProcessAsync<string[]>(false, nameof(GetAccountRightsAsync), nameof(AccountRightsCollectionController), async () =>
      {
        ApplicationUser user = await UserManager.FindByEmailAsync(emailAddress);
        IList<Claim> claims = await UserManager.GetClaimsAsync(user);
        string rightsCustomClaimType = Configuration["RightsCustomClaimType"];
        string[] rights = claims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value).ToArray();
        return Ok(rights);
      });
    }

    [HttpPut]
    [Route("{emailAddress}/rights")]
    [Authorize(Policy = "PutAccountRights")]
    [Produces("application/json")]
    public async Task<ActionResult> PutAccountRightsAsync([FromRoute] string emailAddress, [FromBody] string[] rights)
    {
      return await ProcessAsync(true, nameof(PutAccountRightsAsync), nameof(AccountRightsCollectionController), async () =>
      {
        if (rights == null)
          return BadRequest("The user rights to put was not supplied or parse correctly.");

        // Pull the IdentityRole.  We need it to make updates.
        ApplicationUser? user = await UserManager.FindByEmailAsync(emailAddress);
        if (user == null)
          return BadRequest("The user does not exist.");

        string rightsCustomClaimType = Configuration["RightsCustomClaimType"];

        IList<Claim> claims = await UserManager.GetClaimsAsync(user);
        string[] existingUserRights = claims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value).ToArray();

        string[] newUserRights = rights.Except(existingUserRights).ToArray();
        string[] removedUserRights = existingUserRights.Except(rights).ToArray();

        foreach (string right in newUserRights)
        {
          IdentityResult result = await UserManager.AddClaimAsync(user, new Claim(rightsCustomClaimType, right));
          if (!result.Succeeded)
            return Conflict();
        }

        foreach (string right in removedUserRights)
        {
          IdentityResult result = await UserManager.RemoveClaimAsync(user, new Claim(rightsCustomClaimType, right));
          if (!result.Succeeded)
            return Conflict();
        }

        return Ok();
      });
    }
  }
}
