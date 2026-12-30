using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by a request that does not have an associated resource.
  /// </summary>
  public class CardSetNotFoundException : Exception
  {
    /// <summary>
    /// Instantiates a new NotFound exception.
    /// </summary>
    /// <param name="guid"></param>
    public CardSetNotFoundException(string guid) : base($"CardSet#{guid} does not exist.")
    {
    }
  }
}
