using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace TradingCardsWiki.www.MailServices
{
  /// <summary>
  /// Represents an email message to be sent.
  /// </summary>
  public class MailMessage
  {
    /// <summary>
    /// Specify the email address of the recipient.
    /// </summary>
    public string To { get; set; }

    /// <summary>
    /// Specify the subject of the email message.
    /// </summary>
    public string Subject { get; set; }

    /// <summary>
    /// Specify the body of the email message.
    /// </summary>
    public string Body { get; set; }

    /// <summary>
    /// Specify the attachments to be attached to the email message.
    /// </summary>
    public IFormFile[]? Attachments { get; set; }
  }
}
