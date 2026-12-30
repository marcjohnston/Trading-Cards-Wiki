using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by a request that does not have an associated resource.
  /// </summary>
  public class NotFoundException : Exception
  {
    /// <summary>
    /// Instantiates a new NotFound exception.
    /// </summary>
    /// <param name="message"></param>
    public NotFoundException(string message) : base(message)
    {
    }
  }
}
