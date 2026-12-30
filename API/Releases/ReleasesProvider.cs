using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.Providers.Manufacturers;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Provides the APIs for managing the releases resource.
  /// </summary>
  public class ReleasesProvider : IReleasesProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;
    private readonly ICardSetsProvider _cardSetProvider;

    /// <summary>
    /// Instantiates a new releases provider.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="cardSetProvider"></param>
    public ReleasesProvider(Entities.TradingCardsWikiContext context,
      ICardSetsProvider cardSetProvider)
    {
      Context = context;
      _cardSetProvider = cardSetProvider;
    }

    /// <inheritdoc/>
    public async Task<ReleaseSummary[]> FindAsync()
    {
      Entities.Release[] releases = await Context.Releases
        .Include(_release => _release.Manufacturer)
        .OrderByDescending(_release => _release.Year)
        .ThenBy(_release => _release.Title)
        .ToArrayAsync();
      ReleaseSummary[] releaseSummaries = releases.Select(_release => ToReleaseSummary(_release)).ToArray();
      return releaseSummaries;
    }

    /// <inheritdoc/>
    public async Task<ReleaseDetails> GetAsync(int releaseId)
    {
      // Retrieve the details for the release.
      Entities.Release? release = await Context.Releases
        .Include(_release => _release.Manufacturer) // We need the manufacturer name.
        .Include(_release => _release.CardSets) // We need the card-sets.
        .Include(_release => _release.OwnerUser) // We need the username for the owner.
        .Where(_release => _release.Id == releaseId)
        .SingleOrDefaultAsync();

      if (release == null)
        throw new NotFoundException($"Release #{releaseId} does not exist.");

      // Create a list of the card-set guids so that we can get current card-set details.
      string[] cardSetGuids = release.CardSets.Select(_cardSet => _cardSet.Guid).ToArray();

      // Retrieve all of the current card-set details.
      Entities.CardSetRevision[]? cardSetRevisions = await Context.CardSetRevisions
        .Include(_cardSetRevision => _cardSetRevision.CardSet)
        .Include(_cardSetRevision => _cardSetRevision.Cards) // We need to create summaries of cards for the checklists.
          .ThenInclude(_card => _card.FrontFace.CardFaceImages)
        .Include(_cardSetRevision => _cardSetRevision.DefaultCard == null ? null : _cardSetRevision.DefaultCard.BackFace) // We need the front image for the default card.
        .Include(_cardSetRevision => _cardSetRevision.DefaultCard == null ? null : _cardSetRevision.DefaultCard.FrontFace) // We need the back image for the default card.
        .Include(_cardSetRevision => _cardSetRevision.CardSize) // We need the card width and height details.
        .Where(_cardSetRevision => cardSetGuids.Contains(_cardSetRevision.CardSetGuid)  && _cardSetRevision.Expired == null)
        .ToArrayAsync();

      // Get the card-set Guids for where there are revisions.
      string[] cardSetRevisionGuids = cardSetRevisions.Select(_cardSetRevision => _cardSetRevision.CardSet.Guid).ToArray();

      // Get the card-sets that are based from revisions so that we can concatenate non-initialized card-sets.
      Entities.CardSet[] cardSets = cardSetRevisions.Select(_cardSetRevision => _cardSetRevision.CardSet).ToArray();

      // Determine the card-sets that are non-initialized.
      Entities.CardSet[] nonInitializedCardSets = release.CardSets.Where(_cardSet => !cardSetRevisionGuids.Contains(_cardSet.Guid)).ToArray();

      // Append card-sets that have not been initialized.
      cardSets = cardSets.Concat(nonInitializedCardSets).ToArray();

      return ToReleaseDetails(release, cardSets);
    }

    /// <inheritdoc/>
    public async Task<string> GetOwnerUserNameAsync(int releaseId)
    {
      Entities.Release? release = await Context.Releases
        .Include(_release => _release.OwnerUser) // We need the username for the owner
        .Where(_release => _release.Id == releaseId)
        .SingleOrDefaultAsync();
      if (release == null)
        throw new NotFoundException($"Release#{releaseId} not found.");
      if (release.OwnerUser.UserName == null)
        throw new InvalidDatabaseStateException($"User {release.OwnerUser.Id} has a null username.");
      return release.OwnerUser.UserName;
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
      // Get the release entity.
      Entities.Release? release = await Context.Releases
        .Include(_release => _release.CardSets)
        .Include(_release => _release.ReleaseGenres)
        .Where(_release => _release.Id == id)
        .SingleOrDefaultAsync();
      if (release == null)
        throw new NotFoundException($"Cannot delete release#{id}.  It was not found.");
      if (release.CardSets.Count > 0)
        throw new ReleaseNotEmptyException(id);

      Context.ReleaseGenres.RemoveRange(release.ReleaseGenres);
      Context.Releases.Remove(release);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<ReleaseDetails> UpdateAsync(UpdateRelease updateRelease)
    {
      Entities.Release? release = await Context.Releases.SingleOrDefaultAsync((release) => release.Id == updateRelease.Id);
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == updateRelease.OwnerUserName);
      release.Comments = updateRelease.Comments;
      release.Day = updateRelease.Day;
      release.ManufacturerId = updateRelease.ManufacturerId;
      release.Month = updateRelease.Month;
      release.OwnerUser = user;
      release.Title = updateRelease.Title;
      release.Year = updateRelease.Year;
      await Context.SaveChangesAsync();
      return await GetAsync(updateRelease.Id);
    }

    private static ReleaseDetails ToReleaseDetails(Entities.Release release, Entities.CardSet[]? cardSets)
    {
      if (release.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{release.OwnerUserId} has null username.");

      return new ReleaseDetails
      {
        CardSets = cardSets?.Select(_cardSet => {
          // We need to retrieve details about the parallelness of this card set ... but we haven't created the ParallelOf column yet, nor the ability to provide a map between
          // each matching set of cards.
          // We are synthesizing a parallel because we need to test the parallel checklist setup
          // cardSets.Single(_templateCardSet => _templateCardSet.Id == _cardSet.ParallelCardSetId) -> this is what the next line should look like
          //Entities.CardSetRevision? parallelEntitiesCardSet = (_cardSet.Id != 513 ? null : cardSets.Single(_templateCardSet => _templateCardSet.Id == 504)); 
          return ToCardSetReleaseDetail(_cardSet, null);
        }).ToArray(),
        Comments = release.Comments,
        Day = release.Day,
        Id = release.Id,
        Manufacturer = release.Manufacturer == null ? null : new ManufacturerDetails
        {
          Id = release.Manufacturer.Id,
          Name = release.Manufacturer.Name
        },
        Month = release.Month,
        OwnerUserName = release.OwnerUser.UserName,        
        Title = release.Title,
        Year = release.Year
      };
    }

    private static CardSetReleaseDetail ToCardSetReleaseDetail(Entities.CardSet cardSet, Entities.CardSetRevision? parallelEntitiesCardSet)
    {
      if (cardSet.CardSetRevisions.Count > 1)
        throw new Exception("Internal error.  Number of revisions not expected to be greater than 1.");
      if (cardSet.CardSetRevisions.Count == 0)
      {
        return new CardSetReleaseDetail
        {
          Cards = new CardReleaseDetail[] { },
          DefaultImage = null,
          Guid = cardSet.Guid,
          ImageCount = 0,
          Numbering = "",
          NumberOfCards = null,
          ParallelOf = null, // Identifies the template card set and a map between the parallel matching cards.
          Title = "",
          CardSize = null
        };
      }

      Entities.CardSetRevision cardSetRevision = cardSet.CardSetRevisions.ToArray()[0];

      // Sort the cards so that they are in order.
      Entities.Card[] sortedCards = cardSetRevision.Cards.OrderBy(_card => _card.SortIndex).ToArray();

      // Get the default image for the default card.
      Entities.Card? defaultCard = cardSetRevision.DefaultCard;
      int? defaultImageId = defaultCard?.FrontFace.DefaultCardFaceImage?.ImageId;

      ParallelCardSet? parallelCardSet = (parallelEntitiesCardSet == null ? null : new ParallelCardSet()
      {
        TemplateCardSetId = parallelEntitiesCardSet.Id,
        Map = cardSetRevision.Cards.Select(_card => new ParallelCardMap()
        {
          ParallelCardGuid = _card.Guid,
          TemplateCardGuid = parallelEntitiesCardSet.Cards.Single(_templateCard => _templateCard.Number == _card.Number).Guid, // TODO: This should be upgraded to a custom map.
        }).ToArray() 
      });

      return new CardSetReleaseDetail
      {
        Cards = sortedCards.Select(_card => ToCardSummary(_card)).ToArray(),
        DefaultImage = defaultCard == null || defaultImageId == null ? null : new DefaultImage()
        {
          ImageId = defaultImageId.Value,
          FlippedOrientation = defaultCard.FlippedOrientation
        },
        Guid = cardSetRevision.CardSet.Guid,
        ImageCount = cardSetRevision.CardSet.ImageCount,
        Numbering = cardSetRevision.Numbering,
        NumberOfCards = cardSetRevision.NumberOfCards,
        ParallelOf = parallelCardSet, // Identifies the template card set and a map between the parallel matching cards.
        Title = cardSetRevision.Title,
        CardSize = cardSetRevision.CardSize == null ? null : new CardSizeDetails
        {
          Id = cardSetRevision.CardSize.Id,
          WidthInInches = cardSetRevision.CardSize.WidthInInches,
          HeightInInches = cardSetRevision.CardSize.HeightInInches,
          Title = cardSetRevision.CardSize.Title
        }
      };
    }

    private static CardReleaseDetail ToCardSummary(Entities.Card card)
    {
      return new CardReleaseDetail()
      {
        Guid = card.Guid,
        Number = card.Number,
        Title = card.Title,
        Value = null,
        ValueAsOf = null
      };
    }

    /// <inheritdoc/>
    public async Task<ReleaseSummary> AddAsync(AddRelease addRelease)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleOrDefaultAsync((user) => user.UserName == addRelease.OwnerUserName);
      if (user == null)
        throw new InvalidUserException(addRelease.OwnerUserName);

      Entities.Release entity = new Entities.Release
      {
        Year = addRelease.Year,
        Month = addRelease.Month,
        Day = addRelease.Day,
        ManufacturerId = addRelease.ManufacturerId,
        Title = addRelease.Title,
        Comments = addRelease.Comments,
        OwnerUser = user
      };
      await Context.Releases.AddAsync(entity);
      await Context.SaveChangesAsync();
      return ToReleaseSummary(entity);
    }

    private ReleaseSummary ToReleaseSummary(Entities.Release release)
    {
      Entities.CardSetRevision[] cardSetsRevisions = Context.CardSetRevisions
        .Include(_cardSetRevision => _cardSetRevision.CardSet)
        .Where(_cardSetRevision => _cardSetRevision.CardSet.ReleaseId == release.Id && _cardSetRevision.Expired == null)
        .ToArray(); // TODO: this needs to be denormalized

      return new ReleaseSummary
      {
        CardCount = cardSetsRevisions.Sum(_cardSet => _cardSet.CardCount), // TODO: this needs to be denormalized
        CardSetCount = cardSetsRevisions.Count(),// TODO: this needs to be denormalized
        Comments = release.Comments,
        Day = release.Day,
        Id = release.Id,
        ImageCount = cardSetsRevisions.Sum(_cardSet => _cardSet.CardSet.ImageCount),// TODO: this needs to be denormalized
        Manufacturer = release.Manufacturer == null ? null : new ManufacturerDetails
        {
          Id = release.Manufacturer.Id,
          Name = release.Manufacturer.Name
        },
        Month = release.Month,
        Title = release.Title,
        Year = release.Year
      };
    }
  }
}
