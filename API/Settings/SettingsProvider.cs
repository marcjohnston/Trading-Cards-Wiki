using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Settings
{
  /// <summary>
  /// Provides the APIs for managing the settings resource.
  /// </summary>
  public class SettingsProvider : ISettingsProvider
  {
    private static readonly Dictionary<string, object> PutLockDictionary = new Dictionary<string, object>(); // Lock to prevent two threads from updating the same setting concurrently.
    private readonly Entities.TradingCardsWikiContext Context;

    /// <summary>
    /// Creates a provider for managing settings.
    /// </summary>
    /// <param name="context"></param>
    public SettingsProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<SettingDetails[]> FindAsync()
    {
      Entities.Setting[] entities = await Context.Settings.ToArrayAsync();
      return entities.Select(_entity => ToGetSetting(_entity)).ToArray();
    }

    /// <inheritdoc/>
    public async Task<SettingDetails?> GetAsync(string name)
    {
      Entities.Setting? setting = await Context.Settings.FirstOrDefaultAsync(_setting => _setting.Name == name);
      return setting == null ? null : ToGetSetting(setting);
    }

    /// <inheritdoc/>
    public async Task<SettingDetails> AddAsync(AddSetting addSetting)
    {
      Entities.Setting setting = new Entities.Setting()
      {
        Name = addSetting.Name,
        LongDescription = addSetting.LongDescription,
        ShortDescription = addSetting.ShortDescription,
        DataType = (int)addSetting.DataType,
        IntValue = addSetting.IntValue,
        DateTimeValue = addSetting.DateTimeValue,
        StringValue = addSetting.StringValue,
        BitValue = addSetting.BitValue,
        FloatValue = addSetting.FloatValue,
        BinaryValue = addSetting.BinaryValue
      };
      await Context.Settings.AddAsync(setting);
      await Context.SaveChangesAsync();
      return ToGetSetting(setting);
    }

    private SettingDetails ToGetSetting(Entities.Setting setting)
    {
      return new SettingDetails()
      {
        Name = setting.Name,
        LongDescription = setting.LongDescription,
        ShortDescription = setting.ShortDescription,
        DataType = (SettingDataTypeEnum)setting.DataType,
        IntValue = setting.IntValue,
        DateTimeValue = setting.DateTimeValue,
        StringValue = setting.StringValue,
        BitValue = setting.BitValue,
        FloatValue = setting.FloatValue,
        BinaryValue = setting.BinaryValue
      };
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(string name)
    {
      Entities.Setting setting = await Context.Settings.SingleAsync(_setting => _setting.Name == name);
      Context.Settings.Remove(setting);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public SettingDetails Update(UpdateSetting updateSetting)
    {
      if (!PutLockDictionary.TryGetValue(updateSetting.Name, out object? PutLock))
      {
        PutLock = new object();
        PutLockDictionary.Add(updateSetting.Name, PutLock);
      }

      // We need to prevent concurrent puts because the PK is the name.
      lock (PutLock)
      {
        Entities.Setting setting = Context.Settings.FirstOrDefault(_setting => _setting.Name == updateSetting.Name);

        // Check to see if we need to create a new setting.
        if (setting == null)
        {
          // It doesn't exist.  Create it now.
          setting = new Entities.Setting
          {
            Name = updateSetting.Name
          };
          Context.Settings.Add(setting);
        }
        setting.LongDescription = updateSetting.LongDescription;
        setting.ShortDescription = updateSetting.ShortDescription;
        setting.DataType = (int)updateSetting.DataType;
        setting.IntValue = updateSetting.IntValue;
        setting.DateTimeValue = updateSetting.DateTimeValue;
        setting.StringValue = updateSetting.StringValue;
        setting.BitValue = updateSetting.BitValue;
        setting.FloatValue = updateSetting.FloatValue;
        setting.BinaryValue = updateSetting.BinaryValue;

        Context.SaveChanges();

        return ToGetSetting(setting);
      }
    }
  }
}
