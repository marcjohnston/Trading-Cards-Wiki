import { FormControl, FormGroup, Validators } from "@angular/forms";

export class EditGenreDialogFormGroup extends FormGroup {
  constructor() {
    super({
      title: new FormControl("", Validators.required)
    });
  }

  public get title(): FormControl {
    return this.controls.title as FormControl;
  }
}
