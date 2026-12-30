import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { SignalRService } from '../../services/signal-r/signal-r.service';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { EditRoleDialogData } from '../edit-role-dialog/edit-role-dialog-data';
import { EditRoleDialogComponent } from '../edit-role-dialog/edit-role-dialog.component';
import { SelectRightsDialogData } from '../select-rights-dialog/select-rights-dialog-data';
import { SelectRightsDialogComponent } from '../select-rights-dialog/select-rights-dialog.component';
import { SelectAccountsDialogData } from '../select-accounts-dialog/select-accounts-dialog-data';
import { SelectAccountsDialogComponent } from '../select-accounts-dialog/select-accounts-dialog.component';
import { GetRole } from './get-role';
import { PostRole } from './post-role';
import { PutRole } from './put-role';

@Component({
  selector: 'app-roles',
  templateUrl: './roles.component.html',
  styleUrls: ['./roles.component.scss']
})
export class RolesComponent implements OnInit, OnDestroy {
  public roles: GetRole[] = [];
  public displayedColumns: string[] = ['name', 'emailAddresses', 'rights'];
  public selectedRole: GetRole | null = null;
  public messages: string[] = [];

  constructor(
    private _signalRService: SignalRService,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    private _editRoleDialog: MatDialog,
    private _selectRolesDialog: MatDialog,
    private _selectRightsDialog: MatDialog,
    private _zone: NgZone
  ) {
  }

  ngOnDestroy() {
    this._signalRService.connection.off("RoleRemoved");
    this._signalRService.connection.off("RoleAdded");
    this._signalRService.connection.off("RoleUpdated");
  }

  private addRole(role: GetRole) {
    this.deleteRole(role.name);
    this.roles = this.roles.concat(role);
  }

  private deleteRole(roleName: string) {
    this.roles = this.roles.filter((_role: GetRole) => _role.name !== roleName);
  }

  private updateRole(role: GetRole) {
    this.addRole(role);
  }

  ngOnInit() {
    this._signalRService.start().then(() => {
      this._signalRService.connection.on("RoleAdded", (role: GetRole) => {
        this._zone.run(() => {
          this.addRole(role);
          this._snackBarService.show("Role added.");
        });
      });

      this._signalRService.connection.on("RoleDeleted", (roleName: string) => {
        this._zone.run(() => {
          this.deleteRole(roleName);
          this._snackBarService.show("Role deleted.");
        });
      });

      this._signalRService.connection.on("RoleUpdated", (role: GetRole) => {
        this._zone.run(() => {
          this.updateRole(role);
          this._snackBarService.show("Role updated.");
        });
      });

      this._httpClient.get<GetRole[]>(`/api/roles`).toPromise().then((_roles: GetRole[]) => {
        // We need to assign the value because Angular isn't detecting the change.
        this._zone.run(() => this.roles = _roles);
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    });
  }

  public onRowClick(role: GetRole) {
    if (this.selectedRole === role) {
      this.selectedRole = null;
    } else {
      this.selectedRole = role;
    }
  }

  public onDeleteClick() {
    if (this.selectedRole !== null) {
      if (confirm(`Confirm delete role ${this.selectedRole.name}?`)) {
        this._httpClient.delete(`/api/roles/${this.selectedRole.name}`).toPromise().then(() => {
          this.deleteRole(this.selectedRole.name);
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }
  }

  public onEditMembersClick() {
    if (this.selectedRole !== null) {
      const dialogData: SelectAccountsDialogData = {
        selectedEmailAddresses: this.selectedRole.name
      };

      const matDialogRef: MatDialogRef<SelectAccountsDialogComponent> = this._selectRolesDialog.open(SelectAccountsDialogComponent, {
        height: '450px',
        width: '500px',
        data: dialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((_emailAddresses: string[]) => {
        dialogSubscription.unsubscribe();

        // Update the role, if cancel wasn't clicked.
        if (_emailAddresses !== null) {
          const putRole: PutRole = {
            name: this.selectedRole.name,
            emailAddresses: _emailAddresses,
            rights: this.selectedRole.rights
          };

          this._httpClient.put<GetRole>(`/api/roles/${this.selectedRole.name}`, putRole).toPromise().then((_role: GetRole) => {
            this.updateRole(_role);
          }, (_errorResponse: HttpErrorResponse) => {
            this._snackBarService.showError(_errorResponse);
          });
        }
      }));
    }
  }

  public onEditRightsClick() {
    if (this.selectedRole !== null) {
      const dialogData: SelectRightsDialogData = {
        selected: this.selectedRole.rights
      };

      const matDialogRef: MatDialogRef<SelectRightsDialogComponent> = this._selectRightsDialog.open(SelectRightsDialogComponent, {
        height: '450px',
        width: '650px',
        data: dialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((_rights: string[]) => {
        dialogSubscription.unsubscribe();

        // Update the role, if the dialog wasn't cancelled.
        if (_rights !== null) {
          const putRole: PutRole = {
            name: this.selectedRole.name,
            emailAddresses: this.selectedRole.emailAddresses,
            rights: _rights
          };

          this._httpClient.put<GetRole>(`/api/roles/${this.selectedRole.name}`, putRole).toPromise().then((_role: GetRole) => {
            this.updateRole(_role);
          }, (_errorResponse: HttpErrorResponse) => {
            this._snackBarService.showError(_errorResponse);
          });
        }
      }));
    }
  }

  public onEditClick() {
    if (this.selectedRole !== null) {
      const editRoleDialogData: EditRoleDialogData = {
        role: {
          name: this.selectedRole.name
        },
        buttonName: "Update"
      };
      const matDialogRef: MatDialogRef<EditRoleDialogComponent> = this._editRoleDialog.open(EditRoleDialogComponent, {
        height: '200px',
        width: '450px',
        data: editRoleDialogData
      });

      const dialogSubscription = new Subscription();
      dialogSubscription.add(matDialogRef.afterClosed().subscribe((postRole: PostRole) => {
        dialogSubscription.unsubscribe();

        // Convert the PostRole that the dialog supports into a PutRole for the controller because the controller can update everything.
        const putRole: PutRole = {
          name: postRole.name,
          emailAddresses: this.selectedRole.emailAddresses,
          rights: this.selectedRole.rights
        };

        this._httpClient.put<GetRole>(`/api/roles/${this.selectedRole.name}`, putRole).toPromise().then((_role: GetRole) => {
          this.addRole(_role);
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }));
    }
  }

  public onNewClick() {
    const editRoleDialogData: EditRoleDialogData = {
      role: null,
      buttonName: "Create"
    };
    const matDialogRef: MatDialogRef<EditRoleDialogComponent> = this._editRoleDialog.open(EditRoleDialogComponent, {
      height: '200px',
      width: '450px',
      data: editRoleDialogData
    });

    const dialogSubscription = new Subscription();
    dialogSubscription.add(matDialogRef.afterClosed().subscribe((postRole: PostRole) => {
      dialogSubscription.unsubscribe();

      if (postRole !== null) {
        this._httpClient.post<GetRole>(`/api/roles`, postRole).toPromise().then((_role: GetRole) => {
          this.addRole(_role);
        }, (_errorResponse: HttpErrorResponse) => {
          this._snackBarService.showError(_errorResponse);
        });
      }
    }));
  }
}

