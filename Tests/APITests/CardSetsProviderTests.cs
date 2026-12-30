using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.Releases;
using System.Linq;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Tests.APITests
{
  [TestClass]
  public class CardSetsProviderTests : BaseProviderTests
  {
    [TestMethod]
    public async Task AddAsync_Passes()
    {
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });
    }

    [TestMethod]
    public async Task UpdateAsync_Passes_CardsNull()
    {
      // Assert
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();    
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      CardSetDetails cardSetDetails = await CardSetsProvider.UpdateAsync(new UpdateCardSet()
      {
        AutoNumber = true,
        AutoNumberFormat = "#",
        Cards = null!,
        CardSizeId = cardSizeId,
        DefaultCardIndex = null,
        EdgeColor = "#FFFFFF",
        Guid = guid,
        Numbering = "1-60",
        NumberOfBackFrames = 1,
        NumberOfCards = 60,
        NumberOfFrontFrames = 1,
        SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
        ThicknessInPoints = 20,
        Title = "test"
      });

      Assert.AreEqual(true, cardSetDetails.AutoNumber);
      Assert.AreEqual("#", cardSetDetails.AutoNumberFormat);
      Assert.AreEqual(0, cardSetDetails.Cards.Length);
      Assert.IsNotNull(cardSetDetails.Size);
      Assert.AreEqual(null, cardSetDetails.DefaultCardIndex);
      Assert.AreEqual("#FFFFFF", cardSetDetails.EdgeColor);
      Assert.AreEqual("1-60", cardSetDetails.Numbering);
      Assert.AreEqual(1, cardSetDetails.NumberOfBackFrames);
      Assert.AreEqual(60, cardSetDetails.NumberOfCards);
      Assert.AreEqual(1, cardSetDetails.NumberOfFrontFrames);
      Assert.AreEqual(SortOrderEnum.FirstToLastFrontThenBack, cardSetDetails.SortOrder);
      Assert.AreEqual(20, cardSetDetails.ThicknessInPoints);
      Assert.AreEqual("test", cardSetDetails.Title);
    }

    [TestMethod]
    public async Task UpdateAsync_Passes_CardsEmpty()
    {
      // Assert
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      CardSetDetails cardSetDetails = await CardSetsProvider.UpdateAsync(new UpdateCardSet()
      {
        AutoNumber = true,
        AutoNumberFormat = "#",
        Cards = new UpdateCard[] { },
        CardSizeId = cardSizeId,
        DefaultCardIndex = null,
        EdgeColor = "#FFFFFF",
        Guid = guid,
        Numbering = "1-60",
        NumberOfBackFrames = 1,
        NumberOfCards = 60,
        NumberOfFrontFrames = 1,
        SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
        ThicknessInPoints = 20,
        Title = "test"
      });

      Assert.AreEqual(true, cardSetDetails.AutoNumber);
      Assert.AreEqual("#", cardSetDetails.AutoNumberFormat);
      Assert.AreEqual(0, cardSetDetails.Cards.Length);
      Assert.IsNotNull(cardSetDetails.Size);
      Assert.AreEqual(null, cardSetDetails.DefaultCardIndex);
      Assert.AreEqual("#FFFFFF", cardSetDetails.EdgeColor);
      Assert.AreEqual("1-60", cardSetDetails.Numbering);
      Assert.AreEqual(1, cardSetDetails.NumberOfBackFrames);
      Assert.AreEqual(60, cardSetDetails.NumberOfCards);
      Assert.AreEqual(1, cardSetDetails.NumberOfFrontFrames);
      Assert.AreEqual(SortOrderEnum.FirstToLastFrontThenBack, cardSetDetails.SortOrder);
      Assert.AreEqual(20, cardSetDetails.ThicknessInPoints);
      Assert.AreEqual("test", cardSetDetails.Title);
    }

    [TestMethod]
    public async Task UpdateAsync_Fails_NoCardsFaces()
    {
      // Assert
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });

      // Act
      try
      {
        await CardSetsProvider.UpdateAsync(new UpdateCardSet()
        {
          AutoNumber = true,
          AutoNumberFormat = "#",
          Cards = new UpdateCard[]
          {
            new UpdateCard()
            {

            },
            new UpdateCard()
            {

            }
          },
          CardSizeId = cardSizeId,
          DefaultCardIndex = null,
          EdgeColor = "#FFFFFF",
          Guid = guid,
          Numbering = "1-60",
          NumberOfBackFrames = 1,
          NumberOfCards = 60,
          NumberOfFrontFrames = 1,
          SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
          ThicknessInPoints = 20,
          Title = "test"

        });

        Assert.Fail();
      }
      catch (Exception)
      {
      }
    }

    [TestMethod]
    public async Task UpdateAsync_Passes_MultipleCardsAndImages()
    {
      await AddStandardBitmapFormats();

      // Assert
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });
      int image1Id = await AddImageAsync(guid);
      int image2Id = await AddImageAsync(guid);
      int image3Id = await AddImageAsync(guid);
      int image4Id = await AddImageAsync(guid);

      // Act
      CardSetDetails cardSetDetails = await CardSetsProvider.UpdateAsync(new UpdateCardSet()
      {
        AutoNumber = true,
        AutoNumberFormat = "#",
        Cards = new UpdateCard[]
        {
          new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = "Back1",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] { 
                new UpdateImage() {
                  Id = image1Id,
                  Filename = "newfilename1"
                }
              }
            },
            FlippedOrientation = true,
            FrontFace = new UpdateCardFace()
            {
              Caption = "Front1",
              DefaultFrameIndex = 0,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image2Id,
                  Filename = "newfilename2"
                }
              }
            },
            Guid = Guid.NewGuid().ToString(),
            Notes = "notes1",
            Number = "1",
            Title = "test-card1",
            TitleIsFrontCaption = true
          },
          new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = "Back2",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image3Id,
                  Filename = "newfilename3"
                }
              }
            },
            FlippedOrientation = false,
            FrontFace = new UpdateCardFace()
            {
              Caption = "Front2",
              DefaultFrameIndex = 0,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image4Id,
                  Filename = "newfilename4"
                }
              }
            },
            Guid = Guid.NewGuid().ToString(),
            Notes = "notes2",
            Number = "2",
            Title = "test-card2",
            TitleIsFrontCaption = false
          }
        },
        CardSizeId = cardSizeId,
        DefaultCardIndex = 0,
        EdgeColor = "#FFFFFF",
        Guid = guid,
        Numbering = "1-60",
        NumberOfBackFrames = 1,
        NumberOfCards = 60,
        NumberOfFrontFrames = 1,
        SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
        ThicknessInPoints = 20,
        Title = "test"
      });

      Assert.AreEqual(true, cardSetDetails.AutoNumber);
      Assert.AreEqual("#", cardSetDetails.AutoNumberFormat);
      Assert.AreEqual(2, cardSetDetails.Cards.Length);
      Assert.IsNotNull(cardSetDetails.Size);
      Assert.AreEqual(0, cardSetDetails.DefaultCardIndex);
      Assert.AreEqual("#FFFFFF", cardSetDetails.EdgeColor);
      Assert.AreEqual("1-60", cardSetDetails.Numbering);
      Assert.AreEqual(1, cardSetDetails.NumberOfBackFrames);
      Assert.AreEqual(60, cardSetDetails.NumberOfCards);
      Assert.AreEqual(1, cardSetDetails.NumberOfFrontFrames);
      Assert.AreEqual(SortOrderEnum.FirstToLastFrontThenBack, cardSetDetails.SortOrder);
      Assert.AreEqual(20, cardSetDetails.ThicknessInPoints);
      Assert.AreEqual("test", cardSetDetails.Title);

      Assert.IsTrue(cardSetDetails.Cards[0].FlippedOrientation);
      Assert.IsFalse(cardSetDetails.Cards[1].FlippedOrientation);
      Assert.IsNotNull(cardSetDetails.Cards[0].Guid);
      Assert.IsNotNull(cardSetDetails.Cards[1].Guid);
      Assert.AreNotEqual(cardSetDetails.Cards[0].Guid, cardSetDetails.Cards[1].Guid);
      Assert.AreEqual("notes1", cardSetDetails.Cards[0].Notes);
      Assert.AreEqual("notes2", cardSetDetails.Cards[1].Notes);
      Assert.AreEqual("1", cardSetDetails.Cards[0].Number);
      Assert.AreEqual("2", cardSetDetails.Cards[1].Number);
      Assert.AreEqual("test-card1", cardSetDetails.Cards[0].Title);
      Assert.AreEqual("test-card2", cardSetDetails.Cards[1].Title);
      Assert.IsTrue(cardSetDetails.Cards[0].TitleIsFrontCaption);
      Assert.IsFalse(cardSetDetails.Cards[1].TitleIsFrontCaption);
      Assert.AreEqual(0, cardSetDetails.Cards[0].BackFace.DefaultFrameIndex);
      Assert.AreEqual(0, cardSetDetails.Cards[0].FrontFace.DefaultFrameIndex);
      Assert.AreEqual(0, cardSetDetails.Cards[1].BackFace.DefaultFrameIndex);
      Assert.AreEqual(0, cardSetDetails.Cards[1].FrontFace.DefaultFrameIndex);
      Assert.AreEqual("Back1", cardSetDetails.Cards[0].BackFace.Caption);
      Assert.AreEqual("Front1", cardSetDetails.Cards[0].FrontFace.Caption);
      Assert.AreEqual("Back2", cardSetDetails.Cards[1].BackFace.Caption);
      Assert.AreEqual("Front2", cardSetDetails.Cards[1].FrontFace.Caption);

      Assert.AreEqual(1, cardSetDetails.Cards[0].BackFace.Images.Length);
      Assert.AreEqual(1, cardSetDetails.Cards[0].FrontFace.Images.Length);
      Assert.AreEqual(1, cardSetDetails.Cards[1].BackFace.Images.Length);
      Assert.AreEqual(1, cardSetDetails.Cards[1].FrontFace.Images.Length);
      //Assert.AreEqual("newfilename1", cardSetDetails.Cards[0].BackFace.Images[0].Filename);
      //Assert.AreEqual("newfilename2", cardSetDetails.Cards[0].FrontFace.Images[0].Filename);
      //Assert.AreEqual("newfilename3", cardSetDetails.Cards[1].BackFace.Images[0].Filename);
      //Assert.AreEqual("newfilename4", cardSetDetails.Cards[1].FrontFace.Images[0].Filename);
      Assert.AreEqual(image1Id, cardSetDetails.Cards[0].BackFace.Images[0].Id);
      Assert.AreEqual(image2Id, cardSetDetails.Cards[0].FrontFace.Images[0].Id);
      Assert.AreEqual(image3Id, cardSetDetails.Cards[1].BackFace.Images[0].Id);
      Assert.AreEqual(image4Id, cardSetDetails.Cards[1].FrontFace.Images[0].Id);

      // If we do another pull, it should be identical.
      CardSetDetails getDetails = await CardSetsProvider.GetDetailsAsync(guid);
      Assert.AreEqual(JsonSerializer.Serialize(cardSetDetails), JsonSerializer.Serialize(getDetails));
    }

    [TestMethod]
    public async Task UpdateAsync_Passes_ImageGarbageCollection()
    {
      // Add a user, bitmap formats, a release and a card-set so that we can put a full cardset.
      await AddStandardBitmapFormats();
      await AddUserAsync();
      ReleaseSummary releaseSummary = await AddReleaseAsync();
      int cardSizeId = await AddCardSizeAsync();
      string guid = await AddCardSetAsync(new AddCardSet()
      {
        ReleaseId = releaseSummary.Id
      });
      int image1Id = await AddImageAsync(guid);
      int image2Id = await AddImageAsync(guid);
      int image3Id = await AddImageAsync(guid);
      int image4Id = await AddImageAsync(guid);
      int image5Id = await AddImageAsync(guid);

      // Put a card-set with one card and two images #1 & #2. (1,2)
      CardSetDetails initialCardSetDetails = await CardSetsProvider.UpdateAsync(new UpdateCardSet()
      {
        AutoNumber = true,
        AutoNumberFormat = "#",
        Cards = new UpdateCard[]
        {
          new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = "Back",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image1Id,
                  Filename = "newfilename1"
                }
              }
            },
            FlippedOrientation = true,
            FrontFace = new UpdateCardFace()
            {
              Caption = "Front",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image2Id,
                  Filename = "newfilename2"
                }
              }
            },
            Guid = Guid.NewGuid().ToString(),
            Notes = "",
            Number = "1",
            Title = "test-card1",
            TitleIsFrontCaption = true
          }
        },
        CardSizeId = cardSizeId,
        DefaultCardIndex = 0,
        EdgeColor = "#FFFFFF",
        Guid = guid,
        Numbering = "1-60",
        NumberOfBackFrames = 1,
        NumberOfCards = 60,
        NumberOfFrontFrames = 1,
        SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
        ThicknessInPoints = 20,
        Title = "test"
      });

      // Update that card-set converting image #2 into #3 and adding a card with images #4 and #5. (1,3)(4,5)
      CardSetDetails updatedCardSetDetails = await CardSetsProvider.UpdateAsync(new UpdateCardSet()
      {
        AutoNumber = true,
        AutoNumberFormat = "#",
        Cards = new UpdateCard[]
        {
          new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = "Back",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image1Id,
                  Filename = "newfilename1"
                }
              }
            },
            FlippedOrientation = true,
            FrontFace = new UpdateCardFace()
            {
              Caption = "Front",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image3Id,
                  Filename = "newfilename2"
                }
              }
            },
            Guid = Guid.NewGuid().ToString(),
            Notes = "",
            Number = "1",
            Title = "test-card1",
            TitleIsFrontCaption = true
          },
          new UpdateCard()
          {
            BackFace = new UpdateCardFace()
            {
              Caption = "Back",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image4Id,
                  Filename = "newfilename1"
                }
              }
            },
            FlippedOrientation = true,
            FrontFace = new UpdateCardFace()
            {
              Caption = "Front",
              DefaultFrameIndex = null,
              Images = new UpdateImage?[] {
                new UpdateImage() {
                  Id = image5Id,
                  Filename = "newfilename2"
                }
              }
            },
            Guid = Guid.NewGuid().ToString(),
            Notes = "",
            Number = "1",
            Title = "test-card1",
            TitleIsFrontCaption = true
          }
        },
        CardSizeId = cardSizeId,
        DefaultCardIndex = 0,
        EdgeColor = "#FFFFFF",
        Guid = guid,
        Numbering = "1-60",
        NumberOfBackFrames = 1,
        NumberOfCards = 60,
        NumberOfFrontFrames = 1,
        SortOrder = SortOrderEnum.FirstToLastFrontThenBack,
        ThicknessInPoints = 20,
        Title = "test"
      });

      // Check that the garbage collection deleted image #2 and that the card-set has 2 cards with 4 images total.
      Entities.Image? image2 = Context.Images.FirstOrDefault(_image => _image.Id == image2Id);
      Assert.IsNull(image2);

      // Image #2 becomes orphaned because it is no longer associated with a card-face.

    }

    [TestMethod]
    public async Task UpdateAsync_Passes_ChecklistImageGarbageCollection()
    {
      // Put card-set CSR1 with one card CARD1 and two images IF1 & IB2. (IF1,IB2)
      // Apply a checklist CHK1 against card CARD1.
      // Update card-set CSR1 (now CSR2) and card CARD1 (now CARD2) with images to #IF1 & #IB3. (IF1,IB3)
      // CHK1 references CARD1 which references IF1 and IB2
      // CARD2 references IF1 and IB3
      // CSR1 references IF1, IB2 and IB3
      // Move CARD1 to CSR2.  Do we add a pointer from CSR2 to IF1, IB2 and IB3, or do we copy the images?  An image can only be referenced by ONE CSR?
      // What happens to CHK1?
      // What happens to revisions for CARD1?  Do they ALL move? NO, CARD1 references IF1, IB2 and IB3 still.  The images do not care.
    }

    public async Task GetCardSetDetails_WithNoRevisions()
    {
      // This test needs to simulate what happens when a user creates a new card-set and cancels the save.
    }

    public async Task UpdateCardSetDetails_Filenames()
    {
      // Upload image to cardset with original filename
      // Save card-set with new filename with image in card-face
      // Ensure cardfaceimages.filename has new filename and images still has original filename
      // Save card-set with another new filename with image in orphaned images
      // Ensure cardsetimages.filename has new filename and images still has original filename
    }

    public async Task UpdateCardSetDetails_OrphanedImages()
    {
      // Upload image to cardset with original filename
      // Save card-set with image in card-face
      // Ensure cardfaceimages has image and orphaned does not
      // Save card-set with in orphaned images
      // Ensure cardsetimages has image and cardfaceimages does not
    }

    public async Task DeleteCardSet()
    {

    }

    // Presevation of card guids
    public async Task Put_PreservesCardGuid()
    {

    }
  }
}
