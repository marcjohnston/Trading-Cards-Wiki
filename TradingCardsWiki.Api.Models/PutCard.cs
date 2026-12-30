namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents a card in a card-set when updating or creating a card-set.
  /// </summary>
  public class PutCard
  {
    /// <summary>
    /// Specify the back face of the card.
    /// </summary>
    public PutCardFace BackFace { get; set; } = default!;

    /// <summary>
    /// Specify true, if the card is in a flipped orientation in relation to the card-set.
    /// </summary>
    public bool FlippedOrientation { get; set; } = default!;

    /// <summary>
    /// Specify the front face of the card.
    /// </summary>
    public PutCardFace FrontFace { get; set; } = default!;

    /// <summary>
    /// Specify the unique identifier of the original card for modifications; otherwise, specify null for a new card.
    /// </summary>
    public string? Guid { get; set; } = default!;

    /// <summary>
    /// Specify any additional card notes.
    /// </summary>
    public string Notes { get; set; } = default!;

    /// <summary>
    /// Specify the card number.
    /// </summary>
    public string Number { get; set; } = default!;

    /// <summary>
    /// Specify the title of the card.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// Specify true, if the title of the card is the same as the caption on the front face.
    /// </summary>
    public bool TitleIsFrontCaption { get; set; } = default!;
  }
}
