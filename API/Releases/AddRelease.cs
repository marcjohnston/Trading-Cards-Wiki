namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents a new release.
  /// </summary>
  public class AddRelease
  {
    /// <summary>
    /// Specify any additional comments to associate with the release.
    /// </summary>
    public string Comments { get; set; } = default!;

    /// <summary>
    /// Specify the day of the month the manufacturer released the cards.  Set to null; if unknown.
    /// </summary>
    public int? Day { get; set; } = default!;

    /// <summary>
    /// Specify the unique identifier of the manufacturer.  Set to null, if unknown.
    /// </summary>
    public int? ManufacturerId { get; set; } = default!;

    /// <summary>
    /// Specify the month the manufacturer released the cards.  A value of 1 represents January.  Set to null; if unknown.
    /// </summary>
    public int? Month { get; set; } = default!;

    /// <summary>
    /// Specify the name of the person managing the release.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the title of the release.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify the 4-digit year the manufacturer releasd the cards.  Set to null, if known.
    /// </summary>
    public int? Year { get; set; } = default!;
  }
}
