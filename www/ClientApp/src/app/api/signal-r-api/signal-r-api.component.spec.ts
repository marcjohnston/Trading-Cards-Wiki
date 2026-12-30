import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SignalRApiComponent } from './signal-r-api.component';

describe('SignalRApiComponent', () => {
  let component: SignalRApiComponent;
  let fixture: ComponentFixture<SignalRApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SignalRApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SignalRApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
