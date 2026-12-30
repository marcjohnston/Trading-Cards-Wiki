using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Settings;

namespace TradingCardsWiki.www.SiteStatus
{
  /// <summary>
  /// Represents a settings for the site availability setting.
  /// </summary>
  public interface ISiteStatusSetting
  {
    /// <summary>
    /// Returns the current value of the site status.
    /// </summary>
    /// <returns></returns>
    Task<SiteStatusEnum> ValueAsync();

    /// <summary>
    /// Returns null, if the site is available for the request; otherwise, an error message is returned.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="writeAction"></param>
    /// <returns></returns>
    string? GetSiteAvailability(ClaimsPrincipal user, bool writeAction);

    /// <summary>
    /// Returns the current value of the site status, synchronously.
    /// </summary>
    /// <returns></returns>
    SiteStatusEnum Get();
  }
}
