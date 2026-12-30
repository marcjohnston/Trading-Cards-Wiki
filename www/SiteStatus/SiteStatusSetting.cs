using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Settings;
using TradingCardsWiki.www.Settings;

namespace TradingCardsWiki.www.SiteStatus
{
  /// <summary>
  /// Represents a provider for the site-status setting.
  /// </summary>
  /// <remarks>
  /// This layer  converts the abstract IntSetting into the functionality for the SiteStatus setting using an Enum value and a default value.
  /// </remarks>
  public class SiteStatusSetting : IntSetting, ISiteStatusSetting
  {
    /// <summary>
    /// Returns the message to be returned by the GetSiteAvailability method when the site is in administration mode.
    /// </summary>
    public const string DownForAdministrationMessage = "The site is down for administration.";

    /// <summary>
    /// Returns the message to be returned by the GetSiteAvailability method when the site is in read-only mode.
    /// </summary>
    public const string ReadOnlyModeMessage = "The site is locked for viewing only.";

    /// <inheritdoc/>
    public SiteStatusSetting(ISettingsService settingsService) : base(settingsService, "SiteStatus")
    {
    }

    /// <inheritdoc/>
    protected override string ShortDescription => "Whether the site is public, read-only or administration-only.";

    /// <inheritdoc/>
    protected override string LongDescription => "A value of 0 to restrict the site to only administrators; a value of 1 for publicly open and 2 for read-only.";

    /// <inheritdoc/>
    protected override int DefaultValue => (int)SiteStatusEnum.AdministrationOnly;

    /// <inheritdoc/>
    public async Task<SiteStatusEnum> ValueAsync()
    {
      int value = await GetAsync();
      return (SiteStatusEnum)value;
    }

    /// <inheritdoc/>
    public SiteStatusEnum Get()
    {
      return Task.Run(async () => await ValueAsync()).GetAwaiter().GetResult();
    }

    /// <inheritdoc/>
    public string? GetSiteAvailability(ClaimsPrincipal user, bool writeAction)
    {
      // Get the value of the setting once so we do not hit the cache twice.
      SiteStatusEnum siteStatusSetting = Task.Run(async () => await ValueAsync()).GetAwaiter().GetResult();
      if (siteStatusSetting == SiteStatusEnum.AdministrationOnly && !user.IsInRole("administrator"))
        return DownForAdministrationMessage;
      else if (siteStatusSetting == SiteStatusEnum.ReadOnly && writeAction)
        return ReadOnlyModeMessage;
      return null;
    }
  }
}
