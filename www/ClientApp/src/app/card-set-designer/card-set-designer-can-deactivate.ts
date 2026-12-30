import { Injectable } from '@angular/core';
import { CanDeactivate } from '@angular/router';
import { CardSetDesignerComponent } from './card-set-designer.component';

@Injectable()
export class CardSetDesignerCanDeactivate implements CanDeactivate<CardSetDesignerComponent> {
  canDeactivate(component: CardSetDesignerComponent): boolean {
    return component.hasUnsavedChanges ? confirm("There are unsaved changes.  Do you want to discard them?") : true;
  }
}
