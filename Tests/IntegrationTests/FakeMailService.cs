using System;
using System.Threading.Tasks;
using TradingCardsWiki.www.MailServices;

namespace TradingCardsWiki.Tests
{
  /// <summary>
  /// Represents a fake mail service provider that allows testing of the mail messages being sent.
  /// 
  /// This class is referenced by the Tests appsettings.json using a fully qualified assembly name.  When the tests startup,
  /// this fully qualified assembly name is sent to the Startup.cs ConfigureServices for the TradingCardsWiki site--which 
  /// is used to fulfill the dependency injection for IMailService requests.
  /// 
  /// The SendEmailAsync functionality, simply emits an event with the recieved MailMessage for any listeners.  The BaseTests
  /// super class has a method InterceptMailMessage that instantiates a MailMessageInterceptor object that can has a handler
  /// for this MailMessageReceived event and simple stores the received mail message in a variable.  Since the InterceptMailMessage
  /// is an object, the received mail message can be tracked to the correct request.
  /// </summary>
  public class FakeMailService : IMailService
  {
    public static event EventHandler<MailMessage>? MailMessageReceived;
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
    public virtual async Task SendEmailAsync(MailMessage mailRequest)
    {
      MailMessageReceived?.Invoke(this, mailRequest);
    }
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
  }
}
