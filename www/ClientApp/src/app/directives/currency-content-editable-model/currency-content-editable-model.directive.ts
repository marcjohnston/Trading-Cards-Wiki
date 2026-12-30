import { Directive, ElementRef, EventEmitter, HostListener, Output, Input } from '@angular/core';
import { NgModel } from '@angular/forms';
import { formatCurrency } from '@angular/common';

@Directive({
  selector: '[appCurrencyContentEditableModel]',
  providers: [NgModel]
})
export class CurrencyContentEditableModelDirective {
  private _appCurrencyContentEditableModel: number | null;
  private readonly currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', minimumFractionDigits: 2, maximumFractionDigits: 2 });

  @Output() public appCurrencyContentEditableModelChange = new EventEmitter();

  public get appCurrencyContentEditableModel(): number | null {
    return this._appCurrencyContentEditableModel;
  }

  @Input()
  public set appCurrencyContentEditableModel(newValue: number | null) {
    if (newValue !== this._appCurrencyContentEditableModel) {
      this._appCurrencyContentEditableModel = newValue;
      this.refresh();
    }
  }

  private refresh() {
    const blank = this._appCurrencyContentEditableModel === null || this._appCurrencyContentEditableModel === 0;
    this.elementRef.nativeElement.innerText = blank ? "" : this.currencyFormatter.format(this._appCurrencyContentEditableModel);
  }

  constructor(
    private elementRef: ElementRef
  ) { }

  private isCurrencyKey(key: string): boolean {
    if (key >= "0" && key <= "9" || key === "." || key === "$" || key === "," || key === "-" || key === "+" || key === "Tab" || key === "Backspace" || key === "Delete") {
      return true;
    } else {
      return false;
    }
  }

  @HostListener('keydown', ['$event'])
  public onKeydown(e: any) {
    if (!e.shiftKey) {
      if (!this.isCurrencyKey(e.key)) {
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
    const innerText: string = this.elementRef.nativeElement.innerText;
    const cleanedInnerText = innerText.replace(/[$,]/g, ''); // Drop any $ or , from the input.
    const numericValue = Number(cleanedInnerText);
    this.elementRef.nativeElement.innerText = isNaN(numericValue) ? null : numericValue;
    this.selectAll(this.elementRef.nativeElement);
  }

  @HostListener('blur')
  public onBlur() {
    const innerText: string = this.elementRef.nativeElement.innerText;
    const cleanedInnerText = innerText.replace(/[$,]/g, ''); // Drop any $ or , from the input.
    const numericValue = Number(cleanedInnerText);
    this._appCurrencyContentEditableModel = isNaN(numericValue) ? null : numericValue;;
    this.appCurrencyContentEditableModelChange.emit(this._appCurrencyContentEditableModel);
    this.refresh();
  }
}

