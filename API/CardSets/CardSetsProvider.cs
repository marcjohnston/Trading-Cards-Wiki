using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.Providers.Images;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.CardSets
{ 
  /// <summary>
  /// Provides the APIs for managing the card-sets resource.
  /// </summary>
  public class CardSetsProvider : ICardSetsProvider
  {

    private readonly Entities.TradingCardsWikiContext Context;
    private readonly IImagesProvider ImagesProvider;

    /// <summary>
    /// Creates a provider for managing card-sets.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="imagesProvider"></param>
    public CardSetsProvider(Entities.TradingCardsWikiContext context, IImagesProvider imagesProvider)
    {
      Context = context;
      ImagesProvider = imagesProvider;
    }

    /// <inheritdoc/>
    public async Task<CardSetSummary[]> FindAsync()
    {
      Entities.CardSetRevision[] cardSets = await Context.CardSetRevisions
        .Include(_cardSetRevision => _cardSetRevision.CardSet)
          .ThenInclude(_cardSet => _cardSet.Release)
            .ThenInclude(_release => _release.OwnerUser)
        .Include(_cardSetRevision => _cardSetRevision.CardSize)
        .Where(_cardSet => _cardSet.Expired == null).ToArrayAsync();

      return cardSets.Select(_cardSet => ToCardSetSummary(_cardSet)).ToArray();
    }

    /// <inheritdoc/>
    public async Task<string> AddAsync(AddCardSet addCardSet)
    {
      Entities.CardSet newCardSet = new Entities.CardSet
      {
        Guid = Guid.NewGuid().ToString(),
        ReleaseId = addCardSet.ReleaseId,
        Created = DateTime.Now,
      };

      await Context.CardSets.AddAsync(newCardSet);
      await Context.SaveChangesAsync();

      return newCardSet.Guid;
    }

    /// <inheritdoc/>
    public async Task<CardSetSummary> GetSummaryAsync(string guid)
    {
      Entities.CardSetRevision cardSetRevision = await Context.CardSetRevisions
        .Include(_cardSetRevision => _cardSetRevision.CardSet.Release)
        .ThenInclude(_release => _release.OwnerUser) // We need the username for the owner
        .SingleOrDefaultAsync(_cardSetRevision => _cardSetRevision.CardSetGuid == guid && _cardSetRevision.Expired == null);
      if (cardSetRevision == null)
        throw new Exceptions.NotFoundException($"Card-set#{guid} not found.");

      return ToCardSetSummary(cardSetRevision);
    }

    /// <inheritdoc/>
    public async Task<string> GetOwnerUserNameAsync(string guid)
    {
      Entities.CardSet cardSet = await Context.CardSets
        .Include(_cardSet => _cardSet.Release)
          .ThenInclude(_release => _release.OwnerUser) // We need the username for the owner
        .SingleOrDefaultAsync(_cardSet => _cardSet.Guid == guid);
      if (cardSet == null)
        throw new Exceptions.NotFoundException($"Card-set#{guid} not found.");
      if (cardSet.Release.OwnerUser.UserName == null)
        throw new InvalidDatabaseStateException($"User {cardSet.Release.OwnerUser.Id} has a null username.");
      return cardSet.Release.OwnerUser.UserName;
    }

    /// <inheritdoc/>
    public async Task<CardSetDetails> GetDetailsAsync(string guid)
    {
      Entities.CardSetRevision cardSetRevision = await Context.CardSetRevisions
        .Include(_cardSetRevision => _cardSetRevision.CardSet)
          .ThenInclude(_cardSet => _cardSet.Release)
            .ThenInclude(_release => _release.OwnerUser)
        .Include(_cardSetRevision => _cardSetRevision.CardSize)
        .Include(_cardSetRevision => _cardSetRevision.CardSet)
          .ThenInclude(_cardSet => _cardSet.CardSetImages)
            .ThenInclude(_cardSetImage => _cardSetImage.Image)
        .Include(_cardSetRevision => _cardSetRevision.Cards)
          .ThenInclude(_card => _card.FrontFace)
            .ThenInclude(_cardFace => _cardFace.CardFaceImages)
        .Include(_cardSetRevision => _cardSetRevision.Cards)
          .ThenInclude(_card => _card.BackFace)
            .ThenInclude(_cardFace => _cardFace.CardFaceImages)
        .Where(_cardSetRevision => _cardSetRevision.CardSetGuid == guid && _cardSetRevision.Expired == null)
        .SingleOrDefaultAsync();
      if (cardSetRevision == null)
        throw new NotFoundException($"Card-set#{guid} not found.");

      return ToCardSetDetails(cardSetRevision);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(string guid)
    {
      Entities.CardSet cardSet = await Context.CardSets
        .SingleOrDefaultAsync(_cardSet => _cardSet.Guid == guid);
      if (cardSet == null)
        throw new NotFoundException($"Card-set #{guid} not found.");

      Entities.CardSetRevision cardSetRevision = await Context.CardSetRevisions
        .Where(_cardSetRevision => _cardSetRevision.CardSetGuid == guid)
        .OrderByDescending(_cardSetRevision => _cardSetRevision.Expired)
        .SingleOrDefaultAsync();
    }

    public async Task DeleteHistoryAsync(string guid)
    {
      Entities.CardSet cardSet = await Context.CardSets
        .Include(_cardSet => _cardSet.CardSetRevisions)
          .ThenInclude(_cardSetRevision => _cardSetRevision.CardSet.CardSetImages)
        .Include(_cardSet => _cardSet.CardSetRevisions)
          .ThenInclude(_cardSetRevision => _cardSetRevision.Cards)
            .ThenInclude(_card => _card.FrontFace)
              .ThenInclude(_cardFace => _cardFace.CardFaceImages)
        .Include(_cardSet => _cardSet.CardSetRevisions)
          .ThenInclude(_cardSetRevision => _cardSetRevision.Cards)
            .ThenInclude(_card => _card.BackFace)
              .ThenInclude(_cardFace => _cardFace.CardFaceImages)
        .Where(_cardSet => _cardSet.Guid == guid)
        .SingleOrDefaultAsync();
      if (cardSet == null)
        throw new Exceptions.NotFoundException($"Card-set#{guid} not found.");

      // Generate enumerables for all of the resources that need to be deleted.
      Entities.CardSetRevision[] cardSetRevisions = cardSet.CardSetRevisions.ToArray();
      Entities.Card[] cards = cardSetRevisions.SelectMany(_cardSetRevision => _cardSetRevision.Cards).ToArray();
      Entities.CardFace[] cardFaces = cards.SelectMany(_card => new Entities.CardFace[] { _card.BackFace, _card.FrontFace }).ToArray();
      Entities.CardFaceImage[] cardFaceImages = cardFaces.SelectMany(_cardFace => _cardFace.CardFaceImages).ToArray();
      Entities.CardSetImage[] cardSetImages = cardSet.CardSetImages.ToArray();

      // We need two trips to the database for the delete operation due to cyclic foreign key dependencies.
      using (IDbContextTransaction dbContextTransaction = Context.Database.BeginTransaction())
      {
        try
        {
          // Resolve cyclic foreign keys first.
          foreach (Entities.CardFace cardFace in cardFaces)
            cardFace.DefaultCardFaceImage = null;
          foreach (Entities.CardSetRevision cardSetRevision in cardSetRevisions)
            cardSetRevision.DefaultCard = null;

          await Context.SaveChangesAsync(); // Remove the foreign key dependencies.

          Context.CardSetImages.RemoveRange(cardSetImages);
          Context.CardFaceImages.RemoveRange(cardFaceImages); // CardFace.DefaultCardFaceImage must be deleted prior
          Context.Cards.RemoveRange(cards); // CardSet.DefaultCard and CardFaces must be deleted prior
          Context.CardFaces.RemoveRange(cardFaces);
          Context.CardSetRevisions.RemoveRange(cardSetRevisions);
          Context.CardSets.Remove(cardSet);
          await Context.SaveChangesAsync();

          // Collect the garbage within this transaction.
          int[] cardFaceImageIds = cardFaceImages
            .Select(_cardFaceImage => _cardFaceImage.ImageId)
            .ToArray();
          int[] allImageIds = cardSetImages
            .Select(_cardSetImage => _cardSetImage.ImageId)
            .Union(cardFaceImageIds)
            .ToArray();
          await CollectGarbage(allImageIds);

          dbContextTransaction.Commit(); // Commit this transaction.
        }
        catch (Exception ex)
        {
          dbContextTransaction.Rollback(); // Roll back the transaction.
          throw ex; // We need to rethrow the ex so that the caller knows the operation failed.
        }
      }
    }

    /// <inheritdoc/>
    public async Task<CardSetDetails> UpdateAsync(UpdateCardSet updateCardSet)
    {
      // Institute Nullable References backwards compatability.
      if (updateCardSet.AutoNumberFormat == null)
        updateCardSet.AutoNumberFormat = "";
      if (updateCardSet.Cards == null)
        updateCardSet.Cards = new UpdateCard[] { };
      if (updateCardSet.EdgeColor == null)
        updateCardSet.EdgeColor = "";
      if (updateCardSet.Numbering == null)
        updateCardSet.Numbering = "";
      if (updateCardSet.OrphanedImages == null)
        updateCardSet.OrphanedImages = new UpdateImage[] { };

      foreach (UpdateCard card in updateCardSet.Cards)
      {
        if (card.BackFace.Caption == null)
          card.BackFace.Caption = "";
        if (card.FrontFace.Caption == null)
          card.FrontFace.Caption = "";
        if (card.Notes == null)
          card.Notes = "";
        if (card.Number == null)
          card.Number = "";
        if (card.Title == null)
          card.Title = "";
        if (card.BackFace.Images == null)
          card.BackFace.Images = new UpdateImage?[] { };
        if (card.FrontFace.Images == null)
          card.FrontFace.Images = new UpdateImage?[] { };

        foreach (UpdateImage? image in card.BackFace.Images)
        {
          if (image != null && image.Filename == null)
            image.Filename = "";
        }

        foreach (UpdateImage? image in card.FrontFace.Images)
        {
          if (image != null && image.Filename == null)
            image.Filename = "";
        }
      }

      // Validate the payload.
      if (updateCardSet.Guid == null)
        throw new Exception("Guid cannot be null.");
      if (updateCardSet.Title == null || updateCardSet.Title.Length == 0)
        throw new Exception("Title cannot be empty.");
      if (updateCardSet.Cards.Any(_card => _card.FrontFace == null || _card.BackFace == null))
        throw new Exception("Card missing front or back face.");

      // Consolidate all of the non-null image Id's specified in the update card-set.
      int[] currentRevisionCardFaceUsedImageIds = updateCardSet.Cards
        .SelectMany(_card => new UpdateCardFace[]
          {
            _card.BackFace,
            _card.FrontFace
          })
        .SelectMany(_cardFace => _cardFace.Images)
        .Where(_image => _image != null) // Remove any images that are null.  This allows the .Select to use the null-forgiving operator.
        .Select(_image => _image!.Id) // We add the null-forgiving operator because we have already tested all of the card-face images in the previous where statement.
        .ToArray();
      int[] allUsedImageIds = updateCardSet.OrphanedImages
        .Select(_orphanedImage => _orphanedImage.Id)
        .Union(currentRevisionCardFaceUsedImageIds)
        .ToArray();

      // Retrieve the card-set from the database.
      Entities.CardSet cardSet = await Context.CardSets
        .Include(_cardSet => _cardSet.CardSetImages) // Grab the recently uploaded images
        .Where(_cardSet => _cardSet.Guid == updateCardSet.Guid)
        .SingleOrDefaultAsync();

      // Ensure the card-set exists.
      if (cardSet == null)
        throw new CardSetNotFoundException(updateCardSet.Guid);

      // Ensure all of the new images specified exist in the database (existingImages) and belong to the card-set.  Do not allow images to be join
      int[] validImageIds = await Context.Images
        .Where(_image => allUsedImageIds.Contains(_image.Id))
        .AsNoTracking() // We do not actually need the entities.
        .Select(_image => _image.Id)
        .ToArrayAsync();
      if (validImageIds.Length != allUsedImageIds.Length)
        throw new InvalidImageException(allUsedImageIds.Except(validImageIds).First());

      // Validate that the default card index is valid.
      if (updateCardSet.DefaultCardIndex != null && (updateCardSet.DefaultCardIndex < 0 || updateCardSet.DefaultCardIndex >= updateCardSet.Cards.Length))
        throw new ArgumentOutOfRangeException(nameof(updateCardSet.DefaultCardIndex)); // This is not a user error message.

      using (IDbContextTransaction dbContextTransaction = Context.Database.BeginTransaction())
      {
        try
        {
          // This is an update to an existing card-set.  Set the expired date for the old card-set.
          Entities.CardSetRevision expiredCardSetRevision = await Context.CardSetRevisions
            .SingleOrDefaultAsync(_cardSetRevision => _cardSetRevision.CardSetGuid == updateCardSet.Guid && _cardSetRevision.Expired == null);

          // Create a timestamp.
          DateTime now = DateTime.Now;

          // Expire the old card-set revision.
          if (expiredCardSetRevision != null)
            expiredCardSetRevision.Expired = now;

          // Update the number of images.
          cardSet.ImageCount = allUsedImageIds.Length;

          // Sync the orphaned images.  First delete existing orphaned images that this revision no longer wants to keep.
          int[] newOrphanedImageIds = updateCardSet.OrphanedImages.Select(_updateImage => _updateImage.Id).ToArray();
          int[] existingOrphanedImageIds = cardSet.CardSetImages
            .Select(_cardSetImage => _cardSetImage.ImageId)
            .ToArray();
          Entities.CardSetImage[] cardSetImagesToRemove = cardSet.CardSetImages
            .Where(_cardSetImage => !newOrphanedImageIds.Contains(_cardSetImage.ImageId))
            .ToArray();
          int[] allOrphanedImageIds = cardSet.CardSetImages
            .Select(_cardSetImage => _cardSetImage.ImageId)
            .ToArray();
          UpdateImage[] cardSetImagesToAdd = updateCardSet.OrphanedImages
            .Where(_updateImage => !existingOrphanedImageIds.Contains(_updateImage.Id))
            .ToArray();
          Context.CardSetImages.RemoveRange(cardSetImagesToRemove);
          foreach (UpdateImage image in cardSetImagesToAdd)
          {
            cardSet.CardSetImages.Add(new Entities.CardSetImage() {
              CardSetGuid = cardSet.Guid,
              Filename = image.Filename,
              ImageId = image.Id
            });
          }

          // Create a new card-set revision.
          int sortIndex = 0; // This is used by reference to increment the sort index for the database.
          Entities.CardSetRevision newCardSetRevision = new Entities.CardSetRevision()
          {
            AutoNumber = updateCardSet.AutoNumber,
            AutoNumberFormat = updateCardSet.AutoNumberFormat,
            CardCount = updateCardSet.Cards.Length,
            Cards = updateCardSet.Cards.Select(_updateCard => ToCard(updateCardSet.Guid, _updateCard, ref sortIndex)).ToArray(),
            CardSizeId = updateCardSet.CardSizeId,
            Created = now,
            DefaultCard = null, // This is a cyclic FK that we have to update on a subsequent trip to the database.
            DefaultCardIndex = updateCardSet.DefaultCardIndex,
            EdgeColor = updateCardSet.EdgeColor,
            Expired = null, // This revision becomes the active version.
            CardSetGuid = updateCardSet.Guid, // Link this revision to the card-set.
            Numbering = updateCardSet.Numbering ?? string.Empty,
            NumberOfBackFrames = updateCardSet.NumberOfBackFrames,
            NumberOfFrontFrames = updateCardSet.NumberOfFrontFrames,
            NumberOfCards = updateCardSet.NumberOfCards,
            SortOrder = (int)updateCardSet.SortOrder,
            ThicknessInPoints = updateCardSet.ThicknessInPoints,
            Title = updateCardSet.Title ?? string.Empty
          };
          cardSet.CardSetRevisions.Add(newCardSetRevision);

          // First trip to the database, writes the revision, adding it to the card-set.
          int entitiesWritten = await Context.SaveChangesAsync(); // 1st Trip to the database
          if (entitiesWritten == 0)
            throw new UnexpectedNumberOfEntitesWrittenException();

          // Update the cyclic FK's now.
          foreach (Entities.Card card in newCardSetRevision.Cards)
          {
            // If this is the default card, link it.
            if (card.SortIndex == updateCardSet.DefaultCardIndex)
              newCardSetRevision.DefaultCard = card;

            // Compute the default frame.  Provide a default frame (index=0), if none was specified.
            card.BackFace.DefaultCardFaceImage = GetDefaultCardFaceImage(card.BackFace);
            card.FrontFace.DefaultCardFaceImage = GetDefaultCardFaceImage(card.FrontFace);
          }

          // Second trip to the database to link the cyclic FK dependencies.
          await Context.SaveChangesAsync(); // 2nd Trip to the database

          dbContextTransaction.Commit();
        }
        catch (Exception ex)
        {
          dbContextTransaction.Rollback();
          throw ex;
        }

        // Retrieve the entire cardset from the database and return it.
        return await GetDetailsAsync(updateCardSet.Guid);
      }
    }

    #region Privates

    private Entities.CardFaceImage ToCardFaceImage(string cardSetGuid, UpdateImage updateImage, ref int sortIndex)
    {
      return new Entities.CardFaceImage()
      {
        CardSetGuid = cardSetGuid,
        Filename = updateImage.Filename,
        FrameIndex = sortIndex++,
        ImageId = updateImage.Id
      };
    }

    /// <summary>
    /// Creates a new CardFace entity so that it can be attached to the card entity and stored in the database.
    /// </summary>
    /// <param name="cardSetGuid"></param>
    /// <param name="updateCardFace"></param>
    /// <returns></returns>
    private Entities.CardFace ToCardFace(string cardSetGuid, UpdateCardFace updateCardFace)
    {
      // Compute the default frame.  Provide a default frame (index=0), if none was specified.
      int defaultedFrameIndex = updateCardFace.DefaultFrameIndex ?? 0;
      int? defaultFrameIndex = defaultedFrameIndex < updateCardFace.Images.Length ? defaultedFrameIndex : (int?)null;

      int sortIndex = 0; // This is used by reference to increment the sort index for the database.
      return new Entities.CardFace()
      {
        Caption = updateCardFace.Caption ?? string.Empty,
        DefaultCardFaceImage = null, // This is a cyclic FK that we update on the 2nd trip to the database
        DefaultFrameIndex = defaultFrameIndex,
        CardFaceImages = updateCardFace.Images
          .Where(_updateImage => _updateImage != null)
          .Select(_updateImage => ToCardFaceImage(cardSetGuid, _updateImage!, ref sortIndex))
          .ToArray(),
      };
    }

    private Entities.Card ToCard(string cardSetGuid, UpdateCard updateCard, ref int sortIndex)
    {
      return new Entities.Card()
      {
        BackFace = ToCardFace(cardSetGuid, updateCard.BackFace),
        EBayKeywords = null,
        FlippedOrientation = updateCard.FlippedOrientation,
        FrontFace = ToCardFace(cardSetGuid, updateCard.FrontFace),
        Guid = (updateCard.Guid == null ? Guid.NewGuid() : Guid.Parse(updateCard.Guid)).ToString(),
        Notes = updateCard.Notes ?? string.Empty,
        Number = updateCard.Number ?? string.Empty,
        SortIndex = sortIndex++,
        Title = updateCard.Title ?? string.Empty,
        TitleIsFrontCaption = updateCard.TitleIsFrontCaption
      };
    }

    private void DetachAllEntities()
    {
      var changedEntriesCopy = Context.ChangeTracker.Entries()
          .Where(e => e.State == EntityState.Added ||
                      e.State == EntityState.Modified ||
                      e.State == EntityState.Deleted)
          .ToList();

      foreach (var entry in changedEntriesCopy)
        entry.State = EntityState.Detached;
    }
    
    /// <summary>
    /// Cleanup orphaned images are delete.  An image is not considered orphaned when:
    /// 1. The image is referenced by any card-face (any card-set) or
    /// 2. The image is referenced by any a different card-set.  (E.g. moved to another card-set) NOT TRUE, if a card is moved, it needs to stay
    /// </summary>
    /// <param name="imageIds"></param>
    /// <returns></returns>
    private async Task CollectGarbage(int[] imageIds)
    {
      DetachAllEntities();
      Entities.Image[] images = await Context.Images
        .Include(_image => _image.CardSetImages)
        .Include(_image => _image.CardFaceImages)
        .Include(_image => _image.Bitmaps)
        .Where(_image => imageIds.Contains(_image.Id))
        .ToArrayAsync();

      foreach (Entities.Image image in images)
      {
        if (image.CardSetImages.Count == 0 && image.CardFaceImages.Count == 0)
        {
          Entities.FileContent[] fileContentEntities = image.Bitmaps
            .Select(_bitmap => new Entities.FileContent()
            {
              Id = _bitmap.FileContentId
            })
            .ToArray();
          Context.Bitmaps.RemoveRange(image.Bitmaps);
          Context.FileContents.RemoveRange(fileContentEntities);
          Context.Images.Remove(image);
        }
      }
      await Context.SaveChangesAsync();
    }

    private CardSetSummary ToCardSetSummary(Entities.CardSetRevision cardSetRevision)
    {
      if (cardSetRevision.CardSet.Release.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{cardSetRevision.CardSet.Release.OwnerUserId} has null username.");

      return new CardSetSummary
      {
        CardSize = cardSetRevision.CardSize == null ? null : new CardSizeDetails
        {
          Id = cardSetRevision.CardSize.Id,
          WidthInInches = cardSetRevision.CardSize.WidthInInches,
          HeightInInches = cardSetRevision.CardSize.HeightInInches,
          Title = cardSetRevision.CardSize.Title
        },
        Id = cardSetRevision.Id,
        Numbering = cardSetRevision.Numbering,
        NumberOfCards = cardSetRevision.NumberOfCards,
        OwnerUserName = cardSetRevision.CardSet.Release.OwnerUser.UserName,
        Title = cardSetRevision.Title
      };
    }

    private Entities.CardFaceImage? GetDefaultCardFaceImage(Entities.CardFace cardFace)
    {
      Entities.CardFaceImage[] cardFaceImages = cardFace.CardFaceImages.ToArray();
      int defaultedFrameIndex = cardFace.DefaultFrameIndex ?? 0;
      int? defaultFrameIndex = defaultedFrameIndex < cardFaceImages.Length ? defaultedFrameIndex : (int?)null;
      Entities.CardFaceImage? defaultCardFaceImage = defaultFrameIndex == null ? null : cardFaceImages[defaultFrameIndex.Value];
      return defaultCardFaceImage;
    }

    private CardSetDetails ToCardSetDetails(Entities.CardSetRevision cardSetRevision)
    {
      if (cardSetRevision.CardSet.Release.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{cardSetRevision.CardSet.Release.OwnerUserId} has null username.");

      CardSetDetails cardSetDetails = new CardSetDetails
      {
        AutoNumber = cardSetRevision.AutoNumber,
        AutoNumberFormat = cardSetRevision.AutoNumberFormat,
        Cards = cardSetRevision.Cards.OrderBy(_card => _card.SortIndex).Select((_card) => new CardDetails
        {
          BackFace = new CardFaceDetails
          {
            Id = _card.BackFace.Id,
            Caption = _card.BackFace.Caption,
            DefaultFrameIndex = _card.BackFace.DefaultCardFaceImage?.FrameIndex,
            Images = _card.BackFace.CardFaceImages
              .OrderBy(_cardFaceImage => _cardFaceImage.FrameIndex)
              .Select(_cardFaceImage => new ImageSummary()
              {
                Id = _cardFaceImage.ImageId,
                Filename = _cardFaceImage.Filename
              })
              .ToArray()
          },
          FlippedOrientation = _card.FlippedOrientation,
          FrontFace = new CardFaceDetails
          {
            Id = _card.FrontFace.Id,
            Caption = _card.FrontFace.Caption,
            DefaultFrameIndex = _card.FrontFace.DefaultCardFaceImage?.FrameIndex,
            Images = _card.FrontFace.CardFaceImages
              .OrderBy(_cardFaceImage => _cardFaceImage.FrameIndex)
              .Select(_cardFaceImage => new ImageSummary()
              {
                Id = _cardFaceImage.ImageId,
                Filename = _cardFaceImage.Filename
              })
              .ToArray()
          },
          Guid = _card.Guid.ToString(),
          Notes = _card.Notes,
          Number = _card.Number,
          Title = _card.Title,
          TitleIsFrontCaption = _card.TitleIsFrontCaption
        }).ToArray(),
        DefaultCardIndex = cardSetRevision.DefaultCardIndex,
        EdgeColor = cardSetRevision.EdgeColor,
        Numbering = cardSetRevision.Numbering,
        NumberOfBackFrames = cardSetRevision.NumberOfBackFrames,
        NumberOfCards = cardSetRevision.NumberOfCards,
        NumberOfFrontFrames = cardSetRevision.NumberOfFrontFrames,
        OrphanedImages = cardSetRevision.CardSet.CardSetImages // All unattached images
          .Select(_cardSetImage => new ImageSummary()
          {
            Id = _cardSetImage.ImageId,
            Filename = _cardSetImage.Filename            
          })
          .ToArray(),
        ReleaseId = cardSetRevision.CardSet.ReleaseId,
        ReleaseTitle = cardSetRevision.CardSet.Release.Title,
        ReleaseYear = cardSetRevision.CardSet.Release.Year,
        ReleaseOwnerUserName = cardSetRevision.CardSet.Release.OwnerUser.UserName,
        ReleasePrimaryGenreTitle = "Star Wars",
        Size = cardSetRevision.CardSize == null ? null : new CardSizeDetails {
          HeightInInches = cardSetRevision.CardSize.HeightInInches,
          Id = cardSetRevision.CardSize.Id,
          WidthInInches = cardSetRevision.CardSize.WidthInInches,
          Title = cardSetRevision.CardSize.Title
        },
        SortOrder = (SortOrderEnum)cardSetRevision.SortOrder,
        ThicknessInPoints = cardSetRevision.ThicknessInPoints,
        Title = cardSetRevision.Title
      };
      return cardSetDetails;
    }

    #endregion
  }
}
