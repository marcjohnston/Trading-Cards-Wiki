namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the properties to update a genre.
  /// </summary>
  public class PutGenre
  {
    /// <summary>
    /// Specify the unique identifier of the genre to update.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Specify the new name for the genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
