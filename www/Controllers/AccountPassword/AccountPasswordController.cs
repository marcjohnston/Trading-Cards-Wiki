using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using System.Net;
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
  public class AccountPasswordController : RestController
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
    public AccountPasswordController(IConfiguration config, 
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
    [AllowAnonymous]
    [Route("{emailAddress}/password")]
    [Produces("application/json")]
    public async Task<ActionResult> SendPasswordRecoveryToken([FromRoute] string emailAddress)
    {
      return await ProcessAsync(false, nameof(SendPasswordRecoveryToken), nameof(AccountPasswordController), async () =>
      {
        ApplicationUser? appUser = await UserManager.FindByEmailAsync(emailAddress);
        //if (appUser != null)
        //{
          string resetToken = await UserManager.GeneratePasswordResetTokenAsync(appUser);

          // We want to trap SMTP errors.  We will relay them to the UI.
          //try
          //{
            // Create an email to send to the user.
            string confirmationLink = $"{Request.Scheme}://{Request.Host}/reset-password?token={WebUtility.UrlEncode(resetToken)}&emailAddress={WebUtility.UrlEncode(emailAddress)}";
            var mailMessage = new MailMessage()
            {
              To = emailAddress,
              Subject = "Password Reset",
              Body = confirmationLink,
              Attachments = null
            };
            await MailService.SendEmailAsync(mailMessage);

            // The account was created and there was no error sending email.
            return Ok();
          //}
          //catch
          //{
          //  // The account was created, but there is an error sending email.  Relay the message to the UI.
          //  return StatusCode((int)HttpStatusCode.ServiceUnavailable);
          //}
        //}

        //// We will return Ok because we do not want to expose whether or not an email address is registerd in the system.
        //return BadRequest();
      });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="emailAddress"></param>
    /// <param name="resetPasswordRequest"></param>
    /// <returns></returns>
    [HttpPost]
    [AllowAnonymous]
    [Route("{emailAddress}/password")]
    [Produces("application/json")]
    public async Task<ActionResult> ResetPassword([FromRoute] string emailAddress, [FromBody] ResetPassword resetPasswordRequest)
    {
      return await ProcessAnonymousAsync(false, false, nameof(ResetPassword), nameof(AccountPasswordController), async () =>
      {
        if (resetPasswordRequest == null)
          return BadRequest("The password reset request to post was not supplied or parse correctly.");
        else
        {
          ApplicationUser? appUser = await UserManager.FindByEmailAsync(emailAddress);
          if (appUser != null)
          {
            IdentityResult result = await UserManager.ResetPasswordAsync(appUser, resetPasswordRequest.ResetPasswordToken, resetPasswordRequest.NewPassword);
            if (result.Succeeded)
              return Ok();
          }
          return base.StatusCode((int)HttpStatusCode.Forbidden);
        }
      });
    }

    [HttpPut]
    [Authorize]
    [Route("{emailAddress}/password")]
    [Produces("application/json")]
    public async Task<ActionResult> ChangePassword([FromRoute] string emailAddress, [FromBody] ChangePassword changePasswordRequest)
    {
      return await ProcessAsync(false, nameof(ChangePassword), nameof(AccountPasswordController), async () =>
      {
        if (changePasswordRequest == null)
          return BadRequest("The change password request to put was not supplied or parse correctly.");
        else
        {
          ApplicationUser? appUser = await UserManager.FindByEmailAsync(emailAddress);
          if (appUser == null || appUser.UserName != GetOwnerName(User))
            return base.StatusCode((int)HttpStatusCode.Forbidden);
          
          IdentityResult result = await UserManager.ChangePasswordAsync(appUser, changePasswordRequest.CurrentPassword, changePasswordRequest.NewPassword);
          if (result.Succeeded)
            return Ok();
          else
            return base.StatusCode((int)HttpStatusCode.Forbidden);
        }
      });
    }
  }
}
