import { IdeImagePosition } from "./ide-image-position";

/**
 * Represents an object that implements a cursor for image-position.  An image-position-cursor is used for image-sorting.
 */
export abstract class IdeImagePositionCursor {
  constructor(
    public position: IdeImagePosition
  ) {
  }

  /**
   * Moves the position to the next image in this sequence.
   */
  public abstract next();
}
