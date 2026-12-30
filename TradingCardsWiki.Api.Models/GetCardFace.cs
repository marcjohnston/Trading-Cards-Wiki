namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents a face on a card.
  /// </summary>
  public class GetCardFace
  {
    /// <summary>
    /// The caption on the face.
    /// </summary>
    public string Caption { get; set; } = default!;

    /// <summary>
    /// The default image frame that should be used to represent the face.  Null, if no default image frame has been selected.
    /// </summary>
    public int? DefaultFrameIndex { get; set; } = default!;

    /// <summary>
    /// The unique identifier for the card-face.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// The images that represent the face.
    /// </summary>
    public GetImage[] Images { get; set; } = default!;
  }
}
