using System;

namespace TradingCardsWiki.Providers.Logging
{
  /// <summary>
  /// Represents the details of a genre resource.
  /// </summary>
  public class LogEntryDetails
  {
    /// <summary>
    /// Returns the date/time the entry was logged.
    /// </summary>
    public DateTime DateTime { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the log entry.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the message in the log entry.
    /// </summary>
    public string Message { get; set; } = default!;
  }
}
