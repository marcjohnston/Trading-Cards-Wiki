import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ImageDetailsApiComponent } from './image-details-api.component';

describe('ImageDetailsApiComponent', () => {
  let component: ImageDetailsApiComponent;
  let fixture: ComponentFixture<ImageDetailsApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ImageDetailsApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ImageDetailsApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
