import { FormControl, FormGroup, Validators } from "@angular/forms";

export class EditManufacturerDialogFormGroup extends FormGroup {
  constructor() {
    super({
      name: new FormControl("", Validators.required)
    });
  }

  public get name(): FormControl {
    return this.controls.name as FormControl;
  }
}
