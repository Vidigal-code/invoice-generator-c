import { Clipboard } from '@angular/cdk/clipboard';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, output, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { AGREEMENT_STATUS_LABELS } from '../../../core/constants/labels.constants';
import { Agreement, Billet } from '../../../core/models/agreement.model';
import { CalculationEntry } from '../../../core/models/debt.model';
import { BilletViewerComponent } from '../billet-viewer/billet-viewer.component';
import { CalculationMemoryComponent } from '../calculation-memory/calculation-memory.component';

/** Acordo formalizado: condições, memória de cálculo e boletos das parcelas. */
@Component({
  selector: 'app-agreement-detail',
  imports: [
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    BilletViewerComponent,
    CalculationMemoryComponent
  ],
  templateUrl: './agreement-detail.component.html',
  styleUrl: './agreement-detail.component.scss'
})
export class AgreementDetailComponent {
  private readonly clipboard = inject(Clipboard);

  readonly agreement = input.required<Agreement>();
  readonly title = input('Acordo');
  readonly closed = output<void>();

  readonly calculationEntries = computed<CalculationEntry[]>(() =>
    this.agreement().items.map(({ installmentNumber, ...entry }) => ({ number: installmentNumber, ...entry }))
  );
  readonly viewedBilletId = signal<number | null>(null);
  readonly copiedBilletId = signal<number | null>(null);

  readonly statusLabels = AGREEMENT_STATUS_LABELS;

  toggleBillet(billet: Billet): void {
    this.viewedBilletId.update(current => (current === billet.id ? null : billet.id));
  }

  copyDigitableLine(billet: Billet): void {
    if (this.clipboard.copy(billet.digitableLine)) {
      this.copiedBilletId.set(billet.id);
    }
  }
}
