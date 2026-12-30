using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Manufacturers
{
  /// <inheritdoc/>
  public class ManufacturersProvider : IManufacturersProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;

    /// <inheritdoc/>
    public ManufacturersProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<ManufacturerDetails[]> FindAsync()
    {
      Entities.Manufacturer[] entities = await Context.Manufacturers
        .Include(_manufacturer => _manufacturer.OwnerUser)
        .ToArrayAsync();
      return entities.Select(_entity => ToManufacturerDetails(_entity)).ToArray();
    }

    /// <inheritdoc/>
    public async Task<ManufacturerDetails> GetAsync(int id)
    {
      Entities.Manufacturer manufacturer = await Context.Manufacturers
        .Include(_manufacturer => _manufacturer.OwnerUser)
        .SingleAsync(_manufacturer => _manufacturer.Id == id);
      return ToManufacturerDetails(manufacturer);
    }

    /// <inheritdoc/>
    public async Task<ManufacturerDetails> AddAsync(AddManufacturer addManufacturer)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == addManufacturer.OwnerUserName);
      Entities.Manufacturer entity = new Entities.Manufacturer()
      {
        Name = addManufacturer.Name,
        OwnerUser = user
      };
      await Context.Manufacturers.AddAsync(entity);
      await Context.SaveChangesAsync();
      return ToManufacturerDetails(entity);
    }

    private ManufacturerDetails ToManufacturerDetails(Entities.Manufacturer entity)
    {
      if (entity.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{entity.OwnerUserId} has null username.");

      return new ManufacturerDetails()
      {
        Id = entity.Id,
        Name = entity.Name,
        OwnerUserName = entity.OwnerUser.UserName
      };
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
      Entities.Manufacturer manufacturer = await Context.Manufacturers.SingleAsync(_manufacturer => _manufacturer.Id == id);
      Context.Manufacturers.Remove(manufacturer);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<ManufacturerDetails> UpdateAsync(UpdateManufacturer updateManufacturer)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == updateManufacturer.OwnerUserName);
      Entities.Manufacturer manufacturer = await Context.Manufacturers.SingleAsync(_manufacturer => _manufacturer.Id == updateManufacturer.Id);
      manufacturer.Name = updateManufacturer.Name;
      manufacturer.OwnerUser = user;
      await Context.SaveChangesAsync();
      return ToManufacturerDetails(manufacturer);
    }
  }
}
