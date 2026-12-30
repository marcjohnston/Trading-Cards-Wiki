using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by data in the database not conforming to expectations.
  /// </summary>
  public class InvalidDatabaseStateException : Exception
  {
    /// <summary>
    /// Instantiates a new InvalidDatabaseState exception.
    /// </summary>
    /// <param name="message"></param>
    public InvalidDatabaseStateException(string message) : base(message)
    {
    }
  }
}
