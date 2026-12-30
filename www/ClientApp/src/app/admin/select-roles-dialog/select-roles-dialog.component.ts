import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, Inject, NgZone, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { GetRole } from '../roles/get-role';
import { SelectRolesDialogData } from './select-roles-dialog-data';
import { SelectableRole } from './selectable-role';

@Component({
  selector: 'app-select-roles-dialog',
  templateUrl: './select-roles-dialog.component.html',
  styleUrls: ['./select-roles-dialog.component.scss']
})
export class SelectRolesDialogComponent implements OnInit {
  public displayedColumns: string[] = ['selected', 'roleName'];
  public roles: SelectableRole[];

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: SelectRolesDialogData,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _dialogRef: MatDialogRef<SelectRolesDialogComponent>,
    private _zone: NgZone
  ) { }

  ngOnInit(): void {
    this._httpClient.get<GetRole[]>(`/api/roles`).toPromise().then((_roles: GetRole[]) => {
      // We need to assign the value because Angular isn't detecting the change.
      this._zone.run(() => this.roles = _roles.map<SelectableRole>((_role: GetRole) => {
        return {
          roleName: _role.name,
          selected: this._data.selectedRoles.some((_selectedRoleName: string) => _selectedRoleName === _role.name)
        };
      }));
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  public onSubmit() {
    // Return a list of the email addresses that were selected.
    this._dialogRef.close(this.roles.filter((_role: SelectableRole) => _role.selected).map<string>((_role: SelectableRole) => _role.roleName));
  }

  public onCancelClick() {
    this._dialogRef.close(null);
  }
}
