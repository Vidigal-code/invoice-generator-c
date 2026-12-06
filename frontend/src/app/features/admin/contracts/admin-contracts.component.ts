import { CurrencyPipe } from '@angular/common';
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
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { filter, switchMap } from 'rxjs';
import { CONTRACT_STATUS_LABELS, WALLET_LABELS } from '../../../core/constants/labels.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { User } from '../../../core/models/admin.model';
import {
  Contract,
  ContractStatus,
  CreateContractRequest,
  UpdateContractRequest
} from '../../../core/models/contract.model';
import { PageRequest, emptyPage } from '../../../core/models/paging.model';
import { AdminService } from '../../../core/services/admin.service';
import { ContractsService } from '../../../core/services/contracts.service';
import { NotificationDialogService } from '../../../core/services/notification-dialog.service';
import { ContractCreateDialogComponent } from '../dialogs/contract-create-dialog.component';
import { ContractEditDialogComponent, ContractEditDialogData } from '../dialogs/contract-edit-dialog.component';
import { ContractHistoryDialogComponent } from '../dialogs/contract-history-dialog.component';

const OWNER_OPTIONS_PAGE: PageRequest = { page: 1, pageSize: 100 };
const DIALOG_SIZE = { width: '560px', maxWidth: '96vw' };

@Component({
  selector: 'app-admin-contracts',
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    MatTooltipModule
  ],
  templateUrl: './admin-contracts.component.html'
})
export class AdminContractsComponent {
  private readonly contractsApi = inject(ContractsService);
  private readonly adminApi = inject(AdminService);
  private readonly dialog = inject(MatDialog);
  private readonly notify = inject(NotificationDialogService);

  readonly filters = inject(NonNullableFormBuilder).group({
    search: '',
    status: '' as ContractStatus | ''
  });
  readonly contracts = signal(emptyPage<Contract>(20));
  readonly loading = signal(false);
  readonly owners = signal<User[]>([]);

  readonly walletLabels = WALLET_LABELS;
  readonly statusLabels = CONTRACT_STATUS_LABELS;
  readonly statuses: ContractStatus[] = ['Active', 'Negotiated', 'Closed', 'Cancelled'];

  constructor() {
    this.search();
    this.adminApi.listUsers('', OWNER_OPTIONS_PAGE).subscribe(users => this.owners.set(users.items));
  }

  search(): void {
    this.load({ page: 1, pageSize: this.contracts().pageSize });
  }

  onPage(event: PageEvent): void {
    this.load({ page: event.pageIndex + 1, pageSize: event.pageSize });
  }

  openCreate(): void {
    this.dialog
      .open<ContractCreateDialogComponent, User[], CreateContractRequest>(ContractCreateDialogComponent, {
        ...DIALOG_SIZE,
        data: this.owners()
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(request => this.contractsApi.create(request))
      )
      .subscribe(this.afterChange('Contrato criado.', 'Erro ao criar contrato'));
  }

  openEdit(contract: Contract): void {
    this.dialog
      .open<ContractEditDialogComponent, ContractEditDialogData, UpdateContractRequest>(
        ContractEditDialogComponent,
        { ...DIALOG_SIZE, data: { contract, owners: this.owners() } }
      )
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(request => this.contractsApi.update(contract.id, request))
      )
      .subscribe(this.afterChange('Contrato atualizado.', 'Erro ao atualizar contrato'));
  }

  openHistory(contract: Contract): void {
    this.dialog.open<ContractHistoryDialogComponent, Contract>(ContractHistoryDialogComponent, {
      width: '820px',
      maxWidth: '96vw',
      data: contract
    });
  }

  cancel(contract: Contract): void {
    this.notify
      .confirm(
        'Cancelar contrato',
        `Cancelar o contrato ${contract.contractNumber} de ${contract.debtorName}? Os acordos ativos vinculados serão quebrados.`,
        'Cancelar contrato'
      )
      .pipe(
        filter(Boolean),
        switchMap(() => this.contractsApi.cancel(contract.id))
      )
      .subscribe(this.afterChange('Contrato cancelado.', 'Erro ao cancelar contrato'));
  }

  private load(page: PageRequest): void {
    const { search, status } = this.filters.getRawValue();
    this.loading.set(true);
    this.contractsApi.list({ search, status: status || undefined }, page).subscribe({
      next: contracts => {
        this.contracts.set(contracts);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.notify.showError('Contratos', apiErrorMessage(error));
      }
    });
  }

  private afterChange(successMessage: string, errorTitle: string) {
    return {
      next: () => {
        this.notify.showSuccess(successMessage);
        this.load({ page: this.contracts().page, pageSize: this.contracts().pageSize });
      },
      error: (error: HttpErrorResponse) => this.notify.showError(errorTitle, apiErrorMessage(error))
    };
  }
}
