import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Promise } from 'es6-promise';
import { JwtClaims } from './jwt-claims';
import { LoginResponse } from './login-response';
import { UserDetails } from './user-details';
import { BehaviorSubject } from 'rxjs';

const LOCAL_STORAGE_EMAIL_ADDRESS_KEY_NAME = "email-address";
const LOCAL_STORAGE_PASSWORD_KEY_NAME = "password";
const LOCAL_STORAGE_KEEP_LOGGED_IN_KEY_NAME = "keep-logged-in";

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  public currentUser = new BehaviorSubject<UserDetails | null>(null); // This is a behavior subject so that a page (e.g. account-confirmation) can detect if a login happens during init.

  constructor(
    private _httpClient: HttpClient
  ) { }

  public get isAuthenticated(): boolean {
    return this.currentUser.value !== null;
  }

  public userHasRight(rightName: string): boolean {
    // Check to see if the user isn't logged in.
    if (this.currentUser.value === null)
      return null;

    // Check to see if the user has any rights.
    if (this.currentUser.value.rights === undefined || this.currentUser.value.rights === null)
      return null;

    // Check to see if the user has the associated right.
    return this.currentUser.value.rights.some((_rightName: string) => _rightName === rightName);
  }

  public storeCredentialsLocally(emailAddress: string, password: string, keepLoggedIn: boolean) {
    localStorage.setItem(LOCAL_STORAGE_EMAIL_ADDRESS_KEY_NAME, emailAddress);
    localStorage.setItem(LOCAL_STORAGE_PASSWORD_KEY_NAME, password);
    localStorage.setItem(LOCAL_STORAGE_KEEP_LOGGED_IN_KEY_NAME, keepLoggedIn ? "true" : "false");
  }

  public removeLocallyStoredCredentials() {
    localStorage.removeItem(LOCAL_STORAGE_EMAIL_ADDRESS_KEY_NAME);
    localStorage.removeItem(LOCAL_STORAGE_PASSWORD_KEY_NAME);
    localStorage.removeItem(LOCAL_STORAGE_KEEP_LOGGED_IN_KEY_NAME);
  }

  public renewAuthentication() {
    const emailAddress = localStorage.getItem(LOCAL_STORAGE_EMAIL_ADDRESS_KEY_NAME);
    const password = localStorage.getItem(LOCAL_STORAGE_PASSWORD_KEY_NAME);
    const keepLoggedIn = localStorage.getItem(LOCAL_STORAGE_KEEP_LOGGED_IN_KEY_NAME);
    if (keepLoggedIn === "true") {
      this.login(emailAddress, password).then();
    }
  }

  /**
   * Parses a JWT and returns the tokens.  This method is used by the administrative dashboard for debugging purposes.
   * @param jwtToken
   */
  public parseJwt(jwtToken: string): any { // eslint-disable-line
    // Split the json web token into the three parts.
    const splitTokens: string[] = jwtToken.split('.'); // Header = [0], Payload = [1], Signature = [2]

    // Ensure there were three parts.
    if (splitTokens.length === 3) {
      // Decode the payload from base64.
      const payload: string = atob(splitTokens[1]);

      // Convert the payload into an object.  The jwt properties are always strings.
      return JSON.parse(payload);
    } else {
      return null;
    }
  }

  public autoLogin(): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      const emailAddress = localStorage.getItem('email-address');
      const password = localStorage.getItem('password');
      const keepLoggedIn = localStorage.getItem('keep-logged-in');
      if (keepLoggedIn && emailAddress && password) {
        this.login(emailAddress, password).then(() => {
          resolve();
        }, () => reject());
      }
    });
  }

  public login(emailAddress: string, password: string): Promise<void> {
    return new Promise<void>((resolve, reject) => {
      this._httpClient.post<LoginResponse>(`/api/accounts/${encodeURI(emailAddress)}/authentication`, { password }).toPromise().then((_loginResponse: LoginResponse) => {
        if (_loginResponse.jwtToken !== null) {
          // Convert the payload into an object.  The jwt properties are always strings.
          const jwtClaims: JwtClaims | null = this.parseJwt(_loginResponse.jwtToken) as JwtClaims | null;

          if (jwtClaims !== null) {
            // Now manually convert the claims into a user details with the correct data-types.
            const rights: string[] = jwtClaims['https://www.tradingcards.wiki/rights'];
            const userDetails: UserDetails = {
              aud: jwtClaims.aud,
              email: jwtClaims.email,
              emailVerified: (jwtClaims.email_verified === "true"),
              exp: new Date(Number(jwtClaims.exp) * 1000), // Convert the seconds since epoch to milliseconds since epoch.
              iss: jwtClaims.iss,
              rights,
              jwt: _loginResponse.jwtToken,
              username: jwtClaims.username
            };
            this.currentUser.next(userDetails);
            resolve();
          } else {
            reject();
          }
        } else {
          reject();
        }
      }, () => {
        this.currentUser.next(null);
        reject()
      }).catch(() => {
        this.currentUser.next(null);
        reject();
      });
    })
  }

  public logout(): boolean {
    this.currentUser.next(null);
    return true;
  }
}
