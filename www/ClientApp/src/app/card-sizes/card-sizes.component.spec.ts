import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { CardSizesComponent } from './card-sizes.component';

describe('CardSizesComponent', () => {
  let component: CardSizesComponent;
  let fixture: ComponentFixture<CardSizesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [CardSizesComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSizesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
