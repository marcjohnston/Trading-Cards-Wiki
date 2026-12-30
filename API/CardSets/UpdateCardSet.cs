namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Specifies the details to apply to a card-set.
  /// </summary>
  public class UpdateCardSet
  {
    /// <summary>
    /// Specify the unique identifier of the card-set to update.  
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Specify true, if the card-set is auto-numbered; false, for a manual numbering.
    /// </summary>
    public bool AutoNumber { get; set; } = default!;

    /// <summary>
    /// Specify the format for the auto-numbering.  Only applies when the AutoNumber property is true.
    /// </summary>
    public string AutoNumberFormat { get; set; } = default!;

    /// <summary>
    /// Specify the details of each card in the card-set.
    /// </summary>
    public UpdateCard[] Cards { get; set; } = default!;

    /// <summary>
    /// Specify the unique identifier for the applicable card-size for the card-set.
    /// </summary>
    public int? CardSizeId { get; set; } = default!;

    /// <summary>
    /// Specify the index of the card to be used as the default card.
    /// </summary>
    public int? DefaultCardIndex { get; set; } = default!;

    /// <summary>
    /// Specify the color in hexadecimal format for the edge of the cards.
    /// </summary>
    public string EdgeColor { get; set; } = default!;

    /// <summary>
    /// Specify the numbering range of the cards.
    /// </summary>
    public string Numbering { get; set; } = default!;

    /// <summary>
    /// Specify the number of images on the back face of each card.  
    /// A value of 0 means the back of the card is pure white.
    /// A value of 1 is typical for most card-sets.
    /// Use a value greater than 1 for lenticular back faces of the card.
    /// </summary>
    public int NumberOfBackFrames { get; set; } = default!;

    /// <summary>
    /// Specify the number of cards released by the manufacturer for the card-set.
    /// </summary>
    public int? NumberOfCards { get; set; } = default!;

    /// <summary>
    /// Specify the number of images on the front face of each card.  
    /// A value of 0 means the front of the card is pure white.
    /// A value of 1 is typical for most card-sets.
    /// Use a value greater than 1 for lenticular front faces of the card.
    /// </summary>
    public int NumberOfFrontFrames { get; set; } = default!;

    /// <summary>
    /// Specify any orphaned images to remain with the card-set.
    /// </summary>
    public UpdateImage[] OrphanedImages { get; set; } = default!;

    /// <summary>
    /// Specify how the card images should be sorted when designing the card-set.
    /// </summary>
    public SortOrderEnum SortOrder { get; set; } = default!;

    /// <summary>
    /// Specify the thickness (in points) for the cards.
    /// </summary>
    public int ThicknessInPoints { get; set; } = default!;

    /// <summary>
    /// Specify the title of the card-set.
    /// </summary>
    public string Title { get; set; } = default!;
  }
}

