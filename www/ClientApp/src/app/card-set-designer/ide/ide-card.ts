import { FormControl, FormGroup } from '@angular/forms';
import { IdeCardFace } from './ide-card-face';

export class IdeCard extends FormGroup {
  public front: IdeCardFace;
  public back: IdeCardFace;
  public flippedOrientation = false;
  public guid: string | null; // Null for a new card; otherwise, the unique identifier of the card.

  constructor(
  ) {
    super({
      number: new FormControl(),
      title: new FormControl(),
      notes: new FormControl(),
      titleIsFrontCaption: new FormControl()
    });
    this.front = new IdeCardFace(true);
    this.back = new IdeCardFace(false);
  }

  public get number(): FormControl {
    return this.controls.number as FormControl;
  }

  public get title(): FormControl {
    return this.controls.title as FormControl;
  }

  public get notes(): FormControl {
    return this.controls.notes as FormControl;
  }

  public get titleIsFrontCaption(): FormControl {
    return this.controls.titleIsFrontCaption as FormControl;
  }
}
