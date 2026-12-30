import { IdeBitmapImage } from "./ide-bitmap-image";

/**
 * Represents a single frame index in a card-face image.
 *
 * This object is most useful to simplify the access into the array of image-frames for a card-face.  If this object was
 * merged into the card-face object, then all of these methods would need to have an index number as a parameter to indicate
 * which frame to operate on.
 *
 * Also, since the bitmapImage property will always exist and is one-to-one with the image-frame--it is easy to think that
 * the bitmap-image can be merged into this image-frame but keeping the object separate makes the image-manipulation coding
 * much simplier because the pointers are often moved for image-sorting and detemining whether or not there is an image attached
 * since a bitmap-image has multiple properties.
 */
export class IdeImageFrame {
  /**
   * @param bitmapImage A reference to the bitmap image or null, if there is no bitmap currently loaded.
   */
  constructor(
    /** The actual bitmap image. */
    public bitmapImage: IdeBitmapImage | null
  ) {
  }
}

