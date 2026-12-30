namespace TradingCardsWiki.Providers.Genres
{
  /// <summary>
  /// Represents the details of a genre resource.
  /// </summary>
  public class GenreDetails
  {
    /// <summary>
    /// Returns the unique identifier for the genre.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the username of the owner.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Returns the title of the genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
