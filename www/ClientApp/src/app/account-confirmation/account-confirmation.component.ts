import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, NgZone, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { AccountConfirmationFormGroup } from './account-confirmation-form-group';
import { PutUser } from './put-user';
import { UserDetails } from '../services/authentication/user-details';

@Component({
  selector: 'app-account-confirmation',
  templateUrl: './account-confirmation.component.html',
  styleUrls: ['./account-confirmation.component.scss']
})
export class AccountConfirmationComponent implements OnInit, OnDestroy {
  private _initSubscriptions = new Subscription();
  public errors: string[] = [];
  public messages: string[] = [];
  public formGroup = new AccountConfirmationFormGroup();
  public emailAddress: string | null = null; // This is the email address supplied in the query.
  public verificationToken: string | null = null; // This is the verification token supplied in the query.

  constructor(
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _snackBarService: SnackBarService,
    private _authenticationService: AuthenticationService,
    private _httpClient: HttpClient,
    private _zone: NgZone
  ) {
  }

  ngOnInit(): void {
    this._initSubscriptions.add(this._activatedRoute.queryParamMap.subscribe((paramMap) => {
      // Validate the query parameters.
      // We will be expecting an email address parameter if this is an email validation.
      this.emailAddress = paramMap.get("emailAddress");
      this.verificationToken = paramMap.get("token");
      this.formGroup.emailAddress.setValue(this.emailAddress); // This is ONLY a visual cue for the user.

      this.errors = [];
      if (this.emailAddress === null || this.emailAddress.length === 0) {
        this.errors = this.errors.concat("Invalid email address.");
      }
      if (this.verificationToken === null || this.verificationToken.length === 0) {
        this.errors = this.errors.concat("Invalid verification token.");
      }

      // Attempt a verification.
      this.verify();
    }));

    // Subscribe to changes in the login.  This may be performed by the user or an automatic login.
    this._initSubscriptions.add(this._authenticationService.currentUser.subscribe((u: UserDetails | null) => {
      // Being that current user is a behavior subject, the first call not still not be authenticated.
      this.verify();
    }));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  /**
   * Returns true, if the current authenticated user matches the email-address query token; false, otherwise.
   */
  public get isAuthenticated(): boolean {
    const emailAddressIsValid = (this.emailAddress !== null && this.emailAddress.length > 0);
    return (emailAddressIsValid && this._authenticationService.isAuthenticated && this._authenticationService.currentUser.value.email === this.emailAddress);
  }

  private verify() {
    // This method may be called even if the user is not authenticated.
    if (this.errors.length === 0 && this.isAuthenticated) {
      const putUser: PutUser = {
        token: this.verificationToken
      };
      this._httpClient.put<string[] | null>(`/api/accounts/${this.emailAddress}/verification`, putUser).toPromise().then(() => {
        this._zone.run(() => { this.messages = ["Account confirmed."] });
        this._authenticationService.currentUser.value.emailVerified = true;
      }, (_errorResponse: HttpErrorResponse) => {
        this._snackBarService.showError(_errorResponse);
      });
    }
  }

  public onLoginClick() {
    this.messages = ["Updating your account."];
    // The user needed to login.  Log the user in an then check the verification.
    this._authenticationService.login(this.emailAddress, this.formGroup.password.value).then(() => {
      //this.verify();
    }, () => {
      this.messages = ["Login failed."];
    });
  }

  public onForgotPasswordClick() {

  }
}
