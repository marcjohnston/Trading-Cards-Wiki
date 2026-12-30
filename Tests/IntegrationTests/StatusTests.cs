using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.Tests.IntegrationTests
{
  /// <summary>
  /// Tests various functionality for the site status property.
  /// 1. If the status setting is missing from the database, the default is that the site is down for administration.
  /// 2. When the status is set to administration only:
  /// 2a.  -users in the administrator role are allowed to login and perform all methods
  /// 2b.  -anonymous and non-administrator users receive a ServiceUnavailable HTTP code upon login and all methods except for reset password and status endpoints
  /// 3. When the status is set to read-only:
  /// 3a.  -PUT, POST, DELETE and PATCH methods return a ServiceUnavailable HTTP code.  
  /// 4. All methods operate as normal when set to Open.
  /// </summary>
  [TestClass]
  public class StatusTests : BaseTests
  {
    /// <summary>
    /// Tests the default value for the Status to be administration mode.
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task DefaultStatusIsAdministrationMode()
    {
      TradingCardsWikiAdministrativeClient client = await StartServer();

      await AssertExceptionAsync<ServiceUnavailableStatusCode>("Default Status of Administration Mode", async () => await client.GetManufacturersAsync());

      // Login the administrator to ensure administration logins still works.
      await LoginAdministratorAsync(client);
    }

    [TestMethod]
    public async Task StatusMonitoringWorks()
    {
      // Arrange for the administrator
      TradingCardsWikiAdministrativeClient administratorClient = await StartPublicServer();
      await LoginAdministratorAsync(administratorClient);
      await administratorClient.RegisterAccountAsync(MarcPostAccount);

      // Arrange for a client user
      TradingCardsWikiAdministrativeClient userClient = AttachClient();
      await userClient.LoginAsync(MarcEmailAddress, MarcInitialPassword);
      Assert.IsTrue(await ConnectViaSignalRAsync(userClient), "User signal-r failed to connect.");

      SiteStatusEnum? siteStatus = null;
      userClient.SiteStatusChanged += (sender, status) =>
      {
        siteStatus = status;
      };

      // User: Get the status and start monitoring.
      siteStatus = await AssertOkAsync<SiteStatusEnum>("GetStatus", async () => await userClient.GetStatusAsync());
      Assert.AreEqual(SiteStatusEnum.Public, siteStatus);

      // Administrator: Change the site status to administration only
      await AssertOkAsync("GetStatus", async () => await administratorClient.PutStatusAsync(SiteStatusEnum.AdministrationOnly));
      await Task.Delay(1); // We need to yield to allow the hubConnection.On event to process.
      Assert.AreEqual(SiteStatusEnum.AdministrationOnly, siteStatus);

      // Administrator: Change the site status back to public
      await AssertOkAsync("GetStatus", async () => await administratorClient.PutStatusAsync(SiteStatusEnum.Public));
      await Task.Delay(1); // We need to yield to allow the hubConnection.On event to process.
      Assert.AreEqual(SiteStatusEnum.Public, siteStatus);
    }
  }
}
