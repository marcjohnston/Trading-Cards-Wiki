import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ApiTemplateComponent } from './api-template.component';

describe('ApiTemplateComponent', () => {
  let component: ApiTemplateComponent;
  let fixture: ComponentFixture<ApiTemplateComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ApiTemplateComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ApiTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
