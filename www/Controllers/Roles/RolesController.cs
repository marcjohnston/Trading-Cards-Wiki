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
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.RolesController
{
  /// <summary>
  /// Represents a controller for managing role resources.
  /// </summary>
  [Route("api/roles")]
  public class RolesController : RestController
  {
    private readonly IConfiguration Configuration;
    private readonly RoleManager<ApplicationRole> RoleManager;
    private readonly UserManager<ApplicationUser> UserManager;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub; // Sends notifications to users that are monitoring.
    private readonly IPushNotificationsService PushNotificationsService;

    /// <summary>
    /// Instantiates a new roles controller.
    /// </summary>
    /// <param name="config"></param>
    /// <param name="signalRMessageHub"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="roleManager"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="userManager"></param>
    /// <param name="pushNotificationsService"></param>
    public RolesController(IConfiguration config,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      RoleManager<ApplicationRole> roleManager,
      UserManager<ApplicationUser> userManager,
      IPushNotificationsService pushNotificationsService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      Configuration = config;
      RoleManager = roleManager;
      UserManager = userManager;
      PushNotificationsService = pushNotificationsService;
      SignalRMessageHub = signalRMessageHub;
    }

    /// <summary>
    /// Returns all of the role resources.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "GetRoles")]
    [Produces("application/json")]
    public async Task<ActionResult<GetRole[]>> FindAsync()
    {
      return await ProcessAsync<GetRole[]>(false, nameof(FindAsync), nameof(RolesController), async () =>
      {
        // Determine which client is making the request.
        string? connectionId = SignalRHelpers.GetConnectionId(Request);

        // Check to see if there is a valid connection Id.
        if (connectionId != null)
          PushNotificationsService.StartMonitoring(SignalRMessageHub, new RolesMonitor(connectionId));

        // We need to convert the IdentityUsers into GetUsers without using client projection.
        ApplicationRole[] roles = await RoleManager.Roles.ToArrayAsync();

        List<GetRole> getRoleList = new List<GetRole>();
        foreach (ApplicationRole role in roles)
        {
          getRoleList.Add(await GetAsync(role));
        }
        return Ok(getRoleList.ToArray());
      });
    }

    private async Task<GetRole> GetAsync(ApplicationRole role)
    {
      string rightsCustomClaimType = Configuration["RightsCustomClaimType"];

      IList<Claim> claims = await RoleManager.GetClaimsAsync(role);
      string[] rights = claims.Where(_claim => _claim.Type == rightsCustomClaimType).Select(_claim => _claim.Value).ToArray();
      IList<ApplicationUser> users = await UserManager.GetUsersInRoleAsync(role.Name);
      string[] emailAddresses = users.Select(_user => _user.Email).ToArray();

      return new GetRole()
      {
        Name = role.Name,
        Rights = rights,
        EmailAddresses = emailAddresses
      };
    }

    private async Task<GetRole> GetAsync(string roleName)
    {
      ApplicationRole role = await RoleManager.FindByNameAsync(roleName);
      return await GetAsync(role);
    }

    /// <summary>
    /// Updates a role resource.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="putRole"></param>
    /// <returns></returns>
    [HttpPut]
    [Route("{name}")]
    [Authorize(Policy = "PutRole")]
    [Produces("application/json")]
    public async Task<ActionResult<GetRole>> PutAsync([FromRoute] string name, [FromBody] PutRole putRole)
    {
      return await ProcessAsync<GetRole>(true, nameof(PutAsync), nameof(RolesController), async () =>
      {
        if (putRole == null)
          return BadRequest("The role to put was not supplied or parse correctly.");
        else
        {
          string rightsCustomClaimType = Configuration["RightsCustomClaimType"];

          // This is a put operation. The name must be specified. 
          if (putRole.Name == null || putRole.Name.Length == 0)
            return BadRequest();

          // Pull the IdentityRole.  We need it to make updates.
          ApplicationRole role = await RoleManager.FindByNameAsync(name);

          // Check to see if the role is to be renamed.
          if (name != putRole.Name)
          {
            IdentityResult result = await RoleManager.SetRoleNameAsync(role, putRole.Name);
            if (!result.Succeeded)
              return Conflict();
            result = await RoleManager.UpdateAsync(role);
            if (!result.Succeeded)
              return Conflict();
          }

          // Get the current list of email addresses and claims assigned to the role.
          role = await RoleManager.FindByNameAsync(putRole.Name);
          GetRole getRole = await GetAsync(role);

          // Add new members.
          string[] newEmailAddresses = putRole.EmailAddresses.Except(getRole.EmailAddresses).ToArray();
          foreach (string emailAddress in newEmailAddresses)
          {
            ApplicationUser newUser = await UserManager.FindByNameAsync(emailAddress);
            IdentityResult result = await UserManager.AddToRoleAsync(newUser, putRole.Name);
            if (!result.Succeeded)
              return Conflict();
          }

          // Remove deleted members.
          string[] removedEmailAddresses = getRole.EmailAddresses.Except(putRole.EmailAddresses).ToArray();
          foreach (string emailAddress in removedEmailAddresses)
          {
            ApplicationUser removedUser = await UserManager.FindByNameAsync(emailAddress);
            IdentityResult result = await UserManager.RemoveFromRoleAsync(removedUser, putRole.Name);
            if (!result.Succeeded)
              return Conflict();
          }

          // Add new rights.
          string[] newRights = putRole.Rights.Except(getRole.Rights).ToArray();
          foreach (string right in newRights)
          {
            Claim newClaim = new Claim(rightsCustomClaimType, right);
            IdentityResult result = await RoleManager.AddClaimAsync(role, newClaim);
            if (!result.Succeeded)
              return Conflict();
          }

          // Remove deleted rights.
          string[] removedRights = getRole.Rights.Except(putRole.Rights).ToArray();
          foreach (string right in removedRights)
          {
            Claim claim = new Claim(rightsCustomClaimType, right);
            IdentityResult result = await RoleManager.RemoveClaimAsync(role, claim);
            if (!result.Succeeded)
              return Conflict();
          }

          // Get a complete updated role to send back to the client.
          RoleUpdatedEventData roleUpdatedEventData = new RoleUpdatedEventData()
          {
            TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
            Role = await GetAsync(putRole.Name)
          };
          PushNotificationsService.EventTriggered(SignalRMessageHub, roleUpdatedEventData);

          return roleUpdatedEventData.Role;
        }
      });
    }

    /// <summary>
    /// Adds a new role resource.
    /// </summary>
    /// <param name="postRole"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "PostRole")]
    [Produces("application/json")]
    public async Task<ActionResult<GetRole>> PostAsync([FromBody] PostRole postRole)
    {
      return await ProcessAsync<GetRole>(true, nameof(PostAsync), nameof(RolesController), async () =>
      {
        if (postRole == null)
          return BadRequest("The role to post was not supplied or parse correctly.");
        else
        {
          ApplicationRole newRole = new ApplicationRole()
          {
            Name = postRole.Name
          };

          // We need to convert the IdentityUsers into GetUsers without using client projection.
          IdentityResult result = await RoleManager.CreateAsync(newRole);

          if (!result.Succeeded)
            return Conflict();

          RoleAddedEventData roleAddedEventData = new RoleAddedEventData()
          {
            TriggeringConnectionId = SignalRHelpers.GetConnectionId(Request),
            Role = await GetAsync(postRole.Name)
          };
          PushNotificationsService.EventTriggered(SignalRMessageHub, roleAddedEventData);

          return Ok(roleAddedEventData.Role);
        }
      });
    }

    /// <summary>
    /// Deletes a role resource.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [HttpDelete]
    [Route("{name}")]
    [Authorize(Policy = "DeleteRole")]
    [Produces("application/json")]
    public async Task<ActionResult> DeleteAsync([FromRoute] string name)
    {
      return await ProcessAsync(true, nameof(DeleteAsync), nameof(RolesController), async () =>
      {
        ApplicationRole role = await RoleManager.FindByNameAsync(name);
        IdentityResult result = await RoleManager.DeleteAsync(role);
        if (!result.Succeeded)
          return Conflict();

        // Send a push notification.
        PushNotificationsService.EventTriggered(SignalRMessageHub, new RoleDeletedEventData()
        {
          Name = name
        });

        return Ok();
      });
    }
  }
}
