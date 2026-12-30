import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RightsCollectionApiComponent } from './rights-collection-api.component';

describe('RightsCollectionApiComponent', () => {
  let component: RightsCollectionApiComponent;
  let fixture: ComponentFixture<RightsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RightsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RightsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
