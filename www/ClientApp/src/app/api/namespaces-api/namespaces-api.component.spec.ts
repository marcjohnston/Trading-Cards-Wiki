import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { NamespacesApiComponent } from './namespaces-api.component';

describe('NamespacesApiComponent', () => {
  let component: NamespacesApiComponent;
  let fixture: ComponentFixture<NamespacesApiComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ NamespacesApiComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(NamespacesApiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
