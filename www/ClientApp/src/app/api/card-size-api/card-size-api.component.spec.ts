import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSizeApiComponent } from './card-size-api.component';

describe('CardSizeApiComponent', () => {
  let component: CardSizeApiComponent;
  let fixture: ComponentFixture<CardSizeApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSizeApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSizeApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
