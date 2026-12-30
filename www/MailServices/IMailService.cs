using System.Threading.Tasks;

namespace TradingCardsWiki.www.MailServices
{
  public interface IMailService
  {
    Task SendEmailAsync(MailMessage mailRequest);
  }
}
