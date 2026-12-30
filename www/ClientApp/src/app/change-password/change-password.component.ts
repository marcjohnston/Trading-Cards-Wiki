import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone } from '@angular/core';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { ChangePasswordFormGroup } from './change-password-form-group';
import { ChangePasswordRequest } from './change-password-request';

@Component({
  selector: 'app-change-password',
  templateUrl: './change-password.component.html',
  styleUrls: ['./change-password.component.scss']
})
export class ChangePasswordComponent {
  public formGroup = new ChangePasswordFormGroup();
  public messages: string[] = [];

  constructor(
    private _httpClient: HttpClient,
    private _authenticationService: AuthenticationService,
    private _snackBarService: SnackBarService,
    private _zone: NgZone
  ) { }

  public onChangePasswordClick() {
    if (this.formGroup.valid) {
      const changePasswordRequest: ChangePasswordRequest = {
        currentPassword: this.formGroup.currentPassword.value,
        newPassword: this.formGroup.newPassword.value
      };

      this._httpClient.put(`/api/accounts/${this._authenticationService.currentUser.value.email}/password`, changePasswordRequest).toPromise().then(() => {
        this._zone.run(() => { this.messages = ["Password updated."] });
        this.formGroup.reset();
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
        this._zone.run(() => { this.messages = ["Update failed."] });
      });
    }
  }
}
