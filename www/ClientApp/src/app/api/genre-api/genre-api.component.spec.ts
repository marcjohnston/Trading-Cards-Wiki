import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GenreApiComponent } from './genre-api.component';

describe('GenreApiComponent', () => {
  let component: GenreApiComponent;
  let fixture: ComponentFixture<GenreApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GenreApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GenreApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
