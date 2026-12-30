using System;

namespace TradingCardsWiki.Providers.Profiling
{
  /// <summary>
  /// Represents the details of a genre resource.
  /// </summary>
  public class ProfilerEntryDetails
  {
    /// <summary>
    /// Returns any additional data supplied with the profile.
    /// </summary>
    public string? AdditionalData { get; set; } = default!;

    /// <summary>
    /// Returns the date/time the entry was logged.
    /// </summary>
    public DateTime DateTime { get; set; } = default!;

    /// <summary>
    /// Returns the elapsed time in milliseconds.
    /// </summary>
    public int ElapsedTimeInMilliseconds { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the log entry.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the name of the profile.
    /// </summary>
    public string ProfileName { get; set; } = default!;
  }
}
