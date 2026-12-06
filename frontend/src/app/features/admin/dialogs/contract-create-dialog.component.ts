import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { WALLET_LABELS } from '../../../core/constants/labels.constants';
import { toIsoDate } from '../../../core/datetime/iso-date';
import { User } from '../../../core/models/admin.model';
import { CreateContractRequest, WalletPortfolio } from '../../../core/models/contract.model';

@Component({
  selector: 'app-contract-create-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule
  ],
  templateUrl: './contract-create-dialog.component.html'
})
export class ContractCreateDialogComponent {
  private readonly dialogRef =
    inject<MatDialogRef<ContractCreateDialogComponent, CreateContractRequest>>(MatDialogRef);

  readonly owners = inject<User[]>(MAT_DIALOG_DATA);
  readonly wallets: WalletPortfolio[] = ['Standard'];
  readonly walletLabels = WALLET_LABELS;
  readonly maxInstallments = 120;

  readonly form = inject(NonNullableFormBuilder).group({
    contractNumber: ['', [Validators.required, Validators.maxLength(50)]],
    debtorName: ['', [Validators.required, Validators.maxLength(200)]],
    debtorDocument: ['', Validators.required],
    portfolio: [this.wallets[0], Validators.required],
    originalValue: [0, [Validators.required, Validators.min(0.01)]],
    installmentsCount: [1, [Validators.required, Validators.min(1), Validators.max(this.maxInstallments)]],
    firstDueDate: [new Date(), Validators.required],
    ownerUserId: [null as string | null]
  });

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    const { firstDueDate, ...contract } = this.form.getRawValue();
    this.dialogRef.close({ ...contract, firstDueDate: toIsoDate(firstDueDate) });
  }
}
