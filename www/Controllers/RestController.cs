using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Helpers;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a base class for controllers that includes common controller functionality.
  /// </summary>
  public class RestController : Controller
  {
    /// <summary>
    /// Returns the instance of the site status provider that was provided in the constructor.
    /// </summary>
    protected readonly ISiteStatusSetting SiteStatusProvider;

    /// <summary>
    /// Returns the instance of the logging provider that was provided in the constructor.
    /// </summary>
    protected readonly ILoggingProvider LoggingProvider;

    /// <summary>
    /// Returns the instance of the profiling provider that was provided in the constructor.
    /// </summary>
    protected readonly IProfilingProvider ProfilingProvider;

    /// <summary>
    /// Instantiates a new controller instance.
    /// </summary>
    /// <param name="siteStatusProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="profilingProvider"></param>
    public RestController(ISiteStatusSetting siteStatusProvider, ILoggingProvider loggingProvider, IProfilingProvider profilingProvider)
    {
      SiteStatusProvider = siteStatusProvider;
      LoggingProvider = loggingProvider;
      ProfilingProvider = profilingProvider;
    }

    /// <summary>
    /// Provides an async type wrapper for inbound REST calls that return an object--allowing the calls to be handled consistently.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="methodPerformsUpdate"></param>
    /// <param name="methodName"></param>
    /// <param name="controllerName"></param>
    /// <param name="handleRequest"></param>
    /// <returns></returns>
    protected async Task<ActionResult<T>> ProcessAsync<T>(bool methodPerformsUpdate, string methodName, string controllerName, Func<Task<ActionResult<T>>> handleRequest)
    {
      try
      {
        string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, methodPerformsUpdate);
        if (siteDownMessage != null)
          return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);

        DateTime startTime = DateTime.Now;
        ActionResult<T> result = await handleRequest();
        await ProfilingProvider.RecordProfileAsync($"{controllerName}.{methodName}", DateTime.Now - startTime);

        return result;
      }
      catch (Exception ex)
      {
        await LoggingProvider.LogExceptionAsync(ex, $"Exception thrown processing {methodName} on the {controllerName} controller.");
        return StatusCode((int)HttpStatusCode.InternalServerError, Logging.InternalErrorMessage);
      }
    }

    protected static string? GetOwnerName(ClaimsPrincipal user)
    {
      return user.FindFirstValue("username");
    }

    /// <summary>
    /// Provides an async wrapper for inbound REST calls that do not return an object--allowing the calls to be handled consistently.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="methodPerformsUpdate"></param>
    /// <param name="methodName"></param>
    /// <param name="controllerName"></param>
    /// <param name="handleRequest"></param>
    /// <returns></returns>
    protected async Task<ActionResult> ProcessAsync(bool methodPerformsUpdate, string methodName, string controllerName, Func<Task<ActionResult>> handleRequest)
    {
      try
      {
        string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, methodPerformsUpdate);
        if (siteDownMessage != null)
          return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);

        DateTime startTime = DateTime.Now;
        ActionResult result = await handleRequest();
        await ProfilingProvider.RecordProfileAsync($"{controllerName}.{methodName}", DateTime.Now - startTime);

        return result;
      }
      catch (Exception ex)
      {
        await LoggingProvider.LogExceptionAsync(ex, $"Exception thrown processing {methodName} on the {controllerName} controller.");
        return StatusCode((int)HttpStatusCode.InternalServerError, Logging.InternalErrorMessage);
      }
    }

    /// <summary>
    /// Provides an async type wrapper for inbound REST calls that return an object--allowing the calls to be handled consistently.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="subjectToSiteStatus"></param>
    /// <param name="methodPerformsUpdate"></param>
    /// <param name="methodName"></param>
    /// <param name="controllerName"></param>
    /// <param name="handleRequest"></param>
    /// <returns></returns>
    protected async Task<ActionResult<T>> ProcessAnonymousAsync<T>(bool subjectToSiteStatus, bool methodPerformsUpdate, string methodName, string controllerName, Func<Task<ActionResult<T>>> handleRequest)
    {
      try
      {
        if (subjectToSiteStatus)
        {
          string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, methodPerformsUpdate);
          if (siteDownMessage != null)
            return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);
        }

        DateTime startTime = DateTime.Now;
        ActionResult<T> result = await handleRequest();
        await ProfilingProvider.RecordProfileAsync($"{controllerName}.{methodName}", DateTime.Now - startTime);

        return result;
      }
      catch (Exception ex)
      {
        await LoggingProvider.LogExceptionAsync(ex, $"Exception thrown processing {methodName} on the {controllerName} controller.");
        return StatusCode((int)HttpStatusCode.InternalServerError, Logging.InternalErrorMessage);
      }
    }

    /// <summary>
    /// Provides an async wrapper for inbound REST calls that do not return an object--allowing the calls to be handled consistently.
    /// </summary>
    /// <param name="subjectToSiteStatus"></param>
    /// <param name="methodPerformsUpdate"></param>
    /// <param name="methodName"></param>
    /// <param name="controllerName"></param>
    /// <param name="handleRequest"></param>
    /// <returns></returns>
    protected async Task<ActionResult> ProcessAnonymousAsync(bool subjectToSiteStatus, bool methodPerformsUpdate, string methodName, string controllerName, Func<Task<ActionResult>> handleRequest)
    {
      try
      {
        if (subjectToSiteStatus)
        {
          string? siteDownMessage = SiteStatusProvider.GetSiteAvailability(User, methodPerformsUpdate);
          if (siteDownMessage != null)
            return StatusCode((int)HttpStatusCode.ServiceUnavailable, siteDownMessage);
        }

        DateTime startTime = DateTime.Now;
        ActionResult result = await handleRequest();
        await ProfilingProvider.RecordProfileAsync($"{controllerName}.{methodName}", DateTime.Now - startTime);

        return result;
      }
      catch (Exception ex)
      {
        await LoggingProvider.LogExceptionAsync(ex, $"Exception thrown processing {methodName} on the {controllerName} controller.");
        return StatusCode((int)HttpStatusCode.InternalServerError, Logging.InternalErrorMessage);
      }
    }
  }
}
