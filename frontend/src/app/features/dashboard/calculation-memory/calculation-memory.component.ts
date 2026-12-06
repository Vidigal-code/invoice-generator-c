import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { CalculationEntry } from '../../../core/models/debt.model';

/** Memória de cálculo: como cada parcela em aberto foi atualizada na data de referência. */
@Component({
  selector: 'app-calculation-memory',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './calculation-memory.component.html'
})
export class CalculationMemoryComponent {
  readonly entries = input.required<CalculationEntry[]>();
}
