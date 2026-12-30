namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents updates to a release.
  /// </summary>
  public class UpdateRelease
  {
    /// <summary>
    /// Specify the unique identifier of the release to update.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Specify the comments to associate with the release.
    /// </summary>
    public string Comments { get; set; } = default!;

    /// <summary>
    /// Specify the day that the manufacturer released the cards.  Specify null, if unknown.
    /// </summary>
    public int? Day { get; set; } = default!;

    /// <summary>
    /// Specify the unique identifier of the manufacturer that released the cards.
    /// </summary>
    public int? ManufacturerId { get; set; } = default!;

    /// <summary>
    /// 
    /// Specify the month the manufacturer released the cards.  Specify null, if unknown.
    /// </summary>
    public int? Month { get; set; } = default!;

    /// <summary>
    /// Specify the name for the new owner managing the release.
    /// </summary>
    public string OwnerUserName { get; set; } = default!;

    /// <summary>
    /// Specify the title for the release.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify the year the manufacturer released the card.  Specify null, if unknown.
    /// </summary>
    public int? Year { get; set; } = default!;
  }
}
