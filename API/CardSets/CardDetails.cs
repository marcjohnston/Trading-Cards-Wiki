namespace TradingCardsWiki.Providers.CardSets
{ 
  /// <summary>
  /// Represents a card in a card-set.
  /// </summary>
  public class CardDetails
  {
    /// <summary>
    /// Represents the back of the card.
    /// </summary>
    public CardFaceDetails BackFace { get; set; } = default!;

    /// <summary>
    /// True, if the card is in a flipped orientation in relation to the card-set; false, otherwise.
    /// </summary>
    public bool FlippedOrientation { get; set; } = default!;

    /// <summary>
    /// Represents the front of the card.
    /// </summary>
    public CardFaceDetails FrontFace { get; set; } = default!;

    /// <summary>
    /// The unique identifier for the card.
    /// </summary>
    public string Guid { get; set; } = default!;

    /// <summary>
    /// Any additional card notes.
    /// </summary>
    public string Notes { get; set; } = default!;

    /// <summary>
    /// The card number.
    /// </summary>
    public string Number { get; set; } = default!;

    /// <summary>
    /// The title of the card.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// True, if the title of the card is the same as the caption on the front face.
    /// </summary>
    public bool TitleIsFrontCaption { get; set; } = default!;
  }
}
