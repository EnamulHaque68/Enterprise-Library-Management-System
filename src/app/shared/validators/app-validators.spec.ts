import { FormControl } from '@angular/forms';
import { AppValidators } from './app-validators';

describe('AppValidators', () => {
  describe('notWhitespace', () => {
    it('should return error if control value is only whitespace', () => {
      const validator = AppValidators.notWhitespace();
      const control = new FormControl('   ');
      expect(validator(control)).toEqual({ whitespace: true });
    });

    it('should return null if control has valid characters', () => {
      const validator = AppValidators.notWhitespace();
      const control = new FormControl('valid text');
      expect(validator(control)).toBeNull();
    });
  });

  describe('validEmail', () => {
    it('should return null for valid email address', () => {
      const validator = AppValidators.validEmail();
      const control = new FormControl('admin@library.edu');
      expect(validator(control)).toBeNull();
    });

    it('should return error for invalid email address', () => {
      const validator = AppValidators.validEmail();
      const control = new FormControl('not-an-email');
      expect(validator(control)).toEqual({ invalidEmail: true });
    });
  });

  describe('minLengthCustom', () => {
    it('should return error if value length is below minimum', () => {
      const validator = AppValidators.minLengthCustom(5);
      const control = new FormControl('abc');
      expect(validator(control)).toEqual({ minLengthCustom: { requiredLength: 5, actualLength: 3 } });
    });

    it('should return null if value length meets minimum', () => {
      const validator = AppValidators.minLengthCustom(5);
      const control = new FormControl('abcdef');
      expect(validator(control)).toBeNull();
    });
  });
});
