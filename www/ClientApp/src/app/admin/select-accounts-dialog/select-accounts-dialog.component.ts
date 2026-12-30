import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, Inject, NgZone, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { GetAccount } from '../accounts/get-account';
import { SelectAccountsDialogData } from './select-accounts-dialog-data';
import { SelectableAccount } from './selectable-account';

@Component({
  selector: 'app-select-accounts-dialog',
  templateUrl: './select-accounts-dialog.component.html',
  styleUrls: ['./select-accounts-dialog.component.scss']
})
export class SelectAccountsDialogComponent implements OnInit {
  public displayedColumns: string[] = ['selected', 'emailAddress'];
  public accounts: SelectableAccount[];

  constructor(
    @Inject(MAT_DIALOG_DATA) private _data: SelectAccountsDialogData,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _dialogRef: MatDialogRef<SelectAccountsDialogComponent>,
    private _zone: NgZone
  ) {
  }

  ngOnInit(): void {
    this._httpClient.get<GetAccount[]>(`/api/accounts`).toPromise().then((_accounts: GetAccount[]) => {
      // We need to assign the value because Angular isn't detecting the change.
      this._zone.run(() => this.accounts = _accounts.map<SelectableAccount>((_account: GetAccount) => {
        return {
          emailAddress: _account.emailAddress,
          selected: _account.roles.some((_roleName: string) => _roleName === this._data.selectedEmailAddresses)
        };
      }));
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
    });
  }

  public onSubmit() {
    // Return a list of the email addresses that were selected.
    this._dialogRef.close(this.accounts.filter((_account: SelectableAccount) => _account.selected).map<string>((_account: SelectableAccount) => _account.emailAddress));
  }

  public onCancelClick() {
    this._dialogRef.close();
  }
}
