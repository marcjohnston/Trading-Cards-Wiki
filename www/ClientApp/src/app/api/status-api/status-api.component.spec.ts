import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { StatusApiComponent } from './status-api.component';

describe('StatusApiComponent', () => {
  let component: StatusApiComponent;
  let fixture: ComponentFixture<StatusApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ StatusApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(StatusApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
