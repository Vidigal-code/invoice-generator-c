import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { WALLET_LABELS } from '../../../core/constants/labels.constants';
import { Debt } from '../../../core/models/debt.model';
import { CalculationMemoryComponent } from '../calculation-memory/calculation-memory.component';

/** Dívida atualizada do contrato: totais, regras aplicadas e memória de cálculo. */
@Component({
  selector: 'app-debt-panel',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, MatCardModule, MatIconModule, CalculationMemoryComponent],
  templateUrl: './debt-panel.component.html'
})
export class DebtPanelComponent {
  readonly debt = input.required<Debt>();

  readonly walletLabels = WALLET_LABELS;
}
