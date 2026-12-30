using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace TradingCardsWiki.www.Hubs
{
  public static class SignalRHelpers
  {
    public static string? GetConnectionId(HttpRequest request)
    {
      if (!request.Headers.TryGetValue("signal-r-connection-id", out StringValues signalRConnectionIds))
        return null;

      if (signalRConnectionIds.Count != 1)
        return null;

      return signalRConnectionIds[0];
    }
  }
}
