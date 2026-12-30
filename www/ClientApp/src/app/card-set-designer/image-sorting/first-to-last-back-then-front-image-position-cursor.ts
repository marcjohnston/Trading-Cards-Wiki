import { IdeImagePosition } from "../ide/ide-image-position";
import { IdeImagePositionCursor } from "../ide/ide-image-position-cursor";

export class FirstToLastBackThenFrontImagePositionCursor extends IdeImagePositionCursor {
  constructor(
    public cardsLength: number,
    public numberOfFrontFrames: number,
    public numberOfBackFrames: number
  ) {
    super(new IdeImagePosition(0, (numberOfBackFrames === 0), 0));
  }

  public next() {
    // Check to see if we are on the front or back face of the card.
    if (this.position.cardFaceIsFront) {
      // Yes, we are on the front face.  Check to see if we are on the last image.
      if (this.position.cardFaceImageIndex + 1 === this.numberOfFrontFrames) {
        // Yes, we are on the last image.  Check to see if there are any back face images.
        if (this.numberOfBackFrames > 0) {
          // Yes, there are back face images.  Go to the first image for the back face of the same card.
          this.position.cardFaceIsFront = false;
          this.position.cardIndex++;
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
      if (this.position.cardFaceImageIndex + 1 === this.numberOfBackFrames) {
        // Yes, we are on the last image.  Check to see if there are any front images.
        if (this.numberOfFrontFrames > 0) {
          // Yes, there are front face images.  Go to the front of this card.
          this.position.cardFaceIsFront = true;
          this.position.cardFaceImageIndex = 0;
        } else {
          // No, there are no front face images.  Go to the first image for the back of the next card.
          this.position.cardIndex++;
          this.position.cardFaceImageIndex = 0;
        }
      }
    }
  }
}
