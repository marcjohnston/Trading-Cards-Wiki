import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { SelectRightsDialogData } from '../select-rights-dialog/select-rights-dialog-data';
import { SelectRightsDialogComponent } from '../select-rights-dialog/select-rights-dialog.component';
import { SelectRolesDialogData } from '../select-roles-dialog/select-roles-dialog-data';
import { SelectRolesDialogComponent } from '../select-roles-dialog/select-roles-dialog.component';
import { GetAccount } from './get-account';

@Component({
  selector: 'app-accounts',
  templateUrl: './accounts.component.html',
  styleUrls: ['./accounts.component.scss']
})
export class AccountsComponent implements OnInit, OnDestroy {
  public accounts: GetAccount[] = [];
  public displayedColumns: string[] = ['emailAddress', 'emailConfirmed', 'lockedOutEnabled', 'lockedOutEnd', 'roles', 'roleRights', 'rights'];
  public selectedAccount: GetAccount | null = null;
  public messages: string[] = [];

  constructor(
    private _signalRService: SignalRService,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _selectRightsDialog: MatDialog,
    private _selectRolesDialog: MatDialog,
    private _zone: NgZone
  ) {
  }

  ngOnDestroy() {
    this._signalRService.connection.off("AccountRemoved");
    this._signalRService.connection.off("AccountAdded");
    this._signalRService.connection.off("AccountUpdated");
  }

  ngOnInit() {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("AccountAdded", (account: GetAccount) => {
        // In order for Angular to detect changes, we need to reassign the account variable ... not push a new item.
        this.accounts = this.accounts.concat(account);
        this._snackBarService.show("Account added.");
      });

      this._signalRService.connection.on("AccountRemoved", (emailAddress: string) => {
        this.accounts = this.accounts.filter((_account: GetAccount) => _account.emailAddress !== emailAddress);
        this._snackBarService.show("Account removed.");
      });

      this._signalRService.connection.on("AccountUpdated", (account: GetAccount) => {
        this.accounts = this.accounts.map((_account: GetAccount) => _account.emailAddress === account.emailAddress ? account : _account);
        this._snackBarService.show("Account updated.");
      });

      this._httpClient.get<GetAccount[]>(`/api/accounts`).toPromise().then((_accounts: GetAccount[]) => {
        // We need to assign the value because Angular isn't detecting the change.
        this._zone.run(() => this.accounts = _accounts);
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  public onRowClick(account: GetAccount) {
    if (this.selectedAccount === account) {
      this.selectedAccount = null;
    } else {
      this.selectedAccount = account;
    }
  }

  public onDeleteClick() {
    if (this.selectedAccount !== null) {
      if (confirm(`Confirm delete account ${this.selectedAccount.emailAddress}?`)) {
        this._httpClient.delete<string[] | null>(`/api/accounts/${this.selectedAccount.emailAddress}`).toPromise().then(() => {
          this.accounts = this.accounts.filter((_account: GetAccount) => _account.emailAddress !== this.selectedAccount.emailAddress);
          this._snackBarService.show(`Account '${this.selectedAccount.emailAddress}' deleted.`);
          this.selectedAccount = null;
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }
  }

  public onEditRightsClick() {
    if (this.selectedAccount !== null) {
      const dialogData: SelectRightsDialogData = {
        selected: this.selectedAccount.rights
      };

      const matDialogRef: MatDialogRef<SelectRightsDialogComponent> = this._selectRightsDialog.open(SelectRightsDialogComponent, {
        height: '450px',
        width: '650px',
        data: dialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((_rights: string[]) => {
        dialogSubscription.unsubscribe();

        // Update the account rights, if the dialog wasn't cancelled.
        if (_rights !== null) {
          this._httpClient.put<GetAccount>(`/api/accounts/${this.selectedAccount.emailAddress}/rights`, _rights).toPromise().then(() => {
            this.selectedAccount.rights = _rights;
          }, (_errorResponse: HttpErrorResponse) => {
            this._snackBarService.showError(_errorResponse);
          });
        }
      }));
    }
  }

  public onEditRolesClick() {
    if (this.selectedAccount !== null) {
      const dialogData: SelectRolesDialogData = {
        selectedRoles: this.selectedAccount.roles
      };

      const matDialogRef: MatDialogRef<SelectRolesDialogComponent> = this._selectRolesDialog.open(SelectRolesDialogComponent, {
        height: '450px',
        width: '650px',
        data: dialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((_roleNames: string[]) => {
        dialogSubscription.unsubscribe();

        // Update the account roles, if the dialog wasn't cancelled.
        if (_roleNames !== null) {
          this._httpClient.put(`/api/accounts/${this.selectedAccount.emailAddress}/roles`, _roleNames).toPromise().then(() => {
            this.selectedAccount.roles = _roleNames;
          }, (_errorResponse: HttpErrorResponse) => {
            this._snackBarService.showError(_errorResponse);
          });
        }
      }));
    }
  }

  public onLockClick() {

  }

  public onUnlockClick() {

  }

  public onChangePasswordClick() {

  }
}
