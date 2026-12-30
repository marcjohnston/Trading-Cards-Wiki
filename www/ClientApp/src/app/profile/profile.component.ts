import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { ProfileFormGroup } from './profile-form-group';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss']
})
export class ProfileComponent implements OnInit, OnDestroy {
  public formGroup = new ProfileFormGroup();
  public messages: string[] | null;
  private _initSubscriptions = new Subscription();

  constructor(
    private _httpClient: HttpClient,
    private _activatedRoute: ActivatedRoute,
    private _snackBarService: SnackBarService,
    private _authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.formGroup.emailAddress.setValue(this._authenticationService.currentUser.value.email);
    this.formGroup.username.setValue(this._authenticationService.currentUser.value.username);
    this.formGroup.disable();

    this._initSubscriptions.add(this._activatedRoute.queryParamMap.subscribe((paramMap) => {
      // Validate the query parameters.
      // We will be expecting an email address parameter if this is an email validation.
      console.log(paramMap.get("confirm"));
      if (paramMap.get("confirm") === "true") {
        this.sendConfirmationEmail();
      }
    }));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  public onEditClick() {
    this.formGroup.enable();
  }

  public get emailVerified(): boolean {
    return this._authenticationService.currentUser.value.emailVerified;
  }

  private sendConfirmationEmail() {
    this.messages = ["Sending confirmation email ..."];
    const emailAddress: string = this._authenticationService.currentUser.value.email;
    this._httpClient.get(`/api/accounts/${encodeURI(emailAddress)}/verification`).toPromise().then(() => {
      this.messages = [`Confirmation email sent.`];
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
      this.messages = [ _errorResponse.error ];
    });
  }

  public onResendConfirmationEmailClick() {
    this.sendConfirmationEmail();
  }

  public onSaveClick() {
    this.formGroup.disable();
  }

  public onCancelClick() {
    this.formGroup.disable();
  }
}
