using TradingCardsWiki.Providers.Manufacturers;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents a summary of release details.
  /// </summary>
  public class ReleaseSummary
  {
    /// <summary>
    /// Returns the number of actual cards in the release.  Does not represent the number of cards released by the manufacturer.
    /// </summary>
    public int CardCount { get; set; } = default!;

    /// <summary>
    /// Returns the number of card-sets associated to the release.
    /// </summary>
    public int CardSetCount { get; set; } = default!;

    /// <summary>
    /// Returns any additional comments related to the release.
    /// </summary>
    public string Comments { get; set; } = default!;

    /// <summary>
    /// Returns the day that the cards were released.
    /// </summary>
    public int? Day { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the release.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns the total number of images associated to the card-set including those not associated to a card-face.
    /// </summary>
    public int ImageCount { get; set; } = default!;

    /// <summary>
    /// Returns details about the manufacturer.
    /// </summary>
    public ManufacturerDetails? Manufacturer { get; set; } = default!;

    /// <summary>
    /// Returns the month that the cards were released.
    /// </summary>
    public int? Month { get; set; } = default!;

    /// <summary>
    /// Returns the username of the owner.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Returns the title of the release.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Returns the year that the cards were released.
    /// </summary>
    public int? Year { get; set; } = default!;

  }
}
