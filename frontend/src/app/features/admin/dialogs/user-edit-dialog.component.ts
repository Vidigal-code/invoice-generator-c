import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { USER_ROLE_LABELS } from '../../../core/constants/labels.constants';
import { UpdateUserRequest, User } from '../../../core/models/admin.model';
import { UserRole } from '../../../core/models/auth.model';

@Component({
  selector: 'app-user-edit-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule
  ],
  templateUrl: './user-edit-dialog.component.html'
})
export class UserEditDialogComponent {
  private readonly dialogRef = inject<MatDialogRef<UserEditDialogComponent, UpdateUserRequest>>(MatDialogRef);
  private readonly user = inject<User>(MAT_DIALOG_DATA);

  readonly roles: UserRole[] = ['Admin', 'User'];
  readonly roleLabels = USER_ROLE_LABELS;

  readonly form = inject(NonNullableFormBuilder).group({
    username: [
      this.user.username,
      [Validators.required, Validators.minLength(3), Validators.maxLength(50), Validators.pattern(/^[a-zA-Z0-9._-]+$/)]
    ],
    email: [this.user.email, [Validators.required, Validators.email]],
    role: [this.user.role, Validators.required],
    isActive: [this.user.isActive]
  });

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.getRawValue());
    }
  }
}
