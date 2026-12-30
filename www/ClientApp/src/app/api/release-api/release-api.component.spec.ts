import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReleaseApiComponent } from './release-api.component';

describe('ReleaseApiComponent', () => {
  let component: ReleaseApiComponent;
  let fixture: ComponentFixture<ReleaseApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReleaseApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReleaseApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
