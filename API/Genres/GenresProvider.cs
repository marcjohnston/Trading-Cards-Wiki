using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Genres
{
  /// <summary>
  /// Provides the APIs for managing the genres resource.
  /// </summary>
  public class GenresProvider: IGenresProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;

    /// <summary>
    /// Creates a provider for managing genres.
    /// </summary>
    /// <param name="context"></param>
    public GenresProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    public async Task<GenreDetails[]> FindAsync()
    {
      Entities.Genre[] genres = await Context.Genres
        .Include(_genre => _genre.OwnerUser)
        .ToArrayAsync();
      return genres.Select(_genre => ToGenreDetails(_genre)).ToArray();
    }

    /// <inheritdoc/>
    public async Task<GenreDetails> GetAsync(int id)
    {
      Entities.Genre genre = await Context.Genres
        .Include(_genre => _genre.OwnerUser)
        .SingleAsync(_genre => _genre.Id == id);
      return ToGenreDetails(genre);
    }

    /// <inheritdoc/>
    public async Task<GenreDetails> AddAsync(AddGenre addGenre)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == addGenre.OwnerUserName);
      Entities.Genre entity = new Entities.Genre()
      {
        OwnerUser = user,
        Title = addGenre.Title
      };
      await Context.Genres.AddAsync(entity);
      await Context.SaveChangesAsync();
      return ToGenreDetails(entity);
    }

    private GenreDetails ToGenreDetails(Entities.Genre entity) {
      if (entity.OwnerUser.UserName == null)
        throw new Exceptions.InvalidDatabaseStateException($"User ID#{entity.OwnerUserId} has null username.");

      return new GenreDetails()
      {
        Id = entity.Id,
        OwnerUserName = entity.OwnerUser.UserName,
        Title = entity.Title
      };
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id)
    {
      Entities.Genre genre = await Context.Genres.SingleAsync(_genre => _genre.Id == id);
      Context.Genres.Remove(genre);
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<GenreDetails> UpdateAsync(UpdateGenre updateGenre)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == updateGenre.OwnerUserName);
      Entities.Genre genre = await Context.Genres.SingleAsync(_genre => _genre.Id == updateGenre.Id);
      genre.OwnerUser = user;
      genre.Title = updateGenre.Title;
      await Context.SaveChangesAsync();
      return ToGenreDetails(genre);
    }
  }
}
