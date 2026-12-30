import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { CardSetDesignerComponent } from './card-set-designer.component';

describe('CardSetDesignerComponent', () => {
  let component: CardSetDesignerComponent;
  let fixture: ComponentFixture<CardSetDesignerComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CardSetDesignerComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetDesignerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
