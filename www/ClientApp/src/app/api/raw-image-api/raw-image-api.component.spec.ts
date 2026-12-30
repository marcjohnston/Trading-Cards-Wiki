import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RawImageApiComponent } from './raw-image-api.component';

describe('RawImageApiComponent', () => {
  let component: RawImageApiComponent;
  let fixture: ComponentFixture<RawImageApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RawImageApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RawImageApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
