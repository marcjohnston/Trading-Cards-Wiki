namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details of a genre.
  /// </summary>
  public class GetGenreDetails
  {
    /// <summary>
    /// Returns the unique identifier for the genre.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the title of the genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
