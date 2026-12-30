using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.CardSizes
{
  /// <summary>
  /// Provides the APIs for managing the card-sizes resource.
  /// </summary>
  public interface ICardSizesProvider
  {
    /// <summary>
    /// Finds and returns, if any, card-sizes.
    /// </summary>
    /// <returns></returns>
    Task<CardSizeDetails[]> FindAsync();

    /// <summary>
    /// Returns the details of a card-size.
    /// </summary>
    /// <returns></returns>
    Task<CardSizeDetails> GetAsync(int id);

    /// <summary>
    /// Creates a new card-size resource.
    /// </summary>
    /// <param name="addCardSize"></param>
    /// <returns></returns>
    Task<CardSizeDetails> AddAsync(AddCardSize addCardSize);

    /// <summary>
    /// Deletes a card-size.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task DeleteAsync(int id);

    /// <summary>
    /// Updates a card-size.
    /// </summary>
    /// <param name="updateCardSize"></param>
    /// <returns></returns>
    Task<CardSizeDetails> UpdateAsync(UpdateCardSize updateCardSize);
  }
}
