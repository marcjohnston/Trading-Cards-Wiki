import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, RouterStateSnapshot, UrlTree, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthenticationService } from '../authentication/authentication.service';

@Injectable({
  providedIn: 'root'
})
export class AuthenticatedCanActivateGuardService implements CanActivate {
  constructor(
    private _authenticationService: AuthenticationService,
    private _router: Router
  ) {
  }

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean | UrlTree | Observable<boolean | UrlTree> | Promise<boolean | UrlTree> {
    if (this._authenticationService.isAuthenticated) {
      // Check to see if there are any rights that also need to be checked.
      if (route.data !== null) {
        // Get the rights that need to be validated.
        const rights: string[] | null = route.data.rights;

        // Check to see if there are rights to check.
        if (rights !== undefined) {
          // Check each of the required rights.
          rights.forEach((_rightName: string) => {
            // Check to see if the current user does not have the required right.
            if (!this._authenticationService.userHasRight(_rightName)) {
              // Return false.  Do not activate the component.
              return false;
            }
          })
        }

        // All of the required claims check out.  Return true.
        return true;
      }
      return true;
    } else {
      // The activation is not allowed.  Redirect the user to the login screen and forward a query parameter with the name "return" that
      // tracks the original URL the user desired.
      this._router.navigate(["/login"], {
        queryParams: {
          return: state.url
        }
      });
      return false;
    }
  }
}
