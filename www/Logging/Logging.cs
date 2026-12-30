using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.www.Hubs;

namespace TradingCardsWiki.www.Helpers
{
  /// <summary>
  /// Represents a static helper library for consolidated and consistent logging.
  /// </summary>
  public static class Logging
  {
    public static string InternalErrorMessage = "Service unavailable.";

    /// <summary>
    /// Log an error.
    /// </summary>
    public static void LogException(ILogger loggingProvider, HttpRequest request, Exception ex, string methodName, string controllerName)
    {
      string? connectionId = null;

      try
      {
        connectionId = SignalRHelpers.GetConnectionId(request);
      }
      finally
      {
        string errorMessage = ex.Message;
        while (ex.InnerException != null)
        {
          errorMessage = $"{errorMessage}\n{ex.Message}";
          ex = ex.InnerException;
        }
        loggingProvider.LogError($"{methodName} on the {controllerName} threw an exception.\nSignalR connection ID: {connectionId ?? "null"}\n{errorMessage}");
      }
    }
  }
}
