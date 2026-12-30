import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { CardSetSelectorComponent } from './card-set-selector.component';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';

describe('CardSetSelectorComponent', () => {
  let component: CardSetSelectorComponent;
  let fixture: ComponentFixture<CardSetSelectorComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [CardSetSelectorComponent],
      providers: [
        {
          provide: MAT_DIALOG_DATA, useValue: {
            releaseId: 1,
            excludeReleaseId: 1
          }
        }
      ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CardSetSelectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
