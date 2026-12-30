import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GenresCollectionApiComponent } from './genres-collection-api.component';

describe('GenresCollectionApiComponent', () => {
  let component: GenresCollectionApiComponent;
  let fixture: ComponentFixture<GenresCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GenresCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GenresCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
