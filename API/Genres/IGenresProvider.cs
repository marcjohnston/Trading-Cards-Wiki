using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Genres
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public interface IGenresProvider
  {
    /// <summary>
    /// Returns all genres.
    /// </summary>
    /// <returns></returns>
    Task<GenreDetails[]> FindAsync();

    /// <summary>
    /// Returns the details of a genre.
    /// </summary>
    /// <returns></returns>
    Task<GenreDetails> GetAsync(int id);

    /// <summary>
    /// Adds a new genre.
    /// </summary>
    /// <param name="addGenre"></param>
    /// <returns></returns>
    Task<GenreDetails> AddAsync(AddGenre addGenre);

    /// <summary>
    /// Deletes a genre.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task DeleteAsync(int id);

    /// <summary>
    /// Updates a genre.
    /// </summary>
    /// <param name="updateGenre"></param>
    /// <returns></returns>
    Task<GenreDetails> UpdateAsync(UpdateGenre updateGenre);
  }
}
