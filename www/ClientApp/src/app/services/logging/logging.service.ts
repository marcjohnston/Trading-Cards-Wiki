import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class LoggingService {
  public debugMode = true;

  public debugMethodEnter(component: string, methodName: string) {
    if (this.debugMode) {
      console.log(`${component}: ${methodName}`);
    }
  }
}
