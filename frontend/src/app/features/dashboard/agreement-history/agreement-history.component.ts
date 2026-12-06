import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AGREEMENT_STATUS_LABELS } from '../../../core/constants/labels.constants';
import { AgreementSummary } from '../../../core/models/agreement.model';
import { PagedResponse } from '../../../core/models/paging.model';

@Component({
  selector: 'app-agreement-history',
  imports: [
    CurrencyPipe,
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatPaginatorModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './agreement-history.component.html'
})
export class AgreementHistoryComponent {
  readonly agreements = input.required<PagedResponse<AgreementSummary>>();
  readonly loading = input(false);
  readonly selectedAgreementId = input<string | null>(null);

  readonly open = output<AgreementSummary>();
  readonly pageChange = output<PageEvent>();
  readonly refresh = output<void>();

  readonly statusLabels = AGREEMENT_STATUS_LABELS;
}
