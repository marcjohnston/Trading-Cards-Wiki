import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class YearsService {
  public items: number[] = [];

  constructor() {
    const now = new Date();
    for (let i = now.getUTCFullYear(); i >= 1900; i--) {
      this.items.push(i);
    }
  }
}
