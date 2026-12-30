using System.Threading.Tasks;
using TradingCardsWiki.Providers.Settings;

namespace TradingCardsWiki.www.Settings
{
  /// <summary>
  /// Represents a singleton service that caches settings.
  /// </summary>
  public interface ISettingsService
  {
    /// <summary>
    /// Returns all of the settings in the database.  Also, clears and loads the cache with all settings.
    /// </summary>
    /// <returns></returns>
    Task<SettingDetails[]> FindAsync();

    /// <summary>
    /// Returns the value of a setting.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    Task<SettingDetails?> GetAsync(string name);

    /// <summary>
    /// Sets the value of the setting.  Rename functionality is not supported.
    /// </summary>
    /// <param name="putSetting"></param>
    /// <returns></returns>
    Task<SettingDetails> SetAsync(UpdateSetting putSetting);
  }
}
