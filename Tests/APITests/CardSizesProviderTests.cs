using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Exceptions;

namespace TradingCardsWiki.Tests.APITests
{
  [TestClass]
  public class CardSizesProviderTests : BaseProviderTests
  {
    [TestMethod]
    public async Task AddAsync_Fails_InvalidUser()
    {    
      try
      {
        await AddCardSizeAsync();
        Assert.Fail();
      }
      catch(InvalidUserException)
      {
      }
    }

    [TestMethod]
    public async Task AddAsync_Fails_InvalidData()
    {
      async Task TestFails(string message, AddCardSize addCardSize)
      {
        try
        {
          await CardSizesProvider.AddAsync(addCardSize);
          Assert.Fail();
        }
        catch (InvalidParameterException ex)
        {
          Assert.AreEqual(ex.Message, message);
        }
      }

      // Create a new user.
      string username = await AddUserAsync();

      await TestFails("HeightInInches", new AddCardSize()
      {
        HeightInInches = 0,
        WidthInInches = 2.5,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("HeightInInches", new AddCardSize()
      {
        HeightInInches = -0.1,
        WidthInInches = 2.5,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("HeightInInches", new AddCardSize()
      {
        HeightInInches = 11.1,
        WidthInInches = 2.5,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("WidthInInches", new AddCardSize()
      {
        HeightInInches = 3.0,
        WidthInInches = 0,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("WidthInInches", new AddCardSize()
      {
        HeightInInches = 3.0,
        WidthInInches = -0.1,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("WidthInInches", new AddCardSize()
      {
        HeightInInches = 3.0,
        WidthInInches = 11.1,
        OwnerUserName = username,
        Title = "test"
      });
      await TestFails("Title", new AddCardSize()
      {
        HeightInInches = 3.0,
        WidthInInches = 2.5,
        OwnerUserName = username,
        Title = ""
      });
      await TestFails("Title", new AddCardSize()
      {
        HeightInInches = 3.0,
        WidthInInches = 2.5,
        OwnerUserName = username,
        Title = "12345678901234567890123456"
      });
    }


    [TestMethod]
    public async Task AddAsync_Passes()
    {
      await AddUserAsync();
      await AddCardSizeAsync();
    }

    [TestMethod]
    public async Task DeleteAsync_Passes()
    {
      await AddUserAsync();
      int id = await AddCardSizeAsync();

      await CardSizesProvider.DeleteAsync(id);

      CardSizeDetails[] cardSizeDetailsList = await CardSizesProvider.FindAsync();

      Assert.AreEqual(cardSizeDetailsList.Length, 0);
    }
  }
}
