import { Component, OnInit } from '@angular/core';
import { AuthenticationService } from '../../services/authentication/authentication.service';

@Component({
  selector: 'app-api-header',
  templateUrl: './api-header.component.html',
  styleUrls: ['./api-header.component.scss']
})
export class ApiHeaderComponent implements OnInit {

  constructor(
    private _authenticationService: AuthenticationService
  )
  { }

  ngOnInit(): void {
  }

  public get canSeeAdminApi(): boolean {
    return this._authenticationService.userHasRight("UIAdminApi");
  }
}
