import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ImageTextApiComponent } from './image-text-api.component';

describe('ImageTextApiComponent', () => {
  let component: ImageTextApiComponent;
  let fixture: ComponentFixture<ImageTextApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ImageTextApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ImageTextApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
