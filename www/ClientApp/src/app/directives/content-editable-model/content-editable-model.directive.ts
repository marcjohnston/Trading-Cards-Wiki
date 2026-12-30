import { Directive, ElementRef, EventEmitter, HostListener, Output, Input } from '@angular/core';
import { NgModel } from '@angular/forms';

@Directive({
  selector: '[appContentEditableModel]',
  providers: [NgModel]
})
export class ContentEditableModelDirective {
  private _appContentEditableModel: string;

  @Output() public appContentEditableModelChange = new EventEmitter();

  public get appContentEditableModel(): string {
    return this._appContentEditableModel;
  }

  @Input()
  public set appContentEditableModel(newValue: string) {
    if (newValue !== this._appContentEditableModel) {
      this._appContentEditableModel = newValue;
      const pos = this.elementRef.nativeElement.selectionStart;
      this.elementRef.nativeElement.innerText = this._appContentEditableModel;
    }
  }

  constructor(
    private elementRef: ElementRef
  ) { }

  private isValidKey(key: string): boolean {
    if (key !== "Enter") {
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

  @HostListener('input')
  public onInput() {
    this._appContentEditableModel = this.elementRef.nativeElement.innerText;
    this.appContentEditableModelChange.emit(this._appContentEditableModel);
  }
}

