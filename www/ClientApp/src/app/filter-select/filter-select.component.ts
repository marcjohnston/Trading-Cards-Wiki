import { Component, ElementRef, EventEmitter, HostListener, Input, OnChanges, Output, ViewChild } from '@angular/core';
import { SelectItem } from './select-item';

@Component({
  selector: 'app-filter-select',
  templateUrl: './filter-select.component.html',
  styleUrls: ['./filter-select.component.scss']
})
export class FilterSelectComponent implements OnChanges {
  @ViewChild('panel') panelElementRef: ElementRef;
  @ViewChild('trigger') triggerElementRef: ElementRef;
  @Input() isOpen = false;
  @Input() title = "";
  @Input() items: SelectItem<any>[] | null; // Represents the items supplied by the parent.
  @Output() itemsChange = new EventEmitter<SelectItem<any>[] | null>();
  @Output() opened = new EventEmitter();
  @Output() closed = new EventEmitter();
  public allChecked = false;
  public unfiltered = true; // This is essentially the same as the allChecked but is only applied to the items presented to the parent.
  public filterItems: SelectItem<any>[] | null; // Represents the items that the component will render.  We keep a copy to prevent instant-update

  @HostListener('document:click', ['$event'])
  private clickOutside(event) {
    // Do not process the outside click event, if the panel isn't open.
    if (this.isOpen) {
      // We consider outside click events on for those clicks that are not on the panel or the trigger.
      if (!this.panelElementRef.nativeElement.contains(event.target) && !this.triggerElementRef.nativeElement.contains(event.target)) {
        this.close();
      }
    }
  }

  ngOnChanges() {
    // Generate a deep copy of all of the select-items so that we are not affecting the parent.
    if (this.items !== undefined && this.items !== null) {
      this.filterItems = this.items.map<SelectItem<any>>((_item: SelectItem<any>) => {
        return {
          id: _item.id,
          selected: _item.selected,
          title: _item.title
        }
      });
    }
    this.updateAllChecked();
    this.updateUnfiltered();
  }

  private updateAllChecked() {
    this.allChecked = this.filterItems !== undefined && this.filterItems !== null && this.filterItems.every((_item) => _item.selected);
  }

  private updateUnfiltered() {
    this.unfiltered = this.items !== undefined && this.items !== null && this.items.every((_item) => _item.selected);
  }

  public open() {
    this.isOpen = true;
    this.opened.emit();
  }

  public close() {
    this.isOpen = false;
    this.updateUnfiltered();
    this.closed.emit();
  }
  public onSelectItemChanged() {
    this.updateAllChecked();
  }

  public get someButNotAllChecked(): boolean {
    return this.filterItems !== undefined && this.filterItems !== null && this.filterItems.some((_item: SelectItem<any>) => _item.selected) && !this.allChecked;
  }

  public onSelectAll(checked: boolean) {
    this.allChecked = checked;
    if (this.filterItems !== undefined && this.filterItems !== null) {
      this.filterItems.forEach((_item: SelectItem<any>) => _item.selected = checked);
    }
  }

  public onTriggerClick() {
    if (this.isOpen) {
      this.close();
    } else {
      this.open();
    }
  }

  public ok() {
    // We need to make sure there is at least one item checked, otherwise there wouldn't be any rows.
    if (this.someButNotAllChecked || this.allChecked) {
      // There is at least one item, update the parent items.
      this.items = this.filterItems.map<SelectItem<any>>((_item: SelectItem<any>) => {
        return {
          id: _item.id,
          selected: _item.selected,
          title: _item.title
        };
      });

      // Emit the change event.
      this.itemsChange.emit(this.items);

      // Close the panel.
      this.close();
    }
  }

  public cancel() {
    this.close();
  }
}
