import { Component, Input, OnInit, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-sidebar-card',
  templateUrl: './sidebar-card.component.html',
  styleUrls: ['./sidebar-card.component.scss']
})
export class SidebarCardComponent implements OnInit {
  public isOpen = false;
  @Input() dropdown = "none"; // auto, always, default: none
  @Input() cardTitleClass: string;

  constructor(
    private _changeDetectorRef: ChangeDetectorRef // For some reason there is a 4 second delay unless we trigger a change detection.
  ) {    
  }

  ngOnInit() {
    if (this.dropdown === "none") {
      this.isOpen = false;
    } else if (this.dropdown === "always") {
      this.isOpen = true;
    }
  }

  public openClose() {
    if (this.dropdown === "none") {
      this.isOpen = false;
    } else if (this.dropdown === "always") {
      this.isOpen = true;
    } else {
      this.isOpen = !this.isOpen;
    }
    this._changeDetectorRef.detectChanges();
  }
}
