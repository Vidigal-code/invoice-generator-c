import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { filter, switchMap } from 'rxjs';
import { USER_ROLE_LABELS } from '../../../core/constants/labels.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { UpdateUserRequest, User } from '../../../core/models/admin.model';
import { PageRequest, emptyPage } from '../../../core/models/paging.model';
import { AdminService } from '../../../core/services/admin.service';
import { NotificationDialogService } from '../../../core/services/notification-dialog.service';
import { ResetPasswordDialogComponent } from '../dialogs/reset-password-dialog.component';
import { UserEditDialogComponent } from '../dialogs/user-edit-dialog.component';

const DIALOG_SIZE = { width: '480px', maxWidth: '96vw' };

@Component({
  selector: 'app-admin-users',
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './admin-users.component.html'
})
export class AdminUsersComponent {
  private readonly adminApi = inject(AdminService);
  private readonly dialog = inject(MatDialog);
  private readonly notify = inject(NotificationDialogService);

  readonly filters = inject(NonNullableFormBuilder).group({ search: '' });
  readonly users = signal(emptyPage<User>(20));
  readonly loading = signal(false);

  readonly roleLabels = USER_ROLE_LABELS;

  constructor() {
    this.search();
  }

  search(): void {
    this.load({ page: 1, pageSize: this.users().pageSize });
  }

  onPage(event: PageEvent): void {
    this.load({ page: event.pageIndex + 1, pageSize: event.pageSize });
  }

  openEdit(user: User): void {
    this.dialog
      .open<UserEditDialogComponent, User, UpdateUserRequest>(UserEditDialogComponent, { ...DIALOG_SIZE, data: user })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(request => this.adminApi.updateUser(user.id, request))
      )
      .subscribe({
        next: () => {
          this.notify.showSuccess('Usuário atualizado.');
          this.load({ page: this.users().page, pageSize: this.users().pageSize });
        },
        error: (error: HttpErrorResponse) => this.notify.showError('Erro ao atualizar usuário', apiErrorMessage(error))
      });
  }

  openResetPassword(user: User): void {
    this.dialog
      .open<ResetPasswordDialogComponent, User, string>(ResetPasswordDialogComponent, { ...DIALOG_SIZE, data: user })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(newPassword => this.adminApi.resetPassword(user.id, newPassword))
      )
      .subscribe({
        next: () => this.notify.showSuccess('Senha redefinida.'),
        error: (error: HttpErrorResponse) => this.notify.showError('Erro ao redefinir senha', apiErrorMessage(error))
      });
  }

  private load(page: PageRequest): void {
    this.loading.set(true);
    this.adminApi.listUsers(this.filters.getRawValue().search, page).subscribe({
      next: users => {
        this.users.set(users);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.notify.showError('Usuários', apiErrorMessage(error));
      }
    });
  }
}
