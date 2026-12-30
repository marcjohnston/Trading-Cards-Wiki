import { HttpClient } from '@angular/common/http';
import { Promise } from 'es6-promise';
import { FileReaderEventTarget } from "../../modules/data-url-converter/file-reader-event-target";
import { BitmapFormatIdEnum } from "../../services/rest/image/bitmap-format-id-enum";
import { GetImageDetailsResponse } from '../../services/rest/image/get-image-details-response';
import { ImageService } from "../../services/rest/image/image-service";
import { IdeBitmapImage } from "../ide/ide-bitmap-image";
import { Task } from "./task";

/**
 * Represents a task that retrieves a bitmap from the server for rendering.
 */
export class LoadBitmapTask implements Task {
  constructor(
    private _httpClient: HttpClient,
    private _bitmapImage: IdeBitmapImage
  ) {
  }

  public get title(): string {
    return `${this._bitmapImage.filename}: Load bitmap`;
  }

  public execute(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      this._httpClient.get(`/api/images/${this._bitmapImage.imageId}/formats/Poster/details`, { responseType: 'blob' }).toPromise().then((_data) => {
        // Convert the image data into a data URL.
        const r = new FileReader();
        const image = this._bitmapImage;
        r.onload = function (customFileReaderEvent) {
          const customFileReaderEventTarget: FileReaderEventTarget = customFileReaderEvent.target as FileReaderEventTarget;
          const getImageDetailsResponse: GetImageDetailsResponse = JSON.parse(customFileReaderEventTarget.result);
          image.text = getImageDetailsResponse.text;
          image.dataUrl = getImageDetailsResponse.dataUrl;
          resolve();
        };
        r.readAsBinaryString(_data);
      }, () => {
          reject();
      });
    });
  }

  public get causesChange(): boolean {
    return false;
  }
}
