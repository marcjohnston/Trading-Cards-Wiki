import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { FlipTestComponent } from './flip-test.component';

describe('FlipTestComponent', () => {
  let component: FlipTestComponent;
  let fixture: ComponentFixture<FlipTestComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ FlipTestComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(FlipTestComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
