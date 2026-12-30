import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from "rxjs";
import { SignalRService } from '../../services/signal-r/signal-r.service';

@Injectable({
  providedIn: 'root'
})
export class SignalRSetHeaderInterceptorService implements HttpInterceptor {
  constructor(
    private _signalRService: SignalRService
  ) {
  }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> { // eslint-disable-line
    request = request.clone({
      setHeaders: {
        "signal-r-connection-id": `${this._signalRService.connectionId.value}`
      }
    });

    return next.handle(request);
  }
}
