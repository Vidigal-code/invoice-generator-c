import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { AUDIT_ACTION_LABELS, AUDIT_ENTITY_LABELS } from '../../../core/constants/labels.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { AuditLog } from '../../../core/models/admin.model';
import { PageRequest, emptyPage } from '../../../core/models/paging.model';
import { AdminService } from '../../../core/services/admin.service';
import { NotificationDialogService } from '../../../core/services/notification-dialog.service';
import { AuditLogTableComponent } from './audit-log-table.component';

@Component({
  selector: 'app-admin-audit-logs',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    AuditLogTableComponent
  ],
  templateUrl: './admin-audit-logs.component.html'
})
export class AdminAuditLogsComponent {
  private readonly adminApi = inject(AdminService);
  private readonly notify = inject(NotificationDialogService);

  readonly filters = inject(NonNullableFormBuilder).group({ action: '', entityName: '' });
  readonly logs = signal(emptyPage<AuditLog>(50));
  readonly loading = signal(false);

  readonly actionOptions = Object.entries(AUDIT_ACTION_LABELS);
  readonly entityOptions = Object.entries(AUDIT_ENTITY_LABELS);

  constructor() {
    this.search();
  }

  search(): void {
    this.load({ page: 1, pageSize: this.logs().pageSize });
  }

  onPage(event: PageEvent): void {
    this.load({ page: event.pageIndex + 1, pageSize: event.pageSize });
  }

  private load(page: PageRequest): void {
    this.loading.set(true);
    this.adminApi.listAuditLogs(this.filters.getRawValue(), page).subscribe({
      next: logs => {
        this.logs.set(logs);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.notify.showError('Auditoria', apiErrorMessage(error));
      }
    });
  }
}
