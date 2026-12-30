import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PutSetting } from '../../services/settings/put-setting';
import { SettingDataTypeEnum } from '../../services/settings/setting-data-type-enum';
import { EditSettingDialogData } from './edit-setting-dialog-data';
import { EditSettingDialogFormGroup } from './edit-setting-dialog-form-group';

@Component({
  selector: 'app-edit-setting-dialog',
  templateUrl: './edit-setting-dialog.component.html',
  styleUrls: ['./edit-setting-dialog.component.scss']
})
export class EditSettingDialogComponent implements OnInit {
  public formGroup = new EditSettingDialogFormGroup();
  public settingDataTypeEnum = SettingDataTypeEnum;
  public settingDataTypeEnumKeys: string[];

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: EditSettingDialogData,
    private _dialogRef: MatDialogRef<EditSettingDialogComponent>
  ) {
    this.settingDataTypeEnumKeys = Object.keys(this.settingDataTypeEnum).filter(_settingDataTypeEnum => isNaN(Number(_settingDataTypeEnum)));
  }

  public get buttonName(): string {
    return this._data.buttonName;
  }

  ngOnInit() {
    if (this._data.setting !== null) {
      this.formGroup.name.setValue(this._data.setting.name);
      this.formGroup.shortDescription.setValue(this._data.setting.shortDescription);
      this.formGroup.longDescription.setValue(this._data.setting.longDescription);
      this.formGroup.dataType.setValue(this._data.setting.dataType);
      this.formGroup.intValue.setValue(this._data.setting.intValue);
      this.formGroup.dateTimeValue.setValue(this._data.setting.dateTimeValue);
      this.formGroup.stringValue.setValue(this._data.setting.stringValue);
      this.formGroup.bitValue.setValue(this._data.setting.bitValue);
      this.formGroup.floatValue.setValue(this._data.setting.floatValue);
      this.formGroup.binaryValue.setValue(this._data.setting.binaryValue);
    }
  }

  onSubmit() {
    if (this.formGroup.valid) {
      const putSetting: PutSetting = {
        name: this.formGroup.name.value,
        shortDescription: this.formGroup.shortDescription.value,
        longDescription: this.formGroup.longDescription.value,
        dataType: this.formGroup.dataType.value,
        intValue: this.formGroup.dataType.value === SettingDataTypeEnum.integer ? Number(this.formGroup.intValue.value) : null,
        dateTimeValue: this.formGroup.dataType.value === SettingDataTypeEnum.dateTime ? this.formGroup.dateTimeValue.value : null,
        stringValue: this.formGroup.dataType.value === SettingDataTypeEnum.string ? this.formGroup.stringValue.value : null,
        bitValue: this.formGroup.dataType.value === SettingDataTypeEnum.bit ? this.formGroup.bitValue.value : null,
        floatValue: this.formGroup.dataType.value === SettingDataTypeEnum.float ? Number(this.formGroup.floatValue.value) : null,
        binaryValue: this.formGroup.dataType.value === SettingDataTypeEnum.binary ? this.formGroup.binaryValue.value : null
      };
      this._dialogRef.close(putSetting);
    }
  }

  onCancelClick() {
    this._dialogRef.close(null);
  }
}
