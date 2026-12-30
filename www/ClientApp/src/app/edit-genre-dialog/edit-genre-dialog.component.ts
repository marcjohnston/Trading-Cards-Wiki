import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PutGenre } from '../genres/put-genre';
import { EditGenreDialogData } from './edit-genre-dialog-data';
import { EditGenreDialogFormGroup } from './edit-genre-dialog-form-group';

@Component({
  selector: 'app-edit-genre-dialog',
  templateUrl: './edit-genre-dialog.component.html',
  styleUrls: ['./edit-genre-dialog.component.scss']
})
export class EditGenreDialogComponent implements OnInit {
  public formGroup = new EditGenreDialogFormGroup();

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: EditGenreDialogData,
    private _dialogRef: MatDialogRef<EditGenreDialogComponent>
  ) {
  }

  public get buttonName(): string {
    return this._data.buttonName;
  }

  ngOnInit() {
    if (this._data.genre !== null) {
      this.formGroup.title.setValue(this._data.genre.title);
    }
  }

  onSubmit() {
    if (this.formGroup.valid) {
      const putGenre: PutGenre = {
        title: this.formGroup.title.value
      };
      this._dialogRef.close(putGenre);
    }
  }

  onCancelClick() {
    this._dialogRef.close(null);
  }
}
