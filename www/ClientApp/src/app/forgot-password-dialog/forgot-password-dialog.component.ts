import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, Inject, OnInit } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { ForgotPasswordDialogData } from './forgot-password-dialog-data';
import { ForgotPasswordDialogFormGroup } from './forgot-password-dialog-form-group';

@Component({
  selector: 'app-forgot-password-dialog',
  templateUrl: './forgot-password-dialog.component.html',
  styleUrls: ['./forgot-password-dialog.component.scss']
})
export class ForgotPasswordDialogComponent implements OnInit {
  public formGroup = new ForgotPasswordDialogFormGroup();
  public message = "";

  constructor(
    private _dialogRef: MatDialogRef<ForgotPasswordDialogComponent>,
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService,
    @Inject(MAT_DIALOG_DATA) private _forgotPasswordDialogdata: ForgotPasswordDialogData
  ) {
  }

  ngOnInit(): void {
    this.formGroup.emailAddress.setValue(this._forgotPasswordDialogdata.emailAddress)
  }

  onSendRecoveryLinkClick() {
    this._httpClient.get(`/api/accounts/${this.formGroup.emailAddress.value}/password`).toPromise().then(() => {
      this._dialogRef.close("Password reset email sent.");
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
      this.message = "Unable to send password reset email.";
    });
  }
}
