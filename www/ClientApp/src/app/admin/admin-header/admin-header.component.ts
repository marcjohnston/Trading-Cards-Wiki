import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthenticationService } from '../../services/authentication/authentication.service';

@Component({
  selector: 'app-admin-header',
  templateUrl: './admin-header.component.html',
  styleUrls: ['./admin-header.component.scss']
})
export class AdminHeaderComponent {
  constructor(
    private _router: Router,
    private _authenticationService: AuthenticationService
  ) { }

  public userHasRight(rightName: string): boolean {
    return this._authenticationService.userHasRight(rightName);
  }

  public onSwaggerClick() {
    window.open('/swagger', '_blank');
  }

  public onSwaggerJsonClick() {
    window.open('/swagger/v1/swagger.json', '_blank');
  }
}
