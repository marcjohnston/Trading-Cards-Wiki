import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component } from '@angular/core';
import { SnackBarService } from '../../services/snack-bar/snack-bar.service';
import { EmailTestFormGroup } from './email-test-form-group';

@Component({
  selector: 'app-email-test',
  templateUrl: './email-test.component.html',
  styleUrls: ['./email-test.component.scss']
})
export class EmailTestComponent {
  public message = "";
  public formGroup = new EmailTestFormGroup();

  constructor(
    private _httpClient: HttpClient,
    private _snackBarService: SnackBarService
  ) {
  }

  public onSendClick() {
    const emailAddress: string = this.formGroup.emailAddress.value;
    this._httpClient.post<void>(`/api/accounts/${emailAddress}/email`, null).toPromise().then(() => {
      this.message = "Message sent.";
    }, (_errorResponse: HttpErrorResponse) => {
      this._snackBarService.showError(_errorResponse);
      this.message = "Message failed.";
      this.formGroup.emailAddress.setValue("");
    });
  }
}
