namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the properties to be supplied for new images added to a card-set.
  /// </summary>
  public class PostImage
  {
    /// <summary>
    /// Specify the data-url of the image.  The image must be in .jpg or .png format.
    /// </summary>
    public string DataUrl { get; set; } = default!;

    /// <summary>
    /// Specify the filename for the image.  The filename must be 255 characters or less and include an appropriate 
    /// image extension.
    /// </summary>
    public string Filename { get; set; } = default!;
  }
}
