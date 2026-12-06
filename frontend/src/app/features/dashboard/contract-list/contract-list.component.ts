import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CONTRACT_STATUS_LABELS, WALLET_LABELS } from '../../../core/constants/labels.constants';
import { Contract } from '../../../core/models/contract.model';
import { PagedResponse } from '../../../core/models/paging.model';

@Component({
  selector: 'app-contract-list',
  imports: [MatCardModule, MatButtonModule, MatIconModule, MatPaginatorModule, MatProgressSpinnerModule],
  templateUrl: './contract-list.component.html'
})
export class ContractListComponent {
  readonly contracts = input.required<PagedResponse<Contract>>();
  readonly loading = input(false);
  readonly calculating = input(false);
  readonly selectedContractId = input<string | null>(null);

  readonly calculate = output<Contract>();
  readonly pageChange = output<PageEvent>();
  readonly refresh = output<void>();

  readonly walletLabels = WALLET_LABELS;
  readonly statusLabels = CONTRACT_STATUS_LABELS;
}
