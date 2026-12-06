import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { parseIsoDate, toIsoDate } from '../../../core/datetime/iso-date';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { Agreement, AgreementSimulation, AgreementSimulationRequest } from '../../../core/models/agreement.model';
import { Debt } from '../../../core/models/debt.model';
import { AgreementsService } from '../../../core/services/agreements.service';

interface InstallmentOption {
  count: number;
  discountPercent: number;
}

/** Negociação: escolhe as condições, simula no servidor e formaliza o acordo simulado. */
@Component({
  selector: 'app-negotiation-form',
  imports: [
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule
  ],
  templateUrl: './negotiation-form.component.html',
  styleUrl: './negotiation-form.component.scss'
})
export class NegotiationFormComponent implements OnInit {
  private readonly agreements = inject(AgreementsService);

  readonly debt = input.required<Debt>();
  readonly formalized = output<Agreement>();

  readonly form = inject(NonNullableFormBuilder).group({
    installmentsCount: [1, Validators.required],
    firstDueDate: [new Date(), Validators.required]
  });

  readonly terms = computed(() => this.debt().terms);
  readonly minFirstDueDate = computed(() => parseIsoDate(this.terms().minFirstDueDate));
  readonly maxFirstDueDate = computed(() => parseIsoDate(this.terms().maxFirstDueDate));
  readonly installmentOptions = computed<InstallmentOption[]>(() => {
    const { maxInstallments, discountTiers } = this.terms();
    return Array.from({ length: maxInstallments }, (_, index) => {
      const count = index + 1;
      const tier = discountTiers.find(candidate => count <= candidate.maxInstallments);
      return { count, discountPercent: tier?.chargesDiscountPercent ?? 0 };
    });
  });

  readonly simulation = signal<AgreementSimulation | null>(null);
  readonly busy = signal(false);
  readonly errorMessage = signal('');

  constructor() {
    this.form.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.simulation.set(null));
  }

  ngOnInit(): void {
    this.form.controls.firstDueDate.setValue(this.minFirstDueDate());
  }

  simulate(): void {
    if (this.form.invalid) {
      return;
    }

    this.start();
    this.agreements.simulate(this.conditions()).subscribe({
      next: simulation => {
        this.simulation.set(simulation);
        this.busy.set(false);
      },
      error: (error: HttpErrorResponse) => this.fail(error)
    });
  }

  formalize(): void {
    const simulation = this.simulation();
    if (!simulation) {
      return;
    }

    this.start();
    this.agreements.create({ ...this.conditions(), expectedTotalAmount: simulation.totalAmount }).subscribe({
      next: agreement => this.formalized.emit(agreement),
      error: (error: HttpErrorResponse) => {
        this.simulation.set(null);
        this.fail(error);
      }
    });
  }

  private conditions(): AgreementSimulationRequest {
    const { installmentsCount, firstDueDate } = this.form.getRawValue();
    return { contractId: this.debt().contractId, installmentsCount, firstDueDate: toIsoDate(firstDueDate) };
  }

  private start(): void {
    this.busy.set(true);
    this.errorMessage.set('');
  }

  private fail(error: HttpErrorResponse): void {
    this.busy.set(false);
    this.errorMessage.set(apiErrorMessage(error));
  }
}
