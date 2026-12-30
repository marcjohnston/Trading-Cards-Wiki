namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Returns checklist details for a card-set.
  /// </summary>
  public class GetCardSetReleaseDetail
  {
    /// <summary>
    /// Returns a summary of each of the cards in the card-set.
    /// </summary>
    public GetCardReleaseDetail[] Cards { get; set; } = default!;

    /// <summary>
    /// Returns the size of cards.
    /// </summary>
    public GetCardSizeDetails? CardSize { get; set; } = default!;

    /// <summary>
    /// Returns details about the default card image.
    /// </summary>
    public GetDefaultImage? DefaultImage { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the card-set.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Returns the number of images the card-set has associated to it.
    /// </summary>
    public int ImageCount { get; set; } = default!;

    /// <summary>
    /// Returns the numbering sequence for the card-set.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// Returns the total number of cards belongs to the released card-set.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier of the card-set that this parallel card-set is based on; null, if the card-set is not a parallel card-set.
    /// </summary>
    public GetParallelCardSet? ParallelOf { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
