using System.Threading.Tasks;

namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents the interface for an images provider.
  /// </summary>
  public interface IImagesProvider
  {
    /// <summary>
    /// Adds a new image and returns an image summary with the raw poster image.
    /// </summary>
    /// <param name="cardSetGuid"></param>
    /// <param name="dataUrl"></param>
    /// <param name="filename"></param>
    /// <returns></returns>
    Task<NewImageDetails> AddAsync(string cardSetGuid, string dataUrl, string filename);

    /// <summary>
    /// Returns the text associated with the original bitmap and/or auto-orients the image.
    /// </summary>
    /// <param name="id">Specify the unique identifier of the image to perform text recognition on.</param>
    /// <param name="autoOrient">Specify true, to attempt text recognition with the image rotated in all positions and automaticlly rotate the image based the best text recognition results.</param>
    /// <returns></returns>
    Task<ImageBrief> RecognizeTextAsync(int id, bool autoOrient);

    /// <summary>
    /// Returns a specific bitmap associated to an image based on a format ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="formatName">Specify the bitmap format ID or NULL to return the Raw image format.</param>
    /// <returns></returns>
    Task<ImageDetails?> GetAsync(int id, string formatName);

    /// <summary>
    /// Rotates the original bitmap assigned to an image counter-clockwise by 90 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ImageBrief> RotateLeftAsync(int id);

    /// <summary>
    /// Rotates the original bitmap assigned to an image clockwise by 90 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ImageBrief> RotateRightAsync(int id);

    /// <summary>
    /// Rotates the original bitmap assigned to an image 180 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ImageBrief> Rotate180Async(int id);

    /// <summary>
    /// Deskews the original bitmap assigned to an image.
    /// </summary>
    /// <param name="id">Specify the unique identifier of the image to deskew.</param>
    /// <param name="borderContrastPercentage">Specify the contrast percentage for border recognition.</param>
    /// <param name="autoTrim">Specify true to automatically trim the image after it is deskewed.</param>
    /// <returns></returns>
    Task<ImageBrief> DeskewAsync(int id, int borderContrastPercentage, bool autoTrim);

    /// <summary>
    /// Deletes all of the post-processed bitmaps associated to an image.
    /// </summary>
    /// <param name="id">Specify the unique identifier for the image to be restored.</param>
    /// <returns></returns>
    Task<ImageBrief> RestoreAsync(int id);

    /// <summary>
    /// Moves a card between card-sets.
    /// </summary>
    /// <param name="id">Specify the unique identifier for the image to be moved.</param>
    /// <param name="cardSetGuid">Specify the unique identifier for the card-set to move the card into.</param>
    /// <returns></returns>
    Task MoveToCardSetAsync(int id, string cardSetGuid);
  }
}
