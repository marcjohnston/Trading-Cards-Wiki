using System;
using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Profiling
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public interface IProfilingProvider
  {
    /// <summary>
    /// Returns the details of a single profile.
    /// </summary>
    /// <param name="profileName"></param>
    /// <returns></returns>
    Task<ProfilerEntryDetails?> GetAsync(string profileName);

    /// <summary>
    /// Records a set of profiling data.
    /// </summary>
    /// <returns></returns>
    Task RecordProfileAsync(string profileName, TimeSpan elapsedTime, string? additionalData = null);

    /// <summary>
    /// Resets the profiling data for a specific profile.
    /// </summary>
    /// <returns></returns>
    Task ResetProfileAsync(string profileName);

    /// <summary>
    /// Resets all of the profiling data.
    /// </summary>
    /// <returns></returns>
    Task ResetAllProfilesAsync();

    /// <summary>
    /// Returns all of the log entries.
    /// </summary>
    /// <returns></returns>
    Task<ProfilerEntryDetails[]> FindAsync();
  }
}
