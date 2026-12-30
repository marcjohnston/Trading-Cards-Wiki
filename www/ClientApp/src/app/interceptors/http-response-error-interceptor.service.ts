import { HttpErrorResponse, HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { SnackBarService } from '../services/snack-bar/snack-bar.service';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class HttpResponseErrorInterceptorService implements HttpInterceptor {

  constructor(
    private _snackBarService: SnackBarService,
    private _router: Router
  ) {
  }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        this._snackBarService.show(error.message);
        return throwError(error);
      })
    );
  }
}
