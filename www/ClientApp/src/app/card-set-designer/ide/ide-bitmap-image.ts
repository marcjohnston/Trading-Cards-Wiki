/**
 * Represents a bitmap image associated to an image frame.  Bitmap images are isolated from image frames so that they can be sorted
 * by simply changing a pointer instead of moving the entire contents of a bitmap and its associated properties.
 *
 * The object name was not simplified to simply "Bitmap" because it conflicts with the native bitmap object.
 * 
 * A bitmap image is created when the user drops an image.  The design of this object lends to an asychronous process that allows
 * the user to continue working on the card-set when a large number of images are dropped onto the card-set.  This design involves
 * several steps:
 *
 * Step 1 - The user drops one or more images onto image frame objects or the card-set.  If dropped onto the card-set, a process
 *          that sequences the dropped images onto image frames is used.
 * Step 2 - A bitmap image object is then created and associated to the image-frame object.  The filename property is also set
 *          immediately so that the user can see the filename immediately.
 * Step 3 - The progress property of the bitmap image is set to 0 to indicate that none of the asychronous processing has been started.
 * Step 4 - The dropped image data is stored in the uploadedFile property.  This initial step is fairly quick as all dropped data
 *          is stored with minimal CPU work.
 * Step 5 - A sync action is added to the sync-queue to asychronously handle each dropped image.  The length of the sync queue is
 *          rendered to the user.
 * Step 6 - The sync-queue processes bitmap images one at a time.  This synchronization limits the CPU usage and network bandwidth so that
 *          the user is able to continue working on the card-set at the same time.
 * Step 7 - When the sync-queue processes a bitmap image, the uploaded file contents are first converted into a dataUrl  This conversion
 *          is fairly CPU intensive.
 * Step 8 - Once the dataUrl data is available, it is packaged into a new image request that is sent to the server.  Since the raw
 *          image data is fairly large, it is not rendered.  During the upload process, progress reports are returned by the HTTP client
 *          and the progress property is updated accordingly.
 * Step 9 - Once the upload is complete and server returns the new image details, a scaled down version of the image is also provided.
 *          This scaled down image dataUrl is then stored in the dataUrl property and the uploadedFile property is erased.  This erasure
 *          helps to limit the amount of memory consumed by the browser.  The progress property is then set to null, to indicate that the
 *          upload is complete.  The new image GUID is also stored in the imageId property.
 * Step 10 -         
 */
export class IdeBitmapImage {
  /** The image data in dataUrl format.  It may be null, if the image data hasn't been loaded yet. */
  public dataUrl: string | null = null;

  /** Represents the OCR text. */
  public text: string | null = null;

  public progress: number | null = null;

  public isSelected = false; // True, when the bitmap is selected for cut and paste.

  // This is the dropped file details.  The data has not been converted into a dataUrl yet.
  // Once the data is converted to a dataUrl it is sent to the server.
  // This property is then set to null, once the image is returned from the server.
  // The returned image data is stored in the dataUrl property.
  public uploadedFile: File | null;

  constructor(
    public filename: string,
    public imageId: number | null = null
  ) {
  }
}
