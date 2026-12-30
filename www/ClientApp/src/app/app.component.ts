import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthenticationService } from './services/authentication/authentication.service';
import { GetSetting } from './services/settings/get-setting';
import { SiteStatusSettingEnum } from './services/settings/site-status-setting-enum';
import { SignalRService } from './services/signal-r/signal-r.service';
import { SnackBarService } from './services/snack-bar/snack-bar.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit, OnDestroy {
  public title = 'TradingCards.wiki';
  public siteStatus: SiteStatusSettingEnum;
  private _initSubscriptions: Subscription = new Subscription();

  constructor(
    private _authenticationService: AuthenticationService,
    private _httpClient: HttpClient,
    private _zone: NgZone,
    private _snackBarService: SnackBarService,
    private _signalRService: SignalRService,
    private _router: Router
  ) {
  }

  checkStatus() {
    if (this.siteStatus !== SiteStatusSettingEnum.public) {
      this._router.navigateByUrl(`/maintenance-mode`);
    }
  }

  private signalRConnectionUpdated() {
    this._signalRService.connection.on("SettingUpdated", (setting: GetSetting) => {
      this._zone.run(() => {
        this.siteStatus = setting.intValue;
        this.checkStatus();
      });
    });

    this._httpClient.get<SiteStatusSettingEnum>(`/api/status`).toPromise().then((_siteStatus: SiteStatusSettingEnum) => {
      // We need to assign the value because Angular isn't detecting the change.
      this._zone.run(() => {
        this.siteStatus = _siteStatus;
        this.checkStatus();
      });
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  ngOnInit() {
    this._authenticationService.renewAuthentication()
    this._signalRService.start();
    this._initSubscriptions.add(this._signalRService.connectionId.subscribe(() => this.signalRConnectionUpdated()));
  }

  ngOnDestroy() {
    this._signalRService.connection.off("SettingUpdated");
  }
}
