using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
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
  public class AccountsCollectionController : RestController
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
    public AccountsCollectionController(IConfiguration config, 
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

    /// <summary>
    /// Returns all of the users in the system.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "GetAccounts")]
    [Produces("application/json")]
    public async Task<ActionResult<GetAccount[]>> FindAsync()
    {
      return await ProcessAsync<GetAccount[]>(false, nameof(FindAsync), nameof(AccountsCollectionController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new AccountsMonitor(connectionId));

        // We need to convert the IdentityUsers into GetUsers without using client projection.
        ApplicationUser[] users = await UserManager.Users.ToArrayAsync();
        List<GetAccount> getUsers = new List<GetAccount>();

        foreach (ApplicationUser user in users)
          getUsers.Add(await GetUserAsync(user));

        return Ok(getUsers.ToArray());
      });
    }

    private GetAccount ToGetUser(ApplicationUser user, string[] roles, string[] rights, string[] roleRights)
    {
      return new GetAccount()
      {
        EmailAddress = user.Email,
        EmailConfirmed = user.EmailConfirmed,
        LockedOutEnabled = user.LockoutEnabled,
        LockedOutEnd = user.LockoutEnd,
        Roles = roles,
        Rights = rights,
        RoleRights = roleRights,
        UserName = user.UserName
      };
    }

    private async Task<GetAccount> GetUserAsync(ApplicationUser user)
    {
      string rightsCustomClaimType = Configuration["RightsCustomClaimType"];
      IList<string> roles = await UserManager.GetRolesAsync(user);
      IList<Claim> claims = await UserManager.GetClaimsAsync(user);

      List<string> roleRights = new List<string>();
      foreach (string roleName in roles)
      {
        ApplicationRole role = await RoleManager.FindByNameAsync(roleName);
        IList<Claim> roleClaims = await RoleManager.GetClaimsAsync(role);
        roleRights.AddRange(roleClaims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value));
      }
      string[] rights = claims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value).ToArray();

      return ToGetUser(user, roles.ToArray(), rights, roleRights.ToArray());
    }

    /// <summary>
    /// Returns a single user from the system.
    /// </summary>
    /// <param name="emailAddress"></param>
    /// <returns></returns>
    private async Task<GetAccount> GetUserAsync(string emailAddress)
    {
      ApplicationUser user = await UserManager.FindByEmailAsync(emailAddress);
      return await GetUserAsync(user);
    }

    private bool IsValidEmailAddress(string email)
    {
      if (email.Trim().EndsWith("."))
      {
        return false; // suggested by @TK-421
      }
      try
      {
        var addr = new System.Net.Mail.MailAddress(email);
        return addr.Address == email;
      }
      catch
      {
        return false;
      }
    }

    [HttpPost]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<string[]>> RegisterAsync([FromBody] PostAccount postUser)
    {
      return await ProcessAnonymousAsync<string[]>(true, false, nameof(RegisterAsync), nameof(AccountsCollectionController), async () =>
      {
        if (postUser == null)
          return BadRequest("The user to post was not supplied or parse correctly.");

        if (postUser.Username.Length < 5 || postUser.Username.Length > 15 || !char.IsLetter(postUser.Username[0]) || !postUser.Username.Substring(1).All(char.IsLetterOrDigit))
          return BadRequest("Invalid username.");

        if (!IsValidEmailAddress(postUser.EmailAddress))
          return BadRequest("Invalid email address.");

        // Create a user to add to the ASP.NET Core Identity.
        ApplicationUser newUser = new ApplicationUser()
        {
          UserName = postUser.Username,
          Email = postUser.EmailAddress
        };

        // Create the user.
        IdentityResult result = await UserManager.CreateAsync(newUser, postUser.Password);

        // If it failed, throw.
        if (!result.Succeeded)
        {
          // We may have a special case that we can to clean up. Since the email addresses are used as usernames, we want to hide the concept of usernames
          // from the UI.  If there are errors relating to the "username" ... then remove the error.  There "should" be a corresponding error relating to 
          // the email address.
          string[] errors = result.Errors.Select(_error => _error.Description).ToArray();

          // Filter any error message with the term "username" from the errors.
          //errors = errors.Where(_error => !_error.Contains("user name", System.StringComparison.OrdinalIgnoreCase)).ToArray();
          return Conflict(errors);
        }

        // At this point, the account is created.  The email address may not be valid at all and the email verification may throw.
        // Get the user from the ASP.NET Core Identity so that we can push update notifications.
        GetAccount getUser = await GetUserAsync(postUser.EmailAddress);

        // Send an update push notification to the monitors.
        PushNotificationsService.EventTriggered(SignalRMessageHub, new AccountAddedEventData()
        {
          User = getUser
        });

        return Ok(new string[] {});
      });
    }
  }
}
