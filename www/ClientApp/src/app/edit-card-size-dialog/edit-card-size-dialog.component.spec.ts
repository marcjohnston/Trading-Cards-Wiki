import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EditCardSizeDialogComponent } from './edit-card-size-dialog.component';

describe('EditCardSizeDialogComponent', () => {
  let component: EditCardSizeDialogComponent;
  let fixture: ComponentFixture<EditCardSizeDialogComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EditCardSizeDialogComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EditCardSizeDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
