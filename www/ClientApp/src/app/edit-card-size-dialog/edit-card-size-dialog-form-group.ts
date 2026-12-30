import { FormControl, FormGroup, Validators } from "@angular/forms";

export class EditCardSizeDialogFormGroup extends FormGroup {
  constructor() {
    super({
      title: new FormControl("", Validators.required),
      widthInInches: new FormControl("", Validators.required),
      heightInInches: new FormControl("", Validators.required)
    });
  }

  public get title(): FormControl {
    return this.controls.title as FormControl;
  }

  public get widthInInches(): FormControl {
    return this.controls.widthInInches as FormControl;
  }

  public get heightInInches(): FormControl {
    return this.controls.heightInInches as FormControl;
  }
}
