namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details to update a release.
  /// </summary>
  public class PutRelease
  {
    /// <summary>
    /// Specify any additional comments to add to the release.
    /// </summary>
    public string Comments { get; set; } = default!;

    /// <summary>
    /// Specify the day the manufacturer released the cards, if known; null, if unknown.
    /// </summary>
    public int? Day { get; set; } = default!;

    /// <summary>
    /// Specify the unique identifier of the manufacturer, if known; null, if unknown.
    /// </summary>
    public int? ManufacturerId { get; set; } = default!;

    /// <summary>
    /// Specify the month the manufacturer released the card, if known; null, if unknown.
    /// </summary>
    public int? Month { get; set; } = default!;

    /// <summary>
    /// Specify the title for the release.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify the year the cards were released by the manufacturer, if known; null, if unknown.
    /// </summary>
    public int? Year { get; set; } = default!;
  }
}
