using System;
using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Logging
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public interface ILoggingProvider
  {
    /// <summary>
    /// Writes an exception and message to the log.
    /// </summary>
    /// <returns></returns>
    Task LogExceptionAsync(Exception ex, string message);

    /// <summary>
    /// Writes a message to the log.
    /// </summary>
    /// <returns></returns>
    Task LogMessageAsync(string message);

    /// <summary>
    /// Clears the log.
    /// </summary>
    /// <returns></returns>
    Task ClearLogAsync();

    /// <summary>
    /// Returns all of the log entries.
    /// </summary>
    /// <returns></returns>
    Task<LogEntryDetails[]> FindAsync();
  }
}
