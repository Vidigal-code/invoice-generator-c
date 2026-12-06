import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { User } from '../../../core/models/admin.model';
import { Contract, UpdateContractRequest } from '../../../core/models/contract.model';

export interface ContractEditDialogData {
  contract: Contract;
  owners: User[];
}

@Component({
  selector: 'app-contract-edit-dialog',
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './contract-edit-dialog.component.html'
})
export class ContractEditDialogComponent {
  private readonly dialogRef =
    inject<MatDialogRef<ContractEditDialogComponent, UpdateContractRequest>>(MatDialogRef);

  readonly data = inject<ContractEditDialogData>(MAT_DIALOG_DATA);

  readonly form = inject(NonNullableFormBuilder).group({
    contractNumber: [this.data.contract.contractNumber, [Validators.required, Validators.maxLength(50)]],
    debtorName: [this.data.contract.debtorName, [Validators.required, Validators.maxLength(200)]],
    debtorDocument: [this.data.contract.debtorDocument, Validators.required],
    ownerUserId: [this.data.contract.ownerUserId]
  });

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.getRawValue());
    }
  }
}
