using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception that is caused when the number of entities to be written during a save operation is different than what is expected.
  /// </summary>
  public class UnexpectedNumberOfEntitesWrittenException : Exception
  {
    /// <summary>
    /// Instantiates a new UnexpectedNumberOfEntitiesWritten exception.
    /// </summary>
    public UnexpectedNumberOfEntitesWrittenException() : base("Unexpected number of entities written.  The transaction was rolled-back.")
    {
    }
  }
}
