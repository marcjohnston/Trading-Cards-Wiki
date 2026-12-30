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
  public class AccountRolesCollectionController : RestController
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
    public AccountRolesCollectionController(IConfiguration config, 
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
    [Authorize(Policy = "GetAccountRoles")]
    [Route("{emailAddress}/roles")]
    [Produces("application/json")]
    public async Task<ActionResult<string[]>> GetAccountRolesAsync([FromRoute] string emailAddress)
    {
      return await ProcessAsync<string[]>(false, nameof(GetAccountRolesAsync), nameof(AccountRolesCollectionController), async () =>
      {
        ApplicationUser user = await UserManager.FindByEmailAsync(emailAddress);

        string rightsCustomClaimType = Configuration["RightsCustomClaimType"];
        IList<Claim> claims = await UserManager.GetClaimsAsync(user);
        string[] roles = claims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value).ToArray();
        return Ok(roles);
      });
    }

    [HttpPut]
    [Route("{emailAddress}/roles")]
    [Authorize(Policy = "PutAccountRoles")]
    [Produces("application/json")]
    public async Task<ActionResult> PutAccountRolesAsync([FromRoute] string emailAddress, [FromBody] string[] roleNames)
    {
      return await ProcessAsync(true, nameof(PutAccountRolesAsync), nameof(AccountRolesCollectionController), async () =>
      {
        if (roleNames == null)
          return BadRequest("The user roles to put was not supplied or parse correctly.");
        else
        {
          // Pull the IdentityRole.  We need it to make updates.
          ApplicationUser user = await UserManager.FindByEmailAsync(emailAddress);

          IList<string> existingRoleNames = await UserManager.GetRolesAsync(user);

          string[] newUserRoles = roleNames.Except(existingRoleNames).ToArray();
          string[] removedUserRoles = existingRoleNames.Except(roleNames).ToArray();

          foreach (string roleName in newUserRoles)
          {
            IdentityResult result = await UserManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded)
              return Conflict();
          }

          foreach (string roleName in removedUserRoles)
          {
            IdentityResult result = await UserManager.RemoveFromRoleAsync(user, roleName);
            if (!result.Succeeded)
              return Conflict();
          }

          return Ok();
        }
      });
    }
  }
}
