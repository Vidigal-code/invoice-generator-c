import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { AuditLog } from '../../../core/models/admin.model';
import { Contract } from '../../../core/models/contract.model';
import { PageRequest, emptyPage } from '../../../core/models/paging.model';
import { ContractsService } from '../../../core/services/contracts.service';
import { AuditLogTableComponent } from '../audit-logs/audit-log-table.component';

@Component({
  selector: 'app-contract-history-dialog',
  imports: [MatDialogModule, MatButtonModule, MatPaginatorModule, MatProgressSpinnerModule, AuditLogTableComponent],
  templateUrl: './contract-history-dialog.component.html'
})
export class ContractHistoryDialogComponent {
  private readonly contractsApi = inject(ContractsService);

  readonly contract = inject<Contract>(MAT_DIALOG_DATA);
  readonly history = signal(emptyPage<AuditLog>(10));
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  constructor() {
    this.load({ page: 1, pageSize: this.history().pageSize });
  }

  onPage(event: PageEvent): void {
    this.load({ page: event.pageIndex + 1, pageSize: event.pageSize });
  }

  private load(page: PageRequest): void {
    this.loading.set(true);
    this.errorMessage.set('');
    this.contractsApi.getHistory(this.contract.id, page).subscribe({
      next: history => {
        this.history.set(history);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(apiErrorMessage(error, 'Não foi possível carregar o histórico.'));
      }
    });
  }
}
