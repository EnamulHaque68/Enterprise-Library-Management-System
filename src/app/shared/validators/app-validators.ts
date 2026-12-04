import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export class AppValidators {
  static notWhitespace(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').toString().trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  static validEmail(): ValidatorFn {
    const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.value) return null;
      return emailRegex.test(control.value) ? null : { invalidEmail: true };
    };
  }

  static minLengthCustom(min: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.value) return null;
      return control.value.length < min
        ? { minLengthCustom: { requiredLength: min, actualLength: control.value.length } }
        : null;
    };
  }
}
