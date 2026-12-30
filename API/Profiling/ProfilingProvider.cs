using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Profiling
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public class ProfilingProvider : IProfilingProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;

    /// <summary>
    /// Creates a provider for managing genres.
    /// </summary>
    /// <param name="context"></param>
    public ProfilingProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<ProfilerEntryDetails?> GetAsync(string profileName)
    {
      Entities.ProfilerEntry? profilerEntry = await Context.ProfilerEntries.SingleOrDefaultAsync(_profilerEntry => _profilerEntry.ProfileName == profileName);
      if (profilerEntry == null)
        return null;
      else
        return ToProfilerEntryDetails(profilerEntry);
    }

    /// <inheritdoc/>
    public async Task RecordProfileAsync(string profileName, TimeSpan elapsedTime, string? additionalData = null)
    {
      Entities.ProfilerEntry profilerEntry = new Entities.ProfilerEntry()
      {
        DateTime = DateTime.Now,
        AdditionalData = additionalData,
        ElapsedTimeInMilliseconds = (int)elapsedTime.TotalMilliseconds,
        ProfileName = profileName
      };
      await Context.ProfilerEntries.AddAsync(profilerEntry);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task ResetProfileAsync(string profileName)
    {
      Entities.ProfilerEntry? profilerEntry = await Context.ProfilerEntries.SingleOrDefaultAsync(_profileEntry => _profileEntry.ProfileName == profileName);
      if (profilerEntry != null)
      {
        Context.ProfilerEntries.Remove(profilerEntry);
        await Context.SaveChangesAsync();
      }
    }

    /// <inheritdoc/>
    public async Task ResetAllProfilesAsync()
    {
      await Context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE [ProfilerEntries]");
    }

    /// <inheritdoc/>
    public async Task<ProfilerEntryDetails[]> FindAsync()
    {
      return await Context.ProfilerEntries.Select(_profilerEntry => ToProfilerEntryDetails(_profilerEntry)).ToArrayAsync();
    }

    internal static ProfilerEntryDetails ToProfilerEntryDetails(Entities.ProfilerEntry profilerEntry)
    {
      return new ProfilerEntryDetails()
      {
        AdditionalData = profilerEntry.AdditionalData,
        DateTime = profilerEntry.DateTime,
        ElapsedTimeInMilliseconds = profilerEntry.ElapsedTimeInMilliseconds,
        Id = profilerEntry.Id,
        ProfileName = profilerEntry.ProfileName
      };
    }
  }
}
