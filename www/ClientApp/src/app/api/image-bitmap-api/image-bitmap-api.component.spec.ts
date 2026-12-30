import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ImageBitmapApiComponent } from './image-bitmap-api.component';

describe('ImageBitmapApiComponent', () => {
  let component: ImageBitmapApiComponent;
  let fixture: ComponentFixture<ImageBitmapApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ImageBitmapApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ImageBitmapApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
