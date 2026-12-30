using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Logging
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public class LoggingProvider : ILoggingProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;

    /// <summary>
    /// Creates a provider for managing genres.
    /// </summary>
    public LoggingProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<LogEntryDetails[]> FindAsync()
    {
      Entities.LogEntry[] logEntries = await Context.LogEntries.ToArrayAsync();
      return logEntries.Select(_logEntry => ToLogEntryDetails(_logEntry)).ToArray();
    }

    /// <inheritdoc/>
    public async Task LogExceptionAsync(Exception ex, string message)
    {
      await LogMessageAsync($"Exception: {message}\n{ex.Message}\n{ex.InnerException?.Message}");
    }

    /// <inheritdoc/>
    public async Task LogMessageAsync(string message)
    {
      Entities.LogEntry logEntry = new Entities.LogEntry()
      {
        DateTime = DateTime.Now,
        Message = message
      };
      await Context.LogEntries.AddAsync(logEntry);
      await Context.SaveChangesAsync();
    }

    private LogEntryDetails ToLogEntryDetails(Entities.LogEntry logEntry)
    {
      return new LogEntryDetails()
      {
        DateTime = logEntry.DateTime,
        Id = logEntry.Id,
        Message = logEntry.Message
      };
    }

    /// <inheritdoc/>
    public async Task ClearLogAsync()
    {
      await Context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE [LogEntries]");
    }
  }
}
