import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CardSetApiComponent } from './card-set-api.component';

describe('CardSetApiComponent', () => {
  let component: CardSetApiComponent;
  let fixture: ComponentFixture<CardSetApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSetApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
