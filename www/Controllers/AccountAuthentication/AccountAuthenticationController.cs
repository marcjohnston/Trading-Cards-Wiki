using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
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
using TradingCardsWiki.www.Rights;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// 
  /// </summary>
  [Route("api/accounts")]
  public class AccountAuthenticationController : RestController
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
    public AccountAuthenticationController(IConfiguration config, 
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

    private async Task<string> GenerateJSONWebToken(ApplicationUser userInfo)
    {
      string rightsCustomClaimType = Configuration["RightsCustomClaimType"];
      var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Secret"]));
      var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

      // Generate the claims that we need to include in the JWT.
      List<Claim> claims = new List<Claim>();
      IList<string> roleNames = await UserManager.GetRolesAsync(userInfo);

      foreach (string roleName in roleNames)
      {
        // Add the role to the Json Web Token.  Even though we will enumerate the rights, the roles may also needed.
        claims.Add(new Claim(ClaimTypes.Role, roleName));

        IList<Claim> roleRights;

        // Check to see if this is the built-in administrator role.
        if (roleName == "administrator")
        {
          // Add a claim for every right in the system.
          roleRights = new List<Claim>();
          foreach (GetRight right in RightsModule.GetAllRights())
            roleRights.Add(new Claim(rightsCustomClaimType, right.Name));
        }
        else
        {
          // Get the role.
          ApplicationRole role = await RoleManager.FindByNameAsync(roleName);

          // Get all of the rights associated with the role.
          roleRights = await RoleManager.GetClaimsAsync(role);
        }
        foreach (Claim claim in roleRights)
        {
          if (claim.Type == rightsCustomClaimType)
            claims.Add(new Claim(rightsCustomClaimType, claim.Value));
        }
      }
      IList<Claim> rightsClaims = await UserManager.GetClaimsAsync(userInfo);
      claims.AddRange(rightsClaims.Where(_claim => _claim.Type == rightsCustomClaimType).ToArray());
      claims.Add(new Claim("email", userInfo.Email));
      claims.Add(new Claim("email_verified", userInfo.EmailConfirmed ? "true" : "false"));
      claims.Add(new Claim("username", userInfo.UserName));

      var token = new JwtSecurityToken(Configuration["Jwt:Issuer"],
        Configuration["Jwt:Issuer"],
        claims.ToArray(),
        expires: DateTime.Now.AddSeconds(86400),
        signingCredentials: credentials);

      JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
      return jwtSecurityTokenHandler.WriteToken(token);
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("{emailAddress}/authentication")]
    [Produces("application/json")]
    public async Task<ActionResult<LoginResponse>> LoginAsync([FromRoute] string emailAddress, [FromBody] PostAuthentication postAuthentication)
    {
      return await ProcessAnonymousAsync<LoginResponse>(false, false, nameof(LoginAsync), nameof(AccountAuthenticationController), async () =>
      {
        if (postAuthentication == null)
          return BadRequest("The authentication request to post was not supplied or parse correctly.");

        if (postAuthentication.Password != null)
        {
          ApplicationUser? appUser = await UserManager.FindByEmailAsync(emailAddress);
          if (appUser != null)
          {
            await SignInManager.SignOutAsync();
            Microsoft.AspNetCore.Identity.SignInResult result = await SignInManager.PasswordSignInAsync(appUser, postAuthentication.Password, false, false);
            if (result.Succeeded)
            {
              IList<string> roles = await UserManager.GetRolesAsync(appUser);
              SiteStatusEnum siteStatusSetting = SiteStatusProvider.Get();
              if (siteStatusSetting == SiteStatusEnum.AdministrationOnly && !roles.Any(_role => _role == "administrator"))
                return StatusCode((int)HttpStatusCode.ServiceUnavailable, SiteStatusSetting.DownForAdministrationMessage);

              string tokenString = await GenerateJSONWebToken(appUser);
              return Ok(new LoginResponse()
              {
                JwtToken = tokenString
              });
            }
          }
        }
        return NotFound();
      });
    }
  }
}
