import { Injectable, NgZone } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorMessages } from '../../modules/error-messages/error-messages.module';

@Injectable({
  providedIn: 'root'
})
export class SnackBarService {
  constructor(
    private _snackBar: MatSnackBar,
    private _zone: NgZone
  ) {
  }

  public show(message: string) {
    // We will need to use a zone.run so that Angular has a chance to detect changes as the displaying of messages is often done inside a synchronous method.
    // Without the zone.run, the snack bar message often shows in the wrong position on the screen.
    this._zone.run(() => {
      this._snackBar.open(message, "", {
        duration: 5000
      });
    });
  }

  public open(message: string) {
    // We will need to use a zone.run so that Angular has a chance to detect changes as the displaying of messages is often done inside a synchronous method.
    // Without the zone.run, the snack bar message often shows in the wrong position on the screen.
    this._zone.run(() => {
      this._snackBar.open(message, ""); // Display the message with no label title.
    });
  }

  public showError(errorResponse: HttpErrorResponse) {
    this.show(ErrorMessages.getMessage(errorResponse).join('\n'));
  }

  public dismiss() {
    this._snackBar.dismiss();
  }
}
