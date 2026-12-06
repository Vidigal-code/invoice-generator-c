import { AbstractControl, ValidationErrors } from '@angular/forms';

const REQUIRED_PATTERNS = [/[A-Z]/, /[a-z]/, /\d/, /[^A-Za-z0-9]/];
const MIN_LENGTH = 8;

export const STRONG_PASSWORD_HINT =
  'Mínimo 8 caracteres, com maiúscula, minúscula, número e caractere especial.';

export function strongPasswordValidator(control: AbstractControl<string>): ValidationErrors | null {
  const password = control.value;
  if (!password) {
    return null;
  }

  const isStrong = password.length >= MIN_LENGTH && REQUIRED_PATTERNS.every(pattern => pattern.test(password));
  return isStrong ? null : { strongPassword: true };
}
