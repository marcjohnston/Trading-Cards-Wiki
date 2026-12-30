import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SidebarSearchCardComponent } from './sidebar-search-card.component';

describe('SidebarSearchCardComponent', () => {
  let component: SidebarSearchCardComponent;
  let fixture: ComponentFixture<SidebarSearchCardComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SidebarSearchCardComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SidebarSearchCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
