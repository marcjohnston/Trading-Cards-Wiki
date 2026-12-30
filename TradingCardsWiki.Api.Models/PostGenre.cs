namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the properties to post new genre.
  /// </summary>
  public class PostGenre
  {
    /// <summary>
    /// Specify the title of the new genre.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
