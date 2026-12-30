using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Releases;
using TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Tests
{
  /// <summary>
  /// Provides a base functionality for API testing.
  /// </summary>
  public class BaseProviderTests : BaseTests2
  {
    protected const string SamplePngImageDataUrl = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAANwAAADcCAYAAAAbWs+BAAAABmJLR0QA/wD/AP+gvaeTAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAB3RJTUUH4gIUARQAHY8+4wAAApBJREFUeNrt3cFqAjEUhlEjvv8rXzciiiBGk/He5JxdN2U649dY+KmnEwAAAAAv2uMXEeGOwERntwAEB4IDBAeCAwQHggPBAYIDwQGCA8GB4ADBgeAAwYHgAMGB4EBwgOCgpkuKq2it/r8Li2hbvGKqP6s/PycnHHv9YvSWEgQHCA4EBwgOBAeCAwQHggMEByXM+QRUE6D3suwuPafDn5MTDg50KXnVPSdxa54y/oYDwQGCA8EBggPBAYIDwYHggBE+X5rY3Y3Tey97Nn2eU+rnlGfaZa6Ft5SA4EBwgOBAcCA4QHAgOEBwIDjgZu60y1xrDPtIJxwgOBAcIDgQHAgOEBwIDhAcCA4EBwgOBAcIDgQHCA4EB4IDBAeCAwQHggPBAYIDwQGCA8GB4ADBgeAAwYHgAMGB4GADcz9y2McIgxMOBAeCAwQHggMEB4IDwQGCA8EBggPBATdP6+KIGPRdW7i1LCFi6ALfCQfeUoLgAMGB4ADBgeBAcIDgQHCA4CCdOVvK7quwveQgg7eRTjjwlhIQHAgOBAcIDgQHCA4EB4IDBAfl5dhSdl+17SX3F22rdLlOOBAcCA4QHAgOEBwIDgQHCA4EBwgO0qm5pez6Ce0uSym2jXTCgeAAwYHgQHCA4EBwgOBAcCA4QHBQ3vpbyu47Yns51OLbSCccCA4QHAgOBAcIDgQHCA4EB4ID5jDt+vkObjgFM9dywoHgAMGB4EBwgOBAcIDgQHAgOEBwsA5bysPveMLtpW2kEw4EBwgOBAcIDgQHggMEB4IDBAeCg33ZUqZ/Ql9sL20jnXCA4EBwIDhAcCA4QHAgOBAcIDgQHNOZai3DlhKccCA4QHAgOEBwIDgQHCA4AAAAAGA1VyxaWIohrgXFAAAAAElFTkSuQmCC";
    protected const string SampleWebPImageDataUrl = "data:image/webp;base64,UklGRmACAABXRUJQVlA4WAoAAAAQAAAAMQAAMQAAQUxQSDoBAAARkHPbtrE957Nt2933lbZt26zM2Haq/AUbna2KnW0np7h8TtRGxATAf6hV+tjW3csbfFW86pbt2jaeZa2l8xJyn2z2k/Fe9xC51/pNlVJeouxK0QLKvs1WmEXF246M9WVUXCE1jcqP3ADsH6DyMols1HgN4CxqLBHd1oGjvajzvqAFtX79qgX7OI6H9Og+7cnkvqb0uZwZQ9KzzCZaW5gdtHYyG2htYmZpLWHaaA0wKY8ovcpl3E9SOuPPwAKl1cCNp5TIgxN0zoCwgE6VCPZSOQ6SHm9pfAmQgSIaNSA/RGEcVGeMWwrqs0YtB52jxkyB3joj2kF3mr580B/xSs/7WDDS/qaOO65g8CG102D8DpU9QHFMbh5o1su0AdV0UT7QjfvE/EgAyn5PEF+FAm2nt988gXp2Pvz3AlZQOCAAAQAAkAgAnQEqMgAyAD51LJRGpKKiITP7PACQDolmAMgeE0AP7Xgvth/6rgmfrD4wB6OX+ZApxy/omWPONSGqmBCOYIal1Yr8saKTXige+YAA/u6EgX1MNH332V2vornV4sR3ojnGTJldGH/HwjdHX/Jt1/2au/7/QXZ5u5b/Jf6kf8Xrml8f+23/7GBf1cU+/8Cc9Nsj2PUNvWzpC2sqn9lcYJ5U+68iMCgEckFmqt9f/eKau6wsklwenkjdcfs8IM+fLRZAHYFgdPCUR9ZSCfX/PAHj/ikxH/AjEt/gDPg/qAk/g/l05HsL06AsIG/JPToCt5/5rELdQOWuT+IbeiAAAA==";
    protected const string SampleGifImageDataUrl = "data:image/gif;base64,R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==";
    protected const string SampleJpegImageDataUrl = "data:image/jpeg;base64,/9j/2wBDAAMCAgICAgMCAgIDAwMDBAYEBAQEBAgGBgUGCQgKCgkICQkKDA8MCgsOCwkJDRENDg8QEBEQCgwSExIQEw8QEBD/yQALCAABAAEBAREA/8wABgAQEAX/2gAIAQEAAD8A0s8g/9k=";
    protected const string SampleTiffImageDataUrl = "data:image/tiff;base64,SUkqAAoAAAAAAAUAAAEDAAEAAAABAAAAAQEDAAEAAAABAAAAAwEDAAEAAAABAAAAEQEEAAEAAAAIAAAAFwEEAAEAAAABAAAA";

    protected ICardSetsProvider CardSetsProvider { get; set; }
    protected IReleasesProvider ReleasesProvider { get; set; }
    protected ICardSizesProvider CardSizesProvider { get; set; }
    protected IImagesProvider ImagesProvider { get; set; }

    public BaseProviderTests()
    {
      // Instantiate providers.
      ImagesProvider = new ImagesProvider(Context);
      CardSetsProvider = new CardSetsProvider(Context, ImagesProvider);
      ReleasesProvider = new ReleasesProvider(Context, CardSetsProvider);
      CardSizesProvider = new CardSizesProvider(Context);
    }

    /// <summary>
    /// Returns a valid user ID that can be inserted into the AspNetUsers table for testing.
    /// </summary>
    public string TestUserId = Guid.NewGuid().ToString();

    protected async Task<int> AddImageAsync(string cardSetGuid)
    {
      Providers.Images.NewImageDetails imageSummary = await ImagesProvider.AddAsync(cardSetGuid, SamplePngImageDataUrl, "filename.png");
      return imageSummary.Id;
    }

    /// <summary>
    /// Create a new user in the testing database.
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    protected async Task<string> AddUserAsync(string? username = null)
    {
      if (username == null)
        username = TestUserId;

      Context.AspNetUsers.Add(new AspNetUser()
      {
        Id = Guid.NewGuid().ToString(),
        UserName = username,
        NormalizedUserName = username.ToUpper(),
      });
      await Context.SaveChangesAsync();
      return username;
    }

    /// <summary>
    /// Creates a new card-size that belongs to TestUserId.
    /// </summary>
    /// <param name="addCardSize"></param>
    /// <returns></returns>
    protected async Task<int> AddCardSizeAsync(AddCardSize? addCardSize = null)
    {
      if (addCardSize == null)
      {
        addCardSize = new AddCardSize()
        {
          HeightInInches = 3.0,
          WidthInInches = 2.5,
          OwnerUserName = TestUserId,
          Title = "Portrait"
        };
      }

      CardSizeDetails[] cardSizeDetailsList = await CardSizesProvider.FindAsync();
      Assert.AreEqual(cardSizeDetailsList.Length, 0);

      CardSizeDetails newCardSizeDetails = await CardSizesProvider.AddAsync(addCardSize);

      cardSizeDetailsList = await CardSizesProvider.FindAsync();

      Assert.AreEqual(cardSizeDetailsList.Length, 1);
      return newCardSizeDetails.Id;
    }

    /// <summary>
    /// Adds a new release that belongs to TestUserId.
    /// </summary>
    /// <param name="addRelease"></param>
    /// <returns></returns>
    protected async Task<ReleaseSummary> AddReleaseAsync(AddRelease? addRelease = null)
    {
      if (addRelease == null)
      {
        addRelease = new AddRelease()
        {
          Comments = "",
          Day = null,
          ManufacturerId = null,
          Month = null,
          OwnerUserName = TestUserId,
          Title = "",
          Year = null
        };
      }

      // Create a release.
      return await ReleasesProvider.AddAsync(addRelease);
    }

    /// <summary>
    /// Create a new card-set and return the guid.
    /// </summary>
    /// <returns></returns>
    protected async Task<string> AddCardSetAsync(AddCardSet addCardSet)
    {
      string cardSetGuid = await CardSetsProvider.AddAsync(addCardSet);

      Assert.IsTrue(cardSetGuid.Length > 0);
      return cardSetGuid;
    }

    protected async Task AssertReleaseCount(int expectedCount)
    {
      ReleaseSummary[] releaseSummaries = await ReleasesProvider.FindAsync();
      Assert.AreEqual(expectedCount, releaseSummaries.Length);
    }

    protected async Task AddStandardBitmapFormats()
    {
      Context.BitmapFormatNames.Add(new BitmapFormatName()
      {
        Name = "RawPoster",
        BitmapFormat = new BitmapFormat()
        {
          WidthInPixels = 300,
          HeightInPixels = null,
          Quality = null,
          Description = "Raw Poster."
        }
      });
      Context.BitmapFormatNames.Add(new BitmapFormatName()
      {
        Name = "Thumbnail",
        BitmapFormat = new BitmapFormat()
        {
          WidthInPixels = 75,
          HeightInPixels = null,
          Quality = null,
          Description = "Thumbnail."
        }
      });
      await Context.SaveChangesAsync();
    }
  }
}
