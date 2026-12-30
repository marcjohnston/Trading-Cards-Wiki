import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class DaysService {
  public items: number[] = [];

  constructor() {
    for (let i = 1; i <= 31; i++) {
      this.items.push(i);
    }
  }
}
