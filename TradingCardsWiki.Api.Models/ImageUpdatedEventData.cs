namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the details of an image updated event.
  /// </summary>
  public class ImageUpdatedEventData : IEventData
  {
    /// <summary>
    /// Returns the unique identifier of the card-set that the updated image belongs to.
    /// </summary>
    public string CardSetGuid { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the image that was updated.
    /// </summary>
    public int ImageId { get; set; } = default!;
  }
}
