import { FormControl, FormGroup, Validators } from "@angular/forms";

export class EmailTestFormGroup extends FormGroup {
  constructor() {
    super({
      emailAddress: new FormControl("", Validators.required),
    });
  }

  public get emailAddress(): FormControl {
    return this.controls.emailAddress as FormControl;
  }
}
