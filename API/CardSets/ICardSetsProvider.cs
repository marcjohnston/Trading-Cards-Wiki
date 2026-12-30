using System.Threading.Tasks;
using TradingCardsWiki.Providers.Exceptions;

namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Provides the APIs for managing the card-sets resource.
  /// </summary>
  public interface ICardSetsProvider
  {
    /// <summary>
    /// Returns summarized card-set details for all non-expired card-sets that match the associated search criteria.
    /// and non-provisional card-sets are returned.
    /// </summary>
    /// <returns></returns>
    Task<CardSetSummary[]> FindAsync();

    /// <summary>
    /// Adds a new provisional card-set associated to the release.
    /// </summary>
    /// <param name="addCardSet"></param>
    /// <returns></returns>
    Task<string> AddAsync(AddCardSet addCardSet);

    /// <summary>
    /// Returns the full details of a release.
    /// </summary>
    /// <param name="guid"></param>
    /// <exception cref="InvalidDatabaseStateException">Thrown if the user of the release has a null username.</exception>
    /// <exception cref="NotFoundException">Thrown if the release is not found.</exception>
    /// <returns></returns>
    Task<string> GetOwnerUserNameAsync(string guid);

    /// <summary>
    /// Returns summarized details of a card-set.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    /// <exception cref="Exceptions.NotFoundException"></exception>
    Task<CardSetSummary> GetSummaryAsync(string guid);

    /// <summary>
    /// Returns a detailed card-set.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    Task<CardSetDetails> GetDetailsAsync(string guid);

    /// <summary>
    /// Updates a card-set.
    /// </summary>
    /// <param name="updateCardSet"></param>
    /// <returns></returns>
    Task<CardSetDetails> UpdateAsync(UpdateCardSet updateCardSet);

    /// <summary>
    /// Deletes a card-set and all associated revisions, cards and images.
    /// </summary>
    /// <param name="guid"></param>
    /// <returns></returns>
    Task DeleteAsync(string guid);
  }
}
