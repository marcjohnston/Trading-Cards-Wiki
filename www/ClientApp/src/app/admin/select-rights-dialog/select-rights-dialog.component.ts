import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, Inject, NgZone, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { GetRight } from '../rights/get-right';
import { SelectRightsDialogData } from './select-rights-dialog-data';
import { SelectableRight } from './selectable-right';

@Component({
  selector: 'app-select-rights-dialog',
  templateUrl: './select-rights-dialog.component.html',
  styleUrls: ['./select-rights-dialog.component.scss']
})
export class SelectRightsDialogComponent implements OnInit {
  public displayedColumns: string[] = ['selected', 'name', 'description'];ole
  public rights: SelectableRight[];

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: SelectRightsDialogData,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _dialogRef: MatDialogRef<SelectRightsDialogComponent>,
    private _zone: NgZone
  ) {
  }

  ngOnInit(): void {
    this._httpClient.get<GetRight[]>(`/api/rights`).toPromise().then((_rights: GetRight[]) => {
      // Get all of the rights that are in the system and convert them into SelectableRights.
      this._zone.run(() => this.rights = _rights.map<SelectableRight>((_loadedRight: GetRight) => {
        return {
          name: _loadedRight.name,
          description: _loadedRight.description,
          selected: this._data.selected.some((_selectedRightName: string) => _selectedRightName === _loadedRight.name)
        };
      }));
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  public onRowClick(right: SelectableRight) {
    right.selected = !right.selected;
  }

  public onSubmit() {
    // Return a list of the email addresses that were selected.
    this._dialogRef.close(this.rights.filter((_right: SelectableRight) => _right.selected).map<string>((_right: SelectableRight) => _right.name));
  }

  public onCancelClick() {
    this._dialogRef.close(null);
  }
}
