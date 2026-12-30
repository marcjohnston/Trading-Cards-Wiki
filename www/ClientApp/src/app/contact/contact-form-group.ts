import { FormControl, FormGroup, Validators } from "@angular/forms";

export class ContactFormGroup extends FormGroup {
  constructor() {
    super({
      comments: new FormControl("", Validators.required),
      name: new FormControl("", Validators.required),
      emailAddress: new FormControl("", Validators.required),
    });
  }

  public get name(): FormControl {
    return this.controls.name as FormControl;
  }

  public get emailAddress(): FormControl {
    return this.controls.emailAddress as FormControl;
  }

  public get comments(): FormControl {
    return this.controls.comments as FormControl;
  }
}
