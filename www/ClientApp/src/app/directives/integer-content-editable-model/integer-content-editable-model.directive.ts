import { Directive, ElementRef, EventEmitter, HostListener, Output, Input } from '@angular/core';
import { NgModel } from '@angular/forms';

@Directive({
  selector: '[appIntegerContentEditableModel]',
  providers: [NgModel]
})
export class IntegerContentEditableModelDirective {
  private _appIntegerContentEditableModel: number;

  @Output() public appIntegerContentEditableModelChange = new EventEmitter();

  public get appIntegerContentEditableModel(): number {
    return this._appIntegerContentEditableModel;
  }

  @Input()
  public set appIntegerContentEditableModel(newValue: number) {
    if (newValue !== this._appIntegerContentEditableModel) {
      this._appIntegerContentEditableModel = newValue;
      this.elementRef.nativeElement.innerText = this._appIntegerContentEditableModel;
    }
  }

  constructor(
    private elementRef: ElementRef
  ) { }

  private isValidKey(key: string): boolean {
    if (key >= "0" && key <= "9" || key === "Tab" || key === "Backspace" || key === "Delete") {
      return true;
    } else {
      return false;
    }
  }

  @HostListener('keydown', ['$event'])
  public onKeydown(e: any) {
    if (!e.shiftKey) {
      if (!this.isValidKey(e.key)) {
        e.preventDefault();
      }
    }
  }

  private selectAll(el) {
    var range = document.createRange();
    range.selectNodeContents(el);
    var sel = window.getSelection();
    sel.removeAllRanges();
    sel.addRange(range);
  }

  @HostListener('focus')
  public onFocus() {
    this.selectAll(this.elementRef.nativeElement);
  }

  @HostListener('blur')
  public onInput() {
    const parsedInt = parseInt(this.elementRef.nativeElement.innerText);
    this._appIntegerContentEditableModel = isNaN(parsedInt) ? 0 : parsedInt;
    this.elementRef.nativeElement.innerText = this._appIntegerContentEditableModel;
    this.appIntegerContentEditableModelChange.emit(this._appIntegerContentEditableModel);
  }
}

