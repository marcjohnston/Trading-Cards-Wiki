namespace TradingCardsWiki.Providers.CardSets
{
  /// <summary>
  /// Represents a face on a card when updating or creating a card-set.
  /// </summary>
  public class UpdateCardFace
  {
    /// <summary>
    /// Specify the caption on the face.
    /// </summary>
    public string Caption { get; set; } = default!;

    /// <summary>
    /// Specify the default image frame to represent the card-face.
    /// </summary>
    public int? DefaultFrameIndex { get; set; } = default!;

    /// <summary>
    /// Specify the images that represent the card-face.
    /// </summary>
    public UpdateImage?[] Images { get; set; } = default!;
  }
}
