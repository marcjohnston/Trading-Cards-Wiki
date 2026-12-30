import { TestBed } from '@angular/core/testing';

import { SignalRSetHeaderInterceptorService } from './signal-r-set-header-interceptor.service';

describe('SignalRSetHeaderInterceptorService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: SignalRSetHeaderInterceptorService = TestBed.get(SignalRSetHeaderInterceptorService);
    expect(service).toBeTruthy();
  });
});
