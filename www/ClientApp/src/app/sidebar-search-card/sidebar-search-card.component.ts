import { Component, Output, EventEmitter, Input, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';

@Component({
  selector: 'app-sidebar-search-card',
  templateUrl: './sidebar-search-card.component.html',
  styleUrls: ['./sidebar-search-card.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => SidebarSearchCardComponent), // eslint-disable-line
     multi: true
   }]
})
export class SidebarSearchCardComponent implements ControlValueAccessor {
  @Input() searchText = "";
  @Output() searchTextChange = new EventEmitter<string>();
  onChange: (value: string) => { } | null = null; // eslint-disable-line
  onTouch = () => { }; // eslint-disable-line
  public disabled = false;

  public onSearchTextChange() {
    if (this.onChange !== null) {
      this.onChange(this.searchText);
    }
  }

  writeValue(value: string): void {
    this.searchText = value;
  }
  registerOnChange(fn: () => {}): void {
    this.onChange = fn;
  }
  registerOnTouched(fn: () => {}): void {
    this.onTouch = fn;
  }
  setDisabledState?(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }
}
