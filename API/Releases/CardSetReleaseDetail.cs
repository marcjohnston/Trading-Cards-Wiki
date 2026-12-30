using TradingCardsWiki.Providers.CardSizes;
using TradingCardsWiki.Providers.Checklists;

namespace TradingCardsWiki.Providers.Releases
{
  /// <summary>
  /// Represents a brief summary of a card-set.
  /// </summary>
  public class CardSetReleaseDetail
  {
    /// <summary>
    /// Returns the number of actual cards in the release.  Does not represent the number of cards released by the manufacturer.
    /// </summary>
    public CardReleaseDetail[] Cards { get; set; } = default!;

    /// <summary>
    /// Returns details about the size of the cards.
    /// </summary>
    public CardSizeDetails? CardSize { get; set; } = default!;

    /// <summary>
    /// Returns details about the default image for the card-set.
    /// </summary>
    public DefaultImage? DefaultImage { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the card-set.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Returns the total number of images associated to the card-set including those not associated to a card-face.
    /// </summary>
    public int ImageCount { get; set; } = default!;

    /// <summary>
    /// Returns how the cards are numbered.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// Returns the number of cards released by the manufacturer for this card-set.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier of the card-set that this parallel card-set is based on; null, if the card-set is not a parallel card-set.
    /// </summary>
    public ParallelCardSet? ParallelOf { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}
