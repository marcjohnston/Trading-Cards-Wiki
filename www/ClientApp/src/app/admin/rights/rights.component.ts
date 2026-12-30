import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { GetRight } from './get-right';

@Component({
  selector: 'app-rights',
  templateUrl: './rights.component.html',
  styleUrls: ['./rights.component.scss']
})
export class RightsComponent implements OnInit, OnDestroy {
  public rights: GetRight[] = [];
  public displayedColumns: string[] = ["name", "description"];
  public selectedRight: GetRight | null = null;
  public messages: string[] = [];

  constructor(
    private _signalRService: SignalRService,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _zone: NgZone
  ) {
  }

  ngOnInit(): void {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("RightUpdated", (_getRight: GetRight) => {
        this.rights = this.rights.filter((_right: GetRight) => _right.name !== _getRight.name).concat(_getRight);
        this._snackBarService.show("Right updated.");
      });

      this._httpClient.get<GetRight[]>(`/api/rights`).toPromise().then((_rights: GetRight[]) => {
        // We need to assign the value because Angular isn't detecting the change.
        this._zone.run(() => this.rights = _rights);
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  ngOnDestroy() {
    this._signalRService.connection.off("RightUpdated");
  }

  public onRowClick(right: GetRight) {

  }
}
