import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { GetMonitor } from './get-monitor';

@Component({
  selector: 'app-monitors',
  templateUrl: './monitors.component.html',
  styleUrls: ['./monitors.component.scss']
})
export class MonitorsComponent implements OnInit, OnDestroy {
  public monitors: GetMonitor[] | null = null;
  public displayedColumns: string[] = ['connectionId', 'started', 'description'];

  constructor(
    private _httpClient: HttpClient,
    private _signalRService: SignalRService,
    private _snackBarService: SnackBarService
  ) {
  }

  ngOnInit() {
    // Start the signal-r service.  This is required for updates.
    this._signalRService.start().then(() => {
      this._signalRService.onMonitorAdded((_monitor: GetMonitor) => {
        // In order for the change detection to work properly, we need to update the value of monitors ... not add an element.
        this.monitors = this.monitors.concat(_monitor);
        this._snackBarService.show(`Monitor added.`);
      });
      this._signalRService.onMonitorRemoved((connectionId: string) => {
        this.monitors = this.monitors.filter((_monitor: GetMonitor) => _monitor.connectionId !== connectionId);
        this._snackBarService.show("Monitor removed.");
      });
      this._httpClient.get<GetMonitor[]>(`/api/monitors`).toPromise().then((_monitors: GetMonitor[]) => {
        this.monitors = _monitors;
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  ngOnDestroy() {
    this._signalRService.offMonitorAdded();
    this._signalRService.offMonitorRemoved();
  }
}
