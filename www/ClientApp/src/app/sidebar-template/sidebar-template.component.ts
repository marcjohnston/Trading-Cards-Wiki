import { animate, state, style, transition, trigger } from '@angular/animations';
import { Component } from '@angular/core';

const SIDEBAROPENED = "sidebarOpen";
const SIDEBARCLOSED = "";

@Component({
  selector: 'app-sidebar-template',
  templateUrl: './sidebar-template.component.html',
  styleUrls: ['./sidebar-template.component.scss'],
  animations: [
    trigger('sidebar-animation', [
      state(SIDEBARCLOSED, style({
        width: '0'
      })),
      state(SIDEBAROPENED, style({
        width: '280px'
      })),
      transition('small <=> open', animate('300ms ease-in'))
    ])
  ]
})
export class SidebarTemplateComponent {
  public sidebarOpened = (window.innerWidth < 768 ? SIDEBARCLOSED : SIDEBAROPENED);

  public get isMobile(): boolean {
    return window.innerWidth < 768;
  }

  public get isSidebarOpen(): boolean {
    return this.sidebarOpened === SIDEBAROPENED;
  }

  public openSidebar() {
    this.sidebarOpened = SIDEBAROPENED;
  }

  public closeSidebar() {
    this.sidebarOpened = SIDEBARCLOSED;
  }

  public toggleSidebar() {
    if (this.isSidebarOpen) {
      this.closeSidebar();
    } else {
      this.openSidebar();
    }
  }

//  /**
//   * Handles the toggleSidebar event from the Header component in the template.
//   */
//  public headerToggleSidebarClick() {
//    this.toggleSidebar();
//  }
}
