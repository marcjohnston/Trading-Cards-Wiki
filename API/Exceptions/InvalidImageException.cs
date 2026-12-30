using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by a request that does not have an associated resource.
  /// </summary>
  public class InvalidImageException : Exception
  {
    /// <summary>
    /// Instantiates a new InvalidImageException.
    /// </summary>
    /// <param name="id"></param>
    public InvalidImageException(int id) : base($"Image#{id} specified for the card-set does not exist or does not belong to the card-set.")
    {
    }
  }
}
