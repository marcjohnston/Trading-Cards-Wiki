import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PutManufacturer } from '../manufacturers/put-manufacturer';
import { EditManufacturerDialogData } from './edit-manufacturer-dialog-data';
import { EditManufacturerDialogFormGroup } from './edit-manufacturer-dialog-form-group';

@Component({
  selector: 'app-edit-manufacturer-dialog',
  templateUrl: './edit-manufacturer-dialog.component.html',
  styleUrls: ['./edit-manufacturer-dialog.component.scss']
})
export class EditManufacturerDialogComponent implements OnInit {
  public formGroup = new EditManufacturerDialogFormGroup();

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: EditManufacturerDialogData,
    private _dialogRef: MatDialogRef<EditManufacturerDialogComponent>
  ) {
  }

  public get buttonName(): string {
    return this._data.buttonName;
  }

  ngOnInit() {
    if (this._data.manufacturer !== null) {
      this.formGroup.name.setValue(this._data.manufacturer.name);
    }
  }

  onSubmit() {
    if (this.formGroup.valid) {
      const putManufacturer: PutManufacturer = {
        name: this.formGroup.name.value,
      };
      this._dialogRef.close(putManufacturer);
    }
  }

  onCancelClick() {
    this._dialogRef.close(null);
  }
}
