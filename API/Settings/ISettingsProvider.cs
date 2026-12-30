using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Settings
{
  /// <summary>
  /// Provides the APIs for managing the settings resource.
  /// </summary>
  public interface ISettingsProvider
  {
    /// <summary>
    /// Finds and returns settings, if any, that match the associated search criteria.
    /// </summary>
    /// <returns></returns>
    Task<SettingDetails[]> FindAsync();

    /// <summary>
    /// Returns a setting.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    Task<SettingDetails?> GetAsync(string name);

    /// <summary>
    /// Adds a new setting.
    /// </summary>
    /// <param name="addSetting"></param>
    /// <returns></returns>
    Task<SettingDetails> AddAsync(AddSetting addSetting);

    /// <summary>
    /// Deletes a setting.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    Task DeleteAsync(string name);

    /// <summary>
    /// Updates a setting.
    /// </summary>
    /// <param name="updateSetting"></param>
    /// <returns></returns>
    SettingDetails Update(UpdateSetting updateSetting);
  }
}
