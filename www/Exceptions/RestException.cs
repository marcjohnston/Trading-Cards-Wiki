//using System;

//namespace TradingCardsWiki.www.Exceptions
//{
//  /// <summary>
//  /// Represents an exception that can be thrown by any controller that is derived from the RestController.  This exception allows a custom message to be
//  /// logged and sent to the UI, instead of a standard unhandled Exception.
//  /// </summary>
//  public class RestException : Exception
//  {
//    /// <summary>
//    /// Returns the original exception.
//    /// </summary>
//    public Exception OriginalException { get; }

//    /// <summary>
//    /// Instantiates a new RestException.
//    /// </summary>
//    /// <param name="originalException">Specify the original exception.</param>
//    /// <param name="message">Specify the custom error message to be logged and sent to the UI.</param>
//    public RestException(Exception originalException, string message) : base(message)
//    {
//      OriginalException = originalException;
//    }
//  }
//}
