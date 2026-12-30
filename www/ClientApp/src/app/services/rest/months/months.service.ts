import { Injectable } from '@angular/core';
import { Month } from './month';

@Injectable({
  providedIn: 'root'
})
export class MonthsService {
  public items: Month[] = [];

  constructor() {
    this.items.push({ name: "January", abbr: "Jan", id: 1 });
    this.items.push({ name: "February", abbr: "Feb", id: 2 });
    this.items.push({ name: "March", abbr: "Mar", id: 3 });
    this.items.push({ name: "April", abbr: "Apr", id: 4 });
    this.items.push({ name: "May", abbr: "May", id: 5 });
    this.items.push({ name: "June", abbr: "Jun", id: 6 });
    this.items.push({ name: "July", abbr: "July", id: 7 });
    this.items.push({ name: "August", abbr: "Aug", id: 8 });
    this.items.push({ name: "September", abbr: "Sep", id: 9 });
    this.items.push({ name: "October", abbr: "Oct", id: 10 });
    this.items.push({ name: "November", abbr: "Nov", id: 11 });
    this.items.push({ name: "December", abbr: "Dec", id: 12 });
  }
}
