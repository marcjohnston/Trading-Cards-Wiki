import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Promise } from 'es6-promise';
import { GetCardSetDetails } from './get-card-set-details';

@Injectable({
  providedIn: 'root'
})
export class CardSetService {
  constructor(
    private _httpClient: HttpClient
  ) {
  }

}
