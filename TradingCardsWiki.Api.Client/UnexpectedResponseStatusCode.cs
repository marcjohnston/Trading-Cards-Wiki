using System;
using System.Net.Http;

namespace TradingCardsWiki.Api
{
  /// <summary>
  /// Represents an unexpected exception that is thrown.
  /// </summary>
  public class UnexpectedResponseStatusCode : Exception
  {
    public HttpResponseMessage Response { get; }

    public UnexpectedResponseStatusCode(HttpResponseMessage response)
    {
      Response = response;
    }
  }
}
