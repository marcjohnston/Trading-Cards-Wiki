using System;
using System.Collections.Generic;
using TradingCardsWiki.www.MailServices;

namespace TradingCardsWiki.Tests
{
  /// <summary>
  /// Represents an object that handles the FakeMailService.MailMessageReceived event and stores all of the mail messages received
  /// in a public list.
  /// </summary>
  internal class MailMessageInterceptor
  {
    public List<MailMessage> MailMessageReceived = new List<MailMessage>();

    public void MailMessageReceivedHandler(object? sender, MailMessage mailMessage)
    {
      MailMessageReceived.Add(mailMessage);
    }
  }
}
