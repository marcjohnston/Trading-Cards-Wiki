using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.Providers.Releases;

namespace TradingCardsWiki.Tests.APITests
{
  [TestClass]
  public class ReleasesProviderTests : BaseProviderTests
  {
    [TestMethod]
    public async Task FindAsync_Passes()
    {
      // Add a test user to the database.
      await AddUserAsync();

      await AssertReleaseCount(0);

      // Add a release for this test user.
      await AddReleaseAsync();

      await AssertReleaseCount(1);
    }

    [TestMethod]
    public async Task AddAsync_Passes()
    {
      // Add a test user to the database.
      await AddUserAsync();

      // Add a release for this test user.
      await AddReleaseAsync();
    }

    [TestMethod]
    public async Task AddAsync_Fails_InvalidUser()
    {
      try
      {
        await AddReleaseAsync();
        Assert.Fail();
      }
      catch (InvalidUserException)
      {
      }
    }

    [TestMethod]
    public async Task DeleteAsync_Passes()
    {
      // Add a test user to the database.
      await AddUserAsync();

      // Add a release for this test user.
      ReleaseSummary releaseSummary = await AddReleaseAsync();

      await AssertReleaseCount(1);

      await ReleasesProvider.DeleteAsync(releaseSummary.Id);

      await AssertReleaseCount(0);
    }

    [TestMethod]
    public async Task DeleteAsync_Fails_NotEmpty()
    {
      // Add a test user to the database.
      await AddUserAsync();

      // Add a release.
      ReleaseSummary releaseSummary = await AddReleaseAsync();

      // Add a card-set.
      await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      try
      {
        await ReleasesProvider.DeleteAsync(releaseSummary.Id);
        Assert.Fail();
      }
      catch(ReleaseNotEmptyException)
      {

      }

      await AssertReleaseCount(1);
    }
  }
}
