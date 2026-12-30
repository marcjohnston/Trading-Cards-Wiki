import { IdeImagePosition } from "../ide/ide-image-position";
import { IdeImagePositionCursor } from "../ide/ide-image-position-cursor";

export class FrontsThenBacksLastToFirstImagePositionCursor extends IdeImagePositionCursor {
  constructor(
    public cardsLength: number,
    public numberOfFrontFrames: number,
    public numberOfBackFrames: number
  ) {
    super(new IdeImagePosition(cardsLength - 1, (numberOfFrontFrames > 0), 0));
  }

  public next() {
    if (this.position.cardFaceIsFront) {
      // This is the front of the card.
      if (this.position.cardFaceImageIndex + 1 >= this.numberOfFrontFrames) {
        if (this.position.cardIndex === 0) {
          // Go to the back of the last card.
          this.position.cardIndex = this.cardsLength - 1;
          this.position.cardFaceIsFront = false;
          this.position.cardFaceImageIndex = 0;
        } else {
          // Go to the front of the next card.
          this.position.cardIndex--;
          this.position.cardFaceImageIndex = 0;
        }
      } else {
        // Go to the next image frame for the same card.
        this.position.cardFaceImageIndex++;
      }
    } else {
      // This is the back of the card.
      if (this.position.cardFaceImageIndex + 1 >= this.numberOfBackFrames) {
        // Go to the back of the next card.
        this.position.cardIndex--;
        this.position.cardFaceImageIndex = 0;
      } else {
        // Go to the next image frame for the same card.
        this.position.cardFaceImageIndex++;
      }
    }
  }
}
