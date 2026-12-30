using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Settings;

namespace TradingCardsWiki.www.Settings
{
  /// <summary>
  /// Represents a singleton service for reading and writing settings.  Settings are cached locally to reduce database traffic.
  /// Settings cannot be renamed.
  /// </summary>
  /// <remarks>
  /// This service instantiates a SettingsProvider from the API to access the Settings resource.
  /// This layer converts the API resource into simple interface with only Get and Set methods capable of handling all datatypes.
  /// </remarks>
  public class SettingsService : ISettingsService
  {
    private readonly ConcurrentDictionary<string, SettingDetails?> Cache = new ConcurrentDictionary<string, SettingDetails?>();
    private IServiceProvider ServiceProvider { get; }

    /// <summary>
    /// Instantiates a new settings service that caches settings.
    /// </summary>
    /// <param name="serviceProvider"></param>
    public SettingsService(IServiceProvider serviceProvider)
    {
      ServiceProvider = serviceProvider;
    }

    /// <summary>
    /// Returns all of the settings using a cache.
    /// </summary>
    /// <returns></returns>
    public async Task<SettingDetails[]> FindAsync()
    {
      using (var scope = ServiceProvider.CreateScope())
      {
        ISettingsProvider settingsProvider = scope.ServiceProvider.GetRequiredService<ISettingsProvider>();

        SettingDetails[] settings = await settingsProvider.FindAsync();
        Cache.Clear();
        foreach (SettingDetails setting in settings)
          Cache.AddOrUpdate(setting.Name, setting, (key, oldValue) => setting);
        return settings;
      }
    }

    /// <summary>
    /// Gets the value of a setting using a cache.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public async Task<SettingDetails?> GetAsync(string name)
    {
      if (!Cache.TryGetValue(name, out SettingDetails? setting))
      {
        using (var scope = ServiceProvider.CreateScope())
        {
          if (scope == null)
            Console.WriteLine("scope is null");
          ISettingsProvider settingsProvider = scope.ServiceProvider.GetRequiredService<ISettingsProvider>();
          if (settingsProvider == null)
            Console.WriteLine("settingsProvider is null");
          setting = await settingsProvider.GetAsync(name);
        }
        Cache.AddOrUpdate(name, setting, (key, oldValue) => setting);
      }
      return setting;
    }

    /// <summary>
    /// Sets the value of a setting and updates the cache.
    /// </summary>
    /// <param name="updateSetting"></param>
    /// <returns></returns>
    public async Task<SettingDetails> SetAsync(UpdateSetting updateSetting)
    {
      using (var scope = ServiceProvider.CreateScope())
      {
        ISettingsProvider settingsProvider = scope.ServiceProvider.GetRequiredService<ISettingsProvider>();

        SettingDetails settingDetails = settingsProvider.Update(updateSetting);
        Cache.AddOrUpdate(settingDetails.Name, settingDetails, (key, oldValue) => settingDetails);
        return settingDetails;
      }
    }
  }
}
