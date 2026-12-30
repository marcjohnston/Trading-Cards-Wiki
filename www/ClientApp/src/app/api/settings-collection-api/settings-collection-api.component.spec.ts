import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SettingsCollectionApiComponent } from './settings-collection-api.component';

describe('SettingsCollectionApiComponent', () => {
  let component: SettingsCollectionApiComponent;
  let fixture: ComponentFixture<SettingsCollectionApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SettingsCollectionApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SettingsCollectionApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
