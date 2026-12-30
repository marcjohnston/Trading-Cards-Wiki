import { IdeImagePosition } from '../ide/ide-image-position';
import { IdeImagePositionCursor } from '../ide/ide-image-position-cursor';

export class FirstToLastFrontThenBackImagePositionCursor extends IdeImagePositionCursor {
  constructor(
    public cardsLength: number,
    public numberOfFrontFrames: number,
    public numberOfBackFrames: number,
    cardIndex?: number,
    cardFaceIsFront?: boolean,
    imageFrameIndex?: number
  ) {
    super(new IdeImagePosition(cardIndex === undefined ? 0 : cardIndex, cardFaceIsFront === undefined ? (numberOfFrontFrames > 0) : cardFaceIsFront, imageFrameIndex === undefined ? 0 : imageFrameIndex));
  }

  /**
   * Returns the previous image position in a first-to-last, front-then-back sequence.
   */
  public previous() {
    // Check to see if we are on the first image.
    if (this.position.cardFaceImageIndex === 0) {
      // Yes, we are on the first image.  Check to see if we were on the front face.
      if (this.position.cardFaceIsFront) {
        // Yes, we are on the front face.  Check to see if there are any back face images.
        if (this.numberOfBackFrames > 0) {
          // Yes, there are back face images.  Go to the last image for the back face of the previous card.
          this.position.cardIndex--;
          this.position.cardFaceIsFront = false;
          this.position.cardFaceImageIndex = this.numberOfBackFrames - 1;
        } else {
          // No, there are no back face images.  Go to the last image for the front of the previous card.
          this.position.cardIndex--;
          this.position.cardFaceIsFront = true;
          this.position.cardFaceImageIndex = this.numberOfFrontFrames - 1;
        };
      } else {
        // No, we are on the back face.  Check to see if there are any front images.
        if (this.numberOfFrontFrames > 0) {
          // Yes, there are front face images.  Go to the last image for the front of the this card.
          this.position.cardFaceIsFront = true;
          this.position.cardFaceImageIndex = this.numberOfFrontFrames - 1;
        } else {
          // No, there are no front face images.  Go to the last image for the back of the previous card.
          this.position.cardIndex--;
          this.position.cardFaceIsFront = false;
          this.position.cardFaceImageIndex = this.numberOfBackFrames - 1;
        }
      }
    }
  }

  /**
   * Moves the position to the next image in this sequence.
   */
  public next() {
    // Check to see if we are on the front or back face of the card.
    if (this.position.cardFaceIsFront) {
      // Yes, we are on the front face.  Check to see if we are on the last image.
      if (this.position.cardFaceImageIndex === this.numberOfFrontFrames - 1) {
        // Yes, we are on the last image.  Check to see if there are any back face images.
        if (this.numberOfBackFrames > 0) {
          // Yes, there are back face images.  Go to the first image for the back face of the same card.
          this.position.cardFaceIsFront = false;
          this.position.cardFaceImageIndex = 0;
        } else {
          // No, there are no back-face images.  Go to the first image for the front of the next card.
          this.position.cardIndex++;
          this.position.cardFaceIsFront = true;
          this.position.cardFaceImageIndex = 0;
        }
      }
    } else {
      // No, we are on the back face.  Check to see if we are on the last image.
      if (this.position.cardFaceImageIndex === this.numberOfBackFrames - 1) {
        // Yes, we are on the last image.  Check to see if there are any front images.
        if (this.numberOfFrontFrames > 0) {
          // Yes, there are front face images.  Go to the first image for the front of the next card.
          this.position.cardIndex++;
          this.position.cardFaceIsFront = true;
          this.position.cardFaceImageIndex = 0;
        } else {
          // No, there are no front face images.  Go to the first image for the back of the next card.
          this.position.cardIndex++;
          this.position.cardFaceIsFront = false;
          this.position.cardFaceImageIndex = 0;
        }
      }
    }
  }
}
