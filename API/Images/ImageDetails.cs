namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents an image.
  /// </summary>
  public class ImageDetails
  {
    /// <summary>
    /// Returns the content-type of the image.  This is typically the file extension.
    /// </summary>
    public string ContentType { get; set; } = default!;

    /// <summary>
    /// Returns the binary image data.
    /// </summary>
    public byte[] Data { get; set; } = default!;

    /// <summary>
    /// Returns the name of the image file.
    /// </summary>
    public string Filename { get; set; } = default!;

    /// <summary>
    /// Returns the unique identifier for the image.
    /// </summary>
    public int Id { get; set; } = default!;

    /// <summary>
    /// Returns any text recognized from a previous OCR process.
    /// </summary>
    public string? Text { get; set; } = default!;
  }
}
