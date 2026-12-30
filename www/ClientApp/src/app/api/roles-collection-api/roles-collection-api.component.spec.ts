import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RolesCollectionApiComponent } from './roles-collection-api.component';

describe('RolesCollectionApiComponent', () => {
  let component: RolesCollectionApiComponent;
  let fixture: ComponentFixture<RolesCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RolesCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RolesCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
