import { HttpErrorResponse, HttpClient } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { GetSetting } from '../services/settings/get-setting';
import { SiteStatusSettingEnum } from '../services/settings/site-status-setting-enum';
import { SignalRService } from '../services/signal-r/signal-r.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-maintenance-mode',
  templateUrl: './maintenance-mode.component.html',
  styleUrls: ['./maintenance-mode.component.scss']
})
export class MaintenanceModeComponent implements OnInit, OnDestroy {
  public siteStatus: SiteStatusSettingEnum;
  private _initSubscriptions: Subscription = new Subscription();

  constructor(
    private _httpClient: HttpClient,
    private _zone: NgZone,
    private _snackBarService: SnackBarService,
    private _signalRService: SignalRService
  ) { }

  private signalRConnectionUpdated() {
    this._signalRService.connection.on("SettingUpdated", (setting: GetSetting) => {
      this._zone.run(() => {
        if (setting.name == "SiteStatus") {
          this.siteStatus = setting.intValue;
        }
      });
    });

    this._httpClient.get<SiteStatusSettingEnum>(`/api/status`).toPromise().then((_siteStatus: SiteStatusSettingEnum) => {
      // We need to assign the value because Angular isn't detecting the change.
      this._zone.run(() => {
        this.siteStatus = _siteStatus;
      });
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  ngOnInit(): void {
    // The leaf page being loaded should start the signal-r connection.
    this._initSubscriptions.add(this._signalRService.connectionId.subscribe(() => this.signalRConnectionUpdated()));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
    this._signalRService.connection.off("SettingUpdated");
  }
}
