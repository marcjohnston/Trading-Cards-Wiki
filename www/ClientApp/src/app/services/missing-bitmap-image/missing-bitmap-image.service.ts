import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { DataUrlConverter } from '../../modules/data-url-converter/data-url-converter.module';
import { SnackBarService } from '../snack-bar/snack-bar.service';

/**
  * Singleton service to client-side store the missing bitmap image.
  */
@Injectable({
  providedIn: 'root'
})
export class MissingBitmapImageService {
  public dataUrl = new BehaviorSubject<string | null>(null);
  constructor(
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService
  ) {
    this._httpClient.get('/assets/no-image.png', { responseType: 'blob' }).subscribe((_data) => {
      DataUrlConverter.toDataUrl(_data).then((urlData) => {
        this.dataUrl.next(urlData);
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }
}
