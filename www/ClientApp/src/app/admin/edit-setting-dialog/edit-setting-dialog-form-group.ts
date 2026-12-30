import { FormControl, FormGroup, Validators } from "@angular/forms";

export class EditSettingDialogFormGroup extends FormGroup {
  constructor() {
    super({
      name: new FormControl("", Validators.required),
      shortDescription: new FormControl(""),
      longDescription: new FormControl(""),
      dataType: new FormControl("", Validators.required),
      intValue: new FormControl(""),
      dateTimeValue: new FormControl(""),
      stringValue: new FormControl(""),
      bitValue: new FormControl(""),
      floatValue: new FormControl(""),
      binaryValue: new FormControl("")
    });
  }

  public get name(): FormControl {
    return this.controls.name as FormControl;
  }

  public get shortDescription(): FormControl {
    return this.controls.shortDescription as FormControl;
  }

  public get longDescription(): FormControl {
    return this.controls.longDescription as FormControl;
  }

  public get dataType(): FormControl {
    return this.controls.dataType as FormControl;
  }

  public get intValue(): FormControl {
    return this.controls.intValue as FormControl;
  }

  public get dateTimeValue(): FormControl {
    return this.controls.dateTimeValue as FormControl;
  }

  public get stringValue(): FormControl {
    return this.controls.stringValue as FormControl;
  }

  public get bitValue(): FormControl {
    return this.controls.bitValue as FormControl;
  }

  public get floatValue(): FormControl {
    return this.controls.floatValue as FormControl;
  }

  public get binaryValue(): FormControl {
    return this.controls.binaryValue as FormControl;
  }
}
