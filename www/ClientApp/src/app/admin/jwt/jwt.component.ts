import { Component, OnInit, OnDestroy } from '@angular/core';
import { AuthenticationService } from '../../services/authentication/authentication.service';
import { Claim } from './claim';
import { Subscription } from 'rxjs';
import { UserDetails } from '../../services/authentication/user-details';

@Component({
  selector: 'app-jwt',
  templateUrl: './jwt.component.html',
  styleUrls: ['./jwt.component.scss']
})
export class JwtComponent implements OnInit, OnDestroy {
  public claims: Claim[] = [];
  public displayedColumns: string[] = ['key', 'value'];
  private _initSubscriptions = new Subscription();

  constructor(
    private _authenticationService: AuthenticationService
  ) {
  }

  ngOnInit() {
    this._initSubscriptions.add(this._authenticationService.currentUser.subscribe((_currentUser: UserDetails) => {
      const parsedJwt = this._authenticationService.parseJwt(_currentUser.jwt);
      parsedJwt.bearer = `Bearer ${_currentUser.jwt}`; // We are going to inject this property.  Yes this is javascript.
      parsedJwt.expirationDate = new Date(Number(parsedJwt.exp) * 1000);
      Object.keys(parsedJwt).forEach(key => {
        const claim: Claim = {
          key,
          value: parsedJwt[key]
        };
        this.claims.push(claim);
      });
    }));
  }

  ngOnDestroy() {
    this._initSubscriptions.unsubscribe();
  }
}
