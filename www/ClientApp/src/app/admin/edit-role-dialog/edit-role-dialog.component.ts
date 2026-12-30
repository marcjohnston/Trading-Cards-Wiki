import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { EditRoleDialogData } from './edit-role-dialog-data';
import { EditRoleDialogFormGroup } from './edit-role-dialog-form-group';

@Component({
  selector: 'app-edit-role-dialog',
  templateUrl: './edit-role-dialog.component.html',
  styleUrls: ['./edit-role-dialog.component.scss']
})
export class EditRoleDialogComponent implements OnInit {
  public formGroup = new EditRoleDialogFormGroup();

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: EditRoleDialogData,
    private _dialogRef: MatDialogRef<EditRoleDialogComponent>
  ) {
  }

  public get buttonName(): string {
    return this._data.buttonName;
  }

  ngOnInit() {
    this.formGroup.name.setValue(this._data.role === null ? null : this._data.role.name);
  }

  onSubmit() {
    if (this.formGroup.valid) {
      this._dialogRef.close(this.formGroup.name.value);
    }
  }

  onCancelClick() {
    this._dialogRef.close(null);
  }
}
