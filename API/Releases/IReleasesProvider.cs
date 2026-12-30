using System.Threading.Tasks;
using TradingCardsWiki.Providers.Exceptions;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents the inteface for the releases provider.
  /// </summary>
  public interface IReleasesProvider
  {
    /// <summary>
    /// Adds a new release with no card-sets attached.
    /// </summary>
    /// <param name="addRelease"></param>
    /// <returns></returns>
    Task<ReleaseSummary> AddAsync(AddRelease addRelease);

    /// <summary>
    /// Deletes a release.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task DeleteAsync(int id);

    /// <summary>
    /// Returns all of the Release objects in the database.
    /// </summary>
    /// <returns></returns>
    Task<ReleaseSummary[]> FindAsync();

    /// <summary>
    /// Returns the full details of a release.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ReleaseDetails> GetAsync(int id);

    /// <summary>
    /// Returns the full details of a release.
    /// </summary>
    /// <param name="id"></param>
    /// <exception cref="InvalidDatabaseStateException">Thrown if the user of the release has a null username.</exception>
    /// <exception cref="NotFoundException">Thrown if the release is not found.</exception>
    /// <returns></returns>
    Task<string> GetOwnerUserNameAsync(int id);

    /// <summary>
    /// Updates the details of a release.
    /// </summary>
    /// <param name="updateRelease"></param>
    /// <returns></returns>
    Task<ReleaseDetails> UpdateAsync(UpdateRelease updateRelease);
  }
}
