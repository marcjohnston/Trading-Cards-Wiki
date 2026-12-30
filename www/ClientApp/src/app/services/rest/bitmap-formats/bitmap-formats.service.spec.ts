import { TestBed } from '@angular/core/testing';
import { BitmapFormatsService } from './bitmap-formats.service';

describe('BitmapFormatsService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: BitmapFormatsService = TestBed.get(BitmapFormatsService);
    expect(service).toBeTruthy();
  });
});
