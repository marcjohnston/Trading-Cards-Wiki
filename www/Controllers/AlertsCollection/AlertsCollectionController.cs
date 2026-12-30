using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.MailServices;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a controller for managing release resources.
  /// </summary>
  [Route("api/alerts")]
  public class AlertsCollectionController : RestController
  {
    private readonly IMailService MailService;

    /// <summary>
    /// Instantiates a new system controller.
    /// </summary>
    /// <param name="mailService"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    public AlertsCollectionController
    (
      IMailService mailService,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider
    ) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      MailService = mailService;
    }

    /// <summary>
    /// Posts a contact form to the administrators of the site.
    /// </summary>
    /// <param name="postAlert"></param>
    /// <returns></returns>
    [HttpPost]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult> PostAlertAsync([FromBody] PostAlert postAlert)
    {
      return await ProcessAsync(true, nameof(PostAlertAsync), nameof(AlertsCollectionController), async () =>
      {
        MailMessage mailMessage = new MailMessage()
        {
          To = "marc-johnston@outlook.com",
          Subject = "www.TradingCards.wiki Contact Form",
          Body = $"From: {postAlert.Name}\nEmail Address: {postAlert.EmailAddress}\nComments: {postAlert.Comments}",
          Attachments = null
        };
        await MailService.SendEmailAsync(mailMessage);
        return Ok();
      });
    }
  }
}
