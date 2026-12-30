using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.www.MailServices;

namespace TradingCardsWiki.Tests.IntegrationTests
{
  [TestClass]
  public class PostAlertTests : BaseTests
  {
    [TestMethod]
    public async Task SendsExpectedEmail()
    {
      await AssertOkAsync("postAlert", async () =>
      {
        #region Arrange
        TradingCardsWikiAdministrativeClient client = await StartPublicServer();
        #endregion

        MailMessage[] messagesReceived = await InterceptMailMessages(async () =>
        {
          await client.PostAlertAsync(SamplePostAlert);
        });
        if (messagesReceived.Length == 0)
          throw new System.Exception("postAlert did not send email.");
      });
    }
  }
}
