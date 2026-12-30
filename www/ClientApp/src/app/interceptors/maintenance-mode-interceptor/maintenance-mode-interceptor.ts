import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError } from 'rxjs/operators';
import { Observable, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MaintenanceModeInterceptor implements HttpInterceptor {
  constructor(
    private _router: Router
  ) {
  }

  // Checks if there is an access_token available in the authorize service
  // and adds it to the request in case it's targeted at the same origin as the
  // single page application.
  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        // 503 SERVICE UNAVAILABLE
        const err = `${error.message}`;
        if (error && error.status === 503) {
          this._router.navigateByUrl(`/maintenance-mode`);
        }

        return throwError(error);
      })
    );
  }
}
