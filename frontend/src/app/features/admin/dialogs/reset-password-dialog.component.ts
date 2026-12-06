import { Component, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { User } from '../../../core/models/admin.model';
import { STRONG_PASSWORD_HINT, strongPasswordValidator } from '../../../core/validation/password-strength.validator';

@Component({
  selector: 'app-reset-password-dialog',
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './reset-password-dialog.component.html'
})
export class ResetPasswordDialogComponent {
  private readonly dialogRef = inject<MatDialogRef<ResetPasswordDialogComponent, string>>(MatDialogRef);

  readonly user = inject<User>(MAT_DIALOG_DATA);
  readonly passwordHint = STRONG_PASSWORD_HINT;
  readonly newPassword = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, strongPasswordValidator]
  });

  submit(): void {
    if (this.newPassword.valid) {
      this.dialogRef.close(this.newPassword.value);
    }
  }
}
