import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';

@Component({
  selector: 'app-sessions',
  templateUrl: './sessions.component.html',
  styleUrls: ['./sessions.component.scss']
})
export class SessionsComponent implements OnInit, OnDestroy {
  public displayedColumns: string[] = ['sessionId'];
  public sessionIds: string[] | null = null;

  constructor(
    private _signalRService: SignalRService,
    private _snackBarService: SnackBarService,
    private _router: Router,
    private _httpClient: HttpClient,
    private _zone: NgZone
  ) {
  }

  ngOnDestroy() {
    this._signalRService.offSessionAdded();
    this._signalRService.offSessionRemoved();
  }

  ngOnInit() {
    // Start the signal-r service.  This is required for updates.
    this._signalRService.start().then(() => {
      // Attach to the signal-r-message-hub for updates.
      this._signalRService.onSessionAdded((_sessionId: string) => {
        // This is a change event where session Ids are added.
        this.sessionIds = this.sessionIds.concat(_sessionId); // Angular change detection requires that the variable is reassigned.
        this._snackBarService.show(`${_sessionId} added.`);
      });
      this._signalRService.onSessionRemoved((_sessionId: string) => {
        // This is a change event where session Ids are removed.
        this.sessionIds = this.sessionIds.filter((_filterSessionId: string) => _filterSessionId !== _sessionId);
        this._snackBarService.show(`${_sessionId} removed.`);
      });

      // Send request to get active sessions.
      this._httpClient.get<string[]>(`/api/sessions`).toPromise().then((sessionIds: string[]) => {
        // Send message to the consumer with the data.
        this._zone.run(() => { this.sessionIds = sessionIds });
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
        this._router.navigateByUrl(`/dashboard`);
      });
    }, () => {
      // The signal-r service rejected or faulted.
      this._router.navigateByUrl(`/dashboard`);
    });
  }
}
