using System.Threading.Tasks;
using TradingCardsWiki.Providers.Releases;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Represents the inteface for the users' cards provider.
  /// </summary>
  public interface IChecklistsProvider
  {
    ///// <summary>
    ///// Returns all of the cards that belong to users in the database.
    ///// </summary>
    ///// <returns></returns>
    //Task<CardDetails[]> FindAsync();

    /// <summary>
    /// Returns the checklists associated to a release.
    /// </summary>
    /// <param name="releaseId">The unique identifier for the release.</param>
    /// <param name="userName">The name of the user for which the checklists.</param>
    /// <returns></returns>
    Task<CardSetChecklistDetail[]> GetReleaseAsync(int releaseId, string userName);

    /// <summary>
    /// Updates the details of a specific card belonging to a user.
    /// </summary>
    /// <param name="updateCardLotSet"></param>
    /// <returns></returns>
    Task UpdateCardSetAsync(UpdateCardSetChecklist updateCardSetLotSet);
    /// <summary>
    /// Updates the details of a specific card belonging to a user.
    /// </summary>
    /// <param name="updateCardLotSet"></param>
    /// <returns></returns>
    Task UpdateCardAsync(UpdateCardChecklist updateCardLotSet);
  }
}
