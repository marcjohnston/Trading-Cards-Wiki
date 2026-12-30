import { HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError, Subscriber } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { Router } from '@angular/router';
import { AuthenticationService } from '../../services/authentication/authentication.service';
import { from } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UnauthorizedInterceptorService implements HttpInterceptor {

  constructor(
    private _snackBarService: SnackBarService,
    private _authenticationService: AuthenticationService,
    private _router: Router
  ) {
  }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request.clone()).pipe(
      catchError((error: HttpErrorResponse) => {
        //401 UNAUTHORIZED
        if (error && error.status === 401 && request.url !== "/api/accounts") {
          return new Observable<HttpEvent<any>>((subscriber: Subscriber<any>) => {
            this._authenticationService.autoLogin().then(() => {
              this._snackBarService.show(`JWT Updated`);
              const token = this._authenticationService.currentUser.value.jwt;
              next.handle(request.clone({
                setHeaders: {
                  Authorization: `Bearer ${token}`
                }
              })).subscribe(
                response => subscriber.next(response),
                error => subscriber.error(error),
                () => subscriber.complete()
              );
            }, () => {
              this._snackBarService.show(`ERROR 401 UNAUTHORIZED.  ${error.message}`);
              this._router.navigateByUrl(`/login?url=${encodeURIComponent(request.url)}`);
            });
          });
        } else {

          // this._snackBarService.show(err); Showing this error on all screens affects the registration component that renders errors
          return throwError(error);
        }
      })
    );
  }
}
