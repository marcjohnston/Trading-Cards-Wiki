using TradingCardsWiki.Providers.Manufacturers;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents a release.
  /// </summary>
  public class ReleaseDetails
  {
    /// <summary>
    /// Returns a summary of the card-sets associated to the release.
    /// </summary>
    public CardSetReleaseDetail[] CardSets { get; set; } = default!;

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
