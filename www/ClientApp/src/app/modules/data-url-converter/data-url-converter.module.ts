import { Promise } from 'es6-promise';
import { FileReaderEventTarget } from './file-reader-event-target';

export class DataUrlConverter {
  public static toDataUrl(dataBlob: Blob): Promise<string> {
    return new Promise((resolve) => {
      const fileReader = new FileReader();
      fileReader.onload = function (customFileReaderEvent) {
        const customFileReaderEventTarget: FileReaderEventTarget = customFileReaderEvent.target as FileReaderEventTarget;
        resolve(customFileReaderEventTarget.result);
      };
      fileReader.readAsDataURL(dataBlob);
    });
  }

  public static toHtmlImageElement(dataUrl: string): Promise<HTMLImageElement> {
    return new Promise((resolve) => {
      const canvas: HTMLCanvasElement = document.createElement('canvas');
      const drawingContext = canvas.getContext('2d');
      if (drawingContext === null) {
        throw new Error("Unable to obtain 2d context.")
      }
      const image = new Image();
      image.onload = function () {
        canvas.width = image.height;
        canvas.height = image.width;
        drawingContext.drawImage(image, -image.width / 2, -image.height / 2);
        drawingContext.fillRect(10, 10, 200, 200);
        resolve(image);
      };
      image.src = dataUrl;
    });
  }
}
