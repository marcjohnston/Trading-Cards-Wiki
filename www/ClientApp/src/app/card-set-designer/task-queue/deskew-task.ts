import { Promise } from 'es6-promise';
import { ImageService } from "../../services/rest/image/image-service";
import { IdeBitmapImage } from "../ide/ide-bitmap-image";
import { Task } from "./task";

/**
 * Represents a task that deskews the image.
 */
export class DeskewTask implements Task {
  constructor(
    private _imageService: ImageService,
    private _bitmapImage: IdeBitmapImage,
    private _borderContrastPercentage: number,
    private _autoTrim: boolean
  ) {
  }

  public get title(): string {
    return `${this._bitmapImage.filename}: Deskew`;
  }

  public execute(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      this._imageService.deskew(this._bitmapImage.imageId, this._borderContrastPercentage, this._autoTrim).then(() => {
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
