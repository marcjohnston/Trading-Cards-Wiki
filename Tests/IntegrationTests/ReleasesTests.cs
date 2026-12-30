using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.Tests.IntegrationTests
{
  [TestClass]
  public class ReleasesTests : BaseTests
  {
    [TestMethod]
    public async Task CreateAndDelete()
    {
      // Create a client.
      TradingCardsWikiAdministrativeClient client = await StartServer();

      // Login the administrator.
      await LoginAdministratorAsync(client);

      // Attempt to get a release that does not exists.  Validate a 404 status code.
      try
      {
        GetReleaseDetails missingGetReleaseDetails = await client.GetReleaseAsync(1);
        Assert.Fail("GetReleaseAsync did not throw a NotFoundStatusCode when retrieving a release that does not exist.");
      }
      catch (NotFoundStatusCode)
      {
      }

      // Create a release.
      GetReleaseSummary getReleaseSummary = await client.PostReleaseAsync(SamplePostRelease);

      // Ensure the release was created.
      GetReleaseSummary[] beforeGetReleaseSummaries = await client.GetReleasesAsync();
      Assert.AreEqual(1, beforeGetReleaseSummaries.Length, "The creation of the release did not validate.");

      // Ensure the GetReleaseDetails works as expected with no card-sets.
      GetReleaseDetails zeroCardSetsGetReleaseDetails = await client.GetReleaseAsync(getReleaseSummary.Id);
      Assert.AreEqual(0, zeroCardSetsGetReleaseDetails.CardSets.Length);

      // Create a card-set.
      string cardSetGuid = await client.PostCardSetAsync(getReleaseSummary.Id);

      // Get the release.
      GetReleaseDetails getReleaseDetails = await client.GetReleaseAsync(getReleaseSummary.Id);

      // Ensure the card-set shows up.
      Assert.AreEqual(1, getReleaseDetails.CardSets?.Length, "GetReleaseAsync did not return the initialized card-set.");

      // Now delete the release.  A conflict should occur.
      try
      {
        await client.DeleteReleaseAsync(getReleaseSummary.Id);
        Assert.Fail("DeleteReleaseAsync did not throw a ConflictStatusCode when deleting a release that still has a card-set associated to it.");
      }
      catch (ConflictStatusCode)
      {
      }

      // Delete the card-set.
      await client.DeleteCardSetAsync(cardSetGuid);

      // Ensure the card-set no longer appears.
      GetReleaseDetails deletedCardSetGReleaseDetails = await client.GetReleaseAsync(getReleaseSummary.Id);
      Assert.AreEqual(0, deletedCardSetGReleaseDetails.CardSets.Length, "The deletion of the card-set did not validate.");

      // Now delete the release.
      await client.DeleteReleaseAsync(getReleaseSummary.Id);

      // Ensure the release was deleted.
      GetReleaseSummary[] afterGetReleaseSummaries = await client.GetReleasesAsync();
      Assert.AreEqual(0, afterGetReleaseSummaries.Length, "The deletion of the release did not validate.");

      // Create a another release and card-set.
      getReleaseSummary = await client.PostReleaseAsync(SamplePostRelease);
      cardSetGuid = await client.PostCardSetAsync(getReleaseSummary.Id);

    }
  }
}
