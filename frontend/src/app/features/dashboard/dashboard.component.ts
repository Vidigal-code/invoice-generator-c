import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { apiErrorMessage } from '../../core/http/api-error-message';
import { Agreement, AgreementSummary } from '../../core/models/agreement.model';
import { Contract } from '../../core/models/contract.model';
import { Debt } from '../../core/models/debt.model';
import { PageRequest, emptyPage } from '../../core/models/paging.model';
import { AgreementsService } from '../../core/services/agreements.service';
import { ContractsService } from '../../core/services/contracts.service';
import { NotificationDialogService } from '../../core/services/notification-dialog.service';
import { AgreementDetailComponent } from './agreement-detail/agreement-detail.component';
import { AgreementHistoryComponent } from './agreement-history/agreement-history.component';
import { ContractListComponent } from './contract-list/contract-list.component';
import { DebtPanelComponent } from './debt-panel/debt-panel.component';
import { NegotiationFormComponent } from './negotiation-form/negotiation-form.component';

const PAGE_SIZE = 10;
const FIRST_PAGE: PageRequest = { page: 1, pageSize: PAGE_SIZE };

function toPageRequest(event: PageEvent): PageRequest {
  return { page: event.pageIndex + 1, pageSize: event.pageSize };
}

/** Fluxo de cobrança: contrato → dívida atualizada → simulação → acordo → boletos. */
@Component({
  selector: 'app-dashboard',
  imports: [
    MatIconModule,
    MatProgressSpinnerModule,
    ContractListComponent,
    DebtPanelComponent,
    NegotiationFormComponent,
    AgreementDetailComponent,
    AgreementHistoryComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent {
  private readonly contractsApi = inject(ContractsService);
  private readonly agreementsApi = inject(AgreementsService);
  private readonly notify = inject(NotificationDialogService);

  readonly contracts = signal(emptyPage<Contract>(PAGE_SIZE));
  readonly loadingContracts = signal(false);
  readonly agreements = signal(emptyPage<AgreementSummary>(PAGE_SIZE));
  readonly loadingAgreements = signal(false);

  readonly debt = signal<Debt | null>(null);
  readonly loadingDebt = signal(false);
  readonly agreement = signal<Agreement | null>(null);
  readonly agreementTitle = signal('');

  constructor() {
    this.loadContracts(FIRST_PAGE);
    this.loadAgreements(FIRST_PAGE);
  }

  loadContracts(page: PageRequest): void {
    this.loadingContracts.set(true);
    this.contractsApi.list({}, page).subscribe({
      next: contracts => {
        this.contracts.set(contracts);
        this.loadingContracts.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loadingContracts.set(false);
        this.notify.showError('Contratos', apiErrorMessage(error));
      }
    });
  }

  loadAgreements(page: PageRequest): void {
    this.loadingAgreements.set(true);
    this.agreementsApi.list(page).subscribe({
      next: agreements => {
        this.agreements.set(agreements);
        this.loadingAgreements.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loadingAgreements.set(false);
        this.notify.showError('Histórico de acordos', apiErrorMessage(error));
      }
    });
  }

  onContractsPage(event: PageEvent): void {
    this.loadContracts(toPageRequest(event));
  }

  onAgreementsPage(event: PageEvent): void {
    this.loadAgreements(toPageRequest(event));
  }

  refreshContracts(): void {
    this.loadContracts(this.currentPage(this.contracts()));
  }

  refreshAgreements(): void {
    this.loadAgreements(this.currentPage(this.agreements()));
  }

  calculateDebt(contract: Contract): void {
    this.debt.set(null);
    this.agreement.set(null);
    this.loadingDebt.set(true);

    this.contractsApi.getDebt(contract.id).subscribe({
      next: debt => {
        this.debt.set(debt);
        this.loadingDebt.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loadingDebt.set(false);
        this.notify.showError('Cálculo da dívida', apiErrorMessage(error));
      }
    });
  }

  onFormalized(agreement: Agreement): void {
    this.debt.set(null);
    this.showAgreement(agreement, 'Acordo formalizado');
    this.refreshContracts();
    this.loadAgreements(FIRST_PAGE);
  }

  openAgreement(summary: AgreementSummary): void {
    this.agreementsApi.get(summary.id).subscribe({
      next: agreement => {
        this.debt.set(null);
        this.showAgreement(agreement, 'Detalhe do acordo');
      },
      error: (error: HttpErrorResponse) => this.notify.showError('Acordo', apiErrorMessage(error))
    });
  }

  closeAgreement(): void {
    this.agreement.set(null);
  }

  private showAgreement(agreement: Agreement, title: string): void {
    this.agreementTitle.set(title);
    this.agreement.set(agreement);
  }

  private currentPage({ page, pageSize }: PageRequest): PageRequest {
    return { page, pageSize };
  }
}
