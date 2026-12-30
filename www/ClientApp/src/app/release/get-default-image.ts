/// <summary>
/// Represents details about the default card image.
/// </summary>
export class GetDefaultImage
{
  /// <summary>
  /// Returns the unique identifier for the image to be used as the default for the card-set.
  /// </summary>
  public imageId: number;

  /// <summary>
  /// True, if the card image is in a flipped orientation in relation to the card-set; false, otherwise.
  /// </summary>
  public flippedOrientation: boolean;
}

