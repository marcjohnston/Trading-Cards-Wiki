using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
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
  public class AccountVerificationController : RestController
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
    public AccountVerificationController(IConfiguration config, 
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

    [HttpGet]
    [Authorize]
    [Route("{emailAddress}/verification")]
    [Produces("application/json")]
    public async Task<ActionResult> SendConfirmationEmailAsync([FromRoute] string emailAddress)
    {
      return await ProcessAsync(false, nameof(SendConfirmationEmailAsync), nameof(AccountVerificationController), async () =>
      {
        ApplicationUser newUser = await UserManager.FindByEmailAsync(emailAddress);
        if (newUser != null && newUser.UserName == GetOwnerName(User))
        {
          // Create an email confirmation token and send it to the user.
          string token = await UserManager.GenerateEmailConfirmationTokenAsync(newUser);

          // Create an email to send to the user.
          string confirmationLink = $"{Request.Scheme}://{Request.Host}/account-confirmation?token={WebUtility.UrlEncode(token)}&emailAddress={WebUtility.UrlEncode(emailAddress)}";
          var mailMessage = new MailMessage()
          {
            To = newUser.Email,
            Subject = "Confirmation email link",
            Body = confirmationLink,
            Attachments = null
          };
          await MailService.SendEmailAsync(mailMessage);

          // The account was created and there was no error sending email.
          return Ok();
        }
        else
        {
          // We do not want to exploit whether or not there is an email account.
          return base.StatusCode((int)HttpStatusCode.Forbidden);
        }
      });
    }

    [HttpPut]
    [Authorize]
    [Route("{emailAddress}/verification")]
    [Produces("application/json")]
    public async Task<ActionResult<string[]?>> VerifyAccountAsync([FromRoute] string emailAddress, [FromBody] VerifyAccount verifyAccount)
    {
      return await ProcessAsync<string[]?>(false, nameof(VerifyAccountAsync), nameof(AccountVerificationController), async () =>
      {
        if (verifyAccount == null)
          return BadRequest("The user verification to put was not supplied or parse correctly.");

        // Ensure the user performing the confirmation is the currently logged on user.
        if (User == null)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        ApplicationUser user = await UserManager.FindByEmailAsync(emailAddress);
        if (user.UserName != GetOwnerName(User))
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        IdentityResult result = await UserManager.ConfirmEmailAsync(user, verifyAccount.VerificationToken);
        if (!result.Succeeded)
          return BadRequest(new string?[] { result.Errors.FirstOrDefault()?.Description });

        // Assign the contributor role to the user.
        IdentityResult roleResult = await UserManager.AddToRoleAsync(user, "contributor");
        if (!roleResult.Succeeded)
          return StatusCode((int)HttpStatusCode.InternalServerError, "Unable to apply verification.");

        // Get an update to the user and send a push notification.
        GetAccount getUser = await GetUserAsync(emailAddress);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new AccountUpdatedEventData()
        {
          User = getUser // TODO: We do not want to send an entire account data back to a user
        });
        return Ok();
      });
    }
  }
}
