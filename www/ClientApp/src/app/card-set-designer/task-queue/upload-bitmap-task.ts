import { HttpClient, HttpEventType } from "@angular/common/http";
import { Promise } from 'es6-promise';
import { DataUrlConverter } from "../../modules/data-url-converter/data-url-converter.module";
import { IdeBitmapImage } from "../ide/ide-bitmap-image";
import { ImageResponse } from "./image-response";
import { NewImageRequest } from "./new-image-request";
import { Task } from "./task";

/**
 * Represents a task to upload a bitmap to the server.  This task operated on the BitmapImage object so that the bitmaps can be
 * moved as needed.
 */
export class UploadBitmapTask implements Task {
  private _originalUploadedFilename: string; // This maintains the original uploaded filename in case the upload is rejected so that the title is still correct.

  constructor(
    private _httpClient: HttpClient,
    private _bitmapImage: IdeBitmapImage,
    private _cardSetGuid: string
  ) {
    this._originalUploadedFilename = _bitmapImage.filename;
  }

  public get title(): string {
    return `${this._originalUploadedFilename}: Upload bitmap data`;
  }

  private reset() {
    // The post was rejected.  This is also typical on a 500.
    this._bitmapImage.progress = null;
    this._bitmapImage.filename = null;
    this._bitmapImage.uploadedFile = null; // We do not want to keep the uploaded file in memory.  Dump it.
    this._bitmapImage.imageId = null; // There is no image-id.
    this._bitmapImage.dataUrl = null;
  }

  public execute(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      // Convert the data into a data Url to send to the server.
      DataUrlConverter.toDataUrl(this._bitmapImage.uploadedFile).then(_dataUrl => {
        const newImageRequest: NewImageRequest = {
          dataUrl: _dataUrl,          
          filename: this._bitmapImage.filename
        };

        // Send the image to the server.
        const imagesPostSubscription = this._httpClient.post(`/api/card-sets/${this._cardSetGuid}/images`, newImageRequest, { observe: "events", reportProgress: true }).subscribe((event) => {
          if (event.type === HttpEventType.UploadProgress) {
            this._bitmapImage.progress = event.loaded / event.total * 100;
          }
          if (event.type === HttpEventType.Response) {
            this._bitmapImage.progress = null;
            this._bitmapImage.uploadedFile = null;
            const imageResponse = event.body as ImageResponse;
            this._bitmapImage.imageId = imageResponse.id; // This is the image ID.
            this._bitmapImage.dataUrl = imageResponse.dataUrl;
            //TODO: this._imageFrame.cardFace.caption.value = imageResponse.text;

            // The process is complete.  Resolve now.
            imagesPostSubscription.unsubscribe();
            resolve();
          }
        }, () => {
          // The post was rejected.  This is also typical on a 500.
          this.reset();
          reject();
        });
      }, () => {
        this.reset();
        reject();
      }).catch(() => {
        this.reset();
        reject();
      });
    })
  }

  public get causesChange(): boolean {
    return true;
  }
}
