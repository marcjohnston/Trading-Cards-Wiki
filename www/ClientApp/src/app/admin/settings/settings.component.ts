import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnInit, OnDestroy } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { GetSetting } from '../../services/settings/get-setting';
import { PutSetting } from '../../services/settings/put-setting';
import { SettingDataTypeEnum } from '../../services/settings/setting-data-type-enum';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { EditSettingDialogData } from '../edit-setting-dialog/edit-setting-dialog-data';
import { EditSettingDialogComponent } from '../edit-setting-dialog/edit-setting-dialog.component';

@Component({
  selector: 'app-settings',
  templateUrl: './settings.component.html',
  styleUrls: ['./settings.component.scss']
})
export class SettingsComponent implements OnInit, OnDestroy {
  public settings: GetSetting[] = [];
  public displayedColumns: string[] = ['name', 'shortDescription', 'longDescription', 'dataType', 'value'];
  public selectedSetting: GetSetting | null = null;
  public messages: string[] = [];
  public settingDataTypeEnum = SettingDataTypeEnum;

  constructor(
    private _signalRService: SignalRService,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _editSettingDialog: MatDialog,
    private _selectSettingsDialog: MatDialog,
    private _selectRightsDialog: MatDialog,
    private _zone: NgZone
  ) {
  }

  ngOnDestroy() {
    this._signalRService.connection.off("SettingRemoved");
    this._signalRService.connection.off("SettingAdded");
    this._signalRService.connection.off("SettingUpdated");
  }

  ngOnInit() {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("SettingAdded", (setting: GetSetting) => {
        this._zone.run(() => {
          this.addSetting(setting);
          this._snackBarService.show("Setting added.");
        });
      });

      this._signalRService.connection.on("SettingDeleted", (settingName: string) => {
        this._zone.run(() => {
          this.deleteSetting(settingName);
          this._snackBarService.show("Setting deleted.");
        });
      });

      this._signalRService.connection.on("SettingUpdated", (setting: GetSetting) => {
        this._zone.run(() => {
          this.updateSetting(setting);
          this._snackBarService.show("Setting updated.");
        });
      });

      this._httpClient.get<GetSetting[]>(`/api/settings`).toPromise().then((_settings: GetSetting[]) => {
        // We need to assign the value because Angular isn't detecting the change.
        this._zone.run(() => this.settings = _settings);
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  public onRowClick(setting: GetSetting) {
    if (this.selectedSetting === setting) {
      this.selectedSetting = null;
    } else {
      this.selectedSetting = setting;
    }
  }

  public onEditClick() {
    if (this.selectedSetting !== null) {
      const editSettingDialogData: EditSettingDialogData = {
        setting: this.selectedSetting,
        buttonName: "Update"
      };
      const matDialogRef: MatDialogRef<EditSettingDialogComponent> = this._editSettingDialog.open(EditSettingDialogComponent, {
        height: '450px',
        width: '700px',
        data: editSettingDialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((putSetting: PutSetting) => {
        dialogSubscription.unsubscribe();

        if (putSetting !== null) {
          this._httpClient.put<GetSetting>(`/api/settings/${this.selectedSetting.name}`, putSetting).toPromise().then((_setting: GetSetting) => {
            this.addSetting(_setting);
          }, (_errorResponse: HttpErrorResponse) => {
            this._snackBarService.showError(_errorResponse);
          });
        }
      }));
    }
  }

  private addSetting(setting: GetSetting) {
    this.deleteSetting(setting.name);
    this.settings = this.settings.concat(setting);
  }

  private deleteSetting(settingName: string) {
    this.settings = this.settings.filter((_setting: GetSetting) => _setting.name !== settingName);
  }

  private updateSetting(setting: GetSetting) {
    this.addSetting(setting);
  }

  public dataTypeName(dataTypeValue: number): string {
    return SettingDataTypeEnum[dataTypeValue];
  }
}

