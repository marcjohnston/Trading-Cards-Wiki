import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BitmapFormatIdEnum } from './bitmap-format-id-enum';
import { MoveImageRequest } from './move-image-request';

@Injectable({
  providedIn: 'root'
})
export class ImageService {
  constructor(
    private _httpClient: HttpClient
  ) {
  }

  public moveToCardSet(id: number, cardSetId: number): Promise<void> {
    const moveImageRequest: MoveImageRequest = {
      CardSetId: cardSetId
    }
    return this._httpClient.put<void>(`/api/images/${id}`, moveImageRequest).toPromise();
  }

  public rotateImageLeft(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/rotate-ccw`, null).toPromise();
  }  

  public rotateImageRight(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/rotate-cw`, null).toPromise();
  }  

  public rotateImage180(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/rotate-180`, null).toPromise();
  }

  public recognizeText(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/recognize-text`, { responseType: 'blob' as 'json' }).toPromise();
  }

  public autoOrient(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/auto-orient`, null).toPromise();
  }

  public restore(id: number): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/restore`, null).toPromise();
  }
  
  public deskew(id: number, borderContrastPercentage: number, autoTrim: boolean): Promise<void> {
    return this._httpClient.patch<void>(`/api/images/${id}/deskew?borderContrastPercentage=${borderContrastPercentage}&autoTrim=${autoTrim}`, null).toPromise();
  }

  public get(imageId: number, bitmapFormatId: BitmapFormatIdEnum): Promise<Blob> {
    return this._httpClient.get(`/api/images/${imageId}/formats/${bitmapFormatId}`, { responseType: 'blob' }).toPromise();
  }

  public getDetails(imageId: number, bitmapFormatId: BitmapFormatIdEnum): Promise<Blob> {
    return this._httpClient.get(`/api/images/${imageId}/formats/${bitmapFormatId}/details`, { responseType: 'blob' }).toPromise();
  }
}
