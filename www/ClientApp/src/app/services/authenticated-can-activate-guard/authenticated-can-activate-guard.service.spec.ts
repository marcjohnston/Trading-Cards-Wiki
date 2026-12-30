import { TestBed } from '@angular/core/testing';

import { AuthenticatedCanActivateGuardService } from './authenticated-can-activate-guard.service';

describe('CanActivateGuardService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: AuthenticatedCanActivateGuardService = TestBed.get(AuthenticatedCanActivateGuardService);
    expect(service).toBeTruthy();
  });
});
