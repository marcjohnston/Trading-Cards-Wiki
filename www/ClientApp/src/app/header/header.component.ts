import { Component, EventEmitter, Output, OnInit, OnDestroy } from '@angular/core';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { UserDetails } from '../services/authentication/user-details';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit, OnDestroy {
  @Output() public toggleSidebarClick = new EventEmitter();
  public userDetails: UserDetails;
  private _initSubscriptions = new Subscription();

  constructor(
    private _authenticationService: AuthenticationService
  ) {
  }

  ngOnInit() {
    this._initSubscriptions.add(this._authenticationService.currentUser.subscribe((_userDetails: UserDetails) => this.userDetails = _userDetails));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }

  public get isAuthenticated(): boolean {
    return this._authenticationService.isAuthenticated;
  }

  public get isAdmin(): boolean {
    return this._authenticationService.userHasRight("GetRights");
  }

  public toggleSidebar() {
    this.toggleSidebarClick.emit();
  }
}
