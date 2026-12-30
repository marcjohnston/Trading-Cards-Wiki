using Microsoft.Extensions.Options;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace TradingCardsWiki.www.MailServices
{
  public class MailService : IMailService
  {
    private readonly MailSettings MailSettings;
    public MailService(IOptions<MailSettings> emailSettings)
    {
      MailSettings = emailSettings.Value;
    }

    public async Task SendEmailAsync(MailMessage mailRequest)
    {
      System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
      SmtpClient smtp = new SmtpClient();
      message.From = new MailAddress(MailSettings.EmailAddress, MailSettings.DisplayName);
      message.To.Add(new MailAddress(mailRequest.To));
      message.Subject = mailRequest.Subject;
      if (mailRequest.Attachments != null)
      {
        foreach (var file in mailRequest.Attachments)
        {
          if (file.Length > 0)
          {
            using (var ms = new MemoryStream())
            {
              file.CopyTo(ms);
              var fileBytes = ms.ToArray();
              Attachment att = new Attachment(new MemoryStream(fileBytes), file.FileName);
              message.Attachments.Add(att);
            }
          }
        }
      }
      message.IsBodyHtml = false;
      message.Body = mailRequest.Body;
      smtp.Port = MailSettings.Port;
      smtp.Host = MailSettings.Host;
      smtp.EnableSsl = true;
      smtp.UseDefaultCredentials = false;
      smtp.Credentials = new NetworkCredential(MailSettings.EmailAddress, MailSettings.Password);
      smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
      await smtp.SendMailAsync(message);
    }
  }
}
