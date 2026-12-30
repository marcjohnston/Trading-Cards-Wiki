using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by a request with an invalid user specified.
  /// </summary>
  public class InvalidUserException : Exception
  {
    /// <summary>
    /// Instantiates a new InvalidUser exception.
    /// </summary>
    /// <param name="message"></param>
    public InvalidUserException(string message) : base(message)
    {
    }
  }
}
