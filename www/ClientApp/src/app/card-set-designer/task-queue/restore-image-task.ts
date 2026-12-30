import { Promise } from 'es6-promise';
import { ImageService } from "../../services/rest/image/image-service";
import { IdeBitmapImage } from "../ide/ide-bitmap-image";
import { Task } from "./task";

/**
 * Represents a task that restores the image back to pre-post-processing.
 */
export class RestoreImageTask implements Task {
  constructor(
    private _imageService: ImageService,
    private _bitmapImage: IdeBitmapImage
  ) {
  }

  public get title(): string {
    return `${this._bitmapImage.filename}: Restore`;
  }

  public execute(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      this._imageService.restore(this._bitmapImage.imageId).then(() => {
        resolve();
      }, () => {
        reject();
      });
    });
  }

  public get causesChange(): boolean {
    return true;
  }
}
