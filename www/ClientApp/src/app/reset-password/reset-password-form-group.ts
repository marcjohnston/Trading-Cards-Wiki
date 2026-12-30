import { FormControl, FormGroup, Validators, ValidatorFn, ValidationErrors } from "@angular/forms";

export const passwordsMatch: ValidatorFn = (control: FormGroup): ValidationErrors | null => {
  const newPassword = control.get('newPassword').value;
  const confirmPassword = control.get('confirmPassword').value;

  return newPassword !== confirmPassword ? { confirmPasswordMismatch: true } : null;
};

export class ResetPasswordFormGroup extends FormGroup {
  constructor() {
    super({
      newPassword: new FormControl("", Validators.required),
      confirmPassword: new FormControl("", Validators.required),
    }, { validators: passwordsMatch });
  }

  public get newPassword(): FormControl {
    return this.controls.newPassword as FormControl;
  }
}
