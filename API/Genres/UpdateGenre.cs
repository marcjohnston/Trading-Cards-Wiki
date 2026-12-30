namespace TradingCardsWiki.Providers.Genres
{
  /// <summary>
  /// Represents updates to a genre.
  /// </summary>
  public class UpdateGenre
  {
    /// <summary>
    /// Specify the unique identifier of the genre to update.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the genre.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the new name for the genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
