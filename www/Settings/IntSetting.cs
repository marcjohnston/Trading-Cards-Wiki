using System.Threading.Tasks;
using TradingCardsWiki.Providers.Settings;

namespace TradingCardsWiki.www.Settings
{
  /// <summary>
  /// Represents an abstract class for a cached setting.
  /// </summary>
  /// <remarks>
  /// This layer converts the SettingsService from handling all datatypes into an integer datatype setting and implements a default value.
  /// </remarks>
  public abstract class IntSetting
  {
    public readonly ISettingsService SettingsService;
    public readonly string SettingName;

    public IntSetting(ISettingsService settingsService, string settingName)
    {
      SettingsService = settingsService;
      SettingName = settingName;
    }

    protected abstract string ShortDescription { get; }
    protected abstract string LongDescription { get; }
    protected abstract int DefaultValue { get; }

    protected virtual async Task<int> GetAsync()
    {
      SettingDetails? setting = await SettingsService.GetAsync(SettingName);
      if (setting == null)
        return await SetAsync(DefaultValue);
      else
        return Value(setting);
    }

    protected async Task<int> SetAsync(int value)
    {
      SettingDetails setting = await SettingsService.SetAsync(new UpdateSetting()
      {
        DataType = SettingDataTypeEnum.Integer,
        IntValue = value,
        LongDescription = LongDescription,
        Name = SettingName,
        NewName = SettingName,
        ShortDescription = ShortDescription
      });
      return Value(setting);
    }

    private int Value(SettingDetails setting)
    {
      if (setting.IntValue == null)
        throw new System.Exception($"Setting {SettingName} has a datatype of int but a nullable value.");
      else
        return setting.IntValue.Value;
    }
  }
}
