namespace TradingCardsWiki.Providers.Genres
{
  /// <summary>
  /// Represents a new genre.
  /// </summary>
  public class AddGenre
  {
    /// <summary>
    /// Specify the name of the person managing the genre.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the title of the new genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
