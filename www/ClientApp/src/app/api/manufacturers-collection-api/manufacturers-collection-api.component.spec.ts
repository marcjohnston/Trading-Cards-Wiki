import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ManufacturersCollectionApiComponent } from './manufacturers-collection-api.component';

describe('ManufacturersCollectionApiComponent', () => {
  let component: ManufacturersCollectionApiComponent;
  let fixture: ComponentFixture<ManufacturersCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ManufacturersCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ManufacturersCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
