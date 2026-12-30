import { TestBed } from '@angular/core/testing';

import { MissingBitmapImageService } from './missing-bitmap-image.service';

describe('MissingBitmapImageService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: MissingBitmapImageService = TestBed.get(MissingBitmapImageService);
    expect(service).toBeTruthy();
  });
});
