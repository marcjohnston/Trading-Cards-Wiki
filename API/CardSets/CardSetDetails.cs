using TradingCardsWiki.Providers.CardSizes;

namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents a detailed card-set.
  /// </summary>
  public class CardSetDetails
  {
    /// <summary>
    /// Returns true, if the card-set is automatically numbered; false, otherwise.
    /// </summary>
    public bool AutoNumber { get; set; } = default!;

    /// <summary>
    /// Returns the format for automatically numbering the card.  This property is not used when AutoNumber is false.
    /// </summary>
    public string AutoNumberFormat { get; set; } = default!;

    /// <summary>
    /// Returns each card in the card-set.
    /// </summary>
    public CardDetails[] Cards { get; set; } = default!;

    /// <summary>
    /// Returns the default card to use to represent the entire card-set.
    /// </summary>
    public int? DefaultCardIndex { get; set; } = default!;

    /// <summary>
    /// Returns the color in hexadecimal format (e.g. #FFFFFF).
    /// </summary>
    public string EdgeColor { get; set; } = default!;

    /// <summary>
    /// Returns a string that represents how the cards are numbered.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// Returns the number of faces the back of the card has.  This number can be zero, if the back of the card is plain white.
    /// Most card-sets will have one back face that represents a single image showing the back of the card.
    /// Card-sets that have lenticular back-face printing will have a number higher than one.
    /// </summary>
    public int NumberOfBackFrames { get; set; } = default!;

    /// <summary>
    /// Returns the number of cards in the card-set as released by the manufacturer.  Does not indicate the number of cards returned
    /// in the card-set which may be higher or lower than this property.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// Returns the number of faces the front of the card has.  This number can be zero, if the front of the card is plain white.
    /// Most card-sets will have one front face that represents a single image showing the front of the card.
    /// Card-sets that have lenticular front-face printing will have a number higher than one.
    /// </summary>
    public int NumberOfFrontFrames { get; set; } = default!;

    /// <summary>
    /// Returns the ID of the release that the card-set belongs to.
    /// </summary>
    public int ReleaseId { get; set; } = default!;

    /// <summary>
    /// Returns all of the orphaned images that are still assigned to the card-set, but not assigned to cards.
    /// </summary>
    public ImageSummary[] OrphanedImages { get; set; } = default!;

    /// <summary>
    /// Returns the title of the release that the card-set belongs to.
    /// </summary>
    public string ReleaseTitle { get; set; } = default!;

    /// <summary>
    /// Returns the year the manufacturer released the cards.
    /// </summary>
    public int? ReleaseYear { get; set; } = default!;

    /// <summary>
    /// Returns the title of the primary genre the card-set is associated with.
    /// </summary>
    public string ReleasePrimaryGenreTitle { get; set; } = default!;

    /// <summary>
    /// Returns the username of the owner for the parent release.
    /// </summary>
    public string ReleaseOwnerUserName { get; set; } = default!;

    /// <summary>
    /// Returns the default size of the card-set.
    /// </summary>
    public CardSizeDetails? Size { get; set; } = default!;

    /// <summary>
    /// Returns the default sort order of the cards.
    /// </summary>
    public SortOrderEnum SortOrder { get; set; } = default!;

    /// <summary>
    /// Returns the thickness of each card in the card-set.
    /// </summary>
    public int ThicknessInPoints { get; set; } = default!;

    /// <summary>
    /// Returns the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}

