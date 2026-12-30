import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PutCardSize } from '../card-sizes/put-card-size';
import { EditCardSizeDialogData } from './edit-card-size-dialog-data';
import { EditCardSizeDialogFormGroup } from './edit-card-size-dialog-form-group';

@Component({
  selector: 'app-edit-card-size-dialog',
  templateUrl: './edit-card-size-dialog.component.html',
  styleUrls: ['./edit-card-size-dialog.component.scss']
})
export class EditCardSizeDialogComponent implements OnInit {
  public formGroup = new EditCardSizeDialogFormGroup();

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: EditCardSizeDialogData,
    private _dialogRef: MatDialogRef<EditCardSizeDialogComponent>
  ) {
  }

  public get buttonName(): string {
    return this._data.buttonName;
  }

  ngOnInit() {
    if (this._data.cardSize !== null) {
      this.formGroup.title.setValue(this._data.cardSize.title);
      this.formGroup.widthInInches.setValue(this._data.cardSize.widthInInches);
      this.formGroup.heightInInches.setValue(this._data.cardSize.heightInInches);
    }
  }

  onSubmit() {
    if (this.formGroup.valid) {
      const putCardSize: PutCardSize = {
        title: this.formGroup.title.value,
        widthInInches: Number(this.formGroup.widthInInches.value),
        heightInInches: Number(this.formGroup.heightInInches.value)
      };
      this._dialogRef.close(putCardSize);
    }
  }

  onCancelClick() {
    this._dialogRef.close(null);
  }
}
