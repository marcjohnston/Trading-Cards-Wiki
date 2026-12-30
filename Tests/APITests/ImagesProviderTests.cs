using byMarc.NetStandard2.Library.DataUrl;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Releases;

namespace TradingCardsWiki.Tests.APITests
{
  [TestClass]
  public class ImagesProviderTests : BaseProviderTests
  {
    [TestMethod]
    public async Task AddAsync_Fails_InvalidCardSetGuid()
    {
      try
      {
        await ImagesProvider.AddAsync("", SamplePngImageDataUrl, "filename.png");
        Assert.Fail();
      }
      catch (Exception ex)
      {

      }
    }

    [TestMethod]
    public async Task AddAsync_Throws_InvalidImage()
    {
      try
      {
        // Arrange
        await AddStandardBitmapFormats();
        await AddUserAsync();
        ReleaseSummary releaseSummary = await AddReleaseAsync();
        int cardSizeId = await AddCardSizeAsync();
        string guid = await AddCardSetAsync(new AddCardSet()
        {
          ReleaseId = releaseSummary.Id
        });

        // Act
        NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, "", "filename.png");
        Assert.Fail();
      }
      catch (Exception ex)
      {

      }
    }

    [TestMethod]
    public async Task AddAsync_Succeeds_EmptyFilename()
    {
      // Arrange
      await AddStandardBitmapFormats();
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, SamplePngImageDataUrl, "");

      // Assert
      ImageDetails? getImageDetails = await ImagesProvider.GetAsync(newImageDetails.Id, "");
      Assert.IsNotNull(getImageDetails);
      Assert.AreEqual("", getImageDetails!.Filename);
      Assert.AreEqual("image/png", getImageDetails.ContentType);
      Assert.IsNull(getImageDetails.Text);
    }

    [TestMethod]
    public async Task AddAsync_Succeeds_Png()
    {
      // Arrange
      await AddStandardBitmapFormats();
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, SamplePngImageDataUrl, "filename.png");

      // Assert
      ImageDetails? getImageDetails = await ImagesProvider.GetAsync(newImageDetails.Id, "");
      Assert.IsNotNull(getImageDetails);
      Assert.AreEqual("filename.png", getImageDetails!.Filename);
      Assert.AreEqual("image/png", getImageDetails.ContentType);
      Assert.IsNull(getImageDetails.Text);
    }

    [TestMethod]
    public async Task AddAsync_Succeeds_Webp()
    {
      // Arrange
      await AddStandardBitmapFormats();
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, SampleWebPImageDataUrl, "");

      // Assert
      ImageDetails? getImageDetails = await ImagesProvider.GetAsync(newImageDetails.Id, "");
      Assert.IsNotNull(getImageDetails);
      Assert.AreEqual("filename.png", getImageDetails!.Filename);
      Assert.AreEqual("image/png", getImageDetails.ContentType);
      Assert.IsNull(getImageDetails.Text);
    }

    [TestMethod]
    public async Task AddAsync_Succeeds_Jpeg()
    {
      // Arrange
      await AddStandardBitmapFormats();
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, SampleJpegImageDataUrl, "");

      // Assert
      ImageDetails? getImageDetails = await ImagesProvider.GetAsync(newImageDetails.Id, "");
      Assert.IsNotNull(getImageDetails);
      Assert.AreEqual("filename.png", getImageDetails!.Filename);
      Assert.AreEqual("image/png", getImageDetails.ContentType);
      Assert.IsNull(getImageDetails.Text);
    }
  }
}
