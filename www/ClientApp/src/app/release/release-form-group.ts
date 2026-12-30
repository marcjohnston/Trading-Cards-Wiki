import { FormControl, FormGroup, Validators } from "@angular/forms";

export class ReleaseFormGroup extends FormGroup {
  constructor() {
    super({
      comments: new FormControl(),
      day: new FormControl(),
      manufacturerId: new FormControl(),
      title: new FormControl("", Validators.required),
      month: new FormControl(),
      year: new FormControl()
    });
  }

  public get title(): FormControl {
    return this.controls.title as FormControl;
  }

  public get manufacturerId(): FormControl {
    return this.controls.manufacturerId as FormControl;
  }

  public get year(): FormControl {
    return this.controls.year as FormControl;
  }

  public get month(): FormControl {
    return this.controls.month as FormControl;
  }

  public get day(): FormControl {
    return this.controls.day as FormControl;
  }

  public get comments(): FormControl {
    return this.controls.comments as FormControl;
  }
}
