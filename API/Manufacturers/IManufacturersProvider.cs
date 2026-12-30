using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Manufacturers
{
  /// <summary>
  /// Provides the APIs for managing the manufacturers resource.
  /// </summary>
  public interface IManufacturersProvider
  {
    /// <summary>
    /// Returns all of the manufacturers.
    /// </summary>
    /// <returns></returns>
    Task<ManufacturerDetails[]> FindAsync();

    /// <summary>
    /// Returns the details of a manufacturer.
    /// </summary>
    /// <returns></returns>
    Task<ManufacturerDetails> GetAsync(int id);

    /// <summary>
    /// Adds a new manufacturer.
    /// </summary>
    /// <param name="addManufacturer"></param>
    /// <returns></returns>
    Task<ManufacturerDetails> AddAsync(AddManufacturer addManufacturer);

    /// <summary>
    /// Deletes a manufacturer.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task DeleteAsync(int id);

    /// <summary>
    /// Updates a manufacturer.
    /// </summary>
    /// <param name="updateManufacturer"></param>
    /// <returns></returns>
    Task<ManufacturerDetails> UpdateAsync(UpdateManufacturer updateManufacturer);
  }
}
