using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Tests
{
  /// <summary>
  /// Provides a base class for testing.  This base class provides an in-memory Sqlite Entity Framework "Context".
  /// </summary>
  public class BaseTests2
  {
    protected TradingCardsWikiContext Context { get; set; }

    public BaseTests2()
    {
      // Create an in-memory Sqlite database connection.
      var connection = new SqliteConnection("DataSource=:memory:");
      connection.Open();
      var option = new DbContextOptionsBuilder<TradingCardsWikiContext>().UseSqlite(connection).Options;
      Context = new TradingCardsWikiContext(option);

      // Create the database from code first.
      if (Context == null)
        throw new Exception();
      else
      {
        Context.Database.EnsureDeleted();
        Context.Database.EnsureCreated();
      }
    }
  }
}
