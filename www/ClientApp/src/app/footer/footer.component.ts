import { Component, OnDestroy, OnInit } from '@angular/core';
import { SignalRService } from '../services/signal-r/signal-r.service';

@Component({
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.scss']
})
export class FooterComponent {
  public thisYear: number;

  constructor(
    private _signalRService: SignalRService
  ) {
    const today = new Date();
    this.thisYear = today.getFullYear();
  }

  public get connectionId(): string {
    return this._signalRService.connectionId.value;
  }
}
