using System;

namespace TradingCardsWiki.Providers.Exceptions
{
  /// <summary>
  /// Represents an exception caused by a request that does not have an associated resource.
  /// </summary>
  public class ReleaseNotEmptyException : Exception
  {
    /// <summary>
    /// Instantiates a new NotFound exception.
    /// </summary>
    /// <param name="id">The unique identifier for the release.</param>
    public ReleaseNotEmptyException(int id) : base($"Cannot delete release#{id}.  All card-sets must be deleted first.")
    {
    }
  }
}
