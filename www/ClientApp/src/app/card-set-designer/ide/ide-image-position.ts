/**
 * Represents a pointer to an image-frame in a card-set.  This object maintains state.
 */
export class IdeImagePosition {
  /**
   * Creates a new image-position.
   * @param cardSetOrImageFrame - Specify a card-set to initialize the imagePosition at the first image-frame in the card-set.  Specify
   * an image-frame to initialize the imagePosition on a specific image-frame.
   */
  constructor(
    public cardIndex = 0,
    public cardFaceIsFront = true,
    public cardFaceImageIndex = 0,
  ) {
  }

  public toString(): string {
    return `${this.cardIndex.toString()},${this.cardFaceIsFront ? '1' : '0'},${this.cardFaceImageIndex.toString()}`;
  }
}
