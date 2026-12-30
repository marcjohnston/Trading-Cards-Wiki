using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Exceptions;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.CardSizes
{
  /// <summary>
  /// Provides the APIs for managing the card-sizes resource.
  /// </summary>
  public class CardSizesProvider: ICardSizesProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;

    /// <summary>
    /// Creates a provider for managing card-sizes.
    /// </summary>
    /// <param name="context"></param>
    public CardSizesProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<CardSizeDetails[]> FindAsync()
    {
      Entities.CardSize[] cardSizes = await Context.CardSizes
        .Include(_cardSize => _cardSize.OwnerUser)
        .ToArrayAsync();
      return cardSizes.Select(_cardSize => ToCardSizeDetails(_cardSize)).ToArray();
    }

    /// <inheritdoc/>
    public async Task<CardSizeDetails> GetAsync(int id)
    {
      Entities.CardSize cardSize = await Context.CardSizes
        .Include(_cardSize => _cardSize.OwnerUser)
        .SingleAsync(_cardSize => _cardSize.Id == id);
      return ToCardSizeDetails(cardSize);
    }

    /// <inheritdoc/>
    public async Task<CardSizeDetails> AddAsync(AddCardSize addCardSize)
    {
      Entities.AspNetUser? user = await Context.AspNetUsers.SingleOrDefaultAsync((user) => user.UserName == addCardSize.OwnerUserName);
      if (user == null)
        throw new InvalidUserException(addCardSize.OwnerUserName);

      if (addCardSize.WidthInInches <= 0)
        throw new InvalidParameterException("WidthInInches");
      if (addCardSize.WidthInInches > 11)
        throw new InvalidParameterException("WidthInInches");
      if (addCardSize.HeightInInches <= 0)
        throw new InvalidParameterException("HeightInInches");
      if (addCardSize.HeightInInches > 11)
        throw new InvalidParameterException("HeightInInches");
      if (addCardSize.Title == null || addCardSize.Title.Length < 1 || addCardSize.Title.Length > 25)
        throw new InvalidParameterException("Title");

      Entities.CardSize entity = new Entities.CardSize()
      {
        HeightInInches = addCardSize.HeightInInches,
        OwnerUser = user,
        Title = addCardSize.Title,
        WidthInInches = addCardSize.WidthInInches
      };
      await Context.CardSizes.AddAsync(entity);
      await Context.SaveChangesAsync();

      return ToCardSizeDetails(entity);
    }


    /// <summary>
    /// Converts the entity framework POCO into a model.
    /// </summary>
    /// <param name="entity"></param>
    private CardSizeDetails ToCardSizeDetails(Entities.CardSize entity)
    {
      if (entity.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{entity.OwnerUserId} has null username.");

      return new CardSizeDetails()
      {
        Id = entity.Id,
        OwnerUserName = entity.OwnerUser.UserName,
        Title = entity.Title,
        WidthInInches = entity.WidthInInches,
        HeightInInches = entity.HeightInInches
      };
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
      Entities.CardSize cardSize = await Context.CardSizes.SingleAsync(_cardSize => _cardSize.Id == id);
      Context.CardSizes.Remove(cardSize);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<CardSizeDetails> UpdateAsync(UpdateCardSize updateCardSize)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == updateCardSize.OwnerUserName);
      Entities.CardSize cardSize = await Context.CardSizes.SingleAsync(_cardSize => _cardSize.Id == updateCardSize.Id);
      cardSize.OwnerUser = user;
      cardSize.Title = updateCardSize.Title;
      await Context.SaveChangesAsync();
      return ToCardSizeDetails(cardSize);
    }
  }
}
