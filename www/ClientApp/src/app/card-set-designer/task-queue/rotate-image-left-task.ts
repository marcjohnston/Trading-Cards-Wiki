import { Promise } from 'es6-promise';
import { ImageService } from "../../services/rest/image/image-service";
import { IdeBitmapImage } from "../ide/ide-bitmap-image";
import { Task } from "./task";

export class RotateImageLeftTask implements Task {
  constructor(
    private _imageService: ImageService,
    private _bitmapImage: IdeBitmapImage
  ) {
  }

  public get title(): string {
    return `${this._bitmapImage.filename}: Rotate bitmap 90 degrees counter clockwse`;
  }

  execute(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      this._imageService.rotateImageLeft(this._bitmapImage.imageId).then(() => {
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
